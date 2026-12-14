# Agenda Telefónica en C# — Práctica Experimental 01
# Estudiante: William Gynmar Crespo Farias

Aplicación de consola desarrollada en **C#** para la asignatura **Estructura de Datos (UEA-L-UFB-032)** de la Universidad Estatal Amazónica. Permite gestionar una agenda telefónica aplicando tipos primitivos, vectores, matrices, estructuras (`struct`) y Programación Orientada a Objetos (POO).

## Funcionalidades
- **Registrar contacto:** Nombre, teléfono, correo, categoría (`F` Familia, `T` Trabajo, `O` Otro), edad y condición de favorito (`S`/`N`).
- **Visualizar todos los contactos:** Lista completa de registros almacenados.
- **Consultar por categoría:** Filtra y muestra los contactos según su categoría.
- **Reporte de resumen (Matriz):** Muestra una tabla bidimensional (`3x2`) con la cantidad de contactos por categoría y condición de favorito, más el total y porcentaje de favoritos.
- **Validaciones y control de errores:** Control de excepciones con `try-catch`, `int.TryParse` y validación de formatos de entrada.

## Estructuras de datos utilizadas
- **`struct Contacto`**: Agrupa los datos base de cada contacto (`string`, `char`, `int`, `bool`).
- **Vector (`Contacto[]`)**: Almacena hasta 50 contactos en memoria.
- **Matriz (`int[3, 2]`)**: Contabiliza contactos por categoría (filas) y favorito (columnas).
- **POO**: Clases `AgendaManager` (lógica y encapsulamiento) y `Program` (interfaz de consola y validaciones).

## Requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) instalado.
