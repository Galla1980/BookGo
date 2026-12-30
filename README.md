# Book&Go · Biblioteca de demostración

**C# · .NET 8 · Windows Forms · SQL Server LocalDB**

Aplicación de escritorio para gestionar el catálogo, los préstamos y las devoluciones de una biblioteca. Esta versión de mi proyecto académico permite recorrer el sistema con datos ficticios. Cada inicio prepara una biblioteca nueva y cada cierre normal descarta los cambios de la sesión.

## Cómo probarla

Requiere Windows, el SDK de .NET con soporte para .NET 8, el entorno de escritorio .NET 8 y SQL Server Express LocalDB con la instancia del usuario `MSSQLLocalDB`. La primera compilación necesita acceso a NuGet. Abrí una terminal en la raíz del proyecto y ejecutá

```powershell
dotnet run --project GUI_327LG -c Release
```

También podés abrir `Book&Go.sln` en Visual Studio y elegir **GUI_327LG** como proyecto de inicio.

1. Abrí **Iniciar sesión**. El usuario `demo` y su contraseña aleatoria ya están cargados. Confirmá el ingreso.
2. Consultá los préstamos. Alba Ejemplo tiene un préstamo abierto. Bruno Muestra devolvió un libro con demora y sigue activo como lector.
3. Registrá un préstamo para Cora Prueba, con el identificador ficticio `00000013`. Elegí un ejemplar disponible, por ejemplo de *La casa de los algoritmos*. La seña es simulada.
4. Registrá la devolución y verificá el cambio de disponibilidad. Consultá la bitácora y los reportes.
5. Cerrá la aplicación para finalizar. Al volver a abrirla se restaura el escenario inicial con nuevas claves.

La edición de demostración no procesa pagos ni solicita datos bancarios. Usá únicamente información inventada. Las exportaciones que guardes manualmente fuera de la base permanecen en el equipo.

## Del requisito al código

| Regla | Implementación | Cómo se comprueba |
|---|---|---|
| Un ejemplar solo admite un préstamo abierto | [Transacción de préstamo](DAL_327LG/DALPrestamo_327LG.cs) e [índices únicos](Demo/Esquema.sql) | Un segundo intento sobre el mismo ejemplar se rechaza. |
| Un lector con un préstamo abierto no puede iniciar otro | Validación al crear el préstamo dentro de la transacción | Si se rechaza el alta, la reserva se revierte y el otro libro sigue disponible. |
| La devolución y el estado del ejemplar deben coincidir | La devolución actualiza ambos registros en la misma transacción | Un número de préstamo incorrecto mantiene el ejemplar prestado. |
| Un préstamo cerrado no desactiva al lector | Las consultas usan nombres distintos para los estados de préstamo y cliente | El caso de Bruno comprueba ambos estados. |

La interfaz WinForms llama a la capa de negocio (BLL). El acceso a SQL Server queda en DAL, las entidades están en BE y los servicios compartidos manejan sesión, idiomas, contraseñas y cifrado.

## Base de datos y alcance

- [Esquema](Demo/Esquema.sql) de 24 tablas reconstruido para esta edición. [Datos de ejemplo](Demo/Datos.sql) con dos perfiles, tres lectores, cuatro títulos, seis ejemplares, dos préstamos y una sanción.
- [Inicio y cierre de sesión de demostración](Demo/SesionDemo.cs). El programa crea una base de nombre aleatorio en LocalDB con autenticación integrada. No acepta cadenas de conexión ni respaldos externos. Los scripts necesitan parámetros generados por el iniciador y no se ejecutan por separado.
- Los correos de lectores usan AES-256-GCM y una clave efímera. Las contraseñas usan PBKDF2-HMAC-SHA256 con sal individual. No se admiten formatos heredados.
- La cuenta precargada tiene permisos administrativos dentro de esta demo local. No usar con datos reales ni desplegar como servicio compartido. Los controles de integridad de la aplicación son parte del ejercicio académico.
- Si se interrumpe el proceso a la fuerza, puede quedar una base temporal con prefijo `BookGoDemo_`. El inicio siguiente crea otra base. No se eliminan bases por coincidencia de nombre.
- Los manuales y respaldos de la entrega original se mantienen fuera de esta edición. La ayuda en PDF y la restauración de copias están deshabilitadas.

## Pruebas

Desde la raíz del repositorio en Windows

```powershell
dotnet build 'Book&Go.sln' -c Release
dotnet test Seguridad.Tests -c Release --no-build
dotnet run --project Demo -c Release --no-build -- --verificar
dotnet GUI_327LG/bin/Release/net8.0-windows/BookAndGo.dll --verificar-interfaz
```

Las [pruebas unitarias](Seguridad.Tests/ProteccionTests.cs) comprueban el manejo de contraseñas y correos. La [verificación de integración](Demo/Program.cs) recorre los flujos principales en una base temporal propia. La última orden carga los formularios de inicio, préstamos y devoluciones en segundo plano y prueba el cambio de idioma. Devuelve código 0 si termina correctamente.

El registro de la seña, las sanciones, la auditoría y la actualización de los controles de integridad se ejecutan fuera de la transacción que une préstamo y ejemplar. Los reportes PDF conservan la dependencia académica iTextSharp, que genera advertencias de compatibilidad con .NET 8.

## Autor

Lucas Gallardo Camilli · [Portfolio](https://lucasgallardo.dev/es/)
