-- Solo para una base temporal vacía generada por el iniciador.
IF DB_NAME() NOT LIKE N'BookGoDemo[_]%' THROW 51000, 'Se requiere una base de demo.', 1;

CREATE TABLE dbo.Perfil_327LG (
    CodigoPerfil_327LG int IDENTITY(1,1) PRIMARY KEY,
    NombrePerfil_327LG nvarchar(255) NOT NULL UNIQUE
);

CREATE TABLE dbo.Permiso_327LG (
    CodigoPermiso_327LG int PRIMARY KEY,
    NombrePermiso_327LG nvarchar(255) NOT NULL
);

CREATE TABLE dbo.Familia_327LG (
    CodigoFamilia_327LG int IDENTITY(1,1) PRIMARY KEY,
    NombreFamilia_327LG nvarchar(255) NOT NULL UNIQUE
);

CREATE TABLE dbo.FamiliaFamilia_327LG (
    CodigoFamilia_327LG int NOT NULL REFERENCES dbo.Familia_327LG(CodigoFamilia_327LG),
    CodigoFamiliaRelacionado_327LG int NOT NULL REFERENCES dbo.Familia_327LG(CodigoFamilia_327LG),
    PRIMARY KEY (CodigoFamilia_327LG, CodigoFamiliaRelacionado_327LG)
);

CREATE TABLE dbo.FamiliaPerfil_327LG (
    CodigoFamilia_327LG int NOT NULL REFERENCES dbo.Familia_327LG(CodigoFamilia_327LG),
    CodigoPerfil_327LG int NOT NULL REFERENCES dbo.Perfil_327LG(CodigoPerfil_327LG),
    PRIMARY KEY (CodigoFamilia_327LG, CodigoPerfil_327LG)
);

CREATE TABLE dbo.PermisoFamilia_327LG (
    CodigoPermiso_327LG int NOT NULL REFERENCES dbo.Permiso_327LG(CodigoPermiso_327LG),
    CodigoFamilia_327LG int NOT NULL REFERENCES dbo.Familia_327LG(CodigoFamilia_327LG),
    PRIMARY KEY (CodigoPermiso_327LG, CodigoFamilia_327LG)
);

CREATE TABLE dbo.PermisoPerfil_327LG (
    CodigoPermiso_327LG int NOT NULL REFERENCES dbo.Permiso_327LG(CodigoPermiso_327LG),
    CodigoPerfil_327LG int NOT NULL REFERENCES dbo.Perfil_327LG(CodigoPerfil_327LG),
    PRIMARY KEY (CodigoPermiso_327LG, CodigoPerfil_327LG)
);

CREATE TABLE dbo.Usuario_327LG (
    DNI_327LG nvarchar(64) PRIMARY KEY,
    Apellido_327LG nvarchar(255) NOT NULL,
    Nombre_327LG nvarchar(255) NOT NULL,
    Username_327LG nvarchar(100) NOT NULL UNIQUE,
    Password_327LG varchar(255) NOT NULL,
    Rol_327LG int NOT NULL REFERENCES dbo.Perfil_327LG(CodigoPerfil_327LG),
    Email_327LG nvarchar(255) NOT NULL UNIQUE,
    Bloqueado_327LG bit NOT NULL,
    Activo_327LG bit NOT NULL,
    Intento_327LG int NOT NULL,
    IdiomaPref_327LG nvarchar(255) NOT NULL
);

CREATE TABLE dbo.Evento_327LG (
    idEvento_327LG nvarchar(64) PRIMARY KEY,
    DNI_327LG nvarchar(64) NOT NULL REFERENCES dbo.Usuario_327LG(DNI_327LG),
    Fecha_327LG datetime2(0) NOT NULL,
    Hora_327LG time(0) NOT NULL,
    Modulo_327LG nvarchar(255) NOT NULL,
    Evento_327LG nvarchar(255) NOT NULL,
    Criticidad_327LG int NOT NULL
);

CREATE TABLE dbo.Cliente_327LG (
    DNI_327LG nvarchar(64) PRIMARY KEY,
    Nombre_327LG nvarchar(255) NOT NULL,
    Apellido_327LG nvarchar(255) NOT NULL,
    Email_327LG nvarchar(1024) NOT NULL,
    Direccion_327LG nvarchar(255) NOT NULL,
    Telefono_327LG nvarchar(255) NOT NULL,
    Activo_327LG bit NOT NULL
);

