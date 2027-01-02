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

Las pestañas del inicio sirven para consultar datos. Las operaciones se abren desde el menú superior. Si elegís una fila o la búsqueda deja un único resultado, el formulario correspondiente toma esa selección. También podés abrirlo sin elegir una fila.

**1 · Buscá un libro.** En **Catálogo**, usá **Ctrl + F** y escribí "algoritmos". Seleccioná *La casa de los algoritmos*. La columna **Disponibles** muestra cuántas copias se pueden prestar. Para editar las fichas, usá [el catálogo de Maestros](docs/capturas/catalogo.png).

**2 · Registrá el préstamo.** En la barra superior, elegí **Préstamos → Registrar préstamo**. El formulario propone una copia disponible del libro. Elegí la fila de Cora Prueba, pulsá **Registrar préstamo** y confirmá la seña simulada. Al volver al inicio quedan cuatro de los seis ejemplares disponibles.

![Cora Prueba y un ejemplar de La casa de los algoritmos en el formulario de préstamo](docs/capturas/prestamos.png)

**3 · Devolvé el ejemplar.** En la [pestaña Préstamos](docs/capturas/movimientos.png), buscá a Cora. En la barra superior, elegí **Préstamos → Registrar devolución**. Revisá la fila seleccionada, dejá el estado en **Disponible** y confirmá con **Registrar devolución**. El total vuelve a cinco. Elegí **Todo el historial** para consultar el préstamo cerrado.

![Formulario de devolución con el préstamo activo de Alba al inicio de la demo](docs/capturas/devoluciones.png)

En [Lectores](docs/capturas/lectores.png) podés buscar por nombre o DNI y filtrar a quienes no tienen préstamos. Las fechas de la demo se calculan al iniciar la aplicación.

## Del requisito al código

El problema central es mantener sincronizados el estado del préstamo y el del ejemplar, incluso si una operación falla a mitad de camino.

| Regla de negocio | Decisión técnica | Comprobación |
|---|---|---|
| Un ejemplar admite un solo préstamo activo. | [Actualización condicional](DAL_327LG/DALPrestamo_327LG.cs) e [índice único filtrado](Demo/Esquema.sql). | Se rechaza un segundo préstamo del mismo ejemplar. |
| Un lector con un préstamo activo no puede iniciar otro. | La reserva y el alta comparten una transacción. | Cuando se rechaza el alta, el segundo libro sigue disponible. |
| Una devolución debe coincidir con el préstamo. | El cierre comprueba los identificadores del préstamo y del ejemplar. | Si el identificador es incorrecto, el ejemplar sigue prestado. |
| Devolver un libro no desactiva al lector. | El mapeo usa columnas distintas para ambos estados. | Bruno sigue activo después de devolver el libro. |
| Un préstamo y su seña deben registrarse juntos. | [La BLL coordina la operación](BLL_327LG/BLLPrestamo_327LG.cs) en una [transacción de la DAL](DAL_327LG/Transaccion_327LG.cs). | Una falla al escribir la bitácora revierte la reserva, el alta y la seña. |
| Una sanción confirmada corresponde a una devolución válida. | Se guardan el cierre, el estado del ejemplar, las sanciones confirmadas y la bitácora en la misma transacción. | Si falla la bitácora, el préstamo continúa abierto y no queda una sanción parcial. |
| Una solicitud solo puede generar una orden. | La [orden](BLL_327LG/BLLOrdenCompra_327LG.cs) y el cierre de la solicitud se confirman juntos. La base exige una referencia única. | Si falla la bitácora, se puede reintentar sin duplicar la orden. |
| Las entregas parciales no pueden exceder lo pedido. | La [recepción](DAL_327LG/DALRecepcion_327LG.cs) bloquea la orden mientras se valida el saldo y se actualizan las existencias. | [Dos intentos simultáneos](Demo/PruebasCompras.cs) de completar la misma orden acreditan una sola entrega. |
| Un título retirado no se puede volver a prestar. | Se filtra el inventario y se comprueba la baja al reservar. | [La prueba](Demo/PruebasCatalogo.cs) devuelve un préstamo previo y rechaza una copia seleccionada antes de la baja. |
| Desactivar un distribuidor impide emitir nuevas órdenes. | [La DAL](DAL_327LG/DALSolicitudCotizacion_327LG.cs) comprueba la vigencia al cerrar la solicitud. | Se rechaza una cotización que estaba abierta y se puede terminar de recibir una orden anterior. |
| El historial y el catálogo deben coincidir. | [La escritura auditada](BLL_327LG/EscrituraAuditada.cs) confirma el cambio con la bitácora y los controles de integridad. | Una falla de auditoría revierte el alta de libro y su entrada de historial. |

