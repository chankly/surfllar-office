# Proposal: Modal de búsqueda para añadir alumnos a una clase

## Why

En el detalle de una clase, añadir un alumno obliga a desplegar un listado con todos los alumnos cargados previamente y buscar a mano entre ellos, lo que no escala bien con muchos alumnos y obliga a cargar hasta 100 registros al abrir la página. Un modal con buscador filtrable y paginado permite encontrar y añadir alumnos de forma directa sin salir del detalle de la clase.

## What Changes

- Se elimina el desplegable de alumnos de la cabecera de «Alumnos de la clase» en el detalle de la clase; queda solo el botón `Añadir alumno`.
- Pulsar `Añadir alumno` abre un modal con el buscador de alumnos: filtros de Nombre, Email y Nivel, resultados paginados (20 por página) y un botón por alumno para agregarlo a la clase.
- Los alumnos ya reservados en la clase aparecen en el resultado con el botón deshabilitado y el texto `Ya añadido`.
- Al añadir un alumno, el modal permanece abierto, recarga la página de resultados actual y actualiza la lista de reservas de la clase.
- Se amplía la spec viva `web` con el comportamiento del selector de alumnos en el detalle de clase.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `web`: nueva interacción de búsqueda y selección de alumnos en el detalle de una clase mediante modal (filtros, paginación, estado `Ya añadido` y permanencia del modal tras añadir).

## Impact

- `src/HSoft.SurfllarSchool.Web`: `Pages/ClassDetail.razor` y, si se necesita más ancho, el parámetro opcional de tamaño de `Components/Modal.razor`. El resto de la web no cambia.
- Se reutilizan `GET /api/students?email=&name=&level=&page=&pageSize=` y `POST /api/classes/{classId}/enrollments`; sin cambios en Domain, Application, Persistence ni Api.
- Sin nuevas dependencias.
