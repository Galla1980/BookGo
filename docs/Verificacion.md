# Pruebas y entorno de demostración

[Volver a Book&Go](../README.md)

## Ejecutar las verificaciones en Windows

Usá la raíz de la solución. La integración y la interfaz necesitan la instancia de usuario `MSSQLLocalDB` de SQL Server Express LocalDB. La interfaz requiere Windows con escritorio.

```powershell
dotnet build 'Book&Go.sln' -c Release -warnaserror
dotnet test Negocio.Tests -c Release --no-build
dotnet test Seguridad.Tests -c Release --no-build
dotnet run --project Demo -c Release --no-build -- --verificar
dotnet GUI_327LG/bin/Release/net10.0-windows/BookAndGo.dll --verificar-interfaz
```

| Control | Qué se valida |
|---|---|
| [Dependencias](../Negocio.Tests/DependenciasTests.cs) | Sesiones independientes, servicios transitorios y una misma transacción para todas las escrituras de una orden. |
| [Préstamos](../Negocio.Tests/PrestamosTests.cs) | Límite de sanciones, devolución en fecha, demora, daño, extravío y rechazo de una segunda devolución. |
| [Usuarios y permisos](../Negocio.Tests/UsuariosYPermisosTests.cs) | Cuentas bloqueadas o inactivas, datos de alta, permisos anidados y ciclos. |
| [Catálogo e informes](../Demo/PruebasCatalogo.cs) | Bajas y reactivación, selección previa a una baja, fallos de bitácora, límites del filtro de fechas, préstamos que cruzan de mes, ISBN y lectores homónimos. |
| [Perfiles con SQL Server](../Demo/PruebasPerfiles.cs) | Lectura de usuarios sin credenciales, coincidencia exacta del nombre de usuario y herencia de permisos entre familias. |
| [Reglas de Compras](../Negocio.Tests/ComprasTests.cs) | Totales, precisión de importes, duplicados, cantidades pendientes y cierre de la orden. |
| [Compras con SQL Server](../Demo/PruebasCompras.cs) | Cotización con varios destinos, orden única, errores de bitácora, baja del proveedor con una cotización y una orden pendientes, entregas parciales y dos intentos simultáneos de completar el saldo. |
| [Bitácora y mensajes](../GUI_327LG/VerificacionInterfaz.cs) | Selección de dos operadores, limpieza de la selección y mensajes en español e inglés sin detalles técnicos. |
| [Seguridad](../Seguridad.Tests/ProteccionTests.cs) | Generación y verificación de contraseñas, cifrado, claves ausentes, formatos anteriores y datos alterados. |
| [Integración con SQL Server](../Demo/Program.cs) | Inicio de sesión, permisos, clientes, reportes, movimientos, rechazos y reversión de cambios. El último control verifica el cierre de la sesión temporal. |
| [Inicio de biblioteca](../GUI_327LG/VerificacionInterfaz.cs) | Comprueba la vista sin sesión, dos tamaños, filtros, idioma, búsqueda sin tildes, apertura desde el menú superior con y sin selección, acceso único a distribuidores para el administrador e historial. El recorrido abre los formularios y ejecuta el alta y la devolución desde la BLL sobre LocalDB. Los diálogos de confirmación se revisan manualmente. |
| [Interfaz](../GUI_327LG/Program.cs) | La aplicación carga los formularios en segundo plano, ingresa con la cuenta de la demo, comprueba los datos de lectores y cambia el idioma. También prueba los cuatro tipos de [reporte PDF](../GUI_327LG/VerificacionReportes.cs) sin abrir un visor. El éxito se indica con código de salida 0. |

La [verificación de interfaz](../GUI_327LG/VerificacionInterfaz.cs) también selecciona usuarios con la aplicación en inglés. La ventana de reparación se construye con la referencia a su formulario padre y se libera sin iniciar la reparación.

## Casos de regresión

- **Catálogo.** La búsqueda y el inventario se limitan a títulos vigentes. La reserva verifica la vigencia dentro de la transacción. Un préstamo abierto antes de la baja puede devolverse. Si se reactiva el título, sus ejemplares vuelven a estar visibles.
- **Bitácora.** La [BLL](../BLL_327LG/EscrituraAuditada.cs) coordina el cambio y el evento en una transacción y recalcula los controles de las tablas que los tienen. Un error de auditoría revierte los datos. El historial del libro lo mantiene un disparador de la base.
- **Fechas.** El historial incluye el día final completo, hasta antes de la medianoche siguiente. La prueba fija tres cambios a las 00:00 y las 23:59:59 del mismo día y a las 00:00 del siguiente.
- **Préstamos.** La demo guarda la fecha real del alta junto con el vencimiento y la devolución. Un reloj de prueba permite prestar el 31 de enero y devolver el 1 de febrero. Solo crece el contador de enero.
- **Compras.** Una baja del distribuidor impide crear solicitudes y órdenes nuevas, incluso si una ventana mantiene datos anteriores. La solicitud se conserva en la base y queda fuera de las disponibles. Las órdenes ya emitidas siguen admitiendo recepciones parciales o completas.
- **Duplicados.** La base exige nombres únicos dentro de perfiles y dentro de familias, y correos únicos para cuentas de usuario. Los rankings agrupan por ISBN o por identificador de lector. Las etiquetas repetidas reciben un número para distinguirlas. Los gráficos de barras muestran hasta diez resultados por categoría.

