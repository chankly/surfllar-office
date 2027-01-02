# Spec Delta

## ADDED Requirements

### Requirement: Alta de gasto
Un monitor autenticado DEBE (MUST) poder crear un gasto con `Description`, `ExpenseDate` (`DateOnly`), `Amount` y `Type` obligatorios. `Amount` DEBE ser un decimal mayor que 0 en euros con hasta 2 decimales y `Description` no puede superar 500 caracteres. `Type` DEBE ser `Planned` o `Unplanned`. El sistema DEBE asignar `CreatedAt` y `CreatedByMonitorId`.

#### Scenario: Alta válida
- **WHEN** un monitor autenticado envía `Description`, `ExpenseDate`, un `Amount` mayor que 0 con hasta 2 decimales y un `Type` válido
- **THEN** el sistema responde `201` con el `Id` del gasto y asigna `CreatedAt` y `CreatedByMonitorId`

#### Scenario: Campos obligatorios ausentes
- **WHEN** la petición de alta no incluye `Description`, `ExpenseDate`, `Amount` o `Type`
- **THEN** el sistema responde `400` con errores de validación y no crea el gasto

#### Scenario: Importe inválido
- **WHEN** la petición de alta incluye un `Amount` menor o igual que 0 o con más de 2 decimales
- **THEN** el sistema responde `400` con errores de validación y no crea el gasto

#### Scenario: Tipo inválido
- **WHEN** la petición de alta incluye un `Type` que no es `Planned` ni `Unplanned`
- **THEN** el sistema responde `400` con errores de validación y no crea el gasto

#### Scenario: Descripción demasiado larga
- **WHEN** la petición de alta incluye una `Description` de más de 500 caracteres
- **THEN** el sistema responde `400` con errores de validación y no crea el gasto

### Requirement: Listado de gastos
El sistema DEBE (MUST) devolver los gastos no eliminados de forma paginada, ordenados por `ExpenseDate` descendente (más recientes primero), con filtros opcionales por rango de fechas inclusivo por día (`from`/`to`) y por `type` exacto. La respuesta DEBE incluir `items`, `page`, `pageSize`, `totalCount` y `totalAmount` con la suma de `Amount` de todos los gastos que cumplen los filtros, antes de paginar.

#### Scenario: Listado por defecto
- **WHEN** un monitor autenticado solicita el listado de gastos sin filtros
- **THEN** el sistema devuelve una página de gastos no eliminados ordenados por fecha descendente con `items`, `page`, `pageSize`, `totalCount` y `totalAmount`

#### Scenario: Filtro por rango de fechas
- **WHEN** un monitor autenticado filtra con `from` y `to`
- **THEN** el sistema devuelve solo los gastos cuya `ExpenseDate` está entre ambas fechas, incluidas, y calcula `totalCount` y `totalAmount` sobre ese subconjunto

#### Scenario: Filtro por tipo
- **WHEN** un monitor autenticado filtra con `type=Planned` o `type=Unplanned`
- **THEN** el sistema devuelve solo los gastos de ese tipo y calcula los totales sobre ellos

#### Scenario: Filtros combinados
- **WHEN** un monitor autenticado combina rango de fechas y tipo
- **THEN** el sistema devuelve solo los gastos que cumplen ambos filtros y calcula los totales sobre ellos

#### Scenario: Total acumulado independiente de la página
- **WHEN** el resultado filtrado ocupa varias páginas
- **THEN** `totalAmount` es la suma de todos los gastos filtrados, no solo de la página devuelta

#### Scenario: Tipo inválido en el filtro
- **WHEN** un monitor autenticado filtra el listado con un `type` que no es `Planned` ni `Unplanned`
- **THEN** el sistema responde `400` con errores de validación

### Requirement: Edición de gasto
Un monitor autenticado DEBE (MUST) poder actualizar `Description`, `ExpenseDate`, `Amount` y `Type` de un gasto no eliminado mediante `PUT /api/expenses/{id}`, con las mismas validaciones del alta.

#### Scenario: Edición válida
- **WHEN** un monitor autenticado envía datos válidos a `PUT /api/expenses/{id}` para un gasto no eliminado
- **THEN** el sistema responde `204` y persiste los cambios

#### Scenario: Datos inválidos en la edición
- **WHEN** el monitor envía a `PUT /api/expenses/{id}` un importe inválido, tipo inválido o descripción demasiado larga
- **THEN** el sistema responde `400` con errores de validación y no modifica el gasto

#### Scenario: Editar gasto inexistente o eliminado
- **WHEN** el monitor intenta editar un gasto que no existe o está marcado como eliminado
- **THEN** el sistema responde `404`

### Requirement: Borrado lógico de gasto
Un monitor autenticado DEBE (MUST) poder marcar un gasto como eliminado registrando `DeletedAt` y `DeletedByMonitorId` mediante `DELETE /api/expenses/{id}`. Los gastos eliminados DEBEN quedar excluidos del listado y de `totalAmount`.

#### Scenario: Borrado permitido
- **WHEN** un monitor autenticado elimina un gasto no eliminado
- **THEN** el sistema responde `204`, registra `DeletedAt` y `DeletedByMonitorId` y el gasto deja de aparecer en el listado y en la suma

#### Scenario: Gasto inexistente o ya eliminado
- **WHEN** un monitor autenticado intenta eliminar un gasto que no existe o ya está eliminado
- **THEN** el sistema responde `404`
