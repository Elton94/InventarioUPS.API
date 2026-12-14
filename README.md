# UPS Asset Manager

[![Pruebas](https://github.com/Elton94/InventarioUPS.API/actions/workflows/pruebas.yml/badge.svg)](https://github.com/Elton94/InventarioUPS.API/actions/workflows/pruebas.yml)

**Sistema web de inventario y control de cambios de baterías de UPS para BAC Honduras, 2026**

Este es el proyecto de mi práctica profesional en el área de Redes de Telecomunicaciones de BAC Honduras. Nació de un problema muy concreto: para saber cuándo se cambiaron las baterías de un UPS había que revisar correos del proveedor, hojas de mantenimiento y, muchas veces, llamar a la agencia. La aplicación junta en un solo lugar cada equipo, sus cambios de baterías y la proyección de lo que habrá que comprar cada año.

Todo lo que se ve en las capturas y en los videos usa datos de demostración. El repositorio no contiene información del banco.

## Autor

Elton Eduardo Martinez Fuentes, Ingeniería en Informática, CEUTEC.

Práctica profesional, Proyecto de Graduación Fase 2.

Token de propiedad: `LEARN-CAP-8596457D`

## Documentos de la práctica

Todo lo de la entrega está en la carpeta `tesis`:

- [Informe de práctica (Word)](tesis/UPSAssetManegement%20Informe.docx) y [su versión en PDF](tesis/UPSAssetManegement%20Informe.pdf)
- [Presentación de la defensa](tesis/Presentaci%C3%B3n%20de%20defensa%20UPS%20%E2%80%94%20CEUTEC%20Actualizada.pptx)
- [Guion del video demo](tesis/guion-demo.md)
- Formularios de la práctica: [FO-GR-006, visita](tesis/formularios/fo_gr_006.pdf), [FO-GR-002, descripción de cargo](tesis/formularios/fo_gr_002.pdf) y [FO-GR-004, evaluación de la empresa](tesis/formularios/fo_gr_004.pdf)

## Qué hace la aplicación

- Registra las agencias y sus UPS, con número de inventario, serie, marca, modelo y baterías.
- Guarda cada cambio de baterías con su fecha, estado, responsable y cantidad. Solo un cambio completado actualiza la fecha del último reemplazo.
- Proyecta, mes a mes, cuántas baterías habrá que reemplazar en un año y cuánto costarían en lempiras. Los equipos vencidos sin fecha de atención se muestran aparte.
- Exporta el plan de compras a CSV.
- Controla el acceso por usuario, rol y permisos.

No gestiona inspecciones, limpieza ni reparaciones generales; solo cambios de baterías.

## Cómo está construida

| Capa | Tecnología |
|---|---|
| Interfaz | React + Vite + MUI |
| API | ASP.NET Core 8 (C#), con JWT y permisos por rol |
| Base de datos | SQL Server con Entity Framework Core |

## Pruébala en línea

Publiqué una copia de demostración en Azure: **https://witty-sea-0b1ec231e.4.azurestaticapps.net**

Esa copia usa solo la base de demostración, con agencias, equipos y usuarios ficticios. La base real del banco sigue en mi equipo y nunca se sube. BAC autorizó publicar esta versión de demostración.

Qué hay detrás:

| Parte | Servicio de Azure |
|---|---|
| Interfaz | Static Web Apps, plan Free |
| API | App Service Linux, plan Free F1 (`https://api-upsam-2941.azurewebsites.net`) |
| Base de datos | Azure SQL Database, plan Basic, con la copia de `InventarioUPS_Demo` |

La API está hecha en .NET 8, pero Azure ya solo ofrece .NET 10 en App Service, así que la publicada corre sobre .NET 10 con `DOTNET_ROLL_FORWARD=Major`. Actualizar el proyecto a .NET 10 queda como mejora pendiente.

Como uso los planes gratuitos, la API se apaga cuando nadie la usa: la primera carga puede tardar unos 30 segundos.

La publicación la hago a mano. El pipeline de GitHub Actions solo compila y corre las pruebas; no publica nada.

## Ramas y forma de trabajo

- `desarrollo`: donde hago el trabajo diario.
- `master`: la versión que entrego. Conserva el enlace que uso en Olisbel.
- Para un cambio nuevo creo una rama, abro un pull request hacia `desarrollo` y solo lo integro cuando las pruebas pasan en verde.

## Pruebas

Cada push y cada pull request corre en GitHub Actions ([pruebas.yml](.github/workflows/pruebas.yml)):

- **Backend:** 81 pruebas con xUnit. Usan SQLite en memoria, así que no necesitan SQL Server.
- **Frontend:** pruebas con `node --test` y la compilación de producción.

Para correrlas en tu equipo, desde la raíz:

```powershell
dotnet test backend/InventarioUPS.Tests
npm --prefix frontend test
npm run build
```

## Seguridad

- Cada endpoint revisa el permiso del usuario en el servidor. Si alguien se salta la interfaz y llama directo a la API sin permiso, recibe un 403.
- La sesión usa un token JWT con vencimiento.
- La API y el frontend envían los encabezados `X-Content-Type-Options`, `X-Frame-Options` y `Content-Security-Policy`. Fuera del ambiente de desarrollo, la API también envía HSTS.
- Las escrituras quedan registradas en una bitácora con usuario, ruta y resultado (`App_Data/auditoria.log`, que no se sube al repositorio).
- El inicio de sesión acepta 5 intentos por minuto desde una misma dirección IP. Al sexto, la API responde 429 y hay que esperar. Así un ataque de fuerza bruta no puede probar contraseñas sin parar.
- Las consultas pasan por Entity Framework, que manda los valores como parámetros. Un texto como `' OR '1'='1' --` en el usuario se trata como texto y el login responde 401.
- La clave JWT y la cadena de conexión no están en el repositorio. En mi equipo las guardo con `dotnet user-secrets`; publicada, la API las lee de la configuración de la aplicación. Si falta alguna, la API no arranca.
- CORS solo acepta los orígenes de `Cors:Origenes`: en local, Vite; publicada, la dirección del frontend.

## Cómo ejecutarla

Necesitas .NET 8, Node.js y una base de SQL Server. Antes de arrancar por primera vez, revisa [las instrucciones de la base de datos](backend/Database/README.md).

La primera vez guarda la clave JWT en los secretos de usuario de tu equipo. Tiene que ser larga, de 32 caracteres o más, y no se comparte:

```powershell
dotnet user-secrets set "Jwt:Key" "<una clave larga y aleatoria>" --project backend/InventarioUPS.API
```

La cadena de conexión local está en `appsettings.Development.json` y usa la cuenta de Windows, sin contraseña. Si tu servidor de SQL Server tiene otro nombre, cámbiala con user-secrets en lugar de editar el archivo:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<tu cadena>" --project backend/InventarioUPS.API
```

Instala las dependencias del frontend (solo la primera vez):

```powershell
npm --prefix frontend ci
```

En una terminal levanta la API con el perfil HTTPS:

```powershell
npm run dev:api
```

También puedes levantarla desde Visual Studio con el perfil `https`. Usa una de las dos opciones, no ambas.

En otra terminal levanta el frontend:

```powershell
npm run dev
```

Abre la dirección que muestre Vite. Intenta usar el puerto 5173 y, si está ocupado, toma el siguiente libre.

### Cómo se conectan el frontend y la API

En desarrollo, el navegador pide `/api` al mismo origen del frontend y Vite reenvía esas solicitudes a `https://localhost:7295`, que es el perfil `https` del backend. Así no hay problemas de CORS aunque Vite cambie de puerto. Si ves `ECONNREFUSED`, revisa que la API esté corriendo en el puerto 7295.

`VITE_API_URL` solo se usa al compilar para producción. Si no la configuras, la compilación usa `/api` y el servidor donde se publique debe redirigir esa ruta a la API.

Los pasos para publicarla en Azure están en [docs/publicacion-azure.md](docs/publicacion-azure.md).

## Para traer los últimos cambios

```powershell
git switch desarrollo
git pull --ff-only origin desarrollo
```

Después reinicia la API y el frontend.