El [informe estadístico](GUI_327LG/Reportes/PdfEstadisticas.cs) cuenta cada préstamo en el mes del alta. El ranking de libros distingue ISBN con el mismo título. El de sanciones separa lectores homónimos sin imprimir su DNI.

## Arquitectura por capas

| Capa | Responsabilidad | Dónde verla |
|---|---|---|
| GUI | Muestra los formularios, recoge confirmaciones y genera los informes. | [Devoluciones](GUI_327LG/GUI-RF1/FormRegDevolucion_327LG.cs) y [reportes](GUI_327LG/Reportes) |
| BLL | Define el plazo, la seña y las reglas de devolución. Decide qué cambios se deben confirmar juntos. | [Préstamos](BLL_327LG/BLLPrestamo_327LG.cs) |
| DAL | Ejecuta consultas y administra conexiones y transacciones de SQL Server. | [Acceso a préstamos](DAL_327LG/DALPrestamo_327LG.cs) |
| BE | Representa las entidades del dominio. | [Préstamo](BE_327LG/BEPrestamo_327LG.cs) |
| Services | Gestiona la sesión, los idiomas y la protección de datos. | [Servicios compartidos](Services_327LG) |

La GUI consulta la situación del lector antes de pedir confirmación. La BLL vuelve a comprobar el límite de sanciones al guardar. La DAL valida la disponibilidad del ejemplar y el estado del lector en SQL. El proyecto [Demo](Demo) prepara el entorno temporal y ejecuta pruebas de integración con datos ficticios.

Al seleccionar una cotización o un evento, la GUI reutiliza los datos de la consulta inicial. Antes de confirmar una compra, la BLL vuelve a validar el estado de la solicitud con la DAL. La [gestión de errores](GUI_327LG/Errores.cs) distingue las reglas de negocio de los fallos técnicos y evita mostrar detalles internos al operador.

### Inyección de dependencias

[Program.cs](GUI_327LG/Program.cs) configura el contenedor de .NET. La [BLL](BLL_327LG/DependenciasBLL.cs) incorpora los [registros de la DAL](DAL_327LG/DependenciasDAL.cs), de modo que la GUI sigue sin referenciar la capa de datos. Cada aplicación comparte una sesión y un idioma. La [fábrica de formularios](GUI_327LG/FabricaFormularios.cs) crea las ventanas cuando se necesitan.

Por ejemplo, [la orden de compra](BLL_327LG/BLLOrdenCompra_327LG.cs) recibe por constructor los servicios para cerrar una solicitud y guardar la orden. Una [prueba aislada](Negocio.Tests/DependenciasTests.cs) sustituye la base por objetos de prueba para comprobar qué sucede si la solicitud ya está cerrada. Otra [prueba con SQL Server](Demo/PruebasCompras.cs) comprueba la reversión real ante un fallo de la bitácora.

## Calidad y seguridad

- [Integración continua](.github/workflows/ci.yml) con compilación en Windows, pruebas unitarias, recorridos contra LocalDB y carga de formularios en español e inglés.
- [Auditoría de seguridad](.github/workflows/security.yml) de paquetes NuGet y revisión de archivos que deben quedar fuera del repositorio.
- [Dependabot](.github/dependabot.yml) para proponer actualizaciones semanales de NuGet y GitHub Actions.

[Cómo repetir las pruebas y regenerar las capturas](docs/Verificacion.md) · [Esquema SQL](Demo/Esquema.sql) · [Datos de ejemplo](Demo/Datos.sql)

> **Alcance académico.** Usá datos ficticios. La cuenta de prueba es administradora. Las operaciones de pago son simuladas. No se incluyen respaldos ni documentos privados.

**Lucas Gallardo Camilli** · [Portfolio](https://lucasgallardo.dev/es/) · [GitHub](https://github.com/Galla1980)
