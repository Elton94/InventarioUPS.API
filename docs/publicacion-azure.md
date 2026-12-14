# Cómo publico la aplicación en Azure

Esta guía es para publicar una copia de demostración de UPS Asset Manager. La copia publicada solo lleva la base `InventarioUPS_Demo`, con datos de ejemplo. Nunca se sube la base real ni información de BAC.

Antes de empezar, guarda el correo en el que BAC autoriza la publicación.

La publicación es manual. El pipeline de GitHub Actions sigue haciendo lo mismo de siempre: compila y corre las pruebas, pero no publica nada.

## Lo que se crea

| Parte | Servicio de Azure | Plan |
|---|---|---|
| Base de datos | Azure SQL Database | Oferta gratuita |
| API (.NET 8) | Azure App Service, Linux | Free F1 |
| Frontend (React) | Azure Static Web Apps | Free |

## 1. Cuenta

1. Entra a [Azure for Students](https://azure.microsoft.com/free/students/) con el correo de CEUTEC. No pide tarjeta.
2. En el portal de Azure, crea un **grupo de recursos**, por ejemplo `rg-upsassetmanager`. Usa la misma región para todo; si una región no te deja crear algo, prueba con otra que permita tu suscripción.

## 2. Base de datos

1. Busca **Azure SQL** → **Crear base de datos SQL**. En la parte de arriba debe salir el aviso de la oferta gratuita: presiona **Aplicar oferta**.
2. Crea un servidor nuevo con autenticación de SQL. Inventa un usuario administrador y una contraseña larga; **no los escribas en ningún archivo del repositorio**.
3. Cuando el formulario pregunte qué hacer al terminar el límite gratuito del mes, elige **pausar la base hasta el próximo mes**. Así no hay cobros.
4. En **Redes**, activa *Permitir que los servicios de Azure accedan a este servidor* y agrega la IP de tu equipo.
5. Copia la estructura y los datos de demostración:
   - En SQL Server Management Studio, clic derecho sobre `InventarioUPS_Demo` → **Tareas** → **Generar scripts**.
   - Elige toda la base. En **Avanzado**, pon *Tipos de datos para incluir en el script* = **Esquema y datos** y *Tipo de motor* = **Base de datos SQL de Microsoft Azure**.
   - Conéctate desde SSMS al servidor de Azure y ejecuta el script en la base nueva.
6. En la base de Azure, en **Cadenas de conexión**, copia la de ADO.NET. La vas a pegar en el paso 3, nunca en el código.

## 3. API

1. Busca **App Services** → **Crear** → **Aplicación web**.
   - Publicar: **Código**. Pila: **.NET 8 (LTS)**. Sistema operativo: **Linux**. Plan: **Free F1**.
2. En la aplicación creada, ve a **Configuración** y deja **Solo HTTPS** activado.
3. En **Variables de entorno**:

   | Pestaña | Nombre | Valor |
   |---|---|---|
   | Configuración de la aplicación | `Jwt__Key` | Una clave nueva, larga y aleatoria (32 caracteres o más). No uses la que estuvo en el repositorio. |
   | Configuración de la aplicación | `Cors__Origenes__0` | La dirección del frontend del paso 4, por ejemplo `https://nombre.azurestaticapps.net`. Puedes llenarla después. |
   | Cadenas de conexión | `DefaultConnection` | La cadena del paso 2 con la contraseña. Tipo: **SQLAzure**. |

   Para generar una clave en PowerShell:

   ```powershell
   [Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }))
   ```

4. Publica desde Visual Studio: clic derecho sobre `InventarioUPS.API` → **Publicar** → **Azure** → **Azure App Service (Linux)** → elige la aplicación → **Publicar**.
5. Abre `https://<tu-api>.azurewebsites.net/api/agencias`. Debe responder **401**: la API está arriba y pide sesión. Swagger no se muestra fuera de desarrollo.

## 4. Frontend

1. Busca **Static Web Apps** → **Crear**. Plan: **Free**. En *Origen de implementación* elige **Otro**, para publicar a mano.
2. Compila el frontend apuntando a la API publicada:

   ```powershell
   $env:VITE_API_URL = "https://<tu-api>.azurewebsites.net/api"
   npm run build
   Remove-Item Env:VITE_API_URL
   ```

3. En la Static Web App, **Administrar token de implementación** y copia el token. Publica:

   ```powershell
   npx @azure/static-web-apps-cli deploy ./frontend/dist --deployment-token "<token>" --env production
   ```

   El token es una credencial: no lo guardes en el repositorio ni lo muestres en capturas o videos.

4. Copia la dirección de la Static Web App y ponla en `Cors__Origenes__0` de la API (paso 3). Guarda; la API se reinicia sola.

`frontend/public/staticwebapp.config.json` hace que las rutas de React funcionen al recargar y agrega los encabezados de seguridad al frontend.

## 5. Revisión antes de compartir la dirección

1. Entra con el usuario de demostración y **cámbiale la contraseña** desde **Usuarios**. La que usaba en local no debe servir en la copia publicada.
2. En las herramientas del navegador (F12 → Red), revisa que la API y el frontend envíen `X-Content-Type-Options`, `X-Frame-Options`, `Content-Security-Policy` y `Strict-Transport-Security`.
3. Prueba el login con `' OR '1'='1' --` como usuario y cualquier contraseña: debe responder **401**.
4. Intenta entrar seis veces seguidas con una contraseña equivocada: el sexto intento debe responder **429**.
5. Revisa que no aparezca ningún dato real de BAC.

## Si algo falla

- **La API no arranca:** casi siempre falta `Jwt__Key` o `DefaultConnection`, o la clave es demasiado corta. Mira **Secuencia de registro** en el App Service.
- **El frontend dice error de red:** revisa que `Cors__Origenes__0` tenga exactamente la dirección del frontend, con `https://` y sin `/` al final.
- **La primera carga tarda:** el plan gratuito apaga la API cuando no se usa, y la base de datos también se pausa. Espera unos segundos y recarga.
