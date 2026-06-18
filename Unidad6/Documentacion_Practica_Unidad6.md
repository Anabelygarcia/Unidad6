# Practica Unidad 6: Agenda con archivos binarios

## Objetivo

Desarrollar una aplicacion Windows Forms sencilla que use archivos binarios para guardar y leer contactos, validando excepciones comunes durante el proceso.

## Problema resuelto

La aplicacion registra contactos con nombre, telefono y correo. Despues permite guardar los registros en un archivo binario llamado `contactos.dat` y recuperarlos desde el mismo archivo.

## Controles principales

- `txtNombre`: captura el nombre del contacto.
- `txtTelefono`: captura el telefono.
- `txtCorreo`: captura el correo.
- `btnAgregar`: agrega el contacto a la lista.
- `btnGuardar`: guarda la lista en un archivo binario.
- `btnLeer`: lee los contactos guardados.
- `btnLimpiar`: limpia la pantalla.
- `dgvContactos`: muestra los contactos registrados.
- `txtMensajes`: muestra mensajes de la practica y errores controlados.

## Excepciones validadas

- `ArgumentException`: datos invalidos, por ejemplo nombre vacio, telefono vacio o correo incorrecto.
- `InvalidOperationException`: intento de guardar sin contactos.
- `FileNotFoundException`: intento de leer un archivo que todavia no existe.
- `UnauthorizedAccessException`: falta de permisos para guardar.
- `IOException`: errores generales al leer o escribir el archivo.
- `EndOfStreamException`: archivo binario incompleto o danado.

## Conclusion

Los archivos binarios permiten guardar informacion en un formato compacto. En esta practica se observa que es importante escribir y leer los datos en el mismo orden, porque el programa recupera cada campo segun la secuencia usada al guardar.
