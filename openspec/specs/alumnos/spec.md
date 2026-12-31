# Alumnos Specification

## Purpose
Gestionar los alumnos de la escuela de surf: alta con email único, listado paginado con filtros, consulta individual y edición de sus datos.

## Requirements

### Requirement: Alta de alumno
Un monitor autenticado DEBE (MUST) poder dar de alta un alumno con `Name`, `Email` y `BirthDate` obligatorios y `Surnames` y `Phone` opcionales. El email DEBE ser único en el sistema sin distinguir mayúsculas y `CreatedAt` DEBE asignarlo el sistema.

#### Scenario: Alta válida
- **WHEN** un monitor autenticado envía `Name`, `Email` y `BirthDate` válidos y el email no existe
- **THEN** el sistema responde `201` con el `Id` del alumno, lo persiste y asigna `CreatedAt`

#### Scenario: Email duplicado
- **WHEN** un monitor autenticado intenta dar de alta un alumno con un email ya existente en el sistema, ignorando mayúsculas
- **THEN** el sistema responde `409` y no crea el alumno

#### Scenario: Campos obligatorios ausentes
- **WHEN** la petición de alta no incluye `Name`, `Email` o `BirthDate`
- **THEN** el sistema responde `400` con errores de validación y no crea el alumno

### Requirement: Listado de alumnos
El sistema DEBE (MUST) devolver los alumnos de forma paginada, con filtros opcionales por `email` y `name` por coincidencia parcial sin distinguir mayúsculas y ordenados por `Name` ascendente.

#### Scenario: Listado sin filtros
- **WHEN** un monitor autenticado solicita el listado de alumnos sin filtros
- **THEN** el sistema devuelve una página de alumnos con `items`, `page`, `pageSize` y `totalCount`

#### Scenario: Filtrado parcial
- **WHEN** un monitor autenticado filtra por un fragmento de `email` o de `name`
- **THEN** el sistema devuelve solo los alumnos cuyo campo contiene el fragmento sin distinguir mayúsculas

### Requirement: Consulta de alumno
El sistema DEBE (MUST) devolver los datos de un alumno por su `Id`.

#### Scenario: Alumno existente
- **WHEN** un monitor autenticado consulta un alumno existente por su `Id`
- **THEN** el sistema responde `200` con los datos del alumno

#### Scenario: Alumno inexistente
- **WHEN** un monitor autenticado consulta un `Id` que no existe
- **THEN** el sistema responde `404`

### Requirement: Edición de alumno
Un monitor autenticado DEBE (MUST) poder actualizar los datos de un alumno existente manteniendo `Name`, `Email` y `BirthDate` obligatorios y el email único excluyendo al propio alumno.

#### Scenario: Edición válida
- **WHEN** un monitor autenticado actualiza un alumno existente con datos válidos y un email no usado por otro alumno
- **THEN** el sistema responde `200` o `204` y persiste los cambios

#### Scenario: Edición con email de otro alumno
- **WHEN** un monitor autenticado actualiza un alumno con el email de otro alumno existente
- **THEN** el sistema responde `409` y no persiste los cambios

#### Scenario: Edición del mismo email
- **WHEN** un monitor autenticado actualiza un alumno manteniendo su propio email
- **THEN** el sistema permite la actualización

#### Scenario: Edición de alumno inexistente
- **WHEN** un monitor autenticado intenta actualizar un alumno que no existe
- **THEN** el sistema responde `404`

### Requirement: Foto de alumno
Un monitor autenticado DEBE (MUST) poder subir o reemplazar, descargar y eliminar la foto de un alumno mediante `PUT`, `GET` y `DELETE /api/students/{id}/photo`. La foto DEBE guardarse en el área de fotos de alumnos con nombre único y validando tipo de imagen y tamaño máximo configurados. Las respuestas de alumno DEBEN exponer `photo` como la URL `/api/students/{id}/photo` o `null`.

#### Scenario: Subida válida
- **WHEN** un monitor autenticado sube una imagen permitida dentro del tamaño máximo a `PUT /api/students/{id}/photo`
- **THEN** el sistema responde `204`, guarda el archivo con nombre único en el almacenamiento de fotos de alumnos y la respuesta del alumno expone `photo` como `/api/students/{id}/photo`

#### Scenario: Reemplazo de foto
- **WHEN** un alumno que ya tiene foto recibe una nueva subida válida
- **THEN** el sistema guarda la nueva foto y elimina el archivo anterior

#### Scenario: Tipo o tamaño no permitido
- **WHEN** se sube un archivo que no es una imagen permitida o supera el tamaño máximo de foto
- **THEN** el sistema responde `400` y no guarda archivo ni modifica la foto del alumno

#### Scenario: Descarga de foto
- **WHEN** un monitor autenticado descarga la foto de un alumno que la tiene
- **THEN** el sistema responde `200` con el binario y su tipo de contenido

#### Scenario: Alumno inexistente o sin foto
- **WHEN** se descarga, elimina o sube foto para un alumno inexistente, o se descarga o elimina una foto inexistente
- **THEN** el sistema responde `404`

#### Scenario: Borrado de foto
- **WHEN** un monitor autenticado elimina la foto existente de un alumno
- **THEN** el sistema responde `204`, elimina el archivo del almacenamiento y deja `photo` en `null`
