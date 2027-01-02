# Design: Sección de estadísticas con gráficos

## Context

Ver `proposal.md`. El backend expone clases con `Price` y `ScheduledAt` (UTC), reservas con `EnrollmentStatus` (5 estados) y gastos con `ExpenseDate`, `Amount` y `ExpenseType`; los listados actuales son paginados, por lo que no sirven para agregados del rango. El frontend es Blazor WASM con Tailwind v4 y npm solo para CSS; `wwwroot/js/app.js` expone utilidades JS globales (`window.surfllar`) invocadas con `IJSRuntime`. No hay librería de gráficos ni bundler JS.

## Goals / Non-Goals

**Goals:**

- Un único endpoint agregado por rango de fechas que alimente KPIs, serie temporal y desgloses.
- Una pantalla de estadísticas coherente con el diseño AdminLTE y con gráficos interactivos renderizados con Chart.js local.

**Non-Goals:**

- Encuestas de satisfacción o valoraciones (la repetición es la aproximación acordada).
- Exportaciones, comparativas entre años, estadísticas por alumno individual o caché de agregados.
- Cambios de esquema o migraciones.

## Decisions

1. **Endpoint único `GET /api/statistics?from=&to=`**: devuelve `StatisticsResponse` con `from`, `to`, `summary` (`income`, `expenses`, `profit`, `totalEnrollments`, `cancelledEnrollments`, `cancellationRate`, `activeStudents`, `repeatingStudents`, `repeatRate`), `granularity` (`day`/`week`/`month`), `series` (`periodStart`, `income`, `expenses`, `profit`), `enrollmentStatuses` (conteo por estado), `studentRepeat` (`repeating`, `new`), `incomeByMonitor` (`monitorId`, `monitorName`, `income`), `incomeBySpot` (`spot`, `income`). Alternativa descartada: un endpoint por gráfico; multiplica llamadas y puede dar datos inconsistentes entre gráficos.
2. **Cálculo en Application con repositorio de solo lectura** `IStatisticsRepository` implementado en Persistence con EF Core: obtiene las clases no eliminadas del rango (`ScheduledAt` UTC entre `from` y `to` inclusive) con sus reservas (estado y alumno), los gastos no eliminados del rango (`ExpenseDate` entre `from` y `to` inclusive) y el nombre de monitor por `MonitorId`. El handler `GetStatisticsQueryHandler` calcula ingresos (`Price × reservas en CompletedAndPaid o PaidPendingCompletion`), beneficio, porcentajes, serie temporal y desgloses. Los datos de un año caben holgadamente en memoria; no se crean tablas agregadas.
3. **Serie temporal adaptativa**: granularidad `day` si el rango tiene ≤ 31 días, `week` si ≤ 120 días (semanas naturales empezando en lunes) y `month` en el resto. Se generan todos los tramos entre `from` y `to` (rellenando ceros) para que el eje sea continuo; `periodStart` identifica el inicio del tramo. Cada ingreso de clase se asigna al tramo de la fecha UTC de `ScheduledAt` y cada gasto al tramo de `ExpenseDate`.
4. **Reglas de negocio**: rango inclusivo por día UTC; clases y gastos eliminados excluidos; porcentajes (`cancellationRate`, `repeatRate`) en porcentaje con 2 decimales, 0 si el denominador es 0; alumnos activos = con ≥1 reserva no `Cancelled` en clases del rango; repiten = con ≥2 reservas no `Cancelled`; `incomeByMonitor`/`incomeBySpot` agrupan por monitor o spot (texto con trim, comparación exacta) y solo incluyen ingresos > 0, ordenados descendente.
5. **Persistencia**: consultas `AsNoTracking` de solo lectura en `StatisticsRepository`; sin migración ni `DbSet` nuevos. Los query filters de `SurfClass` y `Expense` excluyen automáticamente los eliminados.
6. **Chart.js local**: añadir `chart.js` a `devDependencies`/`dependencies` en `package.json` y copiar `node_modules/chart.js/dist/chart.umd.js` a `wwwroot/lib/chart.umd.js` mediante script npm/MSBuild integrado en el build del proyecto Web (igual que el CSS de Tailwind); cargar el script en `index.html`. En `wwwroot/js/statistics.js` crear un helper con registro de instancias por id de canvas (`renderLine`, `renderDoughnut`, `renderBar`) que destruye el gráfico previo antes de recrearlo y aplica la paleta índigo/esmeralda/rosa/ámbar y los tooltips en español.
7. **Pantalla `/statistics`**: entrada `Estadísticas` en la sidebar y migas de pan de `MainLayout`; filtros Desde/Hasta en tarjeta (por defecto 1 de enero y 31 de diciembre del año vigente; botones `Filtrar` y `Año actual`); fila de tarjetas KPI; 5 tarjetas con los gráficos: line/area de ingresos/gastos/beneficio, donut de estados de reserva (centro con % cancelaciones), donut repetición (repiten vs no repiten), barras horizontales de ingresos por monitor y barras de ingresos por spot. Cada gráfico con estado vacío cuando no hay datos. Al cambiar de rango se recargan los datos y se vuelven a renderizar los canvas.

## Risks / Trade-offs

- [Volumen de datos en un rango grande] → Las consultas se limitan al rango y solo traen columnas necesarias; el agregado en memoria es aceptable para el tamaño de una escuela.
- [Chart.js y redespliegue del canvas en Blazor] → El renderizado se hace siempre tras `OnAfterRenderAsync` y el helper JS destruye la instancia anterior antes de crear una nueva, evitando fugas y gráficos duplicados.
- [Semanas naturales en UTC] → Los tramos semanales empiezan en lunes UTC; el tooltip muestra la fecha de inicio del tramo para evitar ambigüedad.
- [Agregación por spot con diferencias de mayúsculas] → Se agrupa por texto tal cual con `Trim()`; si en el futuro se normaliza, se ajustará la regla.
