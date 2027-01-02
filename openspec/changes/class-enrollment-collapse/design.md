# Design: Reservas de una clase en collapse con foto del alumno

## Context

Ver `proposal.md` para la motivación. `ListEnrollmentsQueryHandler` proyecta las reservas de la clase a `EnrollmentResponse` con los datos del alumno (`StudentId`, `StudentName`, `StudentSurnames`), estado, comentario y adjuntos; la entidad `Student` ya se carga en la consulta, pero su `Photo` no se expone. En web, `EnrollmentDto` refleja esa respuesta y `ClassDetail.razor` pinta cada reserva como tarjeta siempre abierta. La ficha del alumno (`StudentDetail.razor`) ya implementa un patrón de collapse con alternancia de fondo, botón cabecera, flecha que rota y lista de adjuntos, reutilizable como referencia visual.

## Goals / Non-Goals

**Goals:**

- Exponer la foto del alumno en la respuesta de reservas de la clase.
- Convertir las reservas del detalle de clase en collapses independientes con cabecera compacta y controles solo al desplegar.

**Non-Goals:**

- Cambiar el comportamiento de cambio de estado, comentario o adjuntos.
- Añadir foto del alumno a `StudentEnrollmentResponse` (historial de la ficha del alumno) ni a otras respuestas.

## Decisions

1. **Añadir `StudentPhoto` a `EnrollmentResponse`** con el mismo criterio que `StudentResponse`: URL `/api/students/{studentId}/photo` si existe foto y `null` si no. Se mapea en `ListEnrollmentsQueryHandler` desde `e.Student.Photo`. Alternativa descartada: construir la URL en la web a partir de `StudentId`; obligaría a pedir la foto de todos los alumnos incluso sin foto, generando `404` repetidos.
2. **Collapses independientes con `_expanded` (`HashSet<Guid>`)** por `enrollment.Id`, igual que en la ficha del alumno; todas cerradas al cargar. Alternativa descartada: acordeón de uno solo abierto; el monitor suele comparar o editar varias reservas.
3. **Cabecera**: botón de ancho completo con `PhotoAvatar` (`h-11 w-11 text-sm`), nombre completo y badge de estado con los mismos colores que el historial de la ficha del alumno (`Reserved` gris, `CompletedAndPaid` esmeralda, `CompletedPendingPayment` ámbar, `PaidPendingCompletion` índigo, `Cancelled` rojo), más flecha que rota al desplegar. Fondo alterno `bg-sky-50`/`bg-white` según posición, como en la ficha del alumno.
4. **Contenido desplegado** en el orden pedido: caja de texto de comentario con `Guardar`, bloque de adjuntos con `Subir adjunto` y lista con `Descargar`/`Eliminar` (o `Sin adjuntos`), y desplegable de estado. Se elimina la línea `Reserva <id>`. La lógica y los métodos existentes (`ChangeStatusAsync`, `SaveCommentAsync`, subida, descarga y borrado) no cambian.
5. **Etiqueta y badge de estado**: helpers locales en `ClassDetail.razor` (`StatusLabel`, `StatusBadgeClass`), como en `StudentDetail.razor`; sin abstracción compartida.

## Risks / Trade-offs

- [Respuesta de reservas cambia de forma] → Es un campo añadido, compatible hacia atrás; la web que no lo use lo ignora y el modelo `EnrollmentDto` se actualiza en el mismo cambio.
- [Listas de reservas largas] → Al estar cerradas, la página es más corta; la apertura es bajo demanda y no hay llamadas adicionales más allá de la descarga de fotos de alumnos con foto.
- [Pérdida del id de reserva visible] → El id deja de mostrarse; si hiciera falta depuración, sigue en la respuesta de la API.
