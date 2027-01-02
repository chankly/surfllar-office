# Spec Delta

## ADDED Requirements

### Requirement: Sección de estadísticas en la web
La aplicación DEBE (MUST) incluir la sección `Estadísticas` en la navegación principal con ruta `/statistics` y migas de pan. La pantalla DEBE filtrar por rango de fechas (por defecto del 1 de enero al 31 de diciembre del año vigente), mostrar tarjetas KPI y gráficos con Chart.js: line/area de ingresos, gastos y beneficio, donut de estados de reserva, donut de repetición de alumnos y barras de ingresos por monitor y por spot.

#### Scenario: Acceso a la sección de estadísticas
- **WHEN** el monitor autenticado pulsa `Estadísticas` en la navegación
- **THEN** la aplicación navega a `/statistics`, resalta la sección activa y muestra las migas de pan con `Estadísticas`

#### Scenario: Rango por defecto del año vigente
- **WHEN** el monitor abre la sección sin haber cambiado el rango
- **THEN** los filtros Desde y Hasta muestran el 1 de enero y el 31 de diciembre del año vigente y la aplicación consulta la API con ese rango

#### Scenario: Cambiar el rango de fechas
- **WHEN** el monitor cambia Desde/Hasta y pulsa `Filtrar`, o pulsa `Año actual`
- **THEN** la aplicación consulta `GET /api/statistics` con el rango elegido y actualiza tarjetas KPI y gráficos

#### Scenario: Rango inválido
- **WHEN** el monitor elige una fecha Desde posterior a Hasta
- **THEN** la aplicación muestra el error devuelto por la API sin dejar los gráficos inconsistentes

#### Scenario: Tarjetas KPI
- **WHEN** la API devuelve las estadísticas del rango
- **THEN** la pantalla muestra ingresos, gastos, beneficio, porcentaje de cancelaciones, porcentaje de repetición y total de reservas del rango

#### Scenario: Gráficos del rango
- **WHEN** la consulta termina correctamente
- **THEN** se muestran el line/area de ingresos, gastos y beneficio con su granularidad, el donut de estados de reserva con el porcentaje de cancelaciones, el donut de alumnos que repiten y las barras de ingresos por monitor y por spot

#### Scenario: Rango sin datos
- **WHEN** el rango no tiene datos
- **THEN** los KPIs muestran ceros y cada gráfico muestra un estado vacío en lugar de un gráfico sin datos
