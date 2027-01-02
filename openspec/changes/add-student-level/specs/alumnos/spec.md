# Spec Delta

## MODIFIED Requirements

### Requirement: Alta de alumno
Un monitor autenticado DEBE (MUST) poder dar de alta un alumno con `Name`, `Email`, `BirthDate` y `Level` obligatorios y `Surnames` y `Phone` opcionales. `Level` DEBE ser uno de `Basic`, `Intermediate` o `Advanced`. El email DEBE ser único en el sistema sin distinguir mayúsculas y `CreatedAt` DEBE asignarlo el sistema.

#### Scenario: Alta válida
- **WHEN** un monitor autenticado envía `Name`, `Email`, `BirthDate` y `Level` válidos y el email no existe
- **THEN** el sistema responde `201` con el `Id` del alumno, lo persiste con el `Level` indicado y asigna `CreatedAt`

#### Scenario: Email duplicado
- **WHEN** un monitor autenticado intenta dar de alta un alumno con un email ya existente en el sistema, ignorando mayúsculas
- **THEN** el sistema responde `409` y no crea el alumno

#### Scenario: Campos obligatorios ausentes
- **WHEN** la petición de alta no incluye `Name`, `Email`, `BirthDate` o `Level`
- **THEN** el sistema responde `400` con errores de validación y no crea el alumno

#### Scenario: Nivel inválido en el alta
- **WHEN** la petición de alta incluye un `Level` que no es `Basic`, `Intermediate` ni `Advanced`
- **THEN** el sistema responde `400` con errores de validación y no crea el alumno

### Requirement: Listado de alumnos
El sistema DEBE (MUST) devolver los alumnos de forma paginada, con filtros opcionales por `email` y `name` por coincidencia parcial sin distinguir mayúsculas y por `level` por coincidencia exacta, ordenados por `Name` ascendente. Cada alumno del listado DEBE incluir su `Level`.

#### Scenario: Listado sin filtros
- **WHEN** un monitor autenticado solicita el listado de alumnos sin filtros
- **THEN** el sistema devuelve una página de alumnos con `items`, `page`, `pageSize` y `totalCount`, con el `level` de cada alumno en `items`

#### Scenario: Filtrado parcial
- **WHEN** un monitor autenticado filtra por un fragmento de `email` o de `name`
- **THEN** el sistema devuelve solo los alumnos cuyo campo contiene el fragmento sin distinguir mayúsculas

#### Scenario: Filtrado por nivel
- **WHEN** un monitor autenticado filtra el listado por `level` con `Basic`, `Intermediate` o `Advanced`
- **THEN** el sistema devuelve solo los alumnos cuyo `Level` coincide exactamente con el valor indicado

#### Scenario: Nivel inválido en el filtro
- **WHEN** un monitor autenticado filtra el listado con un `level` que no es `Basic`, `Intermediate` ni `Advanced`
- **THEN** el sistema responde `400` con errores de validación

### Requirement: Consulta de alumno
El sistema DEBE (MUST) devolver los datos de un alumno por su `Id`, incluido su `Level`.

#### Scenario: Alumno existente
- **WHEN** un monitor autenticado consulta un alumno existente por su `Id`
- **THEN** el sistema responde `200` con los datos del alumno, incluido su `Level`

#### Scenario: Alumno inexistente
- **WHEN** un monitor autenticado consulta un `Id` que no existe
- **THEN** el sistema responde `404`

### Requirement: Edición de alumno
Un monitor autenticado DEBE (MUST) poder actualizar los datos de un alumno existente manteniendo `Name`, `Email`, `BirthDate` y `Level` obligatorios y el email único excluyendo al propio alumno. `Level` DEBE ser uno de `Basic`, `Intermediate` o `Advanced`.

#### Scenario: Edición válida
- **WHEN** un monitor autenticado actualiza un alumno existente con datos válidos, incluido un `Level` válido, y un email no usado por otro alumno
- **THEN** el sistema responde `200` o `204` y persiste los cambios, incluido el `Level`

#### Scenario: Edición de nivel
- **WHEN** un monitor autenticado cambia el `Level` de un alumno existente de `Basic` a `Intermediate`
- **THEN** el sistema persiste el nuevo `Level` y las consultas posteriores lo devuelven

#### Scenario: Nivel inválido en la edición
- **WHEN** un monitor autenticado actualiza un alumno con un `Level` que no es `Basic`, `Intermediate` ni `Advanced`
- **THEN** el sistema responde `400` con errores de validación y no persiste los cambios

#### Scenario: Edición con email de otro alumno
- **WHEN** un monitor autenticado actualiza un alumno con el email de otro alumno existente
- **THEN** el sistema responde `409` y no persiste los cambios

#### Scenario: Edición del mismo email
- **WHEN** un monitor autenticado actualiza un alumno manteniendo su propio email
- **THEN** el sistema permite la actualización

#### Scenario: Edición de alumno inexistente
- **WHEN** un monitor autenticado intenta actualizar un alumno que no existe
- **THEN** el sistema responde `404`
