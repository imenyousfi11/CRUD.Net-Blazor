using MonAppFrontend.Services;
using BlazorBootstrap;

namespace MonAppFrontend;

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

        builder.Services.AddMauiBlazorWebView();

        // HttpClient pour appeler l'API backend
        builder.Services.AddHttpClient<IEtablissementApiService, EtablissementApiService>(client =>
        {
            client.BaseAddress = new Uri("http://localhost:5139");
        });
        builder.Services.AddHttpClient<ISocieteApiService, SocieteApiService>(client =>
        {
            client.BaseAddress = new Uri("http://localhost:5139");
        });

        

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        return builder.Build();
    }
}