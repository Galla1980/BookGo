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

Choose Cora Prueba, reader `00000013`, and lend her one copy of *La casa de los algoritmos*. Available copies drop from five to four. Return the book in available condition and check the dashboard again.

[Catalog](capturas/catalogo.png) · [New loan](capturas/prestamos.png) · [Returns](capturas/devoluciones.png)

## Engineering decisions

- [SQL Server transactions](../DAL_327LG/DALPrestamo_327LG.cs) keep a loan and its copy in sync. If the reader already has a loan, the reservation rolls back.
- [Filtered unique indexes](../Demo/Esquema.sql) enforce one active loan per reader and per copy.
- The [integration checks](../Demo/Program.cs) cover successful transactions, rejected duplicates and rollback. [Unit tests](../Seguridad.Tests/ProteccionTests.cs) cover password handling and authenticated encryption.
- [GitHub Actions](../.github/workflows/ci.yml) treats build warnings as errors and runs tests with LocalDB. The interface check also generates and reads the four types of [PDF reports](../GUI_327LG/VerificacionReportes.cs) in memory. A [separate workflow](../.github/workflows/security.yml) checks dependencies and files.

**Lucas Gallardo Camilli** · [Portfolio](https://lucasgallardo.dev/en/)
