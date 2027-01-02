# Definición del proyecto — HSoft.SurfllarSchool

> Documento de definición funcional del producto.
> La documentación se escribe en español; todo el código (entidades, propiedades, métodos, DTOs, enumeraciones) se escribe en inglés. En este documento se indica el nombre en código de cada concepto.

## 1. Contexto y objetivo

HSoft.SurfllarSchool es un servicio Web API que da soporte a una escuela de surf. Su propósito es que los monitores de la escuela puedan:

- Gestionar los monitores que dan las clases y administran la escuela.
- Gestionar las clases programadas y su realización.
- Gestionar los alumnos y las reservas de los alumnos en las clases.

El servicio expone endpoints REST que consumirá un frontend posterior (aplicación móvil o Blazor WebAssembly). El acceso está restringido: solo pueden usar la API los monitores autenticados.

## 2. Alcance

### 2.1 En alcance (v1)

- Autenticación con ASP.NET Core Identity API Endpoints (login y refresh con bearer tokens). Sin registro público.
- Alta, listado y eliminación lógica de monitores.
- Alta, listado, consulta y edición de alumnos. Sin borrado de alumnos.
- Alta, listado y eliminación lógica de clases.
- Gestión de la relación clase–alumno (`Enrollment`): reservar alumno en una clase, cambio libre de estado, comentario y adjuntos (fotos y vídeos).
- Alta, listado filtrable con total, edición y eliminación lógica de gastos.
- Seed del primer monitor para poder arrancar el sistema.
- Aplicación frontend Blazor WebAssembly con diseño adaptativo (Tailwind CSS) que exige login y ofrece las secciones Clases, Alumnos, Monitores y Gastos, incluyendo reservas, adjuntos y fotos.

### 2.2 Fuera de alcance (v1)

- Roles y permisos diferenciados (todos los monitores autenticados tienen las mismas capacidades).
- Registro público, recuperación de contraseña, confirmación de email y 2FA.
- Borrado de alumnos.
- Edición de clases salvo el precio (solo alta, listado, borrado y edición del precio).
- Encuestas de satisfacción o valoraciones de alumnos (la repetición de alumnos es la aproximación usada en estadísticas).
- Exportaciones de estadísticas y comparativas entre años.
- Catálogo gestionado de spots (el spot es texto libre).
- Almacenamiento de adjuntos en la nube (se guarda en disco local).
- Notificaciones, pagos reales o integración con pasarelas de pago (el estado de pago es manual).
- Aplicación móvil nativa (el frontend v1 es Blazor WebAssembly).

## 3. Actores y acceso

- **Monitor**: único actor. Usuario autenticado con credenciales gestionadas por Identity. No hay roles en v1: cualquier monitor no eliminado puede realizar todas las operaciones.
- **Sistema**: asigna fechas de alta/eliminación y el monitor que realizó alta/eliminación. El primer monitor lo crea un seed de arranque (sin monitor autor).
- El acceso a todos los endpoints de negocio exige bearer token válido emitido por Identity. Un monitor marcado como eliminado no puede iniciar sesión y sus tokens dejan de ser aceptados.

## 4. Lenguaje ubicuo y modelo de dominio

| Español | Código (inglés) | Descripción |
|---|---|---|
| Monitor | `Monitor` | Monitor de la escuela |
| Alumno | `Student` | Alumno que recibe clases |
| Clase | `SurfClass` | Sesión de surf programada |
| Clase–alumno | `Enrollment` | Relación entre un alumno y una clase |
| Estado de reserva | `EnrollmentStatus` | Estado de la reserva |
| Nivel del alumno | `StudentLevel` | Nivel de surf del alumno (`Basic`, `Intermediate`, `Advanced`) |
| Adjunto | `Attachment` | Foto o vídeo asociado a una reserva |
| Gasto | `Expense` | Gasto de la escuela |
| Tipo de gasto | `ExpenseType` | Tipo de gasto (`Planned`, `Unplanned`) |
| Estadísticas | `Statistics` | Métricas agregadas del negocio por rango de fechas |

Todas las entidades tienen identificador `Id` de tipo `Guid`. Las entidades de dominio tienen propiedades con setter privado y fábrica estática `Create(...)`.

### 4.1 Monitor (`Monitor`)

