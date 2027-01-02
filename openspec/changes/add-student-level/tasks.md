# Tasks

## 1. Dominio y persistencia

- [x] 1.1 Crear el enum `StudentLevel` (`Basic = 0`, `Intermediate = 1`, `Advanced = 2`) en `Domain/Enumerations` y verificar que compila con `dotnet build HSoft.SurfllarSchool.slnx`
- [x] 1.2 Añadir la propiedad `Level` obligatoria a `Student`, recibirla en `Create` y `Update` y pasarla en `CreateStudentCommandHandler` con verificación de que la solución compila tras ajustar el llamador
- [x] 1.3 Configurar `Level` como columna NOT NULL en `StudentConfiguration` y generar la migración EF Core `AddStudentLevel` con `defaultValue: 0`; verificar que la migración y el snapshot contienen la columna `Level` con valor por defecto

## 2. Application y API

- [x] 2.1 Añadir `Level` a `CreateStudentRequest`, `UpdateStudentRequest` y `StudentResponse`, y los mapeos en `CreateStudentCommandHandler`, `UpdateStudentCommandHandler`, `GetStudentQueryHandler` y `ListStudentsQueryHandler`; verificar que compila
- [x] 2.2 Añadir `RuleFor(x => x.Level).IsInEnum()` en `CreateStudentRequestValidator` y `UpdateStudentRequestValidator`; verificar que un alta/edición sin `level` o con valor inválido devuelve `400` al probar contra la API
- [x] 2.3 Añadir el filtro opcional `Level` a `ListStudentsRequest`, `ListStudentsQuery`, `ListStudentsQueryHandler`, `IStudentRepository.ListAsync` y `StudentRepository` (filtro exacto antes de paginar) y pasarlo desde `StudentsController.List`; verificar con `GET /api/students?level=Intermediate` que solo devuelve alumnos de ese nivel y que un `level` inválido responde `400`
- [x] 2.4 Actualizar `docs/project-definition.md` (entidad `Student`, lenguaje ubicuo Nivel→`Level`, UC-AL-01/02/03/04 y reglas) y `docs/architecture.md` (tabla `Students` y parámetros de `GET /api/students`); verificar que los documentos reflejan el campo, la obligatoriedad, el valor por defecto `Basic` y el filtro `level`

## 3. Frontend web

- [x] 3.1 Añadir `Level` a `StudentDto`, `CreateStudentRequest` y `UpdateStudentRequest` en `Web/Models/Students/StudentModels.cs` y actualizar `ApiClient` (`GetStudentsAsync` con parámetro `level` y envío de `level` en alta/edición); verificar que compila
- [x] 3.2 En `Pages/Students.razor`, añadir el desplegable `Nivel` al modal de alta con Básico preseleccionado, la columna `Nivel` en la tabla y el desplegable `Nivel` en los filtros (vacío = `Todos` no envía `level`); verificar en la UI que el alta guarda el nivel elegido y que el filtro devuelve solo alumnos del nivel seleccionado
- [x] 3.3 En `Pages/StudentDetail.razor`, mostrar la etiqueta `Nivel` (Básico, Intermedio o Avanzado) en modo vista y el desplegable en modo `Modificar`, restaurando el nivel original al cancelar y actualizando la ficha al guardar; verificar en la UI las acciones de ver, modificar y cancelar
- [x] 3.4 Actualizar en `docs/architecture.md` la descripción de las pantallas web de alumnos con el nivel en alta, listado y ficha; verificar que el texto refleja el comportamiento implementado

## 4. Integración

- [x] 4.1 Arrancar la API y verificar de extremo a extremo: alta con `level`, `400` si falta o es inválido, `GET /api/students/{id}` con `level`, `PUT` cambiando el nivel y alumnos existentes en `Basic` tras aplicar la migración
- [x] 4.2 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` (incluye build del frontend) y `openspec validate add-student-level --strict` y verificar que ambos terminan sin errores

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando las specs vivas `alumnos` y `web`.
