# Design: Precio de las clases e ingresos

## Context

Ver `proposal.md`. `SurfClass` no tiene precio y no existe edición de clases; `ClassResponse` se usa tanto en `GET /api/classes` como en `GET /api/classes/{id}`. `IEnrollmentRepository.GetByClassAsync(surfClassId)` devuelve las reservas de una clase con sus estados. El proyecto persiste enums como entero, decimales aún no se usan en el dominio y las migraciones se aplican al arrancar. La web usa DTOs con `decimal` para importes y formateo local `es-ES`.

## Goals / Non-Goals

**Goals:**

- Guardar un precio obligatorio por clase, editable desde el detalle, y exponer `income` en el detalle de la clase.
- Mantener el cambio acotado: sin agregación de ingresos en listados ni interfaz de beneficios.

**Non-Goals:**

- Mostrar ingresos en la interfaz o crear un panel de beneficios.
- Editar otras propiedades de la clase (fecha, spot, monitor) ni cambiar el precio de clases eliminadas.
- Multi-moneda o impuestos.

## Decisions

1. **`decimal Price` en `SurfClass`** con invariante `>= 0` y hasta 2 decimales, columna `decimal(18,2)` NOT NULL con `defaultValue: 0` en la migración para las clases existentes. Se valida en el dominio (`UpdatePrice`/`Create` lanzan `ArgumentOutOfRangeException` si es negativo o tiene más de 2 decimales) y en los validadores FluentValidation de petición.
2. **Actualización dedicada `PUT /api/classes/{id}/price`** con cuerpo `{ price }` y respuesta `204`, `400` o `404` (clase inexistente o eliminada), mediante nuevo `UpdateClassPriceCommand` + handler con `GetByIdAsync` y `UpdatePrice`. Se elige frente a un `PUT /api/classes/{id}` genérico porque el alcance solo permite editar el precio y evita abrir la edición de fecha/spot/monitor, hoy fuera de alcance.
3. **`Income` solo en el detalle**: se crea `ClassDetailResponse` con los mismos campos que `ClassResponse` más `Income`; `ClassResponse` (usado en listado y alta) gana `Price` pero no `Income`, evitando cargar reservas de todas las clases del listado. `GetClassQueryHandler` inyecta `IEnrollmentRepository`, carga las reservas de la clase y cuenta las que están en `CompletedAndPaid` o `PaidPendingCompletion`.
4. **Ingresos como regla de dominio/aplicación**: el cálculo vive en el handler del detalle (`price × count`); no se persiste. Una futura funcionalidad de beneficios podrá reutilizar la regla o crear una consulta agregada.
5. **Web**: `Precio (€)` en el modal de alta con `InputNumber`/`input type="number"` (`min="0"`, `step="0.01"`, obligatorio, valor inicial 0), columna `Precio` en el listado formateada como moneda `es-ES` (EUR) y en el detalle de la clase el precio con botón de edición inline (campo numérico + `Guardar`/`Cancelar`), reutilizando `PUT /api/classes/{id}/price` y recargando la clase al guardar.
6. **Sin cambios en reservas**: cambiar el precio no altera reservas ni estados existentes; el ingreso se recalcula siempre con el precio actual.

## Risks / Trade-offs

- [Ingreso histórico variable] → El ingreso usa el precio actual de la clase; si se cambia el precio, el ingreso calculado cambia también para reservas antiguas. Es coherente con «precio de la clase» y no requiere histórico de precios.
- [Decimal en SQL Server] → Se fija `decimal(18,2)` para evitar truncamientos; los validadores rechazan más de 2 decimales en la entrada.
- [Formato local] → La API envía números decimales sin formato; la web formatea en `es-ES` con `€`, sin afectar a la lógica.
