# Tasks

## 1. Base visual y layout AdminLTE

- [x] 1.1 Cargar Source Sans 3 en `wwwroot/index.html` (con `display=swap`), declarar `--font-sans` en `@theme` de `Styles/app.css` y actualizar fondo, spinner y `blazor-error-ui` de `index.html`; verificar con `dotnet build src\HSoft.SurfllarSchool.Web\HSoft.SurfllarSchool.Web.csproj` que el CSS se genera
- [x] 1.2 Actualizar `EmptyLayout.razor` y el estado de carga de `App.razor` al nuevo fondo y acento índigo; verificar que compila
- [x] 1.3 Rediseñar `Layout/MainLayout.razor` con estructura AdminLTE completa: topbar con marca, hamburguesa, migas de pan y usuario/cierre de sesión; sidebar oscura con sección activa resaltada en índigo; sidebar deslizante con overlay en móvil; contenedor de contenido `max-w-7xl` y footer; verificar compilación y navegación en escritorio y móvil
- [x] 1.4 Crear `Components/StatCard.razor` (small-box con etiqueta, valor, icono y fondo degradado de color) y verificar que compila

## 2. Componentes compartidos

- [x] 2.1 Rediseñar `Alert.razor` (con icono), `Modal.razor` (cabecera separada y fondo oscuro con blur), `Pagination.razor` (botones con estilo AdminLTE), `PhotoAvatar.razor` y `PhotoDialog.razor` con acento índigo, sombras y transiciones; verificar que compilan y conservan su comportamiento

## 3. Pantallas

- [x] 3.1 Rediseñar `Pages/Login.razor` con fondo degradado índigo, tarjeta centrada con sombra marcada, logo y botón principal índigo; verificar que el login se comporta igual
- [x] 3.2 Rediseñar `Pages/Classes.razor`, `Pages/Students.razor` y `Pages/Monitors.razor`: tarjeta de totales con `StatCard` conectada a `_totalCount`, tarjetas con cabecera para filtros y tabla, iconos en botones principales, inputs con foco índigo, filas con hover y badges de estado/estilo AdminLTE; verificar que filtros, paginación, modales y acciones existentes siguen funcionando
- [x] 3.3 Rediseñar `Pages/NotFound.razor` con la nueva estética (tarjeta centrada y botón índigo); verificar que compila
- [x] 3.4 Rediseñar `Pages/ClassDetail.razor` con tarjetas con cabecera, datos con borde de color, small-box con el total de alumnos reservados si aplica, collapses con estilo AdminLTE y badges de estado de colores, manteniendo el modal de búsqueda, comentarios, adjuntos y cambio de estado; verificar compilación y flujos existentes
- [x] 3.5 Rediseñar `Pages/StudentDetail.razor` con tarjetas con cabecera, datos con borde de color, foto y collapses del historial con badges de estado, manteniendo edición, foto, comentario y adjuntos; verificar compilación y flujos existentes

## 4. Documentación e integración

- [x] 4.1 Actualizar en `docs/architecture.md` la sección de aplicación web con el nuevo diseño tipo panel AdminLTE (topbar, sidebar oscura, small-box, tipografía y paleta); verificar que el texto coincide con lo implementado
- [x] 4.2 Ejecutar `dotnet build HSoft.SurfllarSchool.slnx` y `openspec validate adminlte-ui --strict` y verificar que terminan sin errores
- [ ] 4.3 Con la API levantada, revisar todas las pantallas en escritorio y móvil y verificar que no hay regresiones funcionales ni visuales

## Workflow follow-up

- Archivar el cambio cuando la implementación esté revisada y mergeada, actualizando la spec viva `web`.
