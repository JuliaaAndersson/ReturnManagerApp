using Microsoft.Extensions.Logging;
using ReturnManager.Application.Interfaces;
using ReturnManager.Application.Services;
using ReturnManager.Repositories;



namespace ReturnManager
{
    public static class MauiProgram
    {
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

#if DEBUG
    		builder.Logging.AddDebug();

            //Registrerar tjänster för Dependency Injection
#endif
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IProductRepository, ProductRepositoryMongoDb>();



            return builder.Build();
        }
    }
}
