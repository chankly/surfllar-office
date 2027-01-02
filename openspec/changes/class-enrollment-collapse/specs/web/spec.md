# Spec Delta

## ADDED Requirements

### Requirement: Reservas de una clase en collapse
En el detalle de una clase, cada reserva DEBE (MUST) mostrarse como un collapse independiente, cerrado inicialmente. La cabecera DEBE mostrar la foto del alumno, su nombre y apellidos y el estado en texto con un badge de color. Al desplegarlo DEBEN verse la caja de texto del comentario con su botón `Guardar`, el botón `Subir adjunto` con la lista de adjuntos (descargar y eliminar) y el desplegable para cambiar el estado.

#### Scenario: Listado de reservas cerrado
- **WHEN** el monitor abre el detalle de una clase con alumnos reservados
- **THEN** cada reserva aparece como un collapse cerrado con la foto del alumno, su nombre completo y el estado en texto con badge de color

#### Scenario: Desplegar el collapse de un alumno
- **WHEN** el monitor pulsa la cabecera de una reserva
- **THEN** se despliega el contenido con la caja de texto del comentario y su botón `Guardar`, el botón `Subir adjunto` con la lista de adjuntos y el desplegable de estado, y la flecha rota indicando que está abierto

#### Scenario: Collapses independientes
- **WHEN** el monitor despliega una reserva y luego otra
- **THEN** ambas permanecen desplegadas a la vez y se pueden cerrar de forma independiente

#### Scenario: Cambiar el estado desde el desplegable
- **WHEN** el monitor cambia el estado en el desplegable de la reserva desplegada
- **THEN** la aplicación llama a la API, actualiza la reserva y la cabecera muestra el nuevo estado como texto con badge

#### Scenario: Editar comentario y gestionar adjuntos
- **WHEN** el monitor guarda un comentario o sube, descarga o elimina un adjunto en la reserva desplegada
- **THEN** la aplicación llama a la API, recarga las reservas y refleja el cambio dentro del collapse

#### Scenario: Alumno sin foto
- **WHEN** el alumno de una reserva no tiene foto
- **THEN** la cabecera del collapse muestra sus iniciales en lugar de la imagen
