# Proposal: Sección de gastos

## Why

Para medir la rentabilidad del negocio se necesitan registrar los gastos de la escuela, con su descripción, fecha, importe y tipo (previsto o imprevisto), y poder consultarlos filtrando por rango de fechas y tipo. Con los ingresos de clases ya modelados, esta sección será la base para el futuro cálculo de rentabilidad.

## What Changes

- Nueva entidad de dominio `Expense` con `Description`, `ExpenseDate` (`DateOnly`), `Amount` (decimal positivo en euros, hasta 2 decimales), `Type` (enum `ExpenseType`: `Planned` y `Unplanned`), auditoría de alta y borrado lógico.
- Nueva capability `gastos` en la API: alta (`POST /api/expenses`), listado paginado con filtros por rango de días (`from`/`to`) y tipo (`type`), edición (`PUT /api/expenses/{id}`) y borrado lógico (`DELETE /api/expenses/{id}`). El listado devuelve `totalAmount` (suma de importes de los gastos que cumplen los filtros) además de `items`, `page`, `pageSize` y `totalCount`.
- Nueva pantalla web `/expenses` con entrada `Gastos` en la navegación, tarjeta de total con la suma de importes, filtros (Desde, Hasta, Tipo), tabla con fecha, descripción, tipo e importe y modal único para alta y edición, con edición y borrado por fila.
- Persistencia con tabla `Expenses` y migración EF Core; specs vivas (`gastos` y `web`) y documentación actualizada.

## Capabilities

### New Capabilities

- `gastos`: alta, listado filtrable con total acumulado, edición y borrado lógico de gastos.

### Modified Capabilities

- `web`: nueva pantalla de gastos accesible desde la navegación con su listado, filtros, total, alta, edición y borrado.

## Impact

- Dominio: entidad `Expense` y enum `ExpenseType`.
- Persistencia: `DbSet<Expense>`, configuración EF y migración `AddExpenses`.
- Application: modelos, validadores, comandos (`CreateExpense`, `UpdateExpense`, `DeleteExpense`), consulta `ListExpensesQuery` y `IExpenseRepository`; respuesta `ExpenseListResponse` con `totalAmount`.
- API: `ExpensesController` con `GET`/`POST /api/expenses` y `PUT`/`DELETE /api/expenses/{id}`.
- Web: `Expenses.razor`, modelos, `ApiClient`, navegación y migas de pan en `MainLayout`.
- Docs: `docs/project-definition.md` y `docs/architecture.md`. Sin dependencias nuevas.
