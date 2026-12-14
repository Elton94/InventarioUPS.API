# Guion del demo — UPS Asset Manager

## Acto 1 — Así lo usa tu cliente

| Tiempo | Se ve | Digo | Demuestra |
|---|---|---|---|
| 0:00 | Inicio de sesión con el rótulo del caso UPS-CN-01. | Caso de uso: saber cuándo se cambiaron las baterías del UPS de Centro Norte y qué cambio sigue. | Problema del informe: la información del equipo está dispersa entre correos, documentos y confirmaciones. |
| 0:08 | Se inicia sesión (la contraseña sale con puntos) y aparece Inicio. | Entro con mi usuario; la contraseña queda oculta y el menú muestra solo los módulos que permite mi rol. | Acceso controlado a la aplicación (objetivo 3: aplicación desarrollada). |
| 0:28 | Gestión de UPS: se busca UPS-CN-01 y se ven sus datos. | Busco el equipo por su número de inventario y veo su serie, su agencia y sus ocho baterías. | Objetivo 1: los participantes identifican el UPS por su número de inventario. |
| 0:42 | Cambios de baterías: búsqueda por el inventario UPS-CN-01. | En una sola búsqueda aparecen todos los cambios de baterías del equipo, sin revisar correos ni hojas sueltas. | Objetivos 1 y 2: necesidad de centralizar el historial y consultarlo con búsqueda visible. |
| 0:58 | Dos cambios Completado; se abre el del 18/3/2024. | Solo un cambio completado actualiza la fecha del último reemplazo: aquí, el dieciocho de marzo de 2024. | Regla de negocio: solo un cambio Completado actualiza el último reemplazo. |
| 1:14 | Nuevo cambio: Programado, 20/1/2027, 8 baterías. | Programo el siguiente cambio con su fecha, su responsable y la misma cantidad y tipo de baterías. | Objetivo 3: registro de intervenciones vinculadas al activo. |
| 1:34 | Mensaje de confirmación y fila nueva en azul (Programado). | El sistema confirma el registro y lo muestra como programado, sin alterar la fecha del último reemplazo. | Distinción entre trabajo realizado y trabajo programado. |
| 1:50 | Proyecciones: año 2027 → Generar proyección. | Genero la proyección de 2027 con el inventario, las fechas registradas y los costos configurados. | Necesidad del objetivo 2: planificación anual de baterías. |
| 2:04 | Plan de compras: baterías e importe en lempiras por mes. | Veo cuántas baterías se necesitarían cada mes y su importe estimado en lempiras; el cambio programado aparece en enero. | Objetivo 3: módulo de proyección presupuestaria desarrollado. |
| 2:18 | Tarjeta del pendiente vencido sin fecha (UPS-CN-02). | Un equipo vencido sin fecha de atención aparece aparte y no se suma al presupuesto anual. | Separación entre lo programado y lo pendiente sin fecha. |
| 2:26 | CSV exportado con la columna Clasificación. | El CSV exportado indica si cada fila es proyección anual o pendiente sin fecha, para revisarlo fuera. | Exportación del detalle para planificar compras. |

## Acto 2 — Por dentro

| Tiempo | Se ve | Digo | Demuestra |
|---|---|---|---|
| 2:35 | GitHub: el repositorio y la lista de ramas. | El código está en GitHub con las ramas master, desarrollo y una rama de corrección. | Código: repositorio y ramas reales. |
| 2:45 | PR #1 con la etiqueta «Merged» y la pestaña Checks en verde. | Los cambios nuevos entran por un pull request; este trajo el pipeline, los encabezados de seguridad y el README. | Código: rama y pull request revisado antes de integrarse. |
| 3:02 | GitHub Actions: Backend y Frontend en verde; Passed: 81. | GitHub Actions compila y corre las 81 pruebas del backend y las del frontend; si una falla, no integro el cambio. | Código: integración continua con pruebas automáticas. |
| 3:14 | Usuario de consulta: sin menú de administración; /usuarios lo regresa a Inicio. | Un usuario de solo consulta no ve las funciones administrativas y, si escribe la ruta, vuelve a Inicio. | Seguridad: permisos por rol en la interfaz. |
| 3:21 | PowerShell: ese usuario intenta crear un cambio y recibe 403. | Si llama directo a la API para crear un cambio, el servidor revisa el permiso y responde 403. | Seguridad: autorización validada en el servidor. |
| 3:28 | Dirección pública: usuario «' OR '1'='1' --» y respuesta 401 en la pestaña Red. | En la dirección publicada pruebo una inyección SQL en el usuario; el servidor la trata como texto y responde 401. | Seguridad: un ataque de inyección bloqueado en el sitio publicado. |
| 3:36 | Intentos seguidos: el sexto muestra «Demasiados intentos» y la respuesta 429. | Al sexto intento en un minuto, la API responde 429 y frena la fuerza bruta. | Seguridad: límite de intentos de inicio de sesión. |
| 3:43 | Portal de Azure: Jwt__Key y DefaultConnection con el valor oculto. | En Azure, la clave del token y la conexión se guardan como variables; solo muestro sus nombres, nunca los valores. | Seguridad: secretos fuera del código; solo nombres y ubicación. |
| 3:52 | GitHub: appsettings.json sin Jwt:Key y con la conexión vacía. | En GitHub, appsettings.json no guarda la clave y la conexión está vacía. | Seguridad: el repositorio público no guarda secretos. |
| 3:58 | DevTools: CSP, X-Frame-Options: DENY y nosniff. | En el navegador se ven los encabezados de seguridad: CSP con frame-ancestors, X-Frame-Options en DENY y nosniff. | Seguridad: encabezados de seguridad en las respuestas. |
| 4:08 | Swagger con los endpoints y el esquema Bearer. | La API está documentada con Swagger y sus endpoints se autentican con un token Bearer. | Integración: documentación OpenAPI real. |
| 4:16 | GET del historial de UPS-CN-01: código 200 y JSON. | Con un token válido, entra el identificador del UPS y sale su historial; exige el permiso de ver cambios. | Integración: entrada, salida y permiso requerido. |
| 4:26 | Diagrama de tres capas; la copia de demostración está publicada en Azure. | Tres capas: React, API en ASP.NET Core y SQL Server. En desarrollo corren en mi equipo; la demo publicada, en Azure. | Operación: arquitectura y lugar de ejecución. |
| 4:35 | Respaldo y restauración de la base de demostración; los conteos coinciden. | Respaldo la base de demostración, la restauro en otra base y los conteos coinciden. | Operación: respaldo y restauración en pruebas. |
| 4:43 | Bitácora con el cambio guardado (201) y el intento rechazado (403). | Cada escritura queda en la bitácora con usuario, ruta y resultado, incluido el intento rechazado. | Operación: bitácoras y detección de fallos. |

---

**Duración total:** 4:51. Acto 1: 0:00–2:35 (53%). Acto 2: 2:35–4:51 (47%).

Los datos de pantalla son ficticios (agencia Centro Norte, UPS-CN-01 y UPS-CN-02). Los importes son estimaciones, no compras ni presupuesto aprobado. Mostrar la proyección no comprueba su exactitud, y el demo no sustituye la evaluación de tiempos del informe.
