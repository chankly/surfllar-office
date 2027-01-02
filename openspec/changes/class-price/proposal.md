# Proposal: Precio de las clases e ingresos

## Why

Para llevar control de los beneficios de la empresa se necesita saber cuánto ingresa cada clase. El modelo actual de `SurfClass` no tiene precio, por lo que no se puede calcular el ingreso asociado a las reservas cobradas. Se añade el precio por clase y se define y expone el cálculo de ingresos para que una funcionalidad futura pueda agregarlo y mostrarlo.

## What Changes

- Nuevo campo obligatorio `Price` en `SurfClass`: decimal no negativo con hasta 2 decimales, en euros. Las clases existentes se migran a `0,00 €`.
- El alta de clase (`POST /api/classes`) exige `price` y el listado (`GET /api/classes`) lo devuelve.
- Nuevo endpoint `PUT /api/classes/{id}/price` para modificar el precio de una clase no eliminada.
- El detalle de clase (`GET /api/classes/{id}`) devuelve `price` e `income`, calculado como `precio × nº de reservas en estado CompletedAndPaid o PaidPendingCompletion`. Los ingresos no se muestran aún en la interfaz.
- Web: campo `Precio (€)` obligatorio en el modal de alta, columna `Precio` en el listado y visualización con edición inline en el detalle de la clase.
- Specs y docs actualizados en `clases`, `web`, `docs/project-definition.md` y `docs/architecture.md`.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `clases`: el alta y la consulta incluyen el precio; nuevo requisito de precio e ingresos de una clase (cálculo de `income` y actualización de precio).
- `web`: nueva gestión del precio en alta, listado y detalle de clase.

## Impact

- Dominio: `SurfClass.Price`, `SurfClass.UpdatePrice`.
- Persistencia: columna `Price` `decimal(18,2)` NOT NULL con `defaultValue: 0` y nueva migración EF Core.
- Application: `CreateClassRequest`, `CreateClassCommandHandler`, `ClassResponse`, nuevo `UpdateClassPriceRequest`/comando/validador, `ClassDetailResponse` con `Income` y `GetClassQueryHandler` usando `IEnrollmentRepository`.
- API: `ClassesController` (alta y listado con precio, detalle con ingreso y `PUT /api/classes/{id}/price`).
- Web: modelos de clase, `ApiClient`, `Classes.razor` y `ClassDetail.razor`.
- Docs y specs. Sin nuevas dependencias.
