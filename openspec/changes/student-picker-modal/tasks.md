# Tasks

## 1. Componente Modal

- [x] 1.1 Añadir a `Components/Modal.razor` un parámetro opcional `MaxWidthClass` (por defecto `max-w-lg`) aplicado al contenedor del diálogo y verificar con `dotnet build src\HSoft.SurfllarSchool.Web\HSoft.SurfllarSchool.Web.csproj` que compila y que los usos existentes no cambian

## 2. Selector de alumnos en el detalle de clase

- [x] 2.1 En `Pages/ClassDetail.razor`, quitar el `<select>` de alumnos, dejar solo el botón `Añadir alumno` y eliminar la carga inicial de `_students` en `LoadAsync`; verificar que la página compila y que el detalle sigue mostrando clase, monitor y reservas
- [x] 2.2 Añadir el modal de búsqueda con filtros Nombre, Email y Nivel, `Modal` con `MaxWidthClass="max-w-2xl"`, estado de carga/error, lista de resultados paginada con `Pagination` (20 por página) y carga inicial al abrir con filtros vacíos; verificar que al abrir el modal se consulta `GET /api/students` y al buscar, limpiar y paginar se actualizan los resultados
- [x] 2.3 Implementar en cada resultado el botón `Añadir` y el estado deshabilitado `Ya añadido` según los `StudentId` de `_enrollments`; al pulsar `Añadir`, llamar a `POST /api/classes/{classId}/enrollments`, mantener el modal abierto, recargar las reservas de la clase y la página de resultados actual, y mostrar errores de la API en el modal; verificar añadiendo un alumno repetido y uno nuevo
- [x] 2.4 Actualizar en `docs/architecture.md` la descripción de la pantalla `/classes/{id}` con la búsqueda de alumnos en modal; verificar que el texto coincide con el comportamiento implementado

## 3. Integración

- [x] 3.1 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` y `openspec validate student-picker-modal --strict` y verificar que terminan sin errores
- [ ] 3.2 Con la API levantada, revisar en la UI que el desplegable ya no existe, que el modal busca por nombre, email y nivel, pagina, marca `Ya añadido` y que añadir actualiza la lista de reservas sin cerrar el modal

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando la spec viva `web`.
