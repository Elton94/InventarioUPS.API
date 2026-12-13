# Guion del demo — UPS Asset Manager

## Acto 1 — Así lo usa tu cliente

| Tiempo | Se ve | Digo | Demuestra |
|---|---|---|---|
| 0:00 | Pantalla de inicio de sesión con el rótulo del caso: consultar el historial de UPS-CN-01 y revisar sus próximos cambios. | Caso de uso: saber cuándo se cambiaron las baterías del UPS de Centro Norte y qué cambio sigue. | Problema del informe: la información del equipo está dispersa entre correos, documentos y confirmaciones. |
| 0:08 | Se inicia sesión con la cuenta admin (contraseña oculta con puntos) y aparece Inicio con el menú de los módulos permitidos al rol. | Entro con mi usuario; la contraseña queda oculta y el menú muestra solo los módulos que permite mi rol. | Acceso controlado a la aplicación (objetivo 3: aplicación desarrollada). |
| 0:20 | Gestión de UPS: búsqueda «UPS-CN-01»; acercamiento a inventario, marca, modelo, serie y baterías (8 × VRLA AGM 12 V 9 Ah). | Busco el equipo por su número de inventario y veo su serie, su agencia y sus ocho baterías. | Objetivo 1: los participantes identifican el UPS por su número de inventario. |
| 0:32 | Cambios de baterías: «Buscar por» → Número de inventario → «UPS-CN-01»; aparecen sus registros. | En una sola búsqueda aparecen todos los cambios de baterías del equipo, sin revisar correos ni hojas sueltas. | Objetivos 1 y 2: necesidad de centralizar el historial y consultarlo con búsqueda visible. |
| 0:46 | Los dos registros Completado (15/3/2022 y 18/3/2024); se abre el detalle del cambio del 18/3/2024 y se cierra sin modificarlo. | Solo un cambio completado actualiza la fecha del último reemplazo: aquí, el dieciocho de marzo de 2024. | Regla de negocio: solo un cambio Completado actualiza el último reemplazo. |
| 0:58 | Nuevo cambio de baterías: UPS-CN-01, estado (lista con Programado, En proceso, Completado y Cancelado), fecha 20/1/2027, responsable, 8 baterías VRLA AGM 12 V 9 Ah. | Programo el siguiente cambio con su fecha, su responsable y la misma cantidad y tipo de baterías. | Objetivo 3: registro de intervenciones vinculadas al activo. |
| 1:14 | Clic en Guardar; aparece el mensaje real de confirmación y la fila nueva con el estado Programado sobre las completadas. | El sistema confirma el registro y lo muestra como programado, sin alterar la fecha del último reemplazo. | Distinción entre trabajo realizado y trabajo programado. |
| 1:24 | Proyecciones: año 2027 → Generar proyección; resumen de UPS con reemplazo, cambios, baterías y presupuesto estimado. | Genero la proyección de 2027 con el inventario, las fechas registradas y los costos configurados. | Necesidad del objetivo 2: planificación anual de baterías. |
| 1:36 | Plan de compras: tabla «Distribución mensual» con cambios, baterías e importe estimado por mes; UPS-CN-01 aparece en enero. | Veo cuántas baterías se necesitarían cada mes y su importe estimado en lempiras; el cambio programado aparece en enero. | Objetivo 3: módulo de proyección presupuestaria desarrollado. |
| 1:48 | Tarjeta «Pendientes vencidos sin fecha de atención» con UPS-CN-02, excluido del total anual. | Un equipo vencido sin fecha de atención aparece aparte y no se suma al presupuesto anual. | Separación entre lo programado y lo pendiente sin fecha. |
| 1:56 | El CSV exportado, abierto en Excel, muestra la columna Clasificación: «Proyección anual» y «Pendiente sin fecha». | El CSV exportado indica si cada fila es proyección anual o pendiente sin fecha, para revisarlo fuera. | Exportación del detalle para planificar compras. |

## Acto 2 — Por dentro

