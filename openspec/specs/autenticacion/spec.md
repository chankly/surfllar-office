# Autenticación Specification

## Purpose
Controlar el acceso a la API de la escuela de surf mediante ASP.NET Core Identity API Endpoints, de modo que solo los monitores activos puedan usar el servicio y el primer monitor pueda arrancar el sistema de forma segura.

## Requirements

### Requirement: Acceso restringido con Identity API Endpoints
El sistema DEBE (MUST) autenticar mediante Identity API Endpoints y DEBE exigir un bearer token válido en todo endpoint de negocio. Un monitor eliminado no DEBE poder iniciar sesión y sus tokens existentes DEBEN ser rechazados.

#### Scenario: Petición sin token a un endpoint de negocio
- **WHEN** un cliente llama a un endpoint de negocio sin cabecera `Authorization`
- **THEN** el sistema responde `401`

#### Scenario: Inicio de sesión de monitor activo
- **WHEN** un monitor activo envía credenciales válidas a `POST /identity/login`
- **THEN** el sistema responde `200` con un access token y un refresh token de Identity

#### Scenario: Inicio de sesión de monitor eliminado
- **WHEN** un monitor marcado como eliminado envía credenciales válidas a `POST /identity/login`
- **THEN** el sistema rechaza el inicio de sesión y no emite tokens

#### Scenario: Uso de token de monitor eliminado
- **WHEN** un monitor eliminado usa un token emitido antes de su eliminación
- **THEN** el sistema responde `401`

### Requirement: Sin registro público
El sistema NO DEBE (MUST NOT) exponer registro público de usuarios. Los usuarios de Identity SOLO DEBEN crearse mediante el alta autenticada de monitor o mediante el seed del primer monitor.

#### Scenario: Intento de registro público
- **WHEN** un cliente envía `POST /identity/register`
- **THEN** el sistema no crea ningún usuario y responde `404` o `405`

### Requirement: Renovación de token
El sistema DEBE (MUST) permitir renovar el access token mediante `POST /identity/refresh` con un refresh token válido.

#### Scenario: Renovación válida
- **WHEN** un cliente envía un refresh token válido a `POST /identity/refresh`
- **THEN** el sistema responde `200` con un nuevo access token

### Requirement: Sin roles
Cualquier monitor autenticado y no eliminado DEBE (MUST) poder invocar todas las operaciones de negocio. El sistema NO DEBE (MUST NOT) restringir operaciones por rol en la v1.

#### Scenario: Monitor activo invoca cualquier operación
- **WHEN** un monitor activo autenticado invoca cualquier endpoint de negocio
- **THEN** el sistema autoriza la operación con independencia de su rol

### Requirement: Seed del primer monitor
Si no existe ningún monitor, al arrancar el sistema DEBE (MUST) crear el primer monitor y su usuario de Identity a partir de `Seed:FirstMonitor`. La operación DEBE ser idempotente y dejar `CreatedByMonitorId` vacío.

#### Scenario: Arranque sin monitores
- **WHEN** el sistema arranca sobre una base de datos sin monitores y con la configuración de seed presente
- **THEN** el sistema crea el usuario de Identity y el monitor con el mismo `Id` y `CreatedByMonitorId` nulo

#### Scenario: Arranque con monitores existentes
- **WHEN** el sistema arranca y ya existe al menos un monitor
- **THEN** el seed no crea ni modifica usuarios ni monitores