| Campo (ES) | Código | Tipo | Obligatorio | Notas |
|---|---|---|---|---|
| Id | `Id` | `Guid` | Sí | Compartido con el usuario de Identity (`ApplicationUser.Id`) |
| Nombre | `Name` | `string` | Sí | |
| Email | `Email` | `string` | Sí | Único en el sistema (case-insensitive) |
| Password | — | — | Sí (en el alta) | Gestionada por Identity; `Monitor` no almacena contraseña |
| Foto | `Photo` | `string?` | No | Nombre del archivo almacenado en `/app/storage/monitors`; las respuestas exponen la URL `/api/monitors/{id}/photo` o `null` |
| Teléfono | `Phone` | `string?` | No | |
| Fecha de alta | `CreatedAt` | `DateTime` (UTC) | Sí, sistema | |
| Monitor que dio de alta | `CreatedByMonitorId` | `Guid?` | Sí, sistema | `null` para el monitor creado por seed del sistema |
| Fecha de eliminación | `DeletedAt` | `DateTime?` (UTC) | No, sistema | Borrado lógico |
| Monitor que eliminó | `DeletedByMonitorId` | `Guid?` | No, sistema | Borrado lógico |

Reglas:

- El email es único entre monitores (normalizado y comparado sin distinguir mayúsculas).
- `Monitor` y su `ApplicationUser` se crean de forma atómica con el mismo `Id`.
- Un monitor eliminado no puede autenticarse, no puede ser asignado a una clase y no se devuelve en el listado por defecto.

### 4.2 Alumno (`Student`)

| Campo (ES) | Código | Tipo | Obligatorio | Notas |
|---|---|---|---|---|
| Id | `Id` | `Guid` | Sí | |
| Nombre | `Name` | `string` | Sí | |
| Apellidos | `Surnames` | `string?` | No | |
| Foto | `Photo` | `string?` | No | Nombre del archivo almacenado en `/app/storage/students`; las respuestas exponen la URL `/api/students/{id}/photo` o `null` |
| Email | `Email` | `string` | Sí | Único en el sistema (case-insensitive) |
| Fecha de nacimiento | `BirthDate` | `DateOnly` | Sí | |
| Teléfono | `Phone` | `string?` | No | |
| Nivel | `Level` | `StudentLevel` | Sí | `Basic`, `Intermediate` o `Advanced`; los alumnos existentes se migran a `Basic` |
| Fecha de alta | `CreatedAt` | `DateTime` (UTC) | Sí, sistema | |
| Clases | `Enrollments` | colección de `Enrollment` | — | Relación con las clases del alumno |

Reglas:

- El email es único entre alumnos (normalizado y comparado sin distinguir mayúsculas).
- El nivel es obligatorio y toma uno de los valores `Basic`, `Intermediate` o `Advanced`.
- El alumno no tiene borrado lógico ni físico en v1.

### 4.3 Clase (`SurfClass`)

| Campo (ES) | Código | Tipo | Obligatorio | Notas |
|---|---|---|---|---|
| Id | `Id` | `Guid` | Sí | |
| Fecha y hora | `ScheduledAt` | `DateTime` (UTC) | Sí | |
| Spot | `Spot` | `string` | Sí | Texto libre (playa u otro lugar donde se imparte la clase) |
| Precio | `Price` | `decimal` | Sí | Importe en euros, no negativo y con hasta 2 decimales; las clases existentes se migran a `0,00 €` |
| Monitor que realiza la clase | `MonitorId` | `Guid` | Sí | Debe ser un monitor existente y no eliminado |
| Fecha de inserción | `CreatedAt` | `DateTime` (UTC) | Sí, sistema | |
| Monitor que dio de alta la clase | `CreatedByMonitorId` | `Guid` | Sí, sistema | Monitor autenticado que crea la clase |
| Fecha de eliminación | `DeletedAt` | `DateTime?` (UTC) | No, sistema | Borrado lógico |
| Monitor que eliminó la clase | `DeletedByMonitorId` | `Guid?` | No, sistema | |
| Lista de alumnos | `Enrollments` | colección de `Enrollment` | — | |

Reglas:

- No puede existir otra clase no eliminada con el mismo `MonitorId` y `ScheduledAt`.
- El monitor asignado debe existir y no estar eliminado.
- Solo se puede marcar como eliminada si no tiene ningún `Enrollment` asociado (en cualquier estado, incluido `Cancelled`).
- El listado excluye las clases eliminadas salvo que se pida explícitamente incluirlas.
- El precio es un importe en euros no negativo con hasta 2 decimales y puede modificarse en una clase no eliminada.
- El ingreso de una clase es `Price` multiplicado por el número de reservas en estado `CompletedAndPaid` o `PaidPendingCompletion`; se expone en el detalle de la clase y no se muestra aún en la interfaz.

