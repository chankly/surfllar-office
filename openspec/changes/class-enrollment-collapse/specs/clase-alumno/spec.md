# Spec Delta

## MODIFIED Requirements

### Requirement: Listar reservas de una clase
El sistema DEBE (MUST) devolver las reservas de una clase indicada, incluyendo alumno (con su foto como URL `/api/students/{studentId}/photo` o `null`), estado, comentario y metadatos de adjuntos.

#### Scenario: Listado de reservas
- **WHEN** un monitor autenticado consulta las reservas de una clase existente
- **THEN** el sistema responde `200` con todas las reservas de la clase y sus datos

#### Scenario: Foto del alumno en las reservas
- **WHEN** un alumno de una reserva tiene foto
- **THEN** la reserva incluye `studentPhoto` con la URL `/api/students/{studentId}/photo`

#### Scenario: Alumno sin foto en las reservas
- **WHEN** un alumno de una reserva no tiene foto
- **THEN** la reserva incluye `studentPhoto` como `null`

#### Scenario: Clase inexistente
- **WHEN** un monitor autenticado consulta las reservas de una clase que no existe
- **THEN** el sistema responde `404`
