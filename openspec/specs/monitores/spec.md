# Monitores Specification

## Purpose
Gestionar los monitores de la escuela de surf: su alta con credenciales de Identity, su listado filtrado y su eliminación lógica condicionada a las clases asignadas.

## Requirements

### Requirement: Alta de monitor
Un monitor autenticado DEBE (MUST) poder dar de alta a otro monitor con `Name`, `Email` y `Password` obligatorios y `Photo` y `Phone` opcionales. El email DEBE ser único en el sistema sin distinguir mayúsculas. El sistema DEBE crear de forma atómica el usuario de Identity y el `Monitor` con el mismo `Id`, asignando `CreatedAt` y `CreatedByMonitorId`.

#### Scenario: Alta válida
- **WHEN** un monitor autenticado envía `Name`, `Email` y `Password` válidos y el email no existe
- **THEN** el sistema responde `201` con el `Id` del monitor, crea el usuario de Identity y el `Monitor` con el mismo `Id`, y asigna `CreatedAt` y `CreatedByMonitorId`

#### Scenario: Email duplicado
- **WHEN** un monitor autenticado intenta dar de alta un monitor con un email ya existente, ignorando mayúsculas
- **THEN** el sistema responde `409` y no crea usuario de Identity ni monitor

#### Scenario: Campos obligatorios ausentes
- **WHEN** la petición de alta no incluye `Name`, `Email` o `Password`
- **THEN** el sistema responde `400` con errores de validación y no crea nada

#### Scenario: Fallo atómico
- **WHEN** falla la creación del usuario de Identity o la del `Monitor`
- **THEN** el sistema no persiste ninguna de las dos partes

### Requirement: Listado de monitores
El sistema DEBE (MUST) devolver los monitores no eliminados de forma paginada, con filtros opcionales por `email` y `name` por coincidencia parcial sin distinguir mayúsculas y ordenados por `Name` ascendente.

#### Scenario: Listado sin filtros
- **WHEN** un monitor autenticado solicita el listado de monitores sin filtros
- **THEN** el sistema devuelve una página de monitores no eliminados con `items`, `page`, `pageSize` y `totalCount`

#### Scenario: Filtrado combinado
- **WHEN** un monitor autenticado filtra por `email` y `name` parciales
- **THEN** el sistema devuelve solo los monitores no eliminados que cumplen ambos filtros sin distinguir mayúsculas

### Requirement: Eliminación lógica de monitor
Un monitor autenticado DEBE (MUST) poder marcar otro monitor como eliminado, registrando `DeletedAt` y `DeletedByMonitorId`. El borrado DEBE bloquearse si existe una clase asignada no eliminada con `ScheduledAt + 3 horas >= ahora`. Al eliminarse, el monitor DEBE quedar inhabilitado para autenticarse.

#### Scenario: Borrado permitido sin clases
- **WHEN** un monitor autenticado elimina un monitor que no tiene clases asignadas no eliminadas
- **THEN** el sistema responde `204`, marca el monitor como eliminado y lo inhabilita

#### Scenario: Borrado permitido con clases pasadas
- **WHEN** todas las clases no eliminadas asignadas al monitor cumplen `ScheduledAt + 3 horas < ahora`
- **THEN** el sistema permite el borrado y marca el monitor como eliminado

#### Scenario: Borrado bloqueado por clase próxima
- **WHEN** el monitor tiene alguna clase asignada no eliminada con `ScheduledAt + 3 horas >= ahora`
- **THEN** el sistema responde `409` y no marca el monitor como eliminado

#### Scenario: Clase eliminada no bloquea
- **WHEN** la única clase asignada al monitor está marcada como eliminada, aunque cumpla la ventana de 3 horas
- **THEN** el sistema permite el borrado del monitor

#### Scenario: Monitor inexistente o ya eliminado
- **WHEN** un monitor autenticado intenta eliminar un monitor que no existe o ya está eliminado
- **THEN** el sistema responde `404`
