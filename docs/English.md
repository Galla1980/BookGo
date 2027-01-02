# Book&Go · Library management

**C# · .NET 10 · Windows Forms · SQL Server LocalDB** · [Español](../README.md)

I designed and built Book&Go as an individual project for my Systems Analyst degree at Universidad Abierta Interamericana in Buenos Aires. The Windows app manages a library catalog, individual copies, loans and returns. The interface supports English and Spanish.

![Library dashboard showing four titles, six copies and one active loan](capturas/inicio.png)

## Run the demo

On Windows, install the .NET 10 SDK, .NET 10 Desktop Runtime and SQL Server Express LocalDB. From the repository root, run

```powershell
dotnet run --project GUI_327LG -c Release
```

Open **Usuario → Iniciar sesión** and confirm the prefilled demo credentials. Switch the language to **English** from the menu. The demo creates an isolated database in the local `MSSQLLocalDB` instance and removes it on normal exit. Use fictional data only. Payments are simulated.

## Try a loan and a return

In **Catalog**, press **Ctrl + F** and search for *algoritmos*. In the top menu, select **Loans → Register loan**. Select the row for Cora Prueba, reader `00000013`, and lend her one copy of *La casa de los algoritmos*. Available copies drop from five to four. In [Loans](capturas/movimientos.png), look up Cora, select **Loans → Register return** in the top menu and confirm the copy is available. Check the count again and find her in [Readers](capturas/lectores.png).

[Catalog](capturas/catalogo.png) · [New loan](capturas/prestamos.png) · [Returns](capturas/devoluciones.png)

## Engineering decisions

- The [Windows Forms interface](../GUI_327LG) handles confirmations and PDF reports. The [business layer](../BLL_327LG/BLLPrestamo_327LG.cs) applies lending rules and coordinates each operation. [Data access](../DAL_327LG/Transaccion_327LG.cs) manages SQL Server connections and transactions. [Entities](../BE_327LG) and [shared services](../Services_327LG) remain separate.
- [Application startup](../GUI_327LG/Program.cs) uses .NET dependency injection. The [business layer](../BLL_327LG/DependenciasBLL.cs) registers the data layer. A [form factory](../GUI_327LG/FabricaFormularios.cs) creates each window with its dependencies, sharing the current session and language. [Isolated tests](../Negocio.Tests/DependenciasTests.cs) use NSubstitute to exercise the purchase workflow without SQL Server.
- Sign-in reads a single account. The administration screen omits password hashes and loads the [permission hierarchy](../DAL_327LG/LecturaPerfiles.cs) in one database round trip. [Integration tests](../Demo/PruebasPerfiles.cs) verify inherited permissions.
- A withdrawn title disappears from the lending inventory. An open loan can still be returned. Deactivating a supplier blocks new orders while retaining deliveries against existing orders. [Regression tests](../Demo/PruebasCatalogo.cs) check stale selections, audit failures and full-day history filters.
- Monthly totals use the loan start date. A loan issued in January and returned in February counts only in January. The two bar charts show up to ten results each. Books with identical titles and readers with identical names remain separate without exposing reader IDs.
- A loan, its copy reservation, the simulated deposit, audit entry and integrity checks commit together. Returning a copy includes any confirmed penalties in the same transaction. Integration tests simulate a failed audit entry and verify rollback in both cases.
- [Filtered unique indexes](../Demo/Esquema.sql) enforce one active loan per reader and per copy.
- Each quote request can produce only one purchase order. Receiving books locks the order while the business layer checks the remaining quantities. [Integration tests](../Demo/PruebasCompras.cs) verify rollback and simulate two operators trying to receive the same final shipment. [Unit tests](../Negocio.Tests/ComprasTests.cs) cover prices, totals and partial deliveries.
- The event log displays operator details from the original query. The [interface checks](../GUI_327LG/VerificacionInterfaz.cs) switch between operators and verify that technical error details stay out of user messages.
- The [integration checks](../Demo/Program.cs) cover successful transactions, rejected duplicates and rollback. [Unit tests](../Seguridad.Tests/ProteccionTests.cs) cover password handling and authenticated encryption.
- [GitHub Actions](../.github/workflows/ci.yml) treats build warnings as errors and runs tests with LocalDB. The interface check also generates and reads the four types of [PDF reports](../GUI_327LG/VerificacionReportes.cs) in memory. A [separate workflow](../.github/workflows/security.yml) checks dependencies and files.

**Lucas Gallardo Camilli** · [Portfolio](https://lucasgallardo.dev/en/)
