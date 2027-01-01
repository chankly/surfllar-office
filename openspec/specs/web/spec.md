# Web Specification

## Purpose
Aplicación frontend Blazor WebAssembly para que los monitores autenticados gestionen clases, alumnos, monitores, reservas y adjuntos de la escuela de surf con un diseño adaptativo basado en Tailwind CSS.

## Requirements

### Requirement: Acceso autenticado de monitores
La aplicación web DEBE (MUST) exigir autenticación antes de mostrar cualquier sección, redirigir a `/login` a los usuarios sin sesión y usar `POST /identity/login` y `POST /identity/refresh` de Identity API Endpoints. Los tokens DEBEN persistirse en `localStorage` y adjuntarse como `Authorization: Bearer` en cada petición a la API.

#### Scenario: Acceso sin sesión
- **WHEN** un usuario sin sesión abre una ruta privada como `/classes`, `/students` o `/monitors`
- **THEN** la aplicación lo redirige a `/login` guardando la URL de retorno

#### Scenario: Login correcto
- **WHEN** el monitor introduce credenciales válidas en `/login`
- **THEN** la aplicación guarda access y refresh token en `localStorage` y navega a la URL de retorno o a `/classes`

#### Scenario: Login inválido
- **WHEN** el monitor introduce credenciales incorrectas
- **THEN** la aplicación muestra el error sin crear sesión

#### Scenario: Renovación de token
- **WHEN** una petición autenticada responde `401` y existe refresh token válido
- **THEN** la aplicación renueva el token con `POST /identity/refresh`, reintenta la petición una vez y, si falla la renovación, limpia la sesión y redirige a `/login`

#### Scenario: Cierre de sesión
- **WHEN** el monitor pulsa cerrar sesión
- **THEN** la aplicación borra los tokens de `localStorage` y vuelve a `/login`

### Requirement: Diseño adaptativo y navegación
La aplicación DEBE (MUST) usar Tailwind CSS y ofrecer un layout adaptativo con barra lateral fija en escritorio y menú desplegable en móvil, con acceso a las secciones Clases, Alumnos y Monitores y un botón de cierre de sesión.

#### Scenario: Navegación en escritorio
- **WHEN** el monitor usa la aplicación en pantalla de escritorio
- **THEN** ve la barra lateral con las secciones Clases, Alumnos y Monitores y puede cambiar entre ellas

#### Scenario: Navegación en móvil
- **WHEN** el monitor usa la aplicación en pantalla pequeña
- **THEN** ve una cabecera con botón de menú que abre la navegación lateral y se cierra al elegir una sección

### Requirement: Gestión de clases en la web
La aplicación DEBE (MUST) permitir listar clases con filtros de fechas, spot, monitor e incluir eliminadas, paginar, crear clases, eliminarlas y abrir el detalle de una clase con sus reservas: añadir alumno, cambiar estado, editar comentario y gestionar adjuntos (subir, descargar y borrar).

#### Scenario: Listado y filtros de clases
- **WHEN** el monitor filtra clases por rango de fechas, spot o monitor
- **THEN** la aplicación consulta la API con esos filtros y muestra los resultados paginados

#### Scenario: Alta y baja de clase
- **WHEN** el monitor crea una clase válida o confirma la eliminación de una clase sin reservas
- **THEN** la aplicación llama al endpoint correspondiente, muestra el resultado y recarga el listado

#### Scenario: Detalle de clase y reservas
- **WHEN** el monitor abre el detalle de una clase
- **THEN** ve los datos de la clase y la lista de reservas con alumno, estado, comentario y adjuntos, pudiendo añadir alumnos, cambiar estado, guardar comentario y subir, descargar o eliminar adjuntos

#### Scenario: Error de la API en clases
- **WHEN** la API responde un error como `409` al crear una clase duplicada o borrar una clase con reservas
- **THEN** la aplicación muestra el mensaje de error devuelto sin dejar el estado inconsistente

### Requirement: Gestión de alumnos en la web
La aplicación DEBE (MUST) permitir listar alumnos con filtros por nombre y email, paginar, crear alumnos mediante el modal de alta y abrir la ficha de cada alumno con el botón `Ver`.

#### Scenario: Alta de alumno
- **WHEN** el monitor guarda un alumno nuevo con datos válidos en el modal de alta
- **THEN** la aplicación llama a la API, muestra confirmación y recarga el listado

#### Scenario: Filtros de alumnos
- **WHEN** el monitor filtra por nombre o email
- **THEN** la aplicación muestra los alumnos paginados que coinciden

#### Scenario: Abrir ficha del alumno
- **WHEN** el monitor pulsa `Ver` en un alumno del listado
- **THEN** la aplicación navega a `/students/{id}` y muestra la ficha del alumno

