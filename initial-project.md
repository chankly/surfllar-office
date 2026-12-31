# Contexto del proyecto
	Servicio WebApi que ofrecerá diferentes EndPoints para posteriormente ser consumidos por una aplicación frontend (Mobile o aplicación blazor webassembly)

# Objetivo
	La aplicación será orientada a una escuela de surf para llevar la gestión de los monitores que dan las clases y gestionan la escuela, también para poder llevar la gestión de las clases programadas y que realizan los alumnos, también se podrá gestionar los alumnos. La aplicación requerirá seguridad para el acceso, ya que solo podrán acceder los monitores.
	

# Entidades
## Monitor
### Descripción
	Representa los datos de un monitor que da las clases.
### Campos
	- Id
	- Nombre (Requerido)
	- Email (Requerido)
	- Password (Requerido)
	- Foto
	- Teléfono
	- Fecha de alta (Asignado por el sistema)
	- Monitor que dio de alta al monitor (Asignado por el sistema)
	- Fecha de eliminación (Asignado por el sistema)
	- Monitor que eliminó al monitor (Asignado por el sistema)

## Alumnos
### Descripción
	Representa los datos de un alumno
### Campos
	- Id
	- Nombre (Requerido)
	- Apellidos
	- Foto
	- Email (Requerido)
	- Fecha de nacimiento (Requerido)
	- Teléfono
	- Fecha de alta (Asignado por el sistema)
	- Clases (Lista de objetos clases asociados al alumno)

## Clases
### Descripción
	Representa los datos de una clase
###Campos
	- Id
	- Fecha y Hora (Fecha y hora en la que se realizará la clase, requerido)
	- Playa (requerido)
	- Monitor que realiza la clase (Requerido)
	- Fecha de insercción (Asignado por el sistema)
	- Monitor que dio de alta la clase (Asignado por el sistema)
	- Fecha de eliminación (Asignado por el sistema)
	- Monitor que eliminó la clase (Asignado por el sistema)
	- Lista Alumnos
	
## ClaseAlumno
### Descripción
	Representa la relación alumno clase
### Campos
	- Id
	- ClaseId
	- AlumnoId
	- Status (Reservada, Realizada y pagada, Realizada y pendiente de pago, Pagada y pendiente de realizar, Cancelada)
	- Comentario
	- Adjuntos (Serán vídeos y/o fotos)



# Casos de uso
	# Alta de alumno
		- No se pude dar de alta un alumno cuyo email ya exista en el sistema.
	
	# Listado alumnos
		- Se podrá filtrar por email.
		- Se podrá filtrar por nombre.
		
	# Alta de clase
		- No puede haber dos clases con la misma fecha/Hora y mismo monitor.
		- Solo podrá asociarse un monitor que no esté marcado como eliminado.
	
	# Listado clases
		- Se podrá filtrar por un rango de dias. (Se devolverán todas las clases de ese día, independientemente de la hora)
		- Se podrá filtrar por playa.
		- Se podrá filtrar por monitor asignado.
		- Por defecto solo se devolverán clases que no estén eliminadas.
		- Se podrá indicar si se quiere también devolver las eliminadas.		
		
	# Eliminar una clase
		- Solo se pueden marcar como eliminadas las que no tengan ningun alumno asociado.
	
	# Alta de monitor
		- No se pude dar de alta un monitor cuyo email ya exista en el sistema.
		
	# Listado monitores
		- Se podrá filtrar por email.
		- Se podrá filtrar por nombre.
	
	# Eliminar de monitor
		- No se podrá marcar un monitor como borrado si tiene alguna clase asignada y la FechaHora + 3 horas no es inferior al momento justo de realizar el borrado.