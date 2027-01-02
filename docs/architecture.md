# Arquitectura — HSoft.SurfllarSchool

> Documento de arquitectura técnica. Complementa a `docs/project-definition.md` (reglas funcionales y modelo de dominio).
> Convención de idioma: documentación en español; código (entidades, propiedades, métodos, DTOs, enumeraciones, mensajes de error) en inglés.

## 1. Visión general

Servicio Web API REST sobre **.NET 10** con **Clean Architecture** en cuatro proyectos, organizado por capas y con CQRS ligero mediante el mediador de origen `Mediator`. Persistencia con **EF Core + SQL Server**. La autenticación se resuelve con **ASP.NET Core Identity API Endpoints** (bearer tokens emitidos por el propio servicio), sin servidor de identidad externo.

```
┌─────────────────────────────────────────────────────────────┐
│  HSoft.SurfllarSchool.Api                                   │
│  Controllers · Filters · ExceptionHandlers · Swagger · Auth │
└───────────────┬─────────────────────────────────────────────┘
                │
┌───────────────▼─────────────────────────────────────────────┐
│  HSoft.SurfllarSchool.Application                           │
│  Commands · Queries · Handlers · Validators · DTOs ·        │
│  Repositories/Storage/Service interfaces · Behaviors        │
└───────────────┬─────────────────────────────────────────────┘
                │
┌───────────────▼───────────────┐   ┌──────────────────────────┐
│  HSoft.SurfllarSchool.Domain  │◄──│ HSoft.SurfllarSchool.    │
│  Entities · Enums · Events ·  │   │ Persistence              │
│  Primitives                   │   │ EF Core · Identity store │
└───────────────────────────────┘   │ Repositories · Migrations│
                                    └──────────────────────────┘
```

Referencias entre proyectos: `Api → Application + Persistence`; `Application → Domain`; `Persistence → Application + Domain`; `Domain` no referencia ningún proyecto ni paquete de infraestructura (solo `Mediator.Abstractions` para eventos de dominio).

## 2. Estructura de la solución

| Proyecto | Responsabilidad | Piezas clave |
|---|---|---|
| `HSoft.SurfllarSchool.Domain` | Modelo de dominio rico, sin dependencias de infraestructura | `Entities/`, `Enumerations/`, `DomainEvents/`, `Primitives/` (`Entity`, `IAggregateRoot`, `ValueObject`, `IBaseRepository<T>`) |
| `HSoft.SurfllarSchool.Application` | Casos de uso y contratos | `Commands/<Feature>/`, `Queries/<Feature>/`, `Models/<Feature>/`, `Validators/`, `Repositories/`, `Services/`, `Behaviors/`, `Options/`, `IoC/` |
| `HSoft.SurfllarSchool.Persistence` | Implementación de persistencia e Identity store | `MyCompanyDbContext`, `Configurations/`, `Repositories/`, `IoC/Autofac/PersistenceModule.cs`, `Services/MigrationService.cs` |
| `HSoft.SurfllarSchool.Api` | Composición, HTTP, autenticación, documentación | `Controllers/`, `Filters/`, `Infrastructure/ExceptionHandlers/`, `Extensions/`, `Core/`, `Program.cs` |

El código de ejemplo de la plantilla (`Match`, `MatchReferee`, `TeamInfo`, `MatchesController`, etc.) es representativo y se sustituirá por el dominio de la escuela de surf durante la implementación. Las convenciones de la plantilla (capas, patrones, DI, validación, errores) se mantienen.

### 2.1 Capas y reglas de dependencia

