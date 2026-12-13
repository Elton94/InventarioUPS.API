# Base de datos

La base usa SQL Server. Los cambios de estructura los hago con scripts manuales, en el orden de esta carpeta, y no con migraciones de Entity Framework. Por eso no uses `Add-Migration` ni `Update-Database`: el `DbContext` solo describe el modelo que usa la aplicación.

Antes de correr cualquier script, detén la API y haz un respaldo de la base.

## Orden de los scripts

| Orden | Script | Qué hace |
|---|---|---|
| 1 | `20260919_LogicaNegocio.sql` | Reglas de negocio iniciales. |
| 2 | `20260921_NumeroInventarioUPS.sql` | Agrega el número de inventario a los UPS. |
| — | `20260922_IdentificadoresUnicosUPS.sql` | **No ejecutar.** Quedó reemplazado por `UPSIdInterno`. |
| — | `20260922_InventarioClavePrimariaUPS.sql` | **No ejecutar.** Era una propuesta anterior que se descartó. |
| 3 | `20260922_UPSIdInterno.sql` | Usa un Id interno automático como clave del UPS; inventario y serie quedan únicos y editables. |
| 4 | `20260922_MantenimientosSinCostos.sql` | Quita los costos de los registros de mantenimiento. |
| 5 | `20260923_CambiosBaterias.sql` | Deja el módulo solo para cambios de baterías. |
| 6 | `20260927_CatalogoBaterias.sql` | Crea el catálogo de tipos de batería. |
| 7 | `20260927_AdministracionCatalogos.sql` | Agrega la administración de catálogos y su historial. |
| 8 | `20260927_RevisionCampos.sql` | Ajusta campos y responsables. |
| 9 | `20260927_TiposBateriaYUsuarios.sql` | Versión vigente: baterías por tipo, voltaje y capacidad, y responsables ligados a usuarios. |

Si tu base ya tiene aplicados los primeros scripts, sigue desde el que te falte. Del paso 3 en adelante, los scripts son transaccionales: si algo sale mal, revierten la operación completa y no borran equipos ni cambios. También se pueden volver a ejecutar sin duplicar nada.

## Después de actualizar

1. Reinicia la API y el frontend.
2. Cierra sesión y vuelve a entrar, para que se carguen los permisos nuevos.
3. Revisa en **Configuración** los tipos de batería y los usuarios que pueden ser responsables.

## Cosas que conviene saber

**Identidad del UPS.** Cada UPS tiene un Id interno que el usuario nunca ve. El número de inventario y la serie son obligatorios, únicos y se pueden corregir sin perder el historial del equipo. Si `UPSIdInterno` encuentra identificadores repetidos o vacíos, se detiene para que los corrijas con los valores reales; no inventa números. Los valores `INV-PEND-...` se pueden reemplazar después desde el formulario.

**Costos.** `MantenimientosSinCostos` elimina los importes históricos de los mantenimientos; para recuperarlos necesitarías el respaldo anterior. Los costos de la proyección se configuran aparte y no se tocan.

**Cambios de baterías.** Los registros antiguos que no eran reemplazos se conservan en la base, pero no aparecen en el módulo ni en la proyección. Por compatibilidad, las rutas `/api/Mantenimiento` y `/mantenimientos` y los códigos de permisos conservan su nombre, aunque en pantalla dicen «Cambios de baterías».

**Baterías.** Cada batería se registra con tipo, voltaje (V) y capacidad (Ah). Los modelos anteriores y sus precios quedan archivados en tablas `Historico*`. Los valores de V y Ah que no se conocían quedan pendientes; no se deducen del nombre del modelo.

**Responsables.** El responsable de un cambio es una cuenta de usuario. La migración solo vincula los nombres que coinciden sin ambigüedad; los demás conservan el nombre histórico hasta que un administrador los asigne. Los proveedores no se convierten en usuarios automáticamente.

**Catálogos.** Las opciones se agregan, corrigen, desactivan y reactivan, pero no se borran. Desactivar una opción impide elegirla en registros nuevos, sin afectar los existentes. Las tres ciudades locales se identifican por una clasificación guardada, no por su nombre, así que renombrarlas no cambia la política de reemplazo.

## Comprobaciones

Las pruebas del backend revisan la sintaxis de cada script con el analizador T-SQL de Microsoft y prueban los flujos con SQLite en memoria:

```powershell
dotnet test backend/InventarioUPS.Tests
```

Estas pruebas no sustituyen correr los scripts en SQL Server sobre una copia respaldada de tu base.

Más detalles en [campos y catálogos](CAMPOS_Y_CATALOGOS.md) y en [reglas de la proyección](REGLAS_PROYECCION.md).
