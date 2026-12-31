# Book&Go · Gestión de bibliotecas

**C#  /  .NET 10  /  Windows Forms  /  SQL Server LocalDB**  ·  [English](docs/English.md)

Diseñé y desarrollé Book&Go como proyecto individual de la carrera de Analista de Sistemas en la UAI. La aplicación permite gestionar el catálogo de una biblioteca, prestar ejemplares y registrar su devolución. Esta edición se puede probar con datos ficticios desde el primer inicio.

![Panel de Book&Go con cuatro títulos, seis ejemplares y un préstamo activo](docs/capturas/inicio.png)

[Probar la aplicación](#probar-la-aplicación) · [Ver las pantallas](#un-préstamo-paso-a-paso) · [Explorar el código](#del-requisito-al-código) · [Consultar las pruebas](docs/Verificacion.md)

## Probar la aplicación

En Windows, con el SDK de .NET 10, el entorno de escritorio de .NET 10 y SQL Server Express LocalDB instalados, ejecutá desde la raíz del repositorio

```powershell
dotnet run --project GUI_327LG -c Release
```

También podés abrir `Book&Go.sln` en Visual Studio y elegir **GUI_327LG** como proyecto de inicio. La primera compilación descarga las dependencias de NuGet.

Abrí **Usuario → Iniciar sesión** y confirmá los datos precargados. La demo genera una contraseña aleatoria y crea una base temporal en la instancia `MSSQLLocalDB`. Al cerrar la aplicación normalmente se eliminan los cambios de esa sesión. Las exportaciones que guardes por tu cuenta permanecen en el equipo.

## Un préstamo paso a paso

**1 · Consultá el catálogo.** Cada título puede tener varios ejemplares. En la pantalla inicial se ve que *La biblioteca de las mareas* tiene dos copias y una está prestada.

![Catálogo de cuatro libros con título, autor, editorial y edición](docs/capturas/catalogo.png)

**2 · Registrá el préstamo.** En **Préstamos → Registrar préstamo**, elegí a Cora Prueba y pulsá **Seleccionar cliente**. En **Seleccionar libro**, elegí un ejemplar de *La casa de los algoritmos*. Confirmá el préstamo y la seña simulada. El panel pasará de cinco a cuatro ejemplares disponibles.

![Cora Prueba y un ejemplar de La casa de los algoritmos en el formulario de préstamo](docs/capturas/prestamos.png)

**3 · Comprobá la devolución.** En **Préstamos → Registrar devolución**, buscá a Cora con el identificador ficticio `00000013`. Devolvé el ejemplar como **Disponible**. El panel volverá a mostrar cinco ejemplares disponibles.

<details>
<summary>Ver la pantalla de devoluciones al iniciar la demo</summary>

La biblioteca comienza con un préstamo abierto y otro devuelto fuera de plazo. Las fechas son relativas al día de ejecución.

![Préstamo pendiente de Alba y devolución de Bruno registrada dos días después del vencimiento](docs/capturas/devoluciones.png)

</details>

## Del requisito al código

El problema central es mantener sincronizados el estado del préstamo y el del ejemplar, incluso si una operación falla a mitad de camino.

| Regla de negocio | Decisión técnica | Comprobación |
|---|---|---|
| Un ejemplar admite un solo préstamo activo. | [Actualización condicional](DAL_327LG/DALPrestamo_327LG.cs) e [índice único filtrado](Demo/Esquema.sql). | Se rechaza un segundo préstamo del mismo ejemplar. |
| Un lector con un préstamo activo no puede iniciar otro. | La reserva y el alta comparten una transacción. | Cuando se rechaza el alta, el segundo libro sigue disponible. |
| Una devolución debe coincidir con el préstamo. | El cierre comprueba los identificadores del préstamo y del ejemplar. | Si el identificador es incorrecto, el ejemplar sigue prestado. |
| Devolver un libro no desactiva al lector. | El mapeo usa columnas distintas para ambos estados. | Bruno sigue activo después de devolver el libro. |

La [interfaz](GUI_327LG) delega las operaciones en la [capa de negocio](BLL_327LG). La [capa de datos](DAL_327LG) usa ADO.NET y SQL Server. Las [entidades](BE_327LG) representan el dominio y los [servicios](Services_327LG) gestionan sesión, idiomas y protección de datos.

## Calidad y seguridad

- [Integración continua](.github/workflows/ci.yml) con compilación en Windows, pruebas unitarias, recorridos contra LocalDB y carga de formularios en español e inglés.
- [Auditoría de seguridad](.github/workflows/security.yml) de paquetes NuGet y revisión de archivos que deben quedar fuera del repositorio.
- [Dependabot](.github/dependabot.yml) para proponer actualizaciones semanales de NuGet y GitHub Actions.

[Cómo repetir las pruebas y regenerar las capturas](docs/Verificacion.md) · [Esquema SQL](Demo/Esquema.sql) · [Datos de ejemplo](Demo/Datos.sql)

> **Alcance académico.** Usá datos ficticios. La cuenta de prueba es administradora. Las operaciones de pago son simuladas. No se incluyen respaldos ni documentos privados.

**Lucas Gallardo Camilli** · [Portfolio](https://lucasgallardo.dev/es/) · [GitHub](https://github.com/Galla1980)