- **Domain**: entidades con estado encapsulado (`private set`), fábricas estáticas `Create(...)`, eventos de dominio (`Entity.AddDomainEvent`) y enumeraciones. Sin acceso a datos ni a ASP.NET Core.
- **Application**: un caso de uso por comando/consulta. Los handlers orquestan (cargan agregados, invocan métodos de dominio, persisten) y devuelven `Result`/`Result<T>` (`CSharpFunctionalExtensions`). No contienen validaciones de forma del mensaje: eso vive en validadores FluentValidation.
- **Persistence**: configuración EF Core por entidad (`IEntityTypeConfiguration<T>`), repositorios que implementan interfaces de `Application`, `DbContext` con despacho de eventos de dominio, e infrastructura de Identity. Los repositorios se registran por convención (`*Repository`) en `PersistenceModule` de Autofac.
- **Api**: controllers finos que envían comandos/consultas al mediador y traducen resultados a HTTP. Concentra filtros, manejo global de excepciones, Swagger, autenticación/autorización y composición de dependencias.

## 3. Patrones y convenciones de código

### 3.1 CQRS con Mediator

- Comandos y consultas como `record` que implementan `IRequest<Result<T>>` o `IRequest<Result>`.
- Handlers `internal sealed` con `ValueTask<T> Handle(...)`.
- Registro por source generator en `ApplicationServiceExtensions.RegisterMediator()`, con `LoggingBehavior` y `ValidationBehavior` como pipeline.
- Sin AutoMapper: el mapeo entre DTOs y dominio se hace de forma explícita en los handlers/modelos.

### 3.2 Validación

Dos niveles, siguiendo la plantilla:

1. **Forma del mensaje** (`CreateStudentRequestValidator`, etc., en `Validators/Models`): la ejecuta `FluentValidationFilter` al entrar en el controller y produce `400` con `ValidationProblemDetails`.
2. **Reglas de negocio que necesitan repositorio** (`CreateStudentCommandValidator`, `DeleteMonitorCommandValidator`, etc., en `Validators/Commands` y `Validators/Queries`): las ejecuta `ValidationBehavior` en el pipeline del mediador; lanza `ValidationException` y `GlobalExceptionHandler` la traduce a `400` con `ValidationProblemDetails`.

Las reglas que son invariantes del propio agregado viven en el dominio (fábricas y métodos), no en validadores.

### 3.3 Manejo de errores y resultados

- Los handlers devuelven `Result`/`Result<T>`. Un fallo de negocio no lanza excepción: se traduce en el controller a `ProblemDetails` (RFC 7807) con el código HTTP adecuado: `404` (no encontrado), `409` (conflicto: email duplicado, franja de clase ocupada, borrado bloqueado) o `400` (regla de negocio).
- Errores de validación → `400` (`ValidationProblemDetails`).
- Excepciones no controladas → `500` vía `GlobalExceptionHandler`, con `traceId` e información de depuración solo en desarrollo.
- Formato JSON: camelCase, enumeraciones serializadas como string (`JsonStringEnumConverter`), fechas ISO-8601 UTC.

### 3.4 Dominio y persistencia

- Entidades ricas: setters privados, constructores privados para EF, factoría estática `Create`.
- Soft delete explícito en `Monitor` y `SurfClass` mediante `DeletedAt`/`DeletedByMonitorId` y métodos de dominio (`MarkAsDeleted`). En EF se apoya en query filters globales y se omite con `IgnoreQueryFilters()` cuando el caso de uso necesita incluir eliminados.
- `MyCompanyDbContext` despacha los eventos de dominio antes de `SaveChangesAsync` y publica los de post-commit después de confirmar (`DispatchDomainEventsAsync`).
- Configuraciones EF explícitas con longitudes, obligatoriedad e índices (incluidos índices únicos filtrados para reglas de unicidad).
- Migraciones en el proyecto `Persistence`; al arrancar, `DatabaseInitializer` aplica las migraciones pendientes y ejecuta el seed del primer monitor. También se pueden aplicar con `ApplyMigrationCommand` / `ManagementController` o `dotnet ef database update`.
- `AddDbContextPool` con SQL Server y reintentos (`EnableRetryOnFailure`).

