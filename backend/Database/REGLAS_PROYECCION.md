# Reglas de operación y proyección

## Presupuesto

- Se proyecta desde el último cambio completado, o desde la instalación cuando no hay cambios.
- Cada fecha se calcula desde el día base más N ciclos; febrero no desplaza permanentemente el día del mes.
- Años futuros: se suman todas las fechas de enero a diciembre con el costo activo de ese año. No se hereda un precio de otro año ni se aplica inflación automática.
- Año actual: se estima lo pendiente desde hoy hasta diciembre. Los cambios ya completados no son gastos pendientes.
- Si el ciclo venció antes de hoy sin reemplazo y no hay un cambio Programado con fecha de hoy en adelante, el UPS se muestra aparte como «pendiente vencido sin fecha de atención». No genera ciclos ni suma su costo al presupuesto anual; ese costo se informa por separado como referencia. Al programar el cambio se calculan los ciclos posteriores.
- Si el UPS vencido tiene un cambio Programado con fecha de hoy en adelante, esa fecha es la atención del pendiente: se cuenta una sola vez, en el año en que está programada, y los ciclos siguientes parten de esa fecha hasta que se registre el cambio real.
- Si el UPS no está vencido, un trabajo Programado es una referencia operativa: no añade un segundo costo ni modifica el calendario ni la fecha real del último reemplazo.
- No se crean órdenes ni registros de cambios por generar un presupuesto.
- UPS, cambios y baterías se cuentan por separado: 1 UPS con 4 baterías y 4 cambios requiere 16 baterías.
- La consulta de años anteriores se rechaza: no hay un historial de presupuestos congelados ni de gastos reales.
- Se excluyen agencias inactivas y UPS de baja o fuera de servicio. Las fechas o cantidades inválidas se muestran como datos por corregir.
- Los precios deben ser positivos y tener máximo dos decimales. Se admite configurar 2029 y otros años futuros desde el año actual hasta 2100. La interfaz propone los próximos cinco años y otros años configurados.
- La política es global para todos los años. Modificarla recalcula las estimaciones; no modifica hechos históricos.

## Costos por tipo y especificaciones

- El usuario elige valor de referencia o valores por tipo. El modo referencia ignora los precios detallados; el modo tipo aplica el precio del tipo/año o la referencia del mismo año si no hay uno personalizado.
- La tabla muestra todos los tipos e inicialmente utiliza el valor de referencia. Los valores sin personalizar siguen vinculados a la referencia; restablecer referencia elimina el precio personalizado.
- La tabla se guarda en una sola transacción. Se rechazan tipos inexistentes o repetidos, costos no positivos y más de dos decimales.
- El precio por tipo se aplica a sus diferentes voltajes y capacidades. Es una estimación, no una cotización de un repuesto exacto.
- El resumen de compras separa tipo, voltaje y capacidad. Los filtros afectan el resumen, la distribución mensual y el CSV, que indica el método de cálculo y origen de cada precio.
- Un cambio programado no altera las especificaciones instaladas ni su costo proyectado. Solo completarlo actualiza tipo, V y Ah; cancelarlo recupera los datos anteriores.


## Catálogos y clasificación

La condición Local/Foránea se obtiene de la clasificación persistente de la ciudad.
Editar su nombre no cambia el calendario. Las opciones inactivas se conservan en los
registros existentes y en las proyecciones; su desactivación impide nuevas selecciones,
pero no retira equipos del inventario ni elimina necesidades de reemplazo.

## Operación

- Solo Completado modifica la fecha del último cambio. Cancelar o reprogramar un completado restaura la fecha resultante de los otros cambios y la fecha base.
- Un reemplazo no prueba que el UPS esté reparado: al salir de En proceso recupera su estado anterior; no convierte automáticamente Fuera de servicio en Operativo.
- En mantenimiento se administra desde Cambios de baterías. Durante un cambio En proceso no se permite trasladar el UPS, alterar su banco ni forzar otro estado.
- El cambio no puede ser anterior a la instalación. Tampoco se puede mover la instalación a una fecha posterior a cambios ya registrados.
- No se permiten dos cambios En proceso en la validación operativa; debe finalizarse el existente antes de iniciar o completar otro.

## Aplicación local

Esta revisión incorpora el catálogo de baterías. Aplique primero
`20260927_CatalogoBaterias.sql` y `20260927_AdministracionCatalogos.sql`, siguiendo el README de esta carpeta, y reinicie
la API y el frontend. Las pruebas usan SQLite y no sustituyen la verificación
con SQL Server local. Crear y editar cambios utiliza una transacción serializable
para que la validación y el guardado sean atómicos. Un conflicto de bloqueo de SQL
Server devuelve un mensaje para recargar y reintentar. No se ha realizado una
prueba de carga concurrente en SQL Server desde este entorno.
