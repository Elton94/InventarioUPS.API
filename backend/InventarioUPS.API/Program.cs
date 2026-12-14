using InventarioUPS.API.Data;
using InventarioUPS.API.Middleware;
using InventarioUPS.API.Repositories;
using InventarioUPS.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

// La clave no vive en el repositorio. En mi equipo la cargo con user-secrets
// y en Azure con la configuración de la aplicación (Jwt__Key).
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException(
        "Falta la clave JWT (Jwt:Key) o tiene menos de 32 bytes. Configúrala con user-secrets o con una variable de entorno.");

if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection")))
    throw new InvalidOperationException(
        "Falta la cadena de conexión (ConnectionStrings:DefaultConnection).");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddDbContext<InventarioUPSDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Solo se aceptan los orígenes de la configuración: en local, Vite;
// publicada, la dirección del frontend (Cors__Origenes__0).
var origenesPermitidos =
    builder.Configuration.GetSection("Cors:Origenes").Get<string[]>()
    ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("React", policy =>
        policy
            .WithOrigins(origenesPermitidos)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Límite de intentos de inicio de sesión por dirección IP, contra fuerza bruta.
var intentosLogin = builder.Configuration.GetValue("LimiteLogin:Intentos", 5);
var ventanaLogin = builder.Configuration.GetValue("LimiteLogin:VentanaSegundos", 60);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = intentosLogin,
                Window = TimeSpan.FromSeconds(ventanaLogin),
                QueueLimit = 0
            }));

    options.OnRejected = async (contexto, cancelacion) =>
    {
        contexto.HttpContext.Response.Headers.RetryAfter = ventanaLogin.ToString();
        await contexto.HttpContext.Response.WriteAsJsonAsync(
            new { mensaje = "Demasiados intentos de inicio de sesión. Espera un minuto y vuelve a intentarlo." },
            cancelacion);
    };
});

// En Azure App Service la API queda detrás de un proxy: así se toma la IP real del cliente.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
    options.ForwardLimit = 1;
});

builder.Services.AddScoped<IAgenciaRepository, AgenciaRepository>();
builder.Services.AddScoped<IUPSRepository, UPSRepository>();
builder.Services.AddScoped<IMantenimientoRepository, MantenimientoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IConfiguracionPresupuestoRepository, ConfiguracionPresupuestoRepository>();

builder.Services.AddScoped<IAgenciaService, AgenciaService>();
builder.Services.AddScoped<IUPSService, UPSService>();
builder.Services.AddScoped<IMantenimientoService, MantenimientoService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IConfiguracionPresupuestoService, ConfiguracionPresupuestoService>();
builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<
    IPasswordHasher<InventarioUPS.API.Models.Usuario>,
    PasswordHasher<InventarioUPS.API.Models.Usuario>>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese solamente el token JWT."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<InventarioUPSDbContext>();
    await DbSeeder.SeedAsync(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseForwardedHeaders();
app.UseMiddleware<EncabezadosSeguridadMiddleware>();
app.UseHttpsRedirection();
app.UseCors("React");
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<SesionActivaMiddleware>();
app.UseAuthorization();
app.UseMiddleware<AuditoriaMiddleware>();
app.MapControllers();
app.Run();
