# Spec Delta

## MODIFIED Requirements

### Requirement: Alta de clase
Un monitor autenticado DEBE (MUST) poder crear una clase con `ScheduledAt` (UTC), `Spot`, `MonitorId` y `Price` obligatorios. `Price` DEBE ser un decimal no negativo en euros con hasta 2 decimales. El monitor asignado DEBE existir y no estar eliminado y NO DEBE existir otra clase no eliminada con el mismo `MonitorId` y `ScheduledAt`. El sistema DEBE asignar `CreatedAt` y `CreatedByMonitorId`.

#### Scenario: Alta válida
- **WHEN** un monitor autenticado envía `ScheduledAt`, `Spot`, un `MonitorId` existente y no eliminado y un `Price` válido, sin otra clase no eliminada en esa franja
- **THEN** el sistema responde `201` con el `Id` de la clase y asigna `CreatedAt` y `CreatedByMonitorId`

#### Scenario: Franja duplicada
- **WHEN** existe otra clase no eliminada con el mismo `MonitorId` y `ScheduledAt`
- **THEN** el sistema responde `409` y no crea la clase

#### Scenario: Franja liberada por clase eliminada
- **WHEN** la única clase con el mismo `MonitorId` y `ScheduledAt` está marcada como eliminada
- **THEN** el sistema permite crear la nueva clase

#### Scenario: Monitor eliminado o inexistente
- **WHEN** el `MonitorId` indicado no existe o está marcado como eliminado
- **THEN** el sistema responde `400` o `409` y no crea la clase

#### Scenario: Campos obligatorios ausentes
- **WHEN** la petición no incluye `ScheduledAt`, `Spot`, `MonitorId` o `Price`
- **THEN** el sistema responde `400` con errores de validación y no crea la clase

#### Scenario: Precio inválido
- **WHEN** la petición de alta incluye un `Price` negativo o con más de 2 decimales
- **THEN** el sistema responde `400` con errores de validación y no crea la clase

### Requirement: Consulta de clase
El sistema DEBE (MUST) devolver una clase no eliminada por su `Id` en `GET /api/classes/{id}` con sus datos básicos, su `Price` y su `Income`.

#### Scenario: Clase existente
- **WHEN** un monitor autenticado consulta una clase no eliminada por su `Id`
- **THEN** el sistema responde `200` con los datos de la clase, incluidos `Price` e `Income`

#### Scenario: Clase inexistente o eliminada
- **WHEN** un monitor autenticado consulta una clase que no existe o está marcada como eliminada
- **THEN** el sistema responde `404`

## ADDED Requirements

### Requirement: Precio e ingresos de una clase
El sistema DEBE (MUST) exponer `Price` en el listado y detalle de clases, permitir modificar el precio de una clase no eliminada en `PUT /api/classes/{id}/price` con un decimal no negativo de hasta 2 decimales, y calcular `Income` en el detalle como `Price` multiplicado por el número de reservas en estado `CompletedAndPaid` o `PaidPendingCompletion`.

#### Scenario: Precio en el listado
- **WHEN** un monitor autenticado consulta el listado de clases
- **THEN** cada clase incluye su `Price`

#### Scenario: Ingreso con reservas cobradas
- **WHEN** una clase tiene un `Price` de 30 y dos reservas en estado `CompletedAndPaid` o `PaidPendingCompletion`, además de otras reservas en otros estados
- **THEN** el detalle de la clase devuelve `Income` igual a 60

#### Scenario: Ingreso sin reservas cobrables
- **WHEN** una clase no tiene reservas en estado `CompletedAndPaid` ni `PaidPendingCompletion`
- **THEN** el detalle de la clase devuelve `Income` igual a 0

#### Scenario: Modificar el precio
- **WHEN** un monitor autenticado envía un `Price` válido a `PUT /api/classes/{id}/price` para una clase no eliminada
- **THEN** el sistema responde `204` y persiste el nuevo precio

#### Scenario: Precio inválido en la modificación
- **WHEN** el monitor envía a `PUT /api/classes/{id}/price` un precio negativo o con más de 2 decimales
- **THEN** el sistema responde `400` con errores de validación y no modifica la clase

#### Scenario: Modificar precio de clase inexistente o eliminada
- **WHEN** el monitor intenta modificar el precio de una clase que no existe o está marcada como eliminada
- **THEN** el sistema responde `404`