### 3.5 Inyección de dependencias

- Autofac como contenedor (`AutofacServiceProviderFactory`).
- `Program.cs` compone: `PersistenceModule` (repositorios y servicios de persistencia) y extensiones `IServiceCollection` para mediador, validadores, DbContext, Identity y almacenamiento de archivos (adjuntos y fotos).
- Interfaces de repositorio viven en `Application/Repositories`; las de servicios (p. ej. `IFileStorage`) en `Application/Services`; opciones de configuración en `Application/Options`.

### 3.6 Configuración

- `appsettings.json` + `appsettings.{Environment}.json`, user secrets y variables de entorno (`HostBuilderExtensions`).
- Secretos (credenciales del seed, cadena de conexión) nunca en el repositorio.
- Secciones previstas: `ConnectionStrings:MyCompany`, `Seed:FirstMonitor`, `Storage` (`AttachmentsPath`, `MonitorsPhotosPath`, `StudentsPhotosPath`, `MaxFileSizeBytes`, `MaxPhotoSizeBytes`, `AllowedContentTypes`, `AllowedPhotoContentTypes`), `Serilog`.

## 4. Autenticación y autorización (Identity API Endpoints)

Se sustituye el esquema de la plantilla basado en JWT + introspección OAuth2 (Duende) contra un servidor de autorización externo. En su lugar, el propio servicio actúa como emisor y validador mediante **ASP.NET Core Identity API Endpoints**.

### 4.1 Modelo de identidad

