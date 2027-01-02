# Tasks

## 1. Dominio y persistencia

- [x] 1.1 Crear el enum `ExpenseType` (`Planned = 0`, `Unplanned = 1`) en `Domain/Enumerations` y la entidad `Expense` con `Description`, `ExpenseDate`, `Amount`, `Type`, auditoría de alta y borrado lógico, y métodos `Create`, `Update` y `MarkAsDeleted` con invariantes de descripción, importe > 0 con 2 decimales y tipo definido; verificar que compila
- [x] 1.2 Añadir `DbSet<Expense>`, `ExpenseConfiguration` (tabla `Expenses`, `Description` máx. 500, `ExpenseDate` date, `Amount` decimal(18,2), `Type` int, query filter e índices) y generar la migración EF Core `AddExpenses`; verificar la migración y el snapshot

## 2. Application y API

- [x] 2.1 Crear modelos (`CreateExpenseRequest`, `UpdateExpenseRequest`, `ExpenseResponse`, `ListExpensesRequest`, `ExpenseListResponse`), validadores de modelo (descripción obligatoria y máx. 500, fecha obligatoria, importe > 0 y 2 decimales, tipo definido, `from <= to`) y `IExpenseRepository` + `ExpenseRepository` con filtros por rango y tipo, orden descendente, `totalCount` y `totalAmount`; verificar compilación
- [x] 2.2 Implementar comandos `CreateExpense`, `UpdateExpense` y `DeleteExpense` (borrado lógico con `ICurrentUserService`) y consulta `ListExpensesQuery`, y crear `ExpensesController` con `GET/POST /api/expenses` y `PUT/DELETE /api/expenses/{id}`; probar contra la API alta, listado con filtros y total, edición, borrado y errores `400`/`404`
- [x] 2.3 Actualizar `docs/project-definition.md` (lenguaje ubicuo, entidad `Expense`, reglas, casos de uso de gastos y fuera de alcance) y `docs/architecture.md` (tabla `Expenses`, endpoints y pantalla); verificar que los documentos coinciden con el comportamiento

## 3. Frontend web

- [x] 3.1 Añadir la entrada `Gastos` a la sidebar y las migas de pan en `MainLayout.razor` y crear los modelos de gasto y los métodos de `ApiClient` (`GetExpensesAsync`, `CreateExpenseAsync`, `UpdateExpenseAsync`, `DeleteExpenseAsync`); verificar compilación
- [ ] 3.2 Crear `Pages/Expenses.razor` con `StatCard` de suma de importes y número de gastos, filtros (Desde/Hasta/Tipo), tabla paginada (fecha, descripción, badge de tipo, importe) y acciones Editar/Eliminar con confirmación; verificar que listado y filtros muestran datos correctos
- [ ] 3.3 Añadir el modal compartido de alta y edición con Descripción, Fecha del gasto, Importe (€) y Tipo, validaciones locales y manejo de errores de la API; verificar que crear, editar y eliminar recargan listado y totales

## 4. Integración

- [x] 4.1 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` y `openspec validate expenses --strict` y verificar que terminan sin errores
- [x] 4.2 Con la API levantada, probar de extremo a extremo el alta, listado con filtros y `totalAmount`, edición, borrado lógico y los errores de validación

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando las specs vivas `gastos` y `web`.
