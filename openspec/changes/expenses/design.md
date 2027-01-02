# Design: Sección de gastos

## Context

Ver `proposal.md`. El proyecto sigue Clean Architecture con Mediator (`Result`/`AppError`), FluentValidation, repositorios por agregado y EF Core SQL Server con migraciones aplicadas al arrancar. Los listados paginados usan `PagedResponse<T>` (`items`, `page`, `pageSize`, `totalCount`), la fecha `DateOnly` ya se usa en `Student.BirthDate` (`date` en SQL Server) y los enums se persisten como entero y se serializan como string. En web, el layout AdminLTE tiene sidebar, migas de pan, `StatCard` y páginas con tarjetas de filtros/tabla; los formularios de alta usan `Modal` y las confirmaciones `surfllar.confirm`.

## Goals / Non-Goals

**Goals:**

- Registrar gastos con descripción, fecha, importe y tipo, con alta, edición, borrado lógico y listado filtrable con suma de importes.
- Seguir exactamente los patrones y la estética actuales.

**Non-Goals:**

- Cálculo de rentabilidad, comparación con ingresos o informes.
- Relación de gastos con clases o monitores; gestión de tipos de gasto aparte del enum; borrado físico.
- Endpoint `GET /api/expenses/{id}` (la edición en web parte de la fila del listado).

## Decisions

1. **Dominio `Expense` y enum `ExpenseType`**: entidad en `Domain/Entities/Expenses`, propiedades `Description`, `ExpenseDate` (`DateOnly`), `Amount` (`decimal`), `Type` (`ExpenseType`), `CreatedAt`, `CreatedByMonitorId`, `DeletedAt`, `DeletedByMonitorId`; fábrica `Create`, `Update` y `MarkAsDeleted`. Enum `ExpenseType { Planned = 0, Unplanned = 1 }`. Invariantes en dominio: descripción no vacía, importe > 0 y con hasta 2 decimales, tipo definido.
2. **Persistencia**: tabla `Expenses`, `Description` máx. 500, `ExpenseDate` `date`, `Amount` `decimal(18,2)`, `Type` entero, auditoría y query filter `DeletedAt == null`; índices por `ExpenseDate` y `Type`. Migración `AddExpenses`. Sin FK a otras tablas.
3. **Listado con total**: `IExpenseRepository.ListAsync` aplica filtros (`from`, `to` inclusivos por día; `type` exacto; solo no eliminados), calcula `totalCount` y la suma `totalAmount` sobre el conjunto filtrado y después pagina ordenando por `ExpenseDate` descendente y `CreatedAt` descendente como desempate. La respuesta usa `ExpenseListResponse` con `Items`, `Page`, `PageSize`, `TotalCount` y `TotalAmount`.
4. **Validaciones**: `CreateExpenseRequestValidator` y `UpdateExpenseRequestValidator` (`Description` obligatoria y máx. 500, `ExpenseDate` no vacía, `Amount > 0` y 2 decimales, `Type` definido); `ListExpensesRequestValidator` valida `from <= to` (cuando ambos vienen) y `type` definido. El tipo inadmisible en query se rechaza con `400`.
5. **API**: `ExpensesController` con `GET /api/expenses?from=&to=&type=&page=&pageSize=`, `POST /api/expenses` (`201` con `{ id }`), `PUT /api/expenses/{id}` (`204`, `400`, `404`) y `DELETE /api/expenses/{id}` (`204`, `404`). Los errores usan `ProblemFrom`/`AppError` como el resto de controladores.
6. **Web**: página `Expenses.razor` en la ruta `/expenses`, entrada `Gastos` en `MainLayout` (sidebar y migas de pan) con icono SVG inline. `StatCard` con la suma filtrada formateada `1.250,50 €` y subtítulo con el número de gastos; filtros en tarjeta (Desde, Hasta, Tipo: `Todos` sin parámetro, `Previsto`/`Imprevisto` con `Planned`/`Unplanned`); tabla con fecha `dd/MM/yyyy`, descripción, badge de tipo (`Planned` índigo/sky, `Unplanned` ámbar) e importe; modal reutilizado para alta y edición con los cuatro campos; eliminar con confirmación `surfllar.confirm`.

## Risks / Trade-offs

- [Suma con decimales en SQL] → `SUM(Amount)` sobre `decimal(18,2)` devuelve `decimal`; si no hay filas se normaliza a `0m`.
- [Rango de fechas invertido] → El validador exige `from <= to` y responde `400`, evitando listados vacíos ambiguos.
- [Fechas sin zona horaria] → `ExpenseDate` es `DateOnly` y los filtros comparan fechas; no hay conversiones a UTC que puedan desplazar el día del gasto.
