# Spec Delta

## MODIFIED Requirements

### Requirement: Diseño adaptativo y navegación
La aplicación DEBE (MUST) usar Tailwind CSS y ofrecer un layout de panel de administración con barra superior fija (marca, menú, migas de pan y usuario/cierre de sesión), sidebar oscura a la izquierda fija en escritorio y deslizante con overlay en móvil, con acceso a Clases, Alumnos y Monitores resaltando la sección activa, fondo gris claro para el contenido y footer.

#### Scenario: Navegación en escritorio
- **WHEN** el monitor usa la aplicación en pantalla de escritorio
- **THEN** ve la barra superior con marca, migas de pan y cierre de sesión, y la sidebar oscura con Clases, Alumnos y Monitores bajo ella, y puede cambiar de sección

#### Scenario: Navegación en móvil
- **WHEN** el monitor usa la aplicación en pantalla pequeña
- **THEN** ve la barra superior con botón de menú que abre la sidebar deslizante con overlay y se cierra al elegir una sección

#### Scenario: Sección activa resaltada
- **WHEN** el monitor está en una sección como Clases, Alumnos o Monitores
- **THEN** el elemento correspondiente de la sidebar se resalta con fondo índigo y barra lateral de acento

#### Scenario: Migas de pan
- **WHEN** el monitor está en un listado o en un detalle
- **THEN** la barra superior muestra la ruta actual con el nombre de la sección y, en detalle, la sección padre

## ADDED Requirements

### Requirement: Sistema de diseño tipo panel de administración
La interfaz DEBE (MUST) usar un estilo de panel de administración con acento índigo, sidebar gris oscura, tipografía Source Sans 3, tarjetas `rounded-xl` con cabecera separada, sombras, transiciones de 200 ms, iconos minimalistas, badges de estado de colores y botones con color y hover.

#### Scenario: Tarjetas y efectos
- **WHEN** el monitor pasa el puntero sobre una tarjeta, botón o fila de tabla interactiva
- **THEN** el estilo cambia con transición de 200 ms, elevando la sombra o cambiando el fondo del elemento

#### Scenario: Tarjetas de totales en listados
- **WHEN** el monitor abre los listados de Clases, Alumnos o Monitores
- **THEN** ve una tarjeta de resumen tipo small-box con el total actual (total de clases del filtro, total de alumnos o total de monitores), su icono y fondo degradado de color

#### Scenario: Botones, formularios y badges
- **WHEN** se muestran botones principales, campos de formulario o estados de reserva, clase o nivel
- **THEN** los botones principales usan el color de acento con hover, los campos muestran anillo de foco índigo y los estados se muestran con badges de colores suaves

#### Scenario: Login y estados de carga
- **WHEN** el monitor abre la pantalla de login o una pantalla está cargando
- **THEN** el login muestra una tarjeta centrada sobre fondo degradado índigo y la carga muestra un spinner con el color de acento

#### Scenario: Sin cambios de funcionalidad
- **WHEN** el monitor usa la aplicación rediseñada
- **THEN** todas las operaciones y flujos existentes (filtros, modales, reservas, adjuntos, fotos) se comportan igual que antes del rediseño
