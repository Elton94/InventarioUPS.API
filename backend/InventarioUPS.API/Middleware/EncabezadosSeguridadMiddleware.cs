namespace InventarioUPS.API.Middleware
{
    // Encabezados que le dicen al navegador qué puede hacer con las respuestas de la API.
    public class EncabezadosSeguridadMiddleware
    {
        private readonly RequestDelegate _next;

        public EncabezadosSeguridadMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";

            // Swagger carga sus propios scripts; el resto de la API solo devuelve JSON.
            headers["Content-Security-Policy"] = context.Request.Path.StartsWithSegments("/swagger")
                ? "frame-ancestors 'none'"
                : "default-src 'none'; frame-ancestors 'none'";

            return _next(context);
        }
    }
}
