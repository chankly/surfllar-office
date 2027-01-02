# Proposal: Nivel del alumno (`Level`)

## Why

Hoy la ficha del alumno no recoge su nivel de surf, por lo que la escuela no puede clasificar a los alumnos por capacidad ni filtrar el listado por ese criterio. Añadir el nivel permite registrarlo en el alta, consultarlo y modificarlo en la ficha y filtrar el listado.

## What Changes

- Nuevo campo obligatorio `Level` en `Student` con tres valores: `Basic`, `Intermediate` y `Advanced` (etiquetas en español: Básico, Intermedio y Avanzado).
- Los alumnos existentes reciben el valor por defecto `Basic` mediante la migración de base de datos.
- Alta (`POST /api/students`) y edición (`PUT /api/students/{id}`) aceptan y validan `level`; las respuestas de alumno lo incluyen.
- Listado de alumnos (`GET /api/students`): nuevo filtro opcional `level`; se mantiene el orden por `Name` ascendente y la paginación.
- Frontend: el modal de alta añade un desplegable `Nivel` con Básico preseleccionado; la ficha del alumno muestra `Nivel` en modo vista y como desplegable en modo edición; el listado añade la columna `Nivel` y un desplegable `Nivel` en los filtros.
- Documentación actualizada: `docs/project-definition.md`, `docs/architecture.md` y las specs vivas de `alumnos` y `web`.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `alumnos`: alta, listado, consulta y edición de alumno incluyen el campo obligatorio `Level`; el listado admite filtro opcional por nivel.
- `web`: la gestión de alumnos añade el nivel en el alta, el listado (columna y filtro) y la ficha (vista y edición).

## Impact

- Dominio: nuevo enum `StudentLevel` y propiedad `Student.Level`.
- Persistencia: columna `Level` en `Students` y nueva migración EF Core con valor por defecto para filas existentes.
- Application: DTOs de petición y respuesta de alumno, validadores de modelo, repositorio de alumnos (`ListAsync` con filtro de nivel) y handlers de alta, edición, consulta y listado.
- API: endpoints `POST`/`PUT`/`GET /api/students` y `GET /api/students/{id}`.
- Web: `StudentModels.cs`, `ApiClient` y páginas `Students.razor` y `StudentDetail.razor`.
- Sin nuevas dependencias.
