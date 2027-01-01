using Microsoft.Extensions.DependencyInjection;

namespace DAL_327LG;

public static class DependenciasDAL
{
    public static IServiceCollection AgregarDAL(this IServiceCollection servicios)
    {
        servicios.AddTransient<ITransacciones, TransaccionesSql>();
        servicios.AddTransient<DALCliente_327LG>();
        servicios.AddTransient<IDALDigitoVerificador_327LG, DALDigitoVerificador_327LG>();
        servicios.AddTransient<DALDistribuidor_327LG>();
        servicios.AddTransient<DALEjemplar_327LG>();
        servicios.AddTransient<IDALEvento_327LG, DALEvento_327LG>();
        servicios.AddTransient<IDALFactura_327LG, DALFactura_327LG>();
        servicios.AddTransient<DALFamilia_327LG>();
        servicios.AddTransient<DALLibro_327LG>();
        servicios.AddTransient<DALLibro_C_327LG>();
        servicios.AddTransient<IDALOrdenCompra_327LG, DALOrdenCompra_327LG>();
        servicios.AddTransient<DALPerfil_327LG>();
        servicios.AddTransient<DALPermiso_327LG>();
        servicios.AddTransient<IDALPrestamo_327LG, DALPrestamo_327LG>();
        servicios.AddTransient<IDALRecepcion_327LG, DALRecepcion_327LG>();
        servicios.AddTransient<DALReporteInteligente>();
        servicios.AddTransient<IDALSancion_327LG, DALSancion_327LG>();
        servicios.AddTransient<IDALSolicitudCotizacion_327LG, DALSolicitudCotizacion_327LG>();
        servicios.AddTransient<DALUsuario_327LG>();
        return servicios;
    }
}
