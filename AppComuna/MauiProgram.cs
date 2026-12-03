using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using LaBravaService.Services;
using AppComuna.ViewModels;
using AppComuna.Pages;

namespace AppComuna
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Configurar HttpClient con BaseAddress para los servicios de API
            builder.Services.AddHttpClient<ReclamoService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient<NoticiaService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            // Registrar servicios concretos de API
            builder.Services.AddHttpClient<OrdenanzaService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient<ResolucionService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient<ServicioService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient<SolicitudServicioService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient<TipoUsuarioService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient<UsuarioService>(client =>
            {
                client.BaseAddress = new Uri("https://comunalb.onrender.com/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            // Registrar ViewModels en el contenedor de DI
            builder.Services.AddSingleton<ReclamosViewModel>();
            builder.Services.AddSingleton<NoticiaViewModel>();
            builder.Services.AddSingleton<OrdenanzasViewModel>();
            builder.Services.AddSingleton<ResolucionesViewModel>();
            builder.Services.AddSingleton<ServiciosViewModel>();
            builder.Services.AddSingleton<SolicitudesServiciosViewModel>();
            builder.Services.AddSingleton<TiposUsuariosViewModel>();
            builder.Services.AddSingleton<UsuariosViewModel>();
            builder.Services.AddSingleton<HomeViewModel>();

            // Registrar Páginas en el contenedor de DI
            builder.Services.AddSingleton<ReclamosPage>();
            builder.Services.AddSingleton<NoticiasPage>();
            builder.Services.AddSingleton<ServiciosPage>();
            builder.Services.AddSingleton<OrdenanzasPage>();
            builder.Services.AddSingleton<ResolucionesPage>();
            builder.Services.AddSingleton<SolicitudesServiciosPage>();
            builder.Services.AddSingleton<TiposUsuariosPage>();
            builder.Services.AddSingleton<UsuariosPage>();
            builder.Services.AddSingleton<ResivoDeSueldoPage>();
            builder.Services.AddSingleton<HomePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var mauiApp = builder.Build();
            Services = mauiApp.Services;
            return mauiApp;
        }
    }
}
