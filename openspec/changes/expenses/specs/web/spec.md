# Spec Delta

## ADDED Requirements

### Requirement: Gestión de gastos en la web
La aplicación DEBE (MUST) incluir la sección `Gastos` en la navegación principal con ruta `/expenses` y migas de pan. La pantalla DEBE mostrar una tarjeta con la suma de importes y el número de gastos del filtro actual, filtros por rango de fechas y tipo (`Todos`, `Previsto`, `Imprevisto`), un listado paginado con fecha, descripción, tipo con badge e importe en euros, y acciones para crear, editar y eliminar gastos mediante modal y confirmación.

#### Scenario: Acceso a la sección de gastos
- **WHEN** el monitor autenticado pulsa `Gastos` en la navegación
- **THEN** la aplicación navega a `/expenses`, resalta la sección activa y muestra las migas de pan con `Gastos`

#### Scenario: Listado y resumen de gastos
- **WHEN** el monitor abre la sección Gastos
- **THEN** ve la tarjeta con la suma de los importes filtrados en formato español (p. ej. `1.250,50 €`) y el número de gastos, y la tabla paginada con fecha, descripción, tipo con badge e importe

#### Scenario: Filtros de gastos
- **WHEN** el monitor filtra por rango de fechas (Desde/Hasta) o por tipo (`Todos`, `Previsto`, `Imprevisto`) y pulsa `Filtrar`
- **THEN** la aplicación consulta la API con `from`, `to` y `type` (omitiendo `type` en `Todos`), vuelve a la página 1 y actualiza la tabla y la tarjeta de totales

#### Scenario: Limpiar filtros de gastos
- **WHEN** el monitor pulsa `Limpiar` en los filtros de gastos
- **THEN** se vacían los filtros y se recarga la primera página de todos los gastos

#### Scenario: Alta de gasto en modal
- **WHEN** el monitor pulsa `Nuevo gasto`, completa descripción, fecha, importe y tipo y guarda
- **THEN** la aplicación llama a `POST /api/expenses`, muestra confirmación y recarga el listado y los totales

#### Scenario: Edición de gasto en modal
- **WHEN** el monitor pulsa `Editar` en un gasto
- **THEN** se abre el modal con los datos del gasto precargados y, al guardar cambios válidos, la aplicación llama a `PUT /api/expenses/{id}`, muestra confirmación y recarga el listado y los totales

#### Scenario: Eliminación de gasto
- **WHEN** el monitor pulsa `Eliminar` en un gasto y confirma
- **THEN** la aplicación llama a `DELETE /api/expenses/{id}`, muestra confirmación y recarga el listado y los totales

#### Scenario: Validación y errores de la API en gastos
- **WHEN** el monitor envía datos inválidos o la API responde un error
- **THEN** la aplicación muestra el mensaje de error sin cerrar el modal ni dejar el listado inconsistente
