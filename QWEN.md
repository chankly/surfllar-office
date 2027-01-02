# QWEN.md — HSoft.SurfllarSchool

Contexto del proyecto para agentes. La fuente de verdad funcional y técnica está en `docs/` y en las specs vivas de OpenSpec; este archivo resume lo esencial y enlaza al detalle.

## Qué es el proyecto

Servicio Web API REST para una escuela de surf: gestión de monitores, alumnos, clases programadas y reservas de alumnos en clases. Lo consumirá un frontend posterior (app móvil o Blazor WebAssembly). El acceso está restringido a monitores autenticados.

## Documentación de referencia

- `docs/project-definition.md` — definición funcional: alcance, lenguaje ubicuo (ES→EN), modelo de dominio, casos de uso, reglas de negocio y supuestos.
- `docs/architecture.md` — arquitectura técnica: capas, patrones, Identity API Endpoints, persistencia, endpoints previstos y decisiones.
- `openspec/specs/<capacidad>/spec.md` — specs vivas: `autenticacion`, `monitores`, `alumnos`, `clases`, `clase-alumno`, `web`.

Al implementar o cambiar comportamiento, mantener docs y specs coherentes con el código.

## Stack y estructura

Solución `HSoft.SurfllarSchool.slnx`, **.NET 10**, Clean Architecture en cuatro proyectos de backend más el frontend Blazor WebAssembly:

| Proyecto | Responsabilidad |
|---|---|
| `src/HSoft.SurfllarSchool.Domain` | Entidades, enumeraciones, eventos de dominio y primitivas. Sin dependencias de infraestructura |
| `src/HSoft.SurfllarSchool.Application` | Commands/Queries con Mediator, handlers, DTOs, validadores FluentValidation, interfaces de repositorios/servicios, behaviors |
| `src/HSoft.SurfllarSchool.Persistence` | EF Core 10 + SQL Server, configuraciones, repositorios, Identity store, migraciones |
| `src/HSoft.SurfllarSchool.Api` | Controllers, filtros, ProblemDetails, Swagger, CORS, autenticación/autorización y composición (Autofac) |
| `src/HSoft.SurfllarSchool.Web` | Frontend Blazor WebAssembly standalone con Tailwind CSS v4 (build npm integrado en `dotnet build`) |

Librerías principales ya presentes: `Mediator` (source generator) + `CSharpFunctionalExtensions` (`Result`), `FluentValidation`, `EF Core SqlServer` (DbContextPool con reintentos), `Autofac`, `Serilog`, `Swashbuckle`. No se usa AutoMapper. En el frontend: Blazor WebAssembly, `Microsoft.AspNetCore.Components.Authorization`, `Microsoft.Extensions.Http` y Tailwind CSS.

## Convenciones

- **Idioma**: todo el código (entidades, propiedades, métodos, DTOs, enumeraciones, mensajes de error) en **inglés**; documentación, specs y este archivo en **español**.
- **Handlers**: orquestan y devuelven `Result`/`Result<T>`. Las validaciones de forma del mensaje van en validadores de modelos (las ejecuta `FluentValidationFilter`); las reglas que consultan repositorio, en validadores de comandos/consultas (las ejecuta `ValidationBehavior`). Las invariantes del agregado viven en el dominio.
- **Dominio**: entidades con setters privados y fábrica estática `Create(...)`; eventos con `Entity.AddDomainEvent`. Domain es independiente de Identity y de ASP.NET.
- **Errores**: `ProblemDetails` (400 validación/regla, 401, 404, 409 conflicto, 500 inesperado). JSON camelCase y enums como string.
- **Fechas**: UTC en dominio, persistencia y API (ISO-8601).
- **Build**: `dotnet build HSoft.SurfllarSchool.slnx`.
- **OpenSpec**: validar specs con `openspec validate --specs --strict --no-interactive`.

## Dominio (nombres en código)

- `Monitor` — `Id` compartido con `ApplicationUser` (`IdentityUser<Guid>`). Campos: `Name`, `Email` (único), `Photo` (nombre del archivo en `storage/monitors`), `Phone`, `CreatedAt`, `CreatedByMonitorId`, `DeletedAt`, `DeletedByMonitorId` (borrado lógico). La contraseña la gestiona Identity.
- `Student` — `Name`, `Surnames`, `Photo` (nombre del archivo en `storage/students`), `Email` (único), `BirthDate`, `Phone`, `CreatedAt`, `Enrollments`. Sin borrado en v1.
- `SurfClass` — `ScheduledAt` (UTC), `Spot` (texto libre; **no** usar `Beach`), `MonitorId`, `CreatedAt`, `CreatedByMonitorId`, `DeletedAt`, `DeletedByMonitorId`, `Enrollments`.
- `Enrollment` — `SurfClassId`, `StudentId`, `Status` (`EnrollmentStatus`), `Comment`, `Attachments`. Estados: `Reserved`, `CompletedAndPaid`, `CompletedPendingPayment`, `PaidPendingCompletion`, `Cancelled`. Cambio libre de estado.
- `Attachment` — metadatos en BD; binario en disco local vía `IFileStorage` (fotos y vídeos con tipo/tamaño configurables).

Reglas clave:

