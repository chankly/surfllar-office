# Proposal: Sección de estadísticas con gráficos

## Why

La escuela ya registra precio de clases, ingresos por reservas cobradas y gastos, pero no existe una vista que ayude a medir la rentabilidad ni la evolución del negocio. Una sección de estadísticas con gráficos filtrables por rango de fechas permite ver beneficios, gastos, cancelaciones, repetición de alumnos y origen de los ingresos de un vistazo.

## What Changes

- Nueva capability `estadisticas` con un único endpoint `GET /api/statistics?from=&to=` que devuelve, para el rango inclusivo de fechas: resumen (ingresos, gastos, beneficio, reservas, cancelaciones, % cancelación, alumnos activos, alumnos que repiten, % repetición), serie temporal adaptativa (día/semana/mes) de ingresos, gastos y beneficio, distribución de reservas por estado, repetición de alumnos y desgloses de ingresos por monitor y por spot.
- Nueva pantalla web `/statistics` con entrada `Estadísticas` en la navegación, filtro de rango por defecto del 1 de enero al 31 de diciembre del año vigente, tarjetas KPI y gráficos con Chart.js local (npm, sin CDN): line/area de beneficios, donut de estados de reserva, donut de repetición y barras de ingresos por monitor y por spot.
- Dependencia npm `chart.js` y copia local de su bundle en `wwwroot/lib` durante el build del proyecto Web, con interop JS.
- Specs (`estadisticas` y `web`) y documentación actualizadas.

## Capabilities

### New Capabilities

- `estadisticas`: consulta agregada de métricas de negocio por rango de fechas.

### Modified Capabilities

- `web`: nueva sección de estadísticas con filtros de fechas, KPIs y gráficos.

## Impact

- Application: nuevo modelo de respuesta, consulta `GetStatisticsQuery` + handler, `IStatisticsRepository`.
- Persistence: implementación de solo lectura con EF Core (sin cambios de esquema ni migraciones).
- API: `StatisticsController` (`GET /api/statistics`).
- Web: `Statistics.razor`, modelos, `ApiClient`, navegación en `MainLayout`, `package.json`/build para Chart.js y `wwwroot/js` para el interop.
- Docs: `docs/project-definition.md` y `docs/architecture.md`. Sin cambios en entidades de dominio.