CREATE TABLE dbo.Libro_327LG (
    ISBN_327LG nvarchar(64) PRIMARY KEY,
    Titulo_327LG nvarchar(255) NOT NULL,
    Autor_327LG nvarchar(255) NOT NULL,
    Editorial_327LG nvarchar(255) NOT NULL,
    Edicion_327LG int NOT NULL,
    Eliminado_327LG bit NOT NULL
);

CREATE TABLE dbo.Libro_C_327LG (
    IdCambio_327LG int IDENTITY(1,1) PRIMARY KEY,
    ISBN_327LG nvarchar(64) NOT NULL REFERENCES dbo.Libro_327LG(ISBN_327LG),
    Fecha_327LG datetime2(0) NOT NULL,
    Hora_327LG time(0) NOT NULL,
    Titulo_327LG nvarchar(255) NOT NULL,
    Autor_327LG nvarchar(255) NOT NULL,
    Edicion_327LG int NOT NULL,
    Editorial_327LG nvarchar(255) NOT NULL,
    Eliminado_327LG bit NOT NULL,
    Activo_327LG bit NOT NULL
);

CREATE TABLE dbo.Ejemplar_327LG (
    nroEjemplar_327LG int IDENTITY(1,1) PRIMARY KEY,
    Estado_327LG nvarchar(255) NOT NULL,
    ISBN_327LG nvarchar(64) NOT NULL REFERENCES dbo.Libro_327LG(ISBN_327LG)
);

CREATE TABLE dbo.Prestamo_327LG (
    nroPrestamo_327LG int IDENTITY(1,1) PRIMARY KEY,
    FechaPrestamo_327LG datetime2(7) NOT NULL,
    FechaADevolver_327LG datetime2(0) NOT NULL,
    FechaDevolucion_327LG datetime2(0) NULL,
    nroEjemplar_327LG int NOT NULL REFERENCES dbo.Ejemplar_327LG(nroEjemplar_327LG),
    Activo_327LG bit NOT NULL,
    DNI_327LG nvarchar(64) NOT NULL REFERENCES dbo.Cliente_327LG(DNI_327LG)
);

CREATE TABLE dbo.Sancion_327LG (
    nroSancion_327LG int IDENTITY(1,1) PRIMARY KEY,
    Descripcion_327LG nvarchar(255) NOT NULL,
    Razon_327LG nvarchar(255) NOT NULL,
    DNI_327LG nvarchar(64) NOT NULL REFERENCES dbo.Cliente_327LG(DNI_327LG),
    nroPrestamo_327LG int NOT NULL REFERENCES dbo.Prestamo_327LG(nroPrestamo_327LG)
);

CREATE TABLE dbo.Factura_327LG (
    nroFactura_327LG int IDENTITY(1,1) PRIMARY KEY,
    Fecha_327LG datetime2(0) NOT NULL,
    DNI_327LG nvarchar(64) NOT NULL REFERENCES dbo.Cliente_327LG(DNI_327LG),
    Monto_327LG decimal(18,2) NOT NULL,
    ISBN_327LG nvarchar(64) NOT NULL REFERENCES dbo.Libro_327LG(ISBN_327LG)
);

CREATE TABLE dbo.Distribuidor_327LG (
    CUIT_327LG nvarchar(64) PRIMARY KEY,
    Empresa_327LG nvarchar(255) NOT NULL,
    Telefono_327LG nvarchar(255) NOT NULL,
    Direccion_327LG nvarchar(255) NOT NULL,
    Correo_327LG nvarchar(255) NOT NULL,
    Activo_327LG bit NOT NULL
);

CREATE TABLE dbo.SolicitudCotizacion_327LG (
    nroSolicitud_327LG nvarchar(64) PRIMARY KEY,
    Fecha_327LG datetime2(0) NOT NULL,
    CUIT_327LG nvarchar(64) NOT NULL REFERENCES dbo.Distribuidor_327LG(CUIT_327LG),
    Activo_327LG bit NOT NULL
);