- Email único case-insensitive en monitores y alumnos.
- Alta de monitor: crea usuario de Identity + `Monitor` con el mismo `Id` de forma atómica.
- Borrar monitor se bloquea si tiene alguna clase asignada **no eliminada** con `ScheduledAt + 3 h >= ahora`; al eliminarlo se inhabilita su acceso.
- Alta de clase se rechaza si el monitor no existe/está eliminado o si hay otra clase **no eliminada** con el mismo `MonitorId` y `ScheduledAt`.
- Borrar clase se bloquea si existe cualquier `Enrollment` asociado, **incluida `Cancelled`**.
- No se puede repetir `Enrollment` para la misma clase y alumno.
- Listados paginados (`page` 1-based, `pageSize` 20 por defecto/máx. 100); filtros de texto por coincidencia parcial case-insensitive. Listado de clases: filtros `from`/`to` por días UTC completos, `spot`, `monitorId`, `includeDeleted` (false por defecto).
- Fotos de monitores y alumnos: `PUT`/`GET`/`DELETE` en `/api/monitors/{id}/photo` y `/api/students/{id}/photo`; solo imágenes configuradas; nombre de archivo único `Guid`+extensión; reemplazar borra la anterior; las respuestas exponen `photo` como URL del endpoint o `null`.

## Autenticación

- **ASP.NET Core Identity API Endpoints** (`AddIdentityApiEndpoints<ApplicationUser>()` + `MapIdentityApi` bajo `/identity`): login y refresh con bearer tokens de Identity. Sin registro público, sin roles en v1.
- `MyCompanyDbContext` hereda de `IdentityUserContext<ApplicationUser, Guid>` (sin tablas de roles). `ApplicationUser : IdentityUser<Guid>` con el mismo `Id` que `Monitor`.
- Seed del primer monitor al arrancar desde `Seed:FirstMonitor` (idempotente, `CreatedByMonitorId = null`); credenciales fuera del repositorio.
- Un monitor eliminado no puede hacer login y sus tokens se rechazan. Cualquier monitor activo autenticado puede invocar todas las operaciones.

## Cómo ejecutar

- Cadena de conexión: `ConnectionStrings:MyCompany` (SQL Server).
- Primer monitor (seed): `Seed:FirstMonitor:Name`, `Seed:FirstMonitor:Email`, `Seed:FirstMonitor:Password` (y `Phone` opcional). Aportarlos por user secrets o variables de entorno; nunca en `appsettings.json`.
- Al arrancar, la API aplica las migraciones pendientes y, si no hay monitores, ejecuta el seed.
- Archivos: sección `Storage` (`AttachmentsPath`, `MonitorsPhotosPath`, `StudentsPhotosPath`, `MaxFileSizeBytes`, `MaxPhotoSizeBytes`, `AllowedContentTypes`, `AllowedPhotoContentTypes`); los binarios se guardan en disco local fuera de `wwwroot` vía `IFileStorage` con áreas (`Attachments`, `MonitorPhotos`, `StudentPhotos`).
- Autenticación: `POST /identity/login` y `POST /identity/refresh`; el resto de `/identity/*` responde `404`.
- `Directory.Build.props` desactiva SourceLink porque el repo usa hashes SHA-256.
- Frontend: con la API levantada (Docker o F5), ejecutar `dotnet run --project src\HSoft.SurfllarSchool.Web` y abrir `http://localhost:5095`. La URL de la API se configura en `src\HSoft.SurfllarSchool.Web\wwwroot\appsettings.json` (`ApiBaseUrl`). CORS de la API en `Cors:AllowedOrigins` (en Development: `http://localhost:5095` y `https://localhost:7095`). El `dotnet build` del proyecto Web ejecuta `npm ci`/`npm run css:build` si faltan `node_modules` o el CSS.

## Docker

- Copiar `.env.example` a `.env` y completar `SQLSERVER_PASSWORD` y las credenciales `FIRST_MONITOR_*` (el login usa `FIRST_MONITOR_EMAIL` como usuario).
- `docker compose up --build` arranca SQL Server 2022 y la API; la API queda en `http://localhost:5094` y SQL Server en `localhost:1433`.
- El compose monta `attachments-data` en `/app/storage/attachments`, `monitors-photos-data` en `/app/storage/monitors`, `students-photos-data` en `/app/storage/students` (vía `Storage__*Path`) y `sqlserver-data` en `/var/opt/mssql`.
- El seed del primer monitor se pasa como `Seed__FirstMonitor__Name/Email/Password` y solo se crea si no existe ningún monitor.
- `.env` está ignorado por git; Dockerfile multi-stage en la raíz y `.dockerignore` excluyen artefactos de build y ficheros locales.

## Frontend (Web)

- `src/HSoft.SurfllarSchool.Web`: Blazor WASM standalone, interfaz en español y código en inglés.
- Rutas: `/login` (layout vacío), `/classes`, `/classes/{id}`, `/students`, `/students/{id}`, `/monitors`, `/expenses`, `/statistics`; redirección a `/login` sin sesión y logout desde el layout.
- Sesión: access/refresh token en `localStorage` (`wwwroot/js/app.js`), `AuthTokenHandler` añade `Authorization: Bearer`, renueva con `POST /identity/refresh` ante `401` y reintenta una vez.
- Fotos y adjuntos se descargan con `HttpClient` autenticado (fotos como data URL, adjuntos vía descarga base64 con JS).
- Layout adaptativo con Tailwind CSS: barra lateral en escritorio y menú desplegable en móvil.

## Estado actual

- Implementación inicial v1 completa: dominio, Application (CQRS + validadores), Persistence (EF Core + Identity + migración `InitialCreate`), Api (Identity API Endpoints, controllers, almacenamiento local, seed, CORS), frontend Blazor WebAssembly con Tailwind, Docker (`Dockerfile` + `docker-compose.yml`) y build correcto. Sin proyectos de test todavía.
