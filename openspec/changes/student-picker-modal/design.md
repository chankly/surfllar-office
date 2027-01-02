# Design: Modal de búsqueda para añadir alumnos a una clase

## Context

Ver `proposal.md` para la motivación. `ClassDetail.razor` carga hoy todos los alumnos (`GetStudentsAsync(null, null, 1, 100)` o equivalente) solo para alimentar el `<select>` de la cabecera de reservas, y `AddEnrollmentAsync` envía `POST /api/classes/{classId}/enrollments` con el `StudentId` elegido. Existen los componentes reutilizables `Modal` (ancho fijo `max-w-lg`) y `Pagination`, y el endpoint `GET /api/students?email=&name=&level=&page=&pageSize=` devuelve `items`, `page`, `pageSize` y `totalCount`. Cada `EnrollmentDto` de la clase incluye `StudentId`.

## Goals / Non-Goals

**Goals:**

- Sustituir el desplegable por un modal con buscador por nombre, email y nivel, paginado, con botón `Añadir` por resultado y estado `Ya añadido`.
- Dejar de cargar todos los alumnos al abrir el detalle de la clase.

**Non-Goals:**

- Cambiar endpoints, reglas de negocio o modelos de la API.
- Añadir creación rápida de alumnos desde el modal ni selección múltiple.

## Decisions

1. **Reutilizar `GET /api/students` con `pageSize` 20** y el componente `Pagination` dentro del modal. Al abrir el modal se resetean los filtros y se carga la página 1; `Buscar` vuelve a la página 1; `Limpiar` vacía los filtros y recarga la página 1; cambiar de página conserva los filtros.
   - Alternativa descartada: nuevo endpoint de búsqueda o carga en cliente; el listado paginado ya cubre la necesidad y evita cambios en backend.
2. **Estado `Ya añadido` calculado en cliente**: un `HashSet<Guid>` con los `StudentId` de `_enrollments`. Los resultados que ya están en la clase muestran el botón deshabilitado con el texto `Ya añadido`; así se evita el `409` por reserva duplicada.
   - Alternativa descartada: ocultar los ya añadidos; dificulta entender por qué no aparecen o por qué cambia el total.
3. **Modal abierto tras añadir**: `AddEnrollmentAsync` llama a la API, recarga las reservas de la clase (para actualizar el `HashSet`) y recarga la página de resultados actual para refrescar los botones; no cierra el modal. Los errores de la API se muestran en un `Alert` dentro del modal.
4. **Ancho del modal**: añadir un parámetro opcional `MaxWidthClass` (por defecto `max-w-lg`) a `Components/Modal.razor` y usar `max-w-2xl` en el selector de alumnos para que quepan nombre, email, nivel y botón en una fila. Alternativa descartada: mantener `max-w-lg`; el resultado quedaría demasiado apretado en escritorio.
5. **Eliminar `_students` de `ClassDetail`**: la carga inicial de alumnos de la página desaparece (solo la usaba el desplegable); `LoadAsync` sigue cargando la clase, los monitores (para mostrar su nombre) y las reservas.
6. **Etiquetas de nivel**: pequeño helper local en la página (`Basic` → `Básico`, etc.), igual que el resto de páginas web, sin abstracción compartida.

## Risks / Trade-offs

- [Otro monitor añade el mismo alumno mientras el modal está abierto] → La API responde `409` y el mensaje se muestra en el modal; al recargar los resultados el alumno aparece como `Ya añadido`.
- [Resultados del modal desactualizados tras cambios en otros lados] → Cada `Buscar`, cambio de página o añadido recarga desde la API; la lista de reservas de la página se actualiza al añadir.
- [Paginación en páginas pequeñas] → Los controles de `Pagination` ya son responsive y el modal tiene scroll vertical (`max-h-[90vh] overflow-y-auto`).
