using DAL_327LG;
using Microsoft.Extensions.DependencyInjection;
using Services_327LG.Observer_327LG;
using Services_327LG.Singleton_327LG;

namespace BLL_327LG;

public static class DependenciasBLL
{
    public static IServiceCollection AgregarBLL(this IServiceCollection servicios)
    {
        servicios.AgregarDAL();
        servicios.AddSingleton<ISesion, SessionManager_327LG>();
        servicios.AddSingleton<LanguageManager_327LG>();
        servicios.AddSingleton(TimeProvider.System);
        servicios.AddTransient<EscrituraAuditada>();
        servicios.AddTransient<BLLCliente_327LG>();
        servicios.AddTransient<BLLDigitoVerificador_327LG>();
        servicios.AddTransient<BLLDistribuidor_327LG>();
        servicios.AddTransient<BLLEjemplar_327LG>();
        servicios.AddTransient<BLLEvento_327LG>();
        servicios.AddTransient<BLLFactura_327LG>();
        servicios.AddTransient<BLLFamilia_327LG>();
        servicios.AddTransient<BLLLibro_327LG>();
        servicios.AddTransient<BLLLibro_C_327LG>();
        servicios.AddTransient<IBLLOrdenCompra_327LG, BLLOrdenCompra_327LG>();
        servicios.AddTransient<BLLPerfil_327LG>();
        servicios.AddTransient<BLLPermiso_327LG>();
        servicios.AddTransient<IBLLPrestamo_327LG, BLLPrestamo_327LG>();
        servicios.AddTransient<IBLLRecepcion_327LG, BLLRecepcion_327LG>();
        servicios.AddTransient<BLLReporteInteligente_327LG>();
        servicios.AddTransient<BLLSancion_327LG>();
        servicios.AddTransient<BLLSerializacion_327LG>();
        servicios.AddTransient<IBLLSolicitudCotizacion_327LG, BLLSolicitudCotizacion_327LG>();
        servicios.AddTransient<BLLUsuario_327LG>();
        return servicios;
    }
}
