# Clase-Alumno Specification

## Purpose
Gestionar la relación entre alumnos y clases: reservar alumnos, cambiar libremente el estado de la reserva, anotar comentarios y adjuntar fotos o vídeos almacenados en disco local.

## Requirements

### Requirement: Reservar alumno en clase
Un monitor autenticado DEBE (MUST) poder crear un `Enrollment` para una clase no eliminada y un alumno existente, con estado inicial `Reserved`. NO DEBE permitirse más de un `Enrollment` para la misma clase y alumno.

#### Scenario: Reserva válida
- **WHEN** un monitor autenticado reserva un alumno existente en una clase existente y no eliminada sin reserva previa de ese alumno
- **THEN** el sistema responde `201` con el `Id` del `Enrollment` y estado `Reserved`

#### Scenario: Reserva duplicada
- **WHEN** el alumno ya tiene un `Enrollment` en esa clase
- **THEN** el sistema responde `409` y no crea el `Enrollment`

#### Scenario: Clase eliminada o inexistente
- **WHEN** se intenta reservar en una clase eliminada o inexistente
- **THEN** el sistema responde `404` y no crea el `Enrollment`

#### Scenario: Alumno inexistente
- **WHEN** se intenta reservar un alumno inexistente
- **THEN** el sistema responde `404` y no crea el `Enrollment`

### Requirement: Listar reservas de una clase
El sistema DEBE (MUST) devolver las reservas de una clase indicada, incluyendo alumno, estado, comentario y metadatos de adjuntos.

#### Scenario: Listado de reservas
- **WHEN** un monitor autenticado consulta las reservas de una clase existente
- **THEN** el sistema responde `200` con todas las reservas de la clase y sus datos

#### Scenario: Clase inexistente
- **WHEN** un monitor autenticado consulta las reservas de una clase que no existe
- **THEN** el sistema responde `404`

### Requirement: Listar clases de un alumno
El sistema DEBE (MUST) devolver todas las reservas de un alumno en `GET /api/students/{id}/enrollments`, ordenadas por fecha de clase descendente, incluyendo fecha, spot, estado de la reserva, comentario y metadatos de adjuntos, sin excluir ningún estado.

#### Scenario: Alumno con reservas
- **WHEN** un monitor autenticado consulta las reservas de un alumno existente
- **THEN** el sistema responde `200` con todas sus reservas, incluidas las `Cancelled` y futuras, ordenadas por `ScheduledAt` descendente

#### Scenario: Alumno sin reservas
- **WHEN** un monitor autenticado consulta las reservas de un alumno existente que no tiene reservas
- **THEN** el sistema responde `200` con una lista vacía

#### Scenario: Alumno inexistente
- **WHEN** un monitor autenticado consulta las reservas de un alumno que no existe
- **THEN** el sistema responde `404`

### Requirement: Cambio libre de estado
Un monitor autenticado DEBE (MUST) poder cambiar el estado de una reserva a cualquiera de los cinco valores: `Reserved`, `CompletedAndPaid`, `CompletedPendingPayment`, `PaidPendingCompletion` o `Cancelled`, sin transiciones restringidas.

#### Scenario: Cambio a cualquier estado
- **WHEN** un monitor autenticado cambia el estado de un `Enrollment` existente a cualquiera de los cinco valores
- **THEN** el sistema persiste el nuevo estado y responde `200` o `204`

#### Scenario: Estado inválido
- **WHEN** se envía un valor de estado fuera de la enumeración
- **THEN** el sistema responde `400` y no modifica la reserva

#### Scenario: Reserva inexistente
- **WHEN** se intenta cambiar el estado de un `Enrollment` que no existe
- **THEN** el sistema responde `404`

### Requirement: Comentario de reserva
Un monitor autenticado DEBE (MUST) poder editar el comentario opcional de una reserva existente.

#### Scenario: Editar comentario
- **WHEN** un monitor autenticado actualiza el comentario de un `Enrollment` existente
- **THEN** el sistema persiste el comentario y responde `200` o `204`

#### Scenario: Reserva inexistente
- **WHEN** se intenta editar el comentario de un `Enrollment` que no existe
- **THEN** el sistema responde `404`

### Requirement: Adjuntos de reserva
Un monitor autenticado DEBE (MUST) poder subir fotos o vídeos a una reserva, listarlos, descargarlos y eliminarlos. El binario DEBE almacenarse en disco local y los metadatos en base de datos. Se DEBEN rechazar tipos no permitidos y archivos que superen el tamaño máximo configurado. Al borrar un adjunto se DEBE eliminar el registro y el archivo físico.

#### Scenario: Subida válida
- **WHEN** un monitor autenticado sube una imagen o vídeo permitido dentro del tamaño máximo a una reserva existente
- **THEN** el sistema responde `201`, guarda el binario en disco, persiste los metadatos y los devuelve al listar

#### Scenario: Tipo o tamaño no permitido
- **WHEN** se sube un archivo con tipo no permitido o que supera el tamaño máximo
- **THEN** el sistema responde `400` y no guarda archivo ni metadatos

#### Scenario: Descarga de adjunto
- **WHEN** un monitor autenticado descarga un adjunto existente
- **THEN** el sistema devuelve el binario con su tipo de contenido

#### Scenario: Borrado de adjunto
- **WHEN** un monitor autenticado elimina un adjunto existente
- **THEN** el sistema responde `204`, elimina el registro y borra el archivo físico