#### Scenario: Error de validación en alta de alumno
- **WHEN** la API responde `400` o `409` al crear un alumno
- **THEN** la aplicación muestra el mensaje de error en el formulario

### Requirement: Ficha del alumno con edición y foto
La ficha DEBE (MUST) mostrar los datos principales con etiquetas a la izquierda y la imagen a la derecha, con un único botón `Modificar`. Al pulsarlo los datos pasan a cajas de texto con `Guardar cambios` y `Cancelar`, y bajo la imagen aparece `Cambiar foto`.

#### Scenario: Modo vista
- **WHEN** el monitor abre la ficha de un alumno
- **THEN** ve nombre, apellidos, email, fecha de nacimiento y teléfono como etiquetas y solo el botón `Modificar`

#### Scenario: Editar datos
- **WHEN** el monitor pulsa `Modificar`, cambia datos y guarda
- **THEN** la aplicación llama a `PUT /api/students/{id}`, actualiza la ficha y vuelve al modo vista

#### Scenario: Cancelar edición
- **WHEN** el monitor pulsa `Cancelar` en modo edición
- **THEN** la aplicación descarta los cambios y vuelve al modo vista con los datos originales

#### Scenario: Cambiar o quitar foto
- **WHEN** el monitor en modo edición usa `Cambiar foto` o `Quitar foto`
- **THEN** la aplicación llama al endpoint de foto del alumno y actualiza la imagen mostrada

### Requirement: Historial de clases del alumno en la web
La ficha DEBE (MUST) mostrar debajo las clases del alumno como elementos desplegables con fecha, spot y estado, alternando fondo azul claro y blanco. Al desplegar deben verse comentario y adjuntos; en modo edición DEBE poder guardarse el comentario y subirse adjuntos, además de descargarlos. Se DEBEN mostrar todas las reservas en cualquier estado, ordenadas por fecha descendente.

#### Scenario: Desplegar una clase
- **WHEN** el monitor pulsa la flecha de una clase del historial
- **THEN** se muestran su comentario y la lista de adjuntos con opción de descarga

#### Scenario: Alternancia de colores
- **WHEN** la ficha muestra varias clases en el historial
- **THEN** la primera tiene fondo azul claro, la siguiente blanco y así sucesivamente

#### Scenario: Editar comentario y subir adjunto en modo edición
- **WHEN** el monitor está modificando el alumno y guarda un comentario o sube un adjunto en una clase
- **THEN** la aplicación llama a la API, actualiza el historial y muestra confirmación

#### Scenario: Clase sin comentario o sin adjuntos
- **WHEN** una clase no tiene comentario o adjuntos
- **THEN** se muestra `Sin comentario.` o `Sin adjuntos.` respectivamente

#### Scenario: Descargar adjunto desde el historial
- **WHEN** el monitor pulsa `Descargar` en un adjunto de una clase
- **THEN** la aplicación descarga el archivo autenticado con su nombre original

#### Scenario: Alumno sin clases
- **WHEN** el alumno no tiene reservas
- **THEN** la ficha muestra un mensaje indicando que no tiene clases registradas

### Requirement: Gestión de monitores en la web
La aplicación DEBE (MUST) permitir listar monitores con filtros por nombre y email, paginar, crear monitores, eliminarlos y subir, reemplazar o eliminar su foto mediante los endpoints de foto de monitor.

#### Scenario: Listado de monitores
- **WHEN** el monitor abre la sección Monitores
- **THEN** la aplicación muestra los monitores paginados con su foto, nombre, email, teléfono y fecha de alta

#### Scenario: Alta de monitor
- **WHEN** el monitor guarda un nuevo monitor con nombre, email y contraseña válidos
- **THEN** la aplicación llama a la API, muestra confirmación y recarga el listado

#### Scenario: Baja de monitor
- **WHEN** el monitor confirma la eliminación de un monitor
- **THEN** la aplicación llama a la API y muestra el error si el borrado queda bloqueado por clases próximas

#### Scenario: Foto de monitor
- **WHEN** el monitor sube o elimina la foto de un monitor desde el diálogo de foto
- **THEN** la aplicación llama al endpoint de foto correspondiente y actualiza la miniatura mostrada

### Requirement: Visualización de archivos autenticados
La aplicación DEBE (MUST) descargar las fotos y los adjuntos con `HttpClient` autenticado en lugar de usar URLs directas sin token, mostrando las fotos como imágenes embebidas y descargando los adjuntos como archivo.

#### Scenario: Mostrar foto protegida
- **WHEN** una página muestra la foto de un alumno o monitor
- **THEN** la aplicación descarga la imagen con la cabecera `Authorization` y la muestra en la interfaz

#### Scenario: Descargar adjunto
- **WHEN** el monitor pulsa descargar en un adjunto de una reserva
- **THEN** la aplicación descarga el archivo autenticado y lanza la descarga con su nombre original
