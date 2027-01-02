# Spec Delta

## ADDED Requirements

### Requirement: Consulta de estadísticas por rango de fechas
Un monitor autenticado DEBE (MUST) poder consultar las estadísticas del negocio en `GET /api/statistics?from=&to=`, con `from` y `to` obligatorios (`DateOnly`) que definen un rango inclusivo por día en UTC. La respuesta DEBE incluir `from`, `to`, `summary`, `granularity`, `series`, `enrollmentStatuses`, `studentRepeat`, `incomeByMonitor` e `incomeBySpot`.

#### Scenario: Consulta válida
- **WHEN** un monitor autenticado consulta `GET /api/statistics` con `from` y `to` válidos y `from <= to`
- **THEN** el sistema responde `200` con el resumen, la serie temporal y los desgloses del rango

#### Scenario: Fechas ausentes o formato inválido
- **WHEN** la petición no incluye `from` o `to`, o alguna no es una fecha válida
- **THEN** el sistema responde `400` con errores de validación

#### Scenario: Rango invertido
- **WHEN** el monitor envía `from` posterior a `to`
- **THEN** el sistema responde `400` con errores de validación

### Requirement: Cálculo de ingresos, gastos y beneficio
El sistema DEBE (MUST) calcular los ingresos del rango sumando, por cada clase no eliminada con `ScheduledAt` dentro del rango, su `Price` multiplicado por las reservas en estado `CompletedAndPaid` o `PaidPendingCompletion`; los gastos sumando los `Expense` no eliminados con `ExpenseDate` dentro del rango; y el beneficio como ingresos menos gastos.

#### Scenario: Ingresos y gastos con datos
- **WHEN** el rango contiene clases con reservas cobradas y gastos no eliminados
- **THEN** `summary.income` suma el ingreso de esas clases, `summary.expenses` suma esos gastos y `summary.profit` es `income - expenses`

#### Scenario: Gastos eliminados y clases eliminadas
- **WHEN** el rango contiene gastos eliminados lógicamente o clases eliminadas
- **THEN** no se incluyen en los totales de ingresos ni de gastos

#### Scenario: Rango sin datos
- **WHEN** no hay clases ni gastos en el rango
- **THEN** la respuesta devuelve importes y contadores a 0 y porcentajes a 0

### Requirement: Serie temporal adaptativa de beneficios
El sistema DEBE (MUST) devolver una serie temporal continua desde `from` hasta `to` con un elemento por tramo, cada uno con `periodStart`, `income`, `expenses` y `profit`. La granularidad DEBE ser diaria si el rango tiene 31 días o menos, semanal si tiene 120 días o menos y mensual en el resto. Los tramos sin datos DEBEN aparecer con valores a 0.

#### Scenario: Rango de un año
- **WHEN** el rango cubre un año natural completo
- **THEN** `granularity` es `month` y `series` contiene 12 tramos mensuales con sus importes

#### Scenario: Rango corto
- **WHEN** el rango tiene 31 días o menos
- **THEN** `granularity` es `day` y hay un tramo por día con valores a 0 en los días sin datos

#### Scenario: Rango intermedio
- **WHEN** el rango tiene más de 31 días y 120 días o menos
- **THEN** `granularity` es `week` y los tramos son semanales

### Requirement: Distribución de reservas y porcentaje de cancelaciones
El sistema DEBE (MUST) devolver el número de reservas por cada estado (`Reserved`, `CompletedAndPaid`, `CompletedPendingPayment`, `PaidPendingCompletion`, `Cancelled`) de las clases no eliminadas con `ScheduledAt` en el rango, y calcular el porcentaje de cancelaciones como reservas `Cancelled` dividido entre el total de reservas del rango, expresado en porcentaje con 2 decimales.

#### Scenario: Porcentaje de cancelaciones
- **WHEN** en el rango hay 10 reservas y 2 están en `Cancelled`
- **THEN** la distribución devuelve los conteos por estado y el porcentaje de cancelaciones es `20.00`

#### Scenario: Sin reservas
- **WHEN** en el rango no hay reservas
- **THEN** todos los conteos por estado y el porcentaje de cancelaciones son 0

### Requirement: Repetición de alumnos
El sistema DEBE (MUST) considerar alumnos activos del rango a los alumnos con al menos una reserva no cancelada en clases no eliminadas del rango, y alumnos que repiten a los que tienen dos o más reservas no canceladas en esas clases. El porcentaje de repetición DEBE ser alumnos que repiten dividido entre alumnos activos, en porcentaje con 2 decimales, y la respuesta DEBE incluir las cantidades de alumnos que repiten y que no repiten.

#### Scenario: Cálculo de repetición
- **WHEN** en el rango hay 5 alumnos activos y 2 de ellos tienen dos o más reservas no canceladas
- **THEN** `studentRepeat` devuelve 2 alumnos que repiten y 3 que no repiten, y el porcentaje de repetición es `40.00`

#### Scenario: Alumnos solo con cancelaciones
- **WHEN** un alumno solo tiene reservas en estado `Cancelled` en el rango
- **THEN** no cuenta como alumno activo ni como alumno que repite

### Requirement: Desglose de ingresos por monitor y por spot
El sistema DEBE (MUST) devolver la suma de ingresos de las clases no eliminadas del rango agrupada por monitor (`monitorId` y nombre del monitor) y por spot (texto del spot), ordenada de mayor a menor ingreso, incluyendo solo grupos con ingreso mayor que 0.

#### Scenario: Ingresos por monitor
- **WHEN** dos monitores tienen clases con reservas cobradas en el rango
- **THEN** `incomeByMonitor` devuelve ambos monitores con su ingreso y ordenados de mayor a menor

#### Scenario: Ingresos por spot
- **WHEN** varias clases con el mismo spot tienen reservas cobradas en el rango
- **THEN** `incomeBySpot` agrupa sus ingresos bajo ese spot
