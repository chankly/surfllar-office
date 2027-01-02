# Spec Delta

## MODIFIED Requirements

### Requirement: Gestión de clases en la web
La aplicación DEBE (MUST) permitir listar clases con filtros de fechas, spot, monitor e incluir eliminadas, mostrando su precio en la tabla, paginar, crear clases indicando un precio obligatorio, eliminarlas y abrir el detalle de una clase con sus reservas: añadir alumno, cambiar estado, editar comentario, gestionar adjuntos (subir, descargar y borrar) y ver y modificar el precio de la clase.

#### Scenario: Listado y filtros de clases
- **WHEN** el monitor filtra clases por rango de fechas, spot o monitor
- **THEN** la aplicación consulta la API con esos filtros y muestra los resultados paginados con la columna de precio

#### Scenario: Alta y baja de clase
- **WHEN** el monitor crea una clase válida con precio o confirma la eliminación de una clase sin reservas
- **THEN** la aplicación llama al endpoint correspondiente, muestra el resultado y recarga el listado

#### Scenario: Alta de clase con precio
- **WHEN** el monitor abre el modal de alta de clase
- **THEN** ve un campo numérico `Precio (€)` obligatorio, con mínimo 0 y hasta 2 decimales, y lo envía en `POST /api/classes`

#### Scenario: Detalle de clase y reservas
- **WHEN** el monitor abre el detalle de una clase
- **THEN** ve los datos de la clase, incluido su precio, y la lista de reservas con alumno, estado, comentario y adjuntos, pudiendo añadir alumnos, cambiar estado, guardar comentario y subir, descargar o eliminar adjuntos

#### Scenario: Modificar el precio en el detalle
- **WHEN** el monitor pulsa modificar el precio en el detalle de la clase, introduce un precio válido y guarda
- **THEN** la aplicación llama a `PUT /api/classes/{id}/price`, recarga el detalle y muestra el nuevo precio

#### Scenario: Precio inválido en el detalle
- **WHEN** el monitor introduce un precio negativo o con más de 2 decimales al modificar el detalle
- **THEN** la aplicación muestra el error sin actualizar el precio mostrado

#### Scenario: Error de la API en clases
- **WHEN** la API responde un error como `409` al crear una clase duplicada o borrar una clase con reservas
- **THEN** la aplicación muestra el mensaje de error devuelto sin dejar el estado inconsistente
