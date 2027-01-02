# Spec Delta

## MODIFIED Requirements

### Requirement: Gestión de alumnos en la web
La aplicación DEBE (MUST) permitir listar alumnos con filtros por nombre, email y nivel, mostrar la columna `Nivel` con etiquetas en español (Básico, Intermedio, Avanzado), paginar, crear alumnos mediante el modal de alta con un desplegable `Nivel` y abrir la ficha de cada alumno con el botón `Ver`.

#### Scenario: Alta de alumno
- **WHEN** el monitor guarda un alumno nuevo con datos válidos y un nivel seleccionado en el modal de alta
- **THEN** la aplicación llama a la API, muestra confirmación y recarga el listado

#### Scenario: Nivel en el alta de alumno
- **WHEN** el monitor abre el modal de alta de alumno
- **THEN** ve un desplegable `Nivel` con Básico, Intermedio y Avanzado y Básico preseleccionado, y lo envía a la API al guardar

#### Scenario: Filtros de alumnos
- **WHEN** el monitor filtra por nombre o email
- **THEN** la aplicación muestra los alumnos paginados que coinciden

#### Scenario: Columna y filtro de nivel
- **WHEN** el monitor consulta el listado o selecciona un nivel en el desplegable `Nivel` de los filtros
- **THEN** la aplicación muestra la columna `Nivel` con la etiqueta del nivel de cada alumno y, al filtrar, consulta la API con `level` y muestra solo los alumnos de ese nivel

#### Scenario: Filtro de nivel vacío
- **WHEN** el monitor deja el desplegable `Nivel` en `Todos` y filtra
- **THEN** la aplicación consulta la API sin el parámetro `level` y muestra alumnos de todos los niveles

#### Scenario: Abrir ficha del alumno
- **WHEN** el monitor pulsa `Ver` en un alumno del listado
- **THEN** la aplicación navega a `/students/{id}` y muestra la ficha del alumno

#### Scenario: Error de validación en alta de alumno
- **WHEN** la API responde `400` o `409` al crear un alumno
- **THEN** la aplicación muestra el mensaje de error en el formulario

### Requirement: Ficha del alumno con edición y foto
La ficha DEBE (MUST) mostrar los datos principales con etiquetas a la izquierda y la imagen a la derecha, con un único botón `Modificar`. Al pulsarlo los datos pasan a cajas de texto y el nivel a un desplegable con `Guardar cambios` y `Cancelar`, y bajo la imagen aparece `Cambiar foto`.

#### Scenario: Modo vista
- **WHEN** el monitor abre la ficha de un alumno
- **THEN** ve nombre, apellidos, email, fecha de nacimiento, teléfono y nivel (Básico, Intermedio o Avanzado) como etiquetas y solo el botón `Modificar`

#### Scenario: Editar datos
- **WHEN** el monitor pulsa `Modificar`, cambia datos y guarda
- **THEN** la aplicación llama a `PUT /api/students/{id}`, actualiza la ficha y vuelve al modo vista

#### Scenario: Editar nivel
- **WHEN** el monitor pulsa `Modificar`, elige otro nivel en el desplegable `Nivel` y guarda
- **THEN** la aplicación envía el nuevo `level` en `PUT /api/students/{id}` y la ficha vuelve al modo vista mostrando la nueva etiqueta de nivel

#### Scenario: Cancelar edición
- **WHEN** el monitor pulsa `Cancelar` en modo edición
- **THEN** la aplicación descarta los cambios y vuelve al modo vista con los datos originales, incluido el nivel original

#### Scenario: Cambiar o quitar foto
- **WHEN** el monitor en modo edición usa `Cambiar foto` o `Quitar foto`
- **THEN** la aplicación llama al endpoint de foto del alumno y actualiza la imagen mostrada