### 4.4 Reserva clase–alumno (`Enrollment`)

| Campo (ES) | Código | Tipo | Obligatorio | Notas |
|---|---|---|---|---|
| Id | `Id` | `Guid` | Sí | |
| Clase | `SurfClassId` | `Guid` | Sí | Clase existente y no eliminada |
| Alumno | `StudentId` | `Guid` | Sí | Alumno existente |
| Estado | `Status` | `EnrollmentStatus` | Sí | Inicialmente `Reserved` |
| Comentario | `Comment` | `string?` | No | |
| Adjuntos | `Attachments` | colección de `Attachment` | — | |

Estados (`EnrollmentStatus`):

| Español | Código |
|---|---|
| Reservada | `Reserved` |
| Realizada y pagada | `CompletedAndPaid` |
| Realizada y pendiente de pago | `CompletedPendingPayment` |
| Pagada y pendiente de realizar | `PaidPendingCompletion` |
| Cancelada | `Cancelled` |

Reglas:

- Un alumno no puede tener dos reservas para la misma clase.
- El estado se puede cambiar libremente entre cualquiera de los cinco valores (sin máquina de estados).
- La reserva no se elimina; para "anularla" se cambia su estado a `Cancelled`.
- No se puede reservar en una clase eliminada.

### 4.5 Adjunto (`Attachment`)

| Campo (ES) | Código | Tipo | Obligatorio | Notas |
|---|---|---|---|---|
| Id | `Id` | `Guid` | Sí | |
| Reserva | `EnrollmentId` | `Guid` | Sí | |
| Nombre de archivo | `FileName` | `string` | Sí | Nombre original del archivo |
| Ruta almacenada | `StoredPath` | `string` | Sí | Ruta relativa dentro del almacenamiento local |
| Tipo de contenido | `ContentType` | `string` | Sí | |
| Tamaño | `SizeBytes` | `long` | Sí | |
| Fecha de subida | `UploadedAt` | `DateTime` (UTC) | Sí, sistema | |

Reglas:

- Solo se admiten imágenes y vídeos; el límite de tamaño y los tipos permitidos son configurables.
- Los metadatos viven en base de datos; el binario se guarda en disco local a través de la abstracción `IFileStorage`.
- Al borrar un adjunto se eliminan tanto el registro como el archivo físico.

### 4.6 Gasto (`Expense`)

| Campo (ES) | Código | Tipo | Obligatorio | Notas |
|---|---|---|---|---|
| Id | `Id` | `Guid` | Sí | |
| Descripción | `Description` | `string` | Sí | Máximo 500 caracteres |
| Fecha del gasto | `ExpenseDate` | `DateOnly` | Sí | Fecha sin hora; filtros por día inclusivo |
| Importe | `Amount` | `decimal` | Sí | Mayor que 0, en euros y con hasta 2 decimales |
| Tipo de gasto | `Type` | `ExpenseType` | Sí | `Planned` (previsto) o `Unplanned` (imprevisto) |
| Fecha de alta | `CreatedAt` | `DateTime` (UTC) | Sí, sistema | |
| Monitor que dio de alta el gasto | `CreatedByMonitorId` | `Guid` | Sí, sistema | Monitor autenticado que crea el gasto |
| Fecha de eliminación | `DeletedAt` | `DateTime?` (UTC) | No, sistema | Borrado lógico |
| Monitor que eliminó el gasto | `DeletedByMonitorId` | `Guid?` | No, sistema | |

Reglas:

- El importe debe ser mayor que 0 y tener hasta 2 decimales.
- La descripción es obligatoria y no puede superar 500 caracteres.
- Los gastos eliminados lógicamente quedan excluidos del listado y del total acumulado.

### 4.7 Reglas transversales

- **Fechas**: todas las fechas y horas se almacenan y exponen en UTC (ISO-8601).
- **Emails**: se normalizan (trim y minúsculas) antes de comparar y guardar; la unicidad es case-insensitive.
- **Listados**: paginados (`page`, `pageSize`, 1-based) y con filtros de texto por coincidencia parcial case-insensitive.
- **Campos obligatorios**: se validan en el borde de la API antes de llegar al handler.

## 5. Casos de uso

### 5.1 Autenticación y acceso

