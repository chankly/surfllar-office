# Tasks

## 1. Dominio y persistencia

- [x] 1.1 Añadir `Price` obligatorio a `SurfClass` con parámetro en `Create`, método `UpdatePrice` y validación de `>= 0` y máximo 2 decimales; comprobar que compila
- [x] 1.2 Configurar `Price` como `decimal(18,2)` NOT NULL en `SurfClassConfiguration` y generar la migración EF Core `AddClassPrice` con `defaultValue: 0`; verificar la migración y el snapshot

## 2. Application y API

- [x] 2.1 Añadir `Price` a `CreateClassRequest` con validación `>= 0` y 2 decimales, pasarlo en `CreateClassCommandHandler` y exponerlo en `ClassResponse` y en las proyecciones de `ListClassesQueryHandler`; verificar compilación
- [x] 2.2 Crear `UpdateClassPriceRequest` (con validador `>= 0` y 2 decimales), `UpdateClassPriceCommand` y su handler (actualiza una clase no eliminada o devuelve `404`), y añadir `PUT /api/classes/{id}/price` en `ClassesController` con respuestas `204`/`400`/`404`; verificar con la API que modificar precio funciona y que precio inválido o clase inexistente/eliminada responde `400`/`404`
- [x] 2.3 Crear `ClassDetailResponse` con `Price` e `Income`, usarlo en `GET /api/classes/{id}` y calcular `Income` en `GetClassQueryHandler` como `Price` × reservas en `CompletedAndPaid` o `PaidPendingCompletion` usando `IEnrollmentRepository`; verificar con la API el cálculo con reservas cobradas y sin reservas
- [x] 2.4 Actualizar `docs/project-definition.md` (entidad `SurfClass`, UC-CL-01, nuevo UC-CL-04, reglas y fuera de alcance) y `docs/architecture.md` (tabla `SurfClasses`, endpoints de clases y pantallas); verificar que reflejan precio, ingresos y edición

## 3. Frontend web

- [x] 3.1 Actualizar `Web/Models/Classes/ClassModels.cs` y `ApiClient` (precio en clase y alta, nuevo `UpdateClassPriceAsync`); verificar que compila
- [ ] 3.2 Añadir el campo `Precio (€)` obligatorio en el modal de alta y la columna `Precio` en la tabla de `Pages/Classes.razor`, formateados en euros; verificar que el alta envía el precio y el listado lo muestra
- [ ] 3.3 En `Pages/ClassDetail.razor`, mostrar el precio en «Datos de la clase» con edición inline que llama a `PUT /api/classes/{id}/price`, recarga la clase y muestra errores de validación/API; verificar que un precio válido se guarda y uno inválido muestra el error

## 4. Integración

- [x] 4.1 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` y `openspec validate class-price --strict` y verificar que terminan sin errores
- [x] 4.2 Con la API levantada, comprobar de extremo a extremo el alta con precio, el listado, la edición de precio en el detalle y el cálculo de `income` en `GET /api/classes/{id}`

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando las specs vivas `clases` y `web`.