- `ApplicationUser : IdentityUser<Guid>` en `Persistence/Identity/` (credenciales, hash de contraseña, email normalizado, claims, tokens).
- `Monitor` (entidad de dominio) y `ApplicationUser` comparten el mismo `Id` (`Guid`): `Monitor.Id == ApplicationUser.Id`.
- El dominio `Monitor` no referencia Identity; la creación conjunta se orquesta en el handler de alta dentro de una única transacción (si falla una parte, no se persiste la otra).
- `MyCompanyDbContext` hereda de `IdentityUserContext<ApplicationUser, Guid>` (tablas `AspNetUsers`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`). Sin tablas de roles porque en v1 no hay roles; si se añaden, se migrará a `IdentityDbContext`.
- Paquete `Microsoft.AspNetCore.Identity.EntityFrameworkCore` en `Persistence`; `AddIdentityApiEndpoints<ApplicationUser>()` + `AddEntityFrameworkStores<MyCompanyDbContext>()` en la composición de `Api`.

### 4.2 Endpoints de Identity

- `MapIdentityApi<ApplicationUser>()` bajo el grupo `/identity`.
- Expuestos en v1: `POST /identity/login` y `POST /identity/refresh`. El resto de endpoints de Identity (registro público, confirmación de email, recuperación de contraseña, 2FA, gestión de info) se deshabilitan o no se exponen.
- **No existe registro público**: el alta de usuarios solo ocurre en el alta autenticada de monitor o en el seed de arranque.
- Los tokens de Identity son bearer tokens opacos (data-protected), no JWT; el cliente los envía como `Authorization: Bearer <accessToken>`. En Swagger se mantiene la definición de seguridad `Bearer`.
- Opciones de Identity: sin confirmación de email obligatoria, política de contraseñas y bloqueo por defecto de ASP.NET Core Identity.

### 4.3 Autorización

- Política global de fallback: todo endpoint requiere usuario autenticado salvo los de login/refresh (marcados `AllowAnonymous`).
- Sin roles en v1: cualquier monitor autenticado y no eliminado tiene acceso a todas las operaciones.
- Un monitor marcado como eliminado:
  - se bloquea en Identity (`LockoutEnd` máximo) para impedir nuevos logins;
  - sus tokens existentes se rechazan: un requisito/ middleware posterior a la autenticación comprueba que el `Monitor` asociado al claim de identificador de usuario existe y no está eliminado y, si no, responde `401`.
- El identificador del monitor autenticado que realiza cada operación se obtiene del contexto HTTP (claim de usuario) para asignar `CreatedByMonitorId` y `DeletedByMonitorId`.

### 4.4 Seed del primer monitor

- Al arrancar la aplicación, si no existe ningún monitor, se crea el usuario de Identity y el `Monitor` con `CreatedByMonitorId = null` a partir de la configuración `Seed:FirstMonitor` (`Name`, `Email`, `Password`).
- Operación idempotente (si ya hay monitores no hace nada).
- La contraseña del seed se aporta por user secrets, variables de entorno o gestor de secretos; nunca en `appsettings.json` versionado.

## 5. Persistencia

- **Motor**: SQL Server, cadena de conexión `ConnectionStrings:MyCompany`, EF Core 10.
- **DbContext**: `MyCompanyDbContext` (hereda de `IdentityUserContext<ApplicationUser, Guid>`); configuraciones aplicadas por ensamblado (`ApplyConfigurationsFromAssembly`).
- **Tablas de dominio previstas**:

| Entidad | Tabla | Notas |
|---|---|---|
| `Monitor` | `Monitors` | PK compartida con `AspNetUsers.Id`; soft delete |
| `Student` | `Students` | `BirthDate` como `date`; `Level` entero NOT NULL (por defecto `0` = `Basic`) |
| `SurfClass` | `SurfClasses` | FK a `Monitors`; soft delete; `Price` `decimal(18,2)` NOT NULL con valor por defecto `0` |
| `Enrollment` | `Enrollments` | FKs a `SurfClasses` y `Students` |
| `Attachment` | `Attachments` | FK a `Enrollments`; binario fuera de la BD |
| `Expense` | `Expenses` | `ExpenseDate` como `date`; `Amount` `decimal(18,2)`; `Type` entero; soft delete |

- **Índices y unicidad**:
  - `Students`: índice único sobre email normalizado.
  - `Monitors`: email único (coherente con `AspNetUsers.NormalizedEmail` de Identity).
  - `SurfClasses`: índice único filtrado `(MonitorId, ScheduledAt) WHERE DeletedAt IS NULL`; índices por `ScheduledAt`, `Spot`, `MonitorId`.
  - `Enrollments`: índice único `(SurfClassId, StudentId)`; índices por `SurfClassId` y `StudentId`.
  - `Attachments`: índice por `EnrollmentId`.
  - `Expenses`: índices por `ExpenseDate` y `Type`.
- **Soft delete**: query filter global en `Monitor`, `SurfClass` y `Expense` (`DeletedAt == null`); el listado de clases con `includeDeleted=true` usa `IgnoreQueryFilters()` y las comprobaciones de borrado de monitor consultan explícitamente solo clases no eliminadas.
- **Concurrencia y transacciones**: altas que afectan a Identity y dominio (alta de monitor) van en una transacción; el alta de adjunto y la subida/reemplazo de foto coordinan disco + BD y limpian el archivo nuevo si falla la persistencia.
- **Adjuntos**: metadatos en `Attachments`; binarios en disco local bajo la ruta configurada, fuera de `wwwroot` y con nombres almacenados seguros para evitar path traversal. La subida/descarga se hace a través de `IFileStorage` (definido en `Application`, implementación local en `Api/Infrastructure/Storage/LocalFileStorage`; no se expone el disco directamente) indicando el área (`StorageArea`: `Attachments`, `MonitorPhotos`, `StudentPhotos`).
- **Fotos de perfil**: `Monitor.Photo` y `Student.Photo` guardan el nombre del archivo almacenado (nombre único `Guid` + extensión derivada del tipo de contenido) en `StorageOptions.MonitorsPhotosPath` (`storage/monitors`) o `StudentsPhotosPath` (`storage/students`). Solo se admiten imágenes y los límites/tipos son configurables (`MaxPhotoSizeBytes`, `AllowedPhotoContentTypes`). Reemplazar una foto guarda la nueva y elimina la anterior; la eliminación lógica de un monitor conserva su archivo. Las respuestas exponen `photo` como `/api/monitors/{id}/photo` o `/api/students/{id}/photo` (o `null`).

## 6. Superficie HTTP prevista

Todas las rutas de negocio van bajo `/api` y requieren bearer token. Convención de respuesta paginada: `{ items, page, pageSize, totalCount }`.

### 6.1 Autenticación (Identity API Endpoints)

| Método y ruta | Descripción |
|---|---|
| `POST /identity/login` | Login con `{ email, password }` → `{ accessToken, refreshToken, ... }` de Identity |
| `POST /identity/refresh` | Renueva el access token con el refresh token |

### 6.2 Monitores

| Método y ruta | Descripción |
|---|---|
| `POST /api/monitors` | Alta de monitor (crea usuario Identity + `Monitor`) |
| `GET /api/monitors?email=&name=&page=&pageSize=` | Listado paginado, sin eliminados |
| `DELETE /api/monitors/{id}` | Borrado lógico (puede fallar con `409` por regla de 3 h) |
| `PUT /api/monitors/{id}/photo` | Subir o reemplazar foto (`multipart/form-data`, campo `file`) |
| `GET /api/monitors/{id}/photo` | Descargar foto del monitor |
| `DELETE /api/monitors/{id}/photo` | Eliminar foto del monitor |

### 6.3 Alumnos

| Método y ruta | Descripción |
|---|---|
| `POST /api/students` | Alta de alumno |
| `GET /api/students?email=&name=&level=&page=&pageSize=` | Listado paginado con filtros opcionales por nombre, email y nivel |
| `GET /api/students/{id}` | Consulta por id |
| `PUT /api/students/{id}` | Edición de alumno |
| `PUT /api/students/{id}/photo` | Subir o reemplazar foto (`multipart/form-data`, campo `file`) |
| `GET /api/students/{id}/photo` | Descargar foto del alumno |
| `DELETE /api/students/{id}/photo` | Eliminar foto del alumno |
| `GET /api/students/{id}/enrollments` | Clases (reservas) del alumno, ordenadas por fecha descendente |

### 6.4 Clases

| Método y ruta | Descripción |
|---|---|
| `POST /api/classes` | Alta de clase (incluye `price` obligatorio) |
| `GET /api/classes/{id}` | Consulta de una clase no eliminada; incluye `price` e `income` (precio × reservas en `CompletedAndPaid` o `PaidPendingCompletion`) |
| `GET /api/classes?from=&to=&spot=&monitorId=&includeDeleted=&page=&pageSize=` | Listado paginado con filtros; cada clase incluye `price` |
| `PUT /api/classes/{id}/price` | Modifica el precio de una clase no eliminada (`{ price }`; `204`, `400`, `404`) |
| `DELETE /api/classes/{id}` | Borrado lógico (bloqueado con `409` si tiene reservas) |

### 6.5 Reservas y adjuntos

| Método y ruta | Descripción |
|---|---|
| `GET /api/classes/{classId}/enrollments` | Reservas (alumnos) de una clase; incluye `studentPhoto` con la URL de la foto del alumno o `null` |
| `POST /api/classes/{classId}/enrollments` | Reservar alumno (`{ studentId }`) |
| `PATCH /api/enrollments/{id}/status` | Cambiar estado (`{ status }`) |
| `PUT /api/enrollments/{id}/comment` | Editar comentario (`{ comment }`) |
| `POST /api/enrollments/{id}/attachments` | Subir adjunto (`multipart/form-data`) |
| `GET /api/enrollments/{id}/attachments` | Listar adjuntos de la reserva |
| `GET /api/attachments/{id}` | Descargar adjunto |
| `DELETE /api/attachments/{id}` | Borrar adjunto (registro + archivo) |

### 6.6 Gastos

| Método y ruta | Descripción |
|---|---|
| `POST /api/expenses` | Alta de gasto (`{ description, expenseDate, amount, type }`) |
| `GET /api/expenses?from=&to=&type=&page=&pageSize=` | Listado paginado con filtros por rango de fechas y tipo; incluye `totalAmount` con la suma filtrada |
| `PUT /api/expenses/{id}` | Edición de gasto no eliminado |
| `DELETE /api/expenses/{id}` | Borrado lógico de gasto |

### 6.7 Estadísticas

| Método y ruta | Descripción |
|---|---|
| `GET /api/statistics?from=&to=` | Estadísticas agregadas del rango inclusivo: resumen, serie temporal adaptativa (día/semana/mes), estados de reserva, repetición de alumnos e ingresos por monitor y spot (`400` si faltan fechas o `from > to`) |

Códigos de error relevantes: `400` validación/regla de negocio, `401` sin token o monitor eliminado, `404` recurso inexistente, `409` conflicto (email duplicado, clase duplicada, borrado bloqueado). En la implementación se fijará el mapeo exacto resultado→código en los controllers.

## 7. Decisiones de arquitectura

| Decisión | Alternativa descartada | Motivo |
|---|---|---|
| Identity API Endpoints con bearer tokens propios | JWT + introspección Duende contra servidor externo (plantilla) | Autocontenido, sin servidor de autorización adicional, requiere solo `Monitor` como usuario |
| `Monitor` como entidad de dominio con `Id` compartido con `ApplicationUser` | Extender `IdentityUser` con campos de negocio | Mantiene `Domain` independiente de Identity y permite dominio rico |
| Un único `DbContext` con `IdentityUserContext<ApplicationUser, Guid>` | Dos DbContext o `IdentityDbContext` con roles | Una sola base de datos y migraciones; sin roles en v1 |
| Sin roles en v1 | Roles `Admin`/`Monitor` desde el inicio | Todos los monitores autenticados tienen las mismas capacidades |
| Soft delete en `Monitor` y `SurfClass` | Borrado físico | Campos de eliminación definidos en la especificación funcional |
| Adjuntos en disco local tras `IFileStorage` | Azure Blob / binarios en BD | Suficiente para v1 y sustituible por implementación |
| Fotos de perfil en disco por área (`storage/monitors`, `storage/students`) con endpoints `PUT/GET/DELETE .../photo` | URLs externas en `Photo` o multiplart en alta/edición | Separa el ciclo de vida del archivo de las altas/ediciones; nombre único evita colisiones y reutiliza `IFileStorage` |
| Fechas UTC en dominio y API | Zona horaria de la escuela | Simplicidad y ausencia de dependencias de zona |
| Spot como texto libre | Catálogo de spots o enum | No se definió catálogo de spots; el lugar no siempre es una playa |
| Mediator + `Result` + FluentValidation + EF Core (plantilla) | MediatR, excepciones como flujo, Dapper | Convenciones ya establecidas en la plantilla |

## 8. Seguridad

- Todo el tráfico por HTTPS (`UseHttpsRedirection`).
- Sin registro público; el alta de monitores exige token de monitor existente y no eliminado.
- Contraseña del seed fuera del repositorio; política de contraseñas de Identity.
- Comprobación de monitor activo en cada petición autenticada; bloqueo de Identity al eliminar.
- Adjuntos y fotos almacenados fuera de `wwwroot`, con validación de tipo/tamaño, nombre almacenado generado y descarga controlada por autorización.
- ProblemDetails sin detalles internos fuera de desarrollo.
- Validación de entrada en el borde (FluentValidation) y reglas de negocio en validadores/dominio.

## 9. Pruebas y calidad

- La solución aún no tiene proyectos de test; al implementar se prevén tests unitarios de dominio/validadores/handlers y de integración de endpoints con base de datos de prueba.
- La build debe permanecer sin warnings de nulabilidad (`Nullable` e `ImplicitUsings` habilitados en todos los proyectos).
- Se respetará el formato manual existente de los archivos (sin reformateos masivos ajenos al cambio).

## 10. Fuera de alcance y evolución futura

- Roles y autorización granular.
- Confirmación de email, recuperación de contraseña y 2FA de Identity.
- Almacenamiento de adjuntos y fotos en Azure Blob u otro proveedor (basta con otra implementación de `IFileStorage`).
- Borrado lógico de alumnos y edición de clases.
- Catálogo de spots.
- Operaciones en lote o exportaciones.

## 11. Despliegue local con Docker

- `Dockerfile` multi-stage en la raíz: build con `mcr.microsoft.com/dotnet/sdk:10.0` (restore + publish de `HSoft.SurfllarSchool.Api`) y runtime con `mcr.microsoft.com/dotnet/aspnet:10.0`, usuario no root, puerto `8080` y directorios `/app/storage/attachments`, `/app/storage/monitors` y `/app/storage/students` con permisos del usuario de la aplicación.
- `.dockerignore` excluye artefactos de build, repositorio, documentación, `.env` y almacenamiento local.
- `docker-compose.yml` levanta:
  - `sqlserver` (`mcr.microsoft.com/mssql/server:2022-latest`) con healthcheck, puerto `1433` y volumen `sqlserver-data` en `/var/opt/mssql`.
  - `api` construida desde el `Dockerfile`, dependiente de `sqlserver` sano, puerto `5094:8080`, variable `ConnectionStrings__MyCompany`, variables `Storage__AttachmentsPath=/app/storage/attachments`, `Storage__MonitorsPhotosPath=/app/storage/monitors` y `Storage__StudentsPhotosPath=/app/storage/students`, volúmenes `attachments-data`, `monitors-photos-data` y `students-photos-data` montados en esas rutas y variables `Seed__FirstMonitor__Name/Email/Password` (y `Phone` opcional).
- Las credenciales (`SQLSERVER_PASSWORD`, `FIRST_MONITOR_*`) se leen de un `.env` local ignorado por git a partir de `.env.example`; no se versionan contraseñas. El email del primer monitor actúa como usuario de login; la validación de seed existente sigue exigiendo también `Name`.

## 12. Aplicación web (Blazor WebAssembly)

- Proyecto `src/HSoft.SurfllarSchool.Web` (`Microsoft.NET.Sdk.BlazorWebAssembly`, `net10.0`), añadido a la solución, con perfil de desarrollo `http://localhost:5095`. La URL base de la API se configura en `wwwroot/appsettings.json` (`ApiBaseUrl`, por defecto `http://localhost:5094`).
- **Estilos y librerías JS**: Tailwind CSS v4 mediante `package.json`/`package-lock.json` (`tailwindcss` + `@tailwindcss/cli`), entrada `Styles/app.css` y salida generada `wwwroot/css/app.css` (ignorada por git). `chart.js` se instala por npm y el script `libs:copy` copia su bundle a `wwwroot/lib/chart.umd.min.js` (ignorado por git); el target MSBuild `BuildTailwindCss` ejecuta `npm ci`/`npm install` si falta `node_modules`, `npm run css:build` y `npm run libs:copy` antes de cada `Build`; en desarrollo se puede usar `npm run css:watch`. El interop de gráficos vive en `wwwroot/js/statistics.js` (`window.surfllarStatistics`), que destruye la instancia previa antes de dibujar y usa la paleta de la aplicación.
- **Autenticación**: `AuthService` llama a `POST /identity/login` y `POST /identity/refresh` mediante un `HttpClient` sin handler de autenticación; `TokenStore` guarda access token, refresh token y email en `localStorage` a través de `wwwroot/js/app.js`. `MonitorAuthenticationStateProvider` expone el estado a `AuthorizeRouteView`; `AuthTokenHandler` añade `Authorization: Bearer` a las llamadas del `ApiClient` y, ante un `401`, renueva el token y reintenta una vez; si falla, limpia la sesión y redirige a `/login`. La aplicación no expone registro ni recuperación de contraseña.
- **Rutas y pantallas**: `/login` (layout vacío, `[AllowAnonymous]`), `/` redirige a `/classes`, `/classes` (listado filtrable y paginado con columna de precio, alta con precio obligatorio y baja), `/classes/{id}` (datos de la clase con precio y edición inline del precio, reservas en collapse independiente con foto del alumno, nombre y badge de estado en la cabecera y, al desplegar, comentario, adjuntos y desplegable de estado; alta de alumno mediante modal de búsqueda por nombre, email y nivel con resultados paginados y botón `Añadir` por alumno —los ya reservados aparecen como `Ya añadido`—), `/students` (listado filtrable por nombre, email y nivel, paginado, con columna de nivel, alta en modal con desplegable de nivel y botón `Ver`) y `/students/{id}` (ficha del alumno con datos —incluido el nivel— e imagen, edición inline mediante `Modificar`, cambio/borrado de foto y clases del alumno en collapse con fondo alterno, comentario y adjuntos descargables y, en modo edición, edición de comentario y subida de adjuntos) y `/monitors` (listado, alta, baja y foto) y `/expenses` (listado filtrable por rango de fechas y tipo con tarjeta de suma de importes y número de gastos, alta y edición en modal y baja) y `/statistics` (estadísticas por rango de fechas, por defecto el año vigente, con tarjetas KPI y gráficos Chart.js de línea/área de ingresos-gastos-beneficio, donuts de estados de reserva y repetición y barras de ingresos por monitor y por spot). La UI está en español y el código en inglés.
- **Diseño tipo panel AdminLTE**: barra superior fija con marca en bloque oscuro, botón de menú, migas de pan y usuario con cierre de sesión; sidebar oscura `slate-900` fija en escritorio (`lg:`) y deslizante con overlay en móvil, con sección activa en índigo y barra lateral de acento; contenido sobre `slate-100` con contenedor `mx-auto max-w-7xl px-4 sm:px-6 lg:px-8` y footer; tipografía Source Sans 3 desde Google Fonts declarada como `--font-sans` en el `@theme` de `Styles/app.css`. Tarjetas `rounded-xl` con cabecera separada, sombras y transiciones de 200 ms; tarjetas de totales `StatCard` (small-box con fondo degradado e icono) en Clases, Alumnos y Monitores alimentadas con `totalCount`; botones primarios y acentos en `indigo`, badges de estado de colores, alerts con icono y login sobre fondo degradado índigo. Componentes reutilizables: `Alert`, `Modal`, `Pagination`, `PhotoAvatar`, `PhotoDialog`, `StatCard`, `RedirectToLogin`.
- **Archivos autenticados**: las fotos se descargan con `ApiClient.GetPhotoAsync` y se muestran como data URL; los adjuntos se descargan con `ApiClient.DownloadAttachmentAsync` y se guardan en cliente mediante `surfllar.downloadBase64`.
- **CORS**: `CorsOptions` (`Cors:AllowedOrigins`) dentro de `ApplicationOptions`; la API registra la política `Frontend` con `WithOrigins(...).AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("Content-Disposition")` y `app.UseCors("Frontend")` antes de autenticación. En Development se permiten `http://localhost:5095` y `https://localhost:7095`.
- **Errores**: `ApiClient` traduce `ProblemDetails` a `ApiException` con mensaje y errores de validación; las páginas muestran los errores en formularios y avisos.
- **Ejecución**: `dotnet run --project src\HSoft.SurfllarSchool.Web` con la API en marcha; la compilación del proyecto Web genera el CSS de Tailwind automáticamente.