- **UC-AU-01 Iniciar sesión**: un monitor con credenciales válidas obtiene un bearer token a través de Identity API Endpoints (`POST /identity/login`). Un monitor eliminado no puede iniciar sesión.
- **UC-AU-02 Renovar token**: `POST /identity/refresh` con el refresh token de Identity.
- **UC-AU-03 Arranque del primer monitor (seed)**: al arrancar, si no existe ningún monitor, el sistema crea el primero a partir de configuración (`Seed:FirstMonitor`), con `CreatedByMonitorId = null`. Es idempotente.
- **Restricción de acceso**: cualquier endpoint de negocio sin token válido devuelve `401`. No existe registro público de usuarios.

### 5.2 Alumnos

- **UC-AL-01 Alta de alumno**: crea un `Student`. Requeridos `Name`, `Email`, `BirthDate` y `Level` (`Basic`, `Intermediate` o `Advanced`). Si el email ya existe en el sistema, se rechaza. `CreatedAt` se asigna por el sistema.
- **UC-AL-02 Listado de alumnos**: paginado; filtros opcionales por `email` y `name` (coincidencia parcial, case-insensitive) y por `level` (coincidencia exacta).
- **UC-AL-03 Consulta de alumno**: obtiene un alumno por `Id`, incluido su `Level`; si no existe, `404`.
- **UC-AL-04 Edición de alumno**: actualiza los datos del alumno (incluidos email y nivel, sin tocar la foto). El email sigue siendo obligatorio y único (excluyendo al propio alumno) y `Level` obligatorio. Si no existe, `404`.
- **UC-AL-05 Subir/reemplazar foto de alumno**: `PUT /api/students/{id}/photo` con `multipart/form-data` (campo `file`). Solo admite imágenes permitidas dentro del tamaño máximo configurado; guarda el archivo con nombre único (`Guid` + extensión) en el área de fotos de alumnos (`Storage:StudentsPhotosPath`, `/app/storage/students` en Docker). Si ya existía foto, elimina el archivo anterior tras persistir el nuevo. Responde `204`; `400` si tipo/tamaño no es válido; `404` si el alumno no existe.
- **UC-AL-06 Descargar foto de alumno**: `GET /api/students/{id}/photo` devuelve el binario con su `Content-Type`; `404` si el alumno no existe o no tiene foto.
- **UC-AL-07 Eliminar foto de alumno**: `DELETE /api/students/{id}/photo` elimina el archivo, deja `Photo = null` y responde `204`; `404` si el alumno no existe o no tiene foto.
- **UC-AL-08 Clases de un alumno**: `GET /api/students/{id}/enrollments` devuelve todas las reservas del alumno (incluidos todos los estados y clases futuras) ordenadas por fecha de clase descendente, con fecha, spot, estado de la reserva, comentario y metadatos de adjuntos; `404` si el alumno no existe.

### 5.3 Monitores

- **UC-MO-01 Alta de monitor**: un monitor autenticado crea otro monitor. Requeridos `Name`, `Email`, `Password`; opcional `Phone`. Si el email ya existe, se rechaza. Se crean el usuario de Identity y el `Monitor` con el mismo `Id` de forma atómica; `CreatedAt` y `CreatedByMonitorId` se asignan por el sistema.
- **UC-MO-02 Listado de monitores**: paginado; filtros opcionales por `email` y `name` (coincidencia parcial, case-insensitive). Excluye monitores eliminados.
- **UC-MO-03 Eliminación de monitor**: marca el monitor como eliminado (`DeletedAt`, `DeletedByMonitorId`). Se bloquea si el monitor tiene alguna clase asignada **no eliminada** con `ScheduledAt + 3 horas >= ahora`. Si se permite, además se inhabilita su acceso a la API. No se permite eliminar un monitor ya eliminado.
- **UC-MO-04 Subir/reemplazar foto de monitor**: `PUT /api/monitors/{id}/photo` con `multipart/form-data` (campo `file`). Solo admite imágenes permitidas dentro del tamaño máximo configurado; guarda el archivo con nombre único (`Guid` + extensión) en el área de fotos de monitores (`Storage:MonitorsPhotosPath`, `/app/storage/monitors` en Docker). Si ya existía foto, elimina el archivo anterior tras persistir el nuevo. Responde `204`; `400` si tipo/tamaño no es válido; `404` si el monitor no existe o está eliminado.
- **UC-MO-05 Descargar foto de monitor**: `GET /api/monitors/{id}/photo` devuelve el binario con su `Content-Type`; `404` si el monitor no existe, está eliminado o no tiene foto.
- **UC-MO-06 Eliminar foto de monitor**: `DELETE /api/monitors/{id}/photo` elimina el archivo, deja `Photo = null` y responde `204`; `404` si el monitor no existe, está eliminado o no tiene foto. La foto de un monitor eliminado lógicamente se conserva en disco.

