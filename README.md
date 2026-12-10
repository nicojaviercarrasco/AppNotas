Nicolas Alejandro Carasco Javier
Matricula. 2023-1897 
Universidad Central Del Este L UCE.
Aplicación de Windows Forms en C# que permite a un docente calcular el promedio de cada estudiante a partir de tres notas y llevar el resumen del curso. Se desarrolla en un solo formulario (`frmNotas`) y usa `ErrorProvider` para validar los campos y `MessageBox` para mostrar mensajes de alerta.

## Datos de entrada
- **Matrícula** (`txtMatricula`): no puede estar vacía.
- **Nombre** (`txtNombre`): no puede estar vacío ni contener números o símbolos.
- **Nota 1** (`txtNota1`): número entre 0 y 100.
- **Nota 2** (`txtNota2`): número entre 0 y 100.
- **Nota 3** (`txtNota3`): número entre 0 y 100.

## Proceso
1. Al presionar **Registrar** se validan los campos con `ErrorProvider`. Si hay algún error se muestra un mensaje de tipo **Error**: "Hay campos inválidos".
2. Se calcula el promedio: `promedio = (nota1 + nota2 + nota3) / 3`.
3. Se determina el estado: **Aprobado** si el promedio es 70 o más, **Reprobado** si es menor de 70.
4. Se actualizan los contadores y acumuladores: estudiantes, aprobados, reprobados, suma de promedios y promedio mayor.
5. Se desactiva el botón Registrar. Si el promedio es menor de 70 se muestra un mensaje de tipo **Warning**.
6. **Nuevo** limpia los campos y activa Registrar, sin borrar los contadores.
7. **Resumen** calcula el promedio del curso: `suma de promedios / estudiantes`. Si no hay estudiantes registrados se muestra un mensaje de tipo **Warning**.
8. **Salir** pregunta con un mensaje de tipo **Question (Sí/No)** si se desea cerrar la aplicación.

## Salida
- En etiquetas del formulario: **Promedio** y **Estado** del estudiante registrado.
- En etiquetas del formulario: **Aprobados**, **Reprobados**, **Promedio del curso** y **Mayor**.
- En un mensaje de tipo **Information**: el resumen del curso.

**Caso de prueba:** Ana Gómez (2026-001: 90, 85, 95), Luis Peña (2026-002: 60, 70, 65) y Carla Díaz (2026-003: 75, 80, 70).
**Resultado:** 2 aprobados, 1 reprobado, promedio 76.67, mayor 90.00.

