# Proposal: Reservas de una clase en collapse con foto del alumno

## Why

En el detalle de una clase cada reserva se muestra como una tarjeta siempre desplegada con comentario, adjuntos y desplegable de estado, lo que hace la página muy larga cuando hay varios alumnos. Convertir cada reserva en un collapse con foto, nombre y estado en la cabecera deja el listado compacto y muestra los controles de edición solo al desplegar. Para la cabecera se necesita la foto del alumno en la respuesta de reservas de la clase, que hoy no la incluye.

## What Changes

- La respuesta de `GET /api/classes/{classId}/enrollments` añade `studentPhoto` con la URL `/api/students/{studentId}/photo` o `null`, igual que `photo` en las respuestas de alumno.
- En el detalle de una clase, cada reserva pasa a ser un collapse independiente, cerrado al entrar y desplegable de uno en uno o varios a la vez.
- Cabecera del collapse: foto del alumno, nombre y apellidos y estado en texto con badge de color.
- Contenido desplegado: caja de texto de comentario con su botón `Guardar`, botón `Subir adjunto` con la lista de adjuntos (descargar y eliminar) y desplegable para cambiar el estado. Se elimina la línea `Reserva <id>`.
- Se mantiene toda la lógica actual de cambio de estado, comentario y adjuntos.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `clase-alumno`: «Listar reservas de una clase» incluye la foto del alumno como URL o `null`.
- `web`: nuevo requisito del listado de reservas de una clase en collapse (cabecera con foto, nombre y estado; edición al desplegar).

## Impact

- Application: `EnrollmentResponse` y `ListEnrollmentsQueryHandler`.
- Web: `EnrollmentModels.cs`, `Pages/ClassDetail.razor` (reutiliza `PhotoAvatar`).
- Docs: `docs/project-definition.md` (UC-RE-02) y `docs/architecture.md` (respuesta de reservas de la clase y pantalla `/classes/{id}`).
- Sin cambios en Domain, Persistence ni migraciones. Sin nuevas dependencias.
