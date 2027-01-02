# Proposal: Rediseño visual tipo panel AdminLTE

## Why

El diseño actual es plano (todo blanco, sin efectos ni jerarquía visual), lo que hace la gestión poco atractiva y difícil de recorrer. Un aspecto de panel de administración tipo AdminLTE, con barra superior, sidebar oscura, tarjetas con cabecera, tarjetas de totales y efectos de hover, mejora la orientación, la legibilidad y la percepción de calidad sin cambiar la funcionalidad.

## What Changes

- **Layout AdminLTE completo**: barra superior fija con marca, botón de menú, migas de pan y usuario/cierre de sesión; sidebar oscura a la izquierda (deslizante con overlay en móvil); contenido sobre fondo gris claro con footer.
- **Sistema visual**: paleta de acento índigo moderno, sidebar gris oscura, tipografía Source Sans 3 (Google Fonts), tarjetas `rounded-xl` con cabecera separada, sombras, bordes de color y transiciones de 200 ms; iconos SVG inline estilo Heroicons.
- **Tarjetas de totales (small-box)** en los listados de Clases, Alumnos y Monitores con el total del filtro actual (`totalCount` que ya devuelve la API), icono y fondo degradado de color.
- **Componentes y pantallas**: botones, inputs, tablas, badges de estado de colores, alerts, modales, paginación, login con fondo degradado y estados de carga renovados en todas las páginas y componentes compartidos, incluidos los collapses del detalle de clase.
- **Specs y docs**: delta de la capability `web` y actualización de `docs/architecture.md`.
- **Sin cambios de lógica ni de API**: solo marcado y estilos; la única novedad funcional es mostrar el total ya recibido en las tarjetas de resumen.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `web`: se actualiza «Diseño adaptativo y navegación» con la nueva estructura de topbar, sidebar oscura y footer, y se añade el requisito de sistema de diseño tipo panel de administración con small-box de totales.

## Impact

- `src/HSoft.SurfllarSchool.Web`: `Styles/app.css`, `wwwroot/index.html`, `App.razor`, `Layout/*`, `Components/*` y `Pages/*`.
- `docs/architecture.md`: sección de aplicación web con el nuevo diseño.
- Sin cambios en Domain, Application, Persistence ni Api. Sin dependencias npm nuevas; Source Sans 3 se carga por `<link>`.
