# Design: Rediseño visual tipo panel AdminLTE

## Context

Ver `proposal.md`. El frontend es Blazor WASM con Tailwind CSS v4 (`Styles/app.css` solo importa `tailwindcss` y `@source`). Toda la UI son clases utilitarias en componentes `.razor`, con paleta `slate`/`sky` y sin configuración extra. La API devuelve `totalCount` en todos los listados paginados (`PagedResponse<T>`). `MainLayout` tiene sidebar blanca con marca y cierre de sesión; no hay topbar en escritorio ni footer.

## Goals / Non-Goals

**Goals:**

- Reproducir la estructura y estética de AdminLTE (topbar, sidebar oscura, tarjetas con cabecera, small-box, badges y efectos) con acento índigo moderno y solo clases nativas de Tailwind.
- Añadir tarjetas de totales en los tres listados usando datos ya disponibles.

**Non-Goals:**

- Modo oscuro, cambio de tema o nuevas dependencias npm.
- Cambiar lógica, flujos, textos funcionales o endpoints.
- Añadir métricas que requieran llamadas adicionales a la API.

## Decisions

1. **Layout AdminLTE**: topbar fija (`h-14`/`h-16`) con bloque de marca a la izquierda (ancho `w-64` en escritorio, fondo `bg-slate-900` a juego con la sidebar), botón hamburguesa, migas de pan calculadas desde la ruta actual y a la derecha el email del monitor y botón de cierre de sesión. Debajo, sidebar `bg-slate-800`/`slate-900` fija en `lg:` y deslizante con overlay en móvil. Contenido con `bg-slate-100` y contenedor `mx-auto max-w-7xl px-4 sm:px-6 lg:px-8`, más footer `© Surfllar School`.
   - Alternativa descartada: mantener sidebar con marca propia; el usuario pidió estructura AdminLTE completa.
2. **Acento índigo** (`indigo-600`/`indigo-700`, `indigo-50` para fondos suaves) y colores semánticos suaves para estados: reservas (`Reserved` slate/indigo, `CompletedAndPaid` emerald, `CompletedPayment` amber, `PaidPendingCompletion` violet, `Cancelled` rose), clases (`Programada` emerald, `Eliminada` rose) y niveles (`Basic` slate, `Intermediate` sky, `Advanced` indigo).
3. **Tarjetas**: `rounded-xl border border-slate-200 bg-white shadow-md transition-all duration-200 hover:shadow-lg`; cabecera con `border-b border-slate-100 px-5 py-4` y título + subtítulo; tarjetas de datos con borde superior de color (`border-t-4 border-t-indigo-500`).
4. **Small-box de totales**: componente reutilizable `Components/StatCard.razor` con propiedades `Label`, `Value`, `Icon` (RenderFragment opcional o nombre predefinido) y clases de color; fondo `bg-gradient-to-br`, icono en círculo `bg-white/20`, número grande y hover de elevación. En Clases muestra `_totalCount` con etiqueta «Clases»; Alumnos `_totalCount`; Monitores `_totalCount`. Se conecta con `totalCount` tras cargar; mientras carga muestra 0 o el valor previo.
   - Alternativa descartada: duplicar el marcado en las tres páginas; un componente pequeño evita divergencias.
5. **Tipografía Source Sans 3** desde Google Fonts con `<link>` en `index.html` y `--font-sans` en `@theme` de `Styles/app.css`.
6. **Iconos SVG inline** Heroicons, añadiendo iconos a botones principales (`+`), small-box (calendario, usuarios, escudo) y alerts.
7. **Sin cambios de lógica**: se conservan todos los métodos y flujos; solo se ajusta el marcado y los estilos, incluida la nueva tarjeta de totales leyendo `_totalCount`.

## Risks / Trade-offs

- [Dependencia de red para Source Sans 3] → Si falla Google Fonts, el navegador usa la pila del sistema (`display=swap`).
- [Regresiones visuales en pantallas con mucho marcado (ClassDetail, StudentDetail)] → Se revisa cada página y se mantienen intactos todos los eventos y bindings existentes.
- [Clases dinámicas en C#] → Mantener las clases Tailwind como literales completos para que `@source` las detecte.
