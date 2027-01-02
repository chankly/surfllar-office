# Spec Delta

## ADDED Requirements

### Requirement: Selector de alumnos en el detalle de clase
En el detalle de una clase, la cabecera de reservas DEBE (MUST) mostrar solo el botón `Añadir alumno`, sin desplegable de alumnos. Al pulsarlo DEBE abrirse un modal con buscador por nombre, email y nivel, resultados paginados y un botón `Añadir` por alumno; los alumnos ya reservados en la clase DEBEN mostrarse con el botón deshabilitado y el texto `Ya añadido`.

#### Scenario: Abrir el modal de alumnos
- **WHEN** el monitor pulsa `Añadir alumno` en el detalle de una clase
- **THEN** se abre un modal con los filtros Nombre, Email y Nivel y la primera página de resultados (20 alumnos) sin filtros aplicados

#### Scenario: Buscar alumnos con filtros
- **WHEN** el monitor rellena Nombre, Email o Nivel y pulsa `Buscar`
- **THEN** la aplicación consulta `GET /api/students` con esos filtros, vuelve a la página 1 y muestra los resultados paginados

#### Scenario: Limpiar filtros del buscador
- **WHEN** el monitor pulsa `Limpiar` en el buscador del modal
- **THEN** se vacían los filtros y se recarga la primera página de todos los alumnos

#### Scenario: Paginar resultados del modal
- **WHEN** el monitor cambia de página en los resultados del modal
- **THEN** la aplicación consulta esa página con los filtros activos y mantiene el modal abierto

#### Scenario: Alumno ya añadido a la clase
- **WHEN** un resultado del buscador corresponde a un alumno que ya tiene reserva en la clase
- **THEN** su botón aparece deshabilitado con el texto `Ya añadido` y no se puede añadir de nuevo

#### Scenario: Añadir alumno desde el modal
- **WHEN** el monitor pulsa `Añadir` en un alumno no reservado en la clase
- **THEN** la aplicación llama a `POST /api/classes/{classId}/enrollments`, mantiene el modal abierto, recarga la página de resultados actual marcando al alumno como `Ya añadido` y actualiza la lista de reservas de la clase

#### Scenario: Error al añadir alumno
- **WHEN** la API responde un error al añadir el alumno
- **THEN** el modal permanece abierto y muestra el mensaje de error

#### Scenario: Cerrar el modal
- **WHEN** el monitor cierra el modal
- **THEN** el modal se oculta y la lista de reservas de la clase refleja los alumnos añadidos