### 5.4 Clases

- **UC-CL-01 Alta de clase**: un monitor autenticado crea una `SurfClass`. Requeridos `ScheduledAt`, `Spot`, `Price` y `MonitorId`. Se rechaza si:
  - `Price` es negativo o tiene más de 2 decimales;
  - ya existe otra clase no eliminada con el mismo `MonitorId` y `ScheduledAt`;
  - el monitor asignado no existe o está eliminado.
  `CreatedAt` y `CreatedByMonitorId` se asignan por el sistema.
- **UC-CL-02 Listado de clases**: paginado; filtros opcionales:
  - `from` / `to` (rango de días UTC inclusivo: incluye todas las clases del día desde `00:00:00Z` de `from` hasta el final del día `to`, independientemente de la hora);
  - `spot` (coincidencia parcial, case-insensitive);
  - `monitorId`;
  - `includeDeleted` (por defecto `false`; si es `true`, incluye también las eliminadas).
- **UC-CL-03 Eliminación de clase**: marca la clase como eliminada (`DeletedAt`, `DeletedByMonitorId`). Solo se permite si no existe ningún `Enrollment` asociado a la clase (incluidos los que están en estado `Cancelled`). Si no existe o ya está eliminada, `404`.
- **UC-CL-04 Editar precio y consultar ingresos de una clase**: `PUT /api/classes/{id}/price` con `{ price }` actualiza el precio de una clase no eliminada (`204`; `400` si es negativo o tiene más de 2 decimales; `404` si no existe o está eliminada). `GET /api/classes/{id}` devuelve `price` e `income`, donde `income` es el precio multiplicado por el número de reservas en estado `CompletedAndPaid` o `PaidPendingCompletion`.

### 5.5 Reservas clase–alumno

- **UC-RE-01 Reservar alumno en clase**: crea un `Enrollment` para una clase no eliminada y un alumno existentes, en estado `Reserved`. Se rechaza si el alumno ya tiene una reserva en esa clase.
- **UC-RE-02 Listar reservas de una clase**: devuelve las reservas de la clase con alumno (incluida su foto como URL `/api/students/{studentId}/photo` en `studentPhoto` o `null`), estado, comentario y metadatos de adjuntos.
- **UC-RE-03 Cambiar estado**: cambia `Status` a cualquier otro de los cinco valores.
- **UC-RE-04 Editar comentario**: actualiza `Comment`.
- **UC-RE-05 Subir adjunto**: asocia una foto o vídeo a una reserva. Valida tipo y tamaño configurados; guarda el binario en disco local y los metadatos en base de datos.
- **UC-RE-06 Listar y descargar adjuntos**: devuelve los adjuntos de una reserva y permite descargar el binario.
- **UC-RE-07 Borrar adjunto**: elimina el registro y el archivo físico.

### 5.6 Gastos

- **UC-GA-01 Alta de gasto**: un monitor autenticado crea un `Expense`. Requeridos `Description` (máx. 500), `ExpenseDate`, `Amount` (mayor que 0, hasta 2 decimales) y `Type` (`Planned` o `Unplanned`). `CreatedAt` y `CreatedByMonitorId` se asignan por el sistema.
- **UC-GA-02 Listado de gastos**: paginado y ordenado por `ExpenseDate` descendente; filtros opcionales `from`/`to` (rango inclusivo por día) y `type` (coincidencia exacta). Devuelve `items`, `page`, `pageSize`, `totalCount` y `totalAmount` (suma de `Amount` de todos los gastos del filtro, antes de paginar). Excluye los eliminados.
- **UC-GA-03 Edición de gasto**: `PUT /api/expenses/{id}` actualiza `Description`, `ExpenseDate`, `Amount` y `Type` de un gasto no eliminado con las mismas validaciones del alta; `404` si no existe o está eliminado.
- **UC-GA-04 Borrado lógico de gasto**: `DELETE /api/expenses/{id}` marca el gasto como eliminado (`DeletedAt`, `DeletedByMonitorId`); `404` si no existe o ya está eliminado.