CREATE TABLE dbo.SolicitudLibro_327LG (
    nroSolicitud_327LG nvarchar(64) NOT NULL REFERENCES dbo.SolicitudCotizacion_327LG(nroSolicitud_327LG),
    ISBN_327LG nvarchar(64) NOT NULL REFERENCES dbo.Libro_327LG(ISBN_327LG),
    PRIMARY KEY (nroSolicitud_327LG, ISBN_327LG)
);

CREATE TABLE dbo.OrdenCompra_327LG (
    NroOrden_327LG nvarchar(64) PRIMARY KEY,
    NroSolicitud_327LG nvarchar(64) NOT NULL UNIQUE REFERENCES dbo.SolicitudCotizacion_327LG(nroSolicitud_327LG),
    Fecha_327LG datetime2(0) NOT NULL,
    CUIT_327LG nvarchar(64) NOT NULL REFERENCES dbo.Distribuidor_327LG(CUIT_327LG),
    Total_327LG decimal(18,2) NOT NULL,
    Banco_327LG nvarchar(255) NOT NULL,
    CBU_327LG nvarchar(255) NOT NULL,
    NombreTitular_327LG nvarchar(255) NOT NULL,
    NumeroTarjeta_327LG nvarchar(255) NOT NULL,
    Estado_327LG nvarchar(255) NOT NULL
);

CREATE TABLE dbo.OrdenCompraDetalle_327LG (
    NroOrden_327LG nvarchar(64) NOT NULL REFERENCES dbo.OrdenCompra_327LG(NroOrden_327LG),
    ISBN_327LG nvarchar(64) NOT NULL REFERENCES dbo.Libro_327LG(ISBN_327LG),
    Cantidad_327LG int NOT NULL,
    PrecioUnitario_327LG decimal(18,2) NOT NULL,
    CHECK (Cantidad_327LG > 0 AND PrecioUnitario_327LG > 0),
    PRIMARY KEY (NroOrden_327LG, ISBN_327LG)
);

CREATE TABLE dbo.Recepcion_327LG (
    NroRecepcion_327LG int IDENTITY(1,1) PRIMARY KEY,
    Fecha_327LG datetime2(0) NOT NULL,
    NroOrden_327LG nvarchar(64) NOT NULL REFERENCES dbo.OrdenCompra_327LG(NroOrden_327LG)
);

CREATE TABLE dbo.RecepcionDetalle_327LG (
    NroRecepcion_327LG int NOT NULL REFERENCES dbo.Recepcion_327LG(NroRecepcion_327LG),
    ISBN_327LG nvarchar(64) NOT NULL REFERENCES dbo.Libro_327LG(ISBN_327LG),
    Cantidad_327LG int NOT NULL,
    CHECK (Cantidad_327LG > 0),
    PRIMARY KEY (NroRecepcion_327LG, ISBN_327LG)
);

CREATE TABLE dbo.DigitoVerificador_327LG (
    NombreTabla_327LG nvarchar(64) PRIMARY KEY,
    DigitoHorizontal_327LG nvarchar(255) NOT NULL,
    DigitoVertical_327LG nvarchar(255) NOT NULL
);

CREATE UNIQUE INDEX UX_Prestamo_Ejemplar ON dbo.Prestamo_327LG(nroEjemplar_327LG) WHERE Activo_327LG = 1;
CREATE UNIQUE INDEX UX_Prestamo_Cliente ON dbo.Prestamo_327LG(DNI_327LG) WHERE Activo_327LG = 1;

GO
CREATE TRIGGER dbo.trg_Libro_Update ON dbo.Libro_327LG AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE c SET Activo_327LG=0 FROM dbo.Libro_C_327LG c JOIN inserted i ON i.ISBN_327LG=c.ISBN_327LG;
    INSERT dbo.Libro_C_327LG(ISBN_327LG,Fecha_327LG,Hora_327LG,Titulo_327LG,Autor_327LG,Edicion_327LG,Editorial_327LG,Eliminado_327LG,Activo_327LG)
        SELECT ISBN_327LG,GETDATE(),CONVERT(time,GETDATE()),Titulo_327LG,Autor_327LG,Edicion_327LG,Editorial_327LG,Eliminado_327LG,1 FROM inserted;
END;
