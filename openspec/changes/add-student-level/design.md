# Design: Nivel del alumno

## Context

Ver `proposal.md` para la motivación. El proyecto ya tiene un patrón establecido para enumeraciones de dominio: `EnrollmentStatus` es un `enum` en `Domain/Enumerations`, se persiste como entero en SQL Server (sin `HasConversion`) y se serializa como string en la API mediante `JsonStringEnumConverter` configurado en `ServicesCollectionExtensions`. El frontend recibe esos valores como `string` en sus DTOs y los traduce a etiquetas en español en la propia página.

`Student` se gestiona con DTOs de petición/respuesta propios (`CreateStudentRequest`, `UpdateStudentRequest`, `StudentResponse`, `ListStudentsRequest`) y validadores de modelo FluentValidation. El listado delega en `IStudentRepository.ListAsync(email, name, page, pageSize)`.

## Goals / Non-Goals

**Goals:**

- Añadir `Level` obligatorio al alumno con tres valores cerrados y valor por defecto `Basic` para los alumnos existentes.
- Exponerlo en alta, consulta, edición y listado (columna y filtro) de la API y de la web.

**Non-Goals:**

- Rangos, progresión automática del nivel o historial de cambios de nivel.
- Cambiar el orden del listado o añadir filtros combinados nuevos más allá de `level`.

## Decisions

1. **Enum `StudentLevel` en `Domain/Enumerations`** con `Basic = 0`, `Intermediate = 1`, `Advanced = 2`, propiedad `Student.Level` con setter privado y parámetro en `Student.Create` y `Student.Update`.
   - Alternativa descartada: entidad/tabla `Level`; tres valores fijos no justifican una tabla ni un CRUD.
2. **Persistencia como entero con `defaultValue: 0` en la migración**, igual que `EnrollmentStatus`.
   - Alternativa descartada: columna `string`; mejora la legibilidad en BD pero rompe la convención del proyecto y obliga a otra conversión en EF.
3. **Valor por defecto `Basic`** en la migración para que las filas existentes cumplan la obligatoriedad sin paso manual. La obligatoriedad se valida en la API (`IsInEnum()` en los validadores de modelo) y la invariante de no nulidad queda garantizada por el tipo no anulable en dominio y la columna NOT NULL.
4. **Filtro `level` opcional** en `GET /api/students` por coincidencia exacta del enum. El binding de `[FromQuery]` a un enum nullable rechaza valores no reconocidos con `400` (comportamiento estándar de `ApiController`).
   - Alternativa descartada: filtrar en cliente; el listado está paginado en servidor y el filtro debe aplicarse antes de paginar.
5. **Web con `Level` como `string`** en `StudentDto`, peticiones y filtro, coherente con `Status` de las reservas; helpers de etiqueta `Basic → Básico`, `Intermediate → Intermedio`, `Advanced → Avanzado`. En el alta el desplegable preselecciona `Basic`; en el filtro existe una opción vacía `Todos` que no envía el parámetro.

## Risks / Trade-offs

- [Alumnos existentes sin nivel real] → La migración los deja en `Basic`; el monitor puede corregirlos desde la ficha. Se documenta el valor por defecto en la migración.
- [`JsonStringEnumConverter` acepta también valores numéricos] → Los validadores usan `IsInEnum()`, de modo que solo se aceptan valores definidos del enum; los strings desconocidos fallan en el binding con `400`.
- [Filtro y orden con paginación] → El filtro se aplica en la consulta EF antes de `CountAsync`, `Skip` y `Take`, manteniendo `totalCount` y el orden por `Name`.

## Migration Plan

1. Añadir `StudentLevel` y `Student.Level`.
2. Configurar `Level` como NOT NULL en `StudentConfiguration`.
3. Generar migración EF Core (`dotnet ef migrations add AddStudentLevel`) con `defaultValue: 0` en la columna `Level`.
4. La API aplica las migraciones pendientes al arrancar; no hace falta paso manual.
5. Rollback: revertir la migración (`Remove-Migration` si no se ha aplicado; si ya está aplicada, retirar el endpoint/filtro antes de revertir el esquema) — al ser una columna nueva sin datos derivados, eliminar la columna no pérdida de datos críticos más allá del propio nivel.