## Generar capturas

Después de compilar, la siguiente orden vuelve a crear las seis imágenes en `docs/capturas`. Usa el contenido de las ventanas WinForms y una sesión nueva, sin capturar el escritorio ni la ventana de credenciales.

```powershell
dotnet GUI_327LG/bin/Release/net10.0-windows/BookAndGo.dll --capturas
```

Las fechas dependen del día de ejecución. Revisá visualmente los PNG antes de incluirlos en una actualización.

## Automatización

- [BookGo CI](../.github/workflows/ci.yml) corre en cada push, en propuestas de cambio a `main` y por ejecución manual.
- [BookGo Security](../.github/workflows/security.yml) corre en propuestas de cambio, al actualizar `main`, por ejecución manual y los lunes a las 09:23 de Buenos Aires. La auditoría incluye las dependencias indirectas. Falla si NuGet informa alertas o no consigue completar la consulta de seguridad.
- El [control de archivos](../.github/scripts/revisar_publicacion.py) revisa las rutas versionadas, credenciales literales comunes, posibles correos externos y rutas personales. Se ejecuta desde una copia Git con `python .github/scripts/revisar_publicacion.py`. No inspecciona el contenido gráfico ni el historial. Requiere revisión humana de las capturas.
- [Dependabot](../.github/dependabot.yml) propone actualizaciones semanales. La integración requiere revisión. Los flujos tienen acceso de lectura al contenido del repositorio y no publican ejecutables ni versiones.

## Dependencias y consultas

La aplicación y la demo validan sus registros al arrancar. Los servicios de negocio y de datos son transitorios. La sesión y el idioma se comparten dentro de cada contenedor. Los formularios reciben sus dependencias por constructor. La [fábrica](../GUI_327LG/FabricaFormularios.cs) permite que WinForms libere cada ventana al cerrarla. La DAL administra una conexión y una transacción por operación transaccional.

Las pruebas unitarias usan NSubstitute para sustituir dependencias de Compras y Préstamos. No requieren LocalDB. Las pruebas de integración ejecutan los comandos SQL reales y comprueban los cambios que quedan en la base.

Al iniciar sesión, la DAL busca una cuenta por nombre y la BLL carga los permisos tras verificar la contraseña. La administración de usuarios obtiene los perfiles una vez por listado. La [lectura de perfiles](../DAL_327LG/LecturaPerfiles.cs) agrupa las consultas en un comando con varios resultados y construye las relaciones en memoria. El [recorrido](../BLL_327LG/ArbolPermisos.cs) distingue familias de permisos y evita volver a visitar un mismo objeto.

## Diseño y límites

[SesionDemo](../Demo/SesionDemo.cs) crea una base de nombre aleatorio por ejecución y usa autenticación integrada. Los scripts de [estructura](../Demo/Esquema.sql) y [datos](../Demo/Datos.sql) se cargan desde la aplicación. El segundo necesita parámetros generados en memoria. No se aceptan cadenas de conexión ni respaldos externos.

El modelo incluye 24 tablas, dos perfiles, tres lectores, cuatro títulos, seis ejemplares, dos préstamos y una sanción. Los correos de lectores usan AES-256-GCM con una clave efímera. Las contraseñas usan PBKDF2-HMAC-SHA256 con sal individual.

Si se interrumpe el proceso de forma abrupta, puede quedar una base temporal con prefijo `BookGoDemo_`. Las ejecuciones nuevas solo retiran la base creada por su propia sesión.

En el alta, la reserva, el préstamo y la factura de la seña comparten una transacción. En la devolución, la transacción incluye el estado del ejemplar, el cierre y las sanciones confirmadas. Ambas operaciones incluyen la bitácora y los controles de integridad. Las pruebas simulan un operador inexistente en la base temporal para provocar un fallo de la bitácora y verificar la reversión de los cambios. La emisión del PDF ocurre por separado.

En Compras, cada operación tiene su propia transacción. Una solicitud con varios distribuidores se guarda completa o se revierte. La orden consume una única solicitud. Cada recepción vuelve a comprobar el saldo bajo bloqueo y confirma los ejemplares, el detalle, el estado, la bitácora y la integridad juntos. La prueba de dos entregas simultáneas cubre el último saldo de una orden y deja fuera las pruebas de carga sostenida.

Los reportes utilizan iTextSharp.LGPLv2.Core. La verificación de interfaz genera en memoria la factura, la orden de compra, la bitácora en dos idiomas y las estadísticas con gráficos. Comprueba que cada PDF se pueda leer y que la primera página tenga contenido. Esta edición está pensada para una demostración local con datos sintéticos.
