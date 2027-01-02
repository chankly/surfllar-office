# Tasks

## 1. Application y persistencia

- [x] 1.1 Crear modelos de estadísticas (`StatisticsResponse`, `StatisticsSummary`, `StatisticsSeriesPoint`, `StatisticsDistributions`, `StatisticsIncomeByMonitor`, `StatisticsIncomeBySpot`), validadores de `GetStatisticsRequest` (`from`/`to` obligatorios y `from <= to`), `IStatisticsRepository` y su implementación de solo lectura `StatisticsRepository` (clases no eliminadas con reservas, gastos no eliminados y monitores del rango); verificar compilación
- [x] 1.2 Implementar `GetStatisticsQuery` y `GetStatisticsQueryHandler` con los cálculos de ingresos, gastos, beneficio, porcentajes de cancelación y repetición, serie temporal adaptativa (día/semana/mes con tramos a 0) y desgloses por monitor y spot; añadir `StatisticsController` con `GET /api/statistics` validando `from`/`to` (`400` si faltan o rango inválido); probar contra la API con datos de ejemplo y comprobar resumen, serie y desgloses

## 2. Frontend web

- [x] 2.1 Añadir `chart.js` a `package.json`, copiar el bundle a `wwwroot/lib/chart.umd.js` desde el build del proyecto Web y cargarlo en `index.html`; crear `wwwroot/js/statistics.js` con helpers de renderizado/destrucción de line/area, donut y barras (paleta y tooltips en español) y verificar que el bundle se genera con `dotnet build`
- [x] 2.2 Añadir la entrada `Estadísticas` en la sidebar y migas de pan de `MainLayout.razor`, los modelos de estadísticas y el método `GetStatisticsAsync` de `ApiClient`; verificar compilación
- [ ] 2.3 Crear `Pages/Statistics.razor` con filtros Desde/Hasta por defecto del año vigente, botones `Filtrar` y `Año actual`, tarjetas KPI y los cinco gráficos (line/area de ingresos-gastos-beneficio, donut de estados con % cancelaciones, donut de repetición, barras por monitor y por spot) con estados vacíos y manejo de errores; verificar que cambiar el rango recarga y redibuja los gráficos

## 3. Documentación e integración

- [x] 3.1 Actualizar `docs/project-definition.md` (lenguaje ubicuo, nuevo UC-ES-01 de estadísticas, reglas de cálculo y fuera de alcance de encuestas) y `docs/architecture.md` (endpoint 6.7, pantalla `/statistics`, Chart.js local e interop JS); verificar que coinciden con la implementación
- [x] 3.2 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` y `openspec validate statistics --strict` y verificar que terminan sin errores
- [x] 3.3 Con la API levantada, comprobar de extremo a extremo la consulta de estadísticas con distintos rangos y validar los valores frente a los datos existentes

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando las specs vivas `estadisticas` y `web`.
