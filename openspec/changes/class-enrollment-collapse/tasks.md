# Tasks

## 1. Foto del alumno en reservas de la clase (API)

- [x] 1.1 Añadir `string? StudentPhoto` a `EnrollmentResponse` y mapearlo en `ListEnrollmentsQueryHandler` como `/api/students/{studentId}/photo` cuando `e.Student.Photo` no es nulo y `null` en caso contrario; verificar que compila con `dotnet build src\HSoft.SurfllarSchool.Api\HSoft.SurfllarSchool.Api.csproj`
- [x] 1.2 Actualizar `docs/project-definition.md` (UC-RE-02) y `docs/architecture.md` (respuesta de `GET /api/classes/{classId}/enrollments`) con `studentPhoto`; verificar que los documentos describen el campo y su valor `null`

## 2. Collapse de reservas en el detalle de clase (web)

- [x] 2.1 Añadir `string? StudentPhoto` a `EnrollmentDto` en `Web/Models/Enrollments/EnrollmentModels.cs` y verificar que compila
- [x] 2.2 Convertir cada reserva de `Pages/ClassDetail.razor` en un collapse independiente con `_expanded` (`HashSet<Guid>` por `enrollment.Id`), todos cerrados al cargar, con cabecera que muestra `PhotoAvatar` (`PhotoUrl="@enrollment.StudentPhoto"`), nombre completo y badge de estado en texto, más flecha que rota; eliminar la línea `Reserva <id>` y mantener el fondo alterno claro/blanco
- [x] 2.3 Mover al contenido desplegado la caja de texto del comentario con `Guardar`, el botón `Subir adjunto` con la lista de adjuntos (`Descargar`/`Eliminar` o `Sin adjuntos`) y el desplegable de estado, reutilizando los métodos existentes; añadir los helpers locales `StatusLabel` y `StatusBadgeClass`; verificar que todo el comportamiento previo se conserva
- [x] 2.4 Actualizar en `docs/architecture.md` la descripción de la pantalla `/classes/{id}` con las reservas en collapse y la foto del alumno; verificar que el texto coincide con la implementación

## 3. Integración

- [x] 3.1 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` y `openspec validate class-enrollment-collapse --strict` y verificar que terminan sin errores
- [ ] 3.2 Con la API levantada, revisar en la UI que las reservas aparecen cerradas con foto, nombre y badge de estado, que se despliegan de forma independiente y que cambiar estado, comentario y adjuntos sigue funcionando

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando las specs vivas `clase-alumno` y `web`.