### 5.7 Estadísticas

- **UC-ES-01 Consultar estadísticas por rango de fechas**: `GET /api/statistics?from=&to=` devuelve las métricas agregadas del rango inclusivo de días UTC (`from` y `to` obligatorios; `400` si faltan, son inválidos o `from > to`):
  - ingresos: suma de `Price × reservas en CompletedAndPaid o PaidPendingCompletion` de las clases no eliminadas con `ScheduledAt` en el rango;
  - gastos: suma de `Amount` de los gastos no eliminados con `ExpenseDate` en el rango; beneficio = ingresos − gastos;
  - serie temporal continua con granularidad diaria (≤31 días), semanal (≤120 días) o mensual (resto), con tramos sin datos a 0;
  - distribución de reservas por los cinco estados y porcentaje de cancelaciones (`Cancelled / total`, 2 decimales);
  - alumnos activos (≥1 reserva no cancelada en el rango) y alumnos que repiten (≥2 reservas no canceladas), con porcentaje de repetición (2 decimales);
  - ingresos por monitor y por spot, ordenados de mayor a menor ingreso y solo con importe mayor que 0.

## 6. Decisiones funcionales y supuestos

Decisiones confirmadas con el propietario:

- Documentación en español; código en inglés.
- Autenticación con Identity API Endpoints; `Monitor` con `Id` compartido con el usuario de Identity; sin roles.
- Spot como texto libre (el lugar no siempre es una playa).
- Borrado de monitor: solo cuentan clases asignadas no eliminadas y ventana de 3 horas.
- Borrado de clase: cualquier `Enrollment` (incluida `Cancelled`) bloquea.
- `Enrollment`: cambio libre de estado, comentario y adjuntos en v1.
- Adjuntos en disco local con abstracción `IFileStorage`.
- Fotos de perfil de monitores y alumnos como archivos en disco con nombre único (`Guid` + extensión) por área (`monitors`/`students`), subidos vía `PUT /api/{...}/{id}/photo`, descargados vía `GET` y eliminados vía `DELETE`; en BD `Photo` guarda solo el nombre del archivo y la API expone la URL del endpoint. Se reutilizan `IFileStorage` (por área) y los límites/tipos configurables de `StorageOptions`.
- Alumnos: alta, listado, consulta y edición; sin borrado.
- Gastos: alta, listado con filtros por rango de fechas y tipo, edición y borrado lógico; el listado incluye la suma de importes filtrados.
- Estadísticas: consulta agregada por rango de fechas con ingresos, gastos, beneficio, serie temporal adaptativa, estados de reserva, repetición de alumnos e ingresos por monitor y spot; la repetición aproxima el «les ha gustado» al no existir encuestas.
- Listados paginados y filtros por coincidencia parcial.
- Alta de monitor autenticada (registro público deshabilitado) + seed del primer monitor.
- Fechas en UTC; rango de días del listado de clases interpretado en UTC.

Interpretaciones adoptadas (pendientes de confirmar si no se indicó lo contrario):

1. La unicidad `(MonitorId, ScheduledAt)` de clases se comprueba solo entre clases no eliminadas.
2. Un alumno no puede repetir reserva en la misma clase.
3. El filtro `spot` es también por coincidencia parcial case-insensitive.
4. El listado de monitores excluye los eliminados (no tiene parámetro `includeDeleted`).
5. Paginación con `page` 1-based, `pageSize` por defecto 20 y máximo 100; monitores y alumnos ordenados por `Name` ascendente y clases por `ScheduledAt` ascendente.
6. Los mensajes de error de la API se escriben en inglés, en línea con el código y la plantilla existente.
7. El filtro `level` del listado de alumnos es por coincidencia exacta del valor del enum.
8. El filtro `type` del listado de gastos es por coincidencia exacta y `totalAmount` se calcula sobre todos los gastos filtrados, no solo sobre la página devuelta.
9. El importe de un gasto debe ser estrictamente mayor que 0; los gastos se ordenan por fecha descendente con desempate por fecha de alta descendente.
10. En estadísticas, el rango se aplica por fecha UTC de `ScheduledAt` en clases no eliminadas y por `ExpenseDate` en gastos no eliminados; los porcentajes se redondean a 2 decimales; los alumnos con solo reservas canceladas no cuentan como activos; las semanas empiezan en lunes UTC y los desgloses por spot agrupan por el texto del spot con `Trim`.
