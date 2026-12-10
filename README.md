# Integrantes: Farid Araujo, Mayeli Caballero Guido, Fabian Ramirez, Andrey Sanchez Delgado
También están en [G3_Integrantes.txt](G3_Integrantes.txt).
# CP2 - Students G3

Proyecto práctico de Programación Avanzada Web: un juego de escape rooms desarrollado con ASP.NET Core MVC y .NET 9.

## Cómo funciona

El jugador se registra o inicia sesión y empieza en la sala 0. Cada sala muestra una pista y recibe una respuesta. `RoomsController` envía la respuesta a `RoomsBusiness`; si es correcta, la aplicación guarda el progreso en la sesión y desbloquea la siguiente sala. Después de la sala 14 se llega a la sala 15, donde se comprueba si se puede salir.

Algunas respuestas se comprueban mediante hashes con `SecureHashService` y los valores de `CP2.Core/appsettings.json`. Las salas 1, 2 y 3 se resuelven localmente, sin llamadas a APIs externas.

## Archivos principales

- `CP2.sln`: solución para abrir el proyecto en Visual Studio.
- `CP2/`: aplicación web, controladores y vistas de las salas.
- `CP2.Core/RoomsBusiness.cs`: lógica que valida las respuestas.
- `CP2.Architecture/`: servicios de apoyo, incluido `SecureHashService`.
- `CP2.Data/`: modelos y acceso a datos.

## Cómo ejecutarlo

1. Configura `ConnectionStrings:DefaultConnection` para tu SQL Server en `CP2/appsettings.json` o mediante User Secrets.
2. Selecciona `CP2` como proyecto de inicio y ejecuta el perfil `https`.
3. Abre `https://localhost:7256/`, regístrate o inicia sesión y sigue las pistas desde la sala 0.