| Tiempo | Se ve | Digo | Demuestra |
|---|---|---|---|
| 2:04 | GitHub: repositorio Elton94/InventarioUPS.API y la lista de ramas master, desarrollo y fix/proyeccion-pendientes-20261024. | El código está en GitHub con las ramas master, desarrollo y una rama de corrección. | Código: repositorio y ramas reales. |
| 2:12 | GitHub: pull requests cerrados; el #1 «Mejora/pruebas y seguridad» aparece como Merged hacia desarrollo y su pestaña Checks muestra Backend (.NET 8) y Frontend (React) en verde. | Los cambios nuevos entran por un pull request; este trajo el pipeline, los encabezados de seguridad y el README. | Código: rama y pull request revisado antes de integrarse. |
| 2:22 | GitHub Actions: ejecución «Mejora/pruebas y seguridad» con los trabajos Backend y Frontend en verde; el paso «Pruebas del backend» termina con Passed: 81, Failed: 0. | GitHub Actions compila y corre las 81 pruebas del backend y las del frontend; si una falla, no integro el cambio. | Código: integración continua con pruebas automáticas. |
| 2:32 | Sesión de demo.consulta (rol Consulta): el menú no ofrece Usuarios y Roles ni el botón de nuevo cambio; al escribir /usuarios en la barra, la aplicación lo regresa a Inicio. | Un usuario de solo consulta no ve las funciones administrativas y, si escribe la ruta, vuelve a Inicio. | Seguridad: permisos por rol en la interfaz. |
| 2:40 | PowerShell: el mismo usuario intenta crear un cambio con POST /api/Mantenimiento; la API responde 403 Forbidden. | Si llama directo a la API para crear un cambio, el servidor revisa el permiso y responde 403. | Seguridad: autorización validada en el servidor. |
| 2:48 | Script contra localhost: sin token → 401; token alterado → 401; rol sin permiso → 403; resumen en pantalla. | Contra mi entorno local, una llamada sin token o con el token alterado se rechaza con 401. | Seguridad: validación de firma y vigencia del JWT. |
| 2:56 | PowerShell: el script lista los nombres Jwt:Key y ConnectionStrings:DefaultConnection, dónde se leen (appsettings.json o variable de entorno) y los valores como [oculto]. | Muestro dónde se configuran la clave del token y la conexión a la base, sin mostrar sus valores. | Seguridad: nombres y ubicación de la configuración sensible, sin valores. |
| 3:04 | DevTools de Edge, pestaña Red: la página responde 200 y sus encabezados de respuesta muestran Content-Security-Policy con frame-ancestors, X-Frame-Options: DENY y X-Content-Type-Options: nosniff. | En el navegador se ven los encabezados de seguridad: CSP con frame-ancestors, X-Frame-Options en DENY y nosniff. | Seguridad: encabezados de seguridad en las respuestas. |
| 3:14 | Swagger UI en https://localhost:7295/swagger con los controladores y el esquema Bearer; el token se pega fuera de cámara. | La API está documentada con Swagger y sus endpoints se autentican con un token Bearer. | Integración: documentación OpenAPI real. |
| 3:21 | GET /api/Mantenimiento/ups/{id} del UPS-CN-01: código 200 y JSON con estado, fecha, baterías e inventario. | Con un token válido, entra el identificador del UPS y sale su historial; exige el permiso de ver cambios. | Integración: entrada, salida y permiso requerido. |
| 3:30 | Diagrama: React + Vite (:5173, proxy /api) → API ASP.NET Core 8 en HTTPS :7295 (JWT, permisos, auditoría) → SQL Server, todo en el equipo de desarrollo. | Tres capas, React, API en ASP.NET Core y SQL Server, que hoy corren solo en mi equipo de desarrollo. | Operación: arquitectura y lugar de ejecución. |
| 3:38 | sqlcmd: BACKUP de InventarioUPS_Demo, restauración en InventarioUPS_Demo_Restore y conteo de UPS y cambios iguales en ambas. | Respaldo la base de demostración, la restauro en otra base y los conteos coinciden. | Operación: respaldo y restauración en pruebas. |
| 3:47 | App_Data/auditoria.log con la línea del POST del cambio programado (usuario, rol, ruta, estado 201) y la del intento rechazado (403). | Cada escritura queda en la bitácora con usuario, ruta y resultado, incluido el intento rechazado. | Operación: bitácoras y detección de fallos. |

---

**Duración total:** 3:56. Acto 1: 0:00–2:04 (53%). Acto 2: 2:04–3:56 (47%).

Los datos de pantalla son ficticios (agencia Centro Norte, UPS-CN-01 y UPS-CN-02). Los importes son estimaciones, no compras ni presupuesto aprobado. Mostrar la proyección no comprueba su exactitud, y el demo no sustituye la evaluación de tiempos del informe.
