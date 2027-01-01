# Clases Specification

## Purpose
Gestionar las clases de surf programadas: su alta con control de duplicados y monitor válido, su listado con filtros y su eliminación lógica condicionada a las reservas asociadas.

## Requirements

### Requirement: Alta de clase
Un monitor autenticado DEBE (MUST) poder crear una clase con `ScheduledAt` (UTC), `Spot` y `MonitorId` obligatorios. El monitor asignado DEBE existir y no estar eliminado y NO DEBE existir otra clase no eliminada con el mismo `MonitorId` y `ScheduledAt`. El sistema DEBE asignar `CreatedAt` y `CreatedByMonitorId`.

#### Scenario: Alta válida
- **WHEN** un monitor autenticado envía `ScheduledAt`, `Spot` y un `MonitorId` existente y no eliminado, sin otra clase no eliminada en esa franja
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
- **WHEN** la petición no incluye `ScheduledAt`, `Spot` o `MonitorId`
- **THEN** el sistema responde `400` con errores de validación y no crea la clase

### Requirement: Listado de clases
El sistema DEBE (MUST) devolver las clases paginadas y ordenadas por `ScheduledAt` ascendente, con filtros opcionales por rango de días UTC (`from`/`to` inclusivo a día completo), `spot` parcial sin distinguir mayúsculas y `monitorId`. Por defecto DEBE excluir las eliminadas y DEBE incluirlas cuando `includeDeleted=true`.

#### Scenario: Listado por defecto
- **WHEN** un monitor autenticado solicita el listado de clases sin filtros
- **THEN** el sistema devuelve una página de clases no eliminadas con `items`, `page`, `pageSize` y `totalCount`

#### Scenario: Rango de días inclusivo
- **WHEN** un monitor autenticado filtra de `from` a `to`
- **THEN** el sistema devuelve las clases desde las `00:00:00Z` de `from` hasta el final del día `to` en UTC, independientemente de la hora de cada clase

#### Scenario: Incluir eliminadas
- **WHEN** un monitor autenticado envía `includeDeleted=true`
- **THEN** el sistema devuelve tanto las clases eliminadas como las no eliminadas que cumplen el resto de filtros

#### Scenario: Filtros combinados
- **WHEN** un monitor autenticado combina `spot` y `monitorId` con un rango de días
- **THEN** el sistema devuelve solo las clases que cumplen todos los filtros

### Requirement: Consulta de clase
El sistema DEBE (MUST) devolver una clase no eliminada por su `Id` en `GET /api/classes/{id}` con sus datos básicos.

#### Scenario: Clase existente
- **WHEN** un monitor autenticado consulta una clase no eliminada por su `Id`
- **THEN** el sistema responde `200` con los datos de la clase

#### Scenario: Clase inexistente o eliminada
- **WHEN** un monitor autenticado consulta una clase que no existe o está marcada como eliminada
- **THEN** el sistema responde `404`

### Requirement: Eliminación lógica de clase
Un monitor autenticado DEBE (MUST) poder marcar una clase como eliminada registrando `DeletedAt` y `DeletedByMonitorId`, solo si no existe ningún `Enrollment` asociado en cualquier estado, incluido `Cancelled`.

#### Scenario: Borrado permitido sin reservas
- **WHEN** un monitor autenticado elimina una clase que no tiene ningún `Enrollment` asociado
- **THEN** el sistema responde `204`, marca la clase como eliminada y registra `DeletedAt` y `DeletedByMonitorId`

#### Scenario: Borrado bloqueado por reserva cancelada
- **WHEN** la clase tiene al menos un `Enrollment` asociado, aunque esté en estado `Cancelled`
- **THEN** el sistema responde `409` y no marca la clase como eliminada

#### Scenario: Clase inexistente o ya eliminada
- **WHEN** un monitor autenticado intenta eliminar una clase que no existe o ya está eliminada
- **THEN** el sistema responde `404`
