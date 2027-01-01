namespace NotsAndroid;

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
                fonts.AddFont("Poppins.ttf", "Poppins");
                fonts.AddFont("Montserrat.ttf", "Montserrat");
                fonts.AddFont("Lora.ttf", "Lora");
                fonts.AddFont("Anton.ttf", "Anton");
                fonts.AddFont("ArchivoBlack.ttf", "ArchivoBlack");
                fonts.AddFont("Bitter.ttf", "Bitter");
                fonts.AddFont("Cardo.ttf", "Cardo");
                fonts.AddFont("ComicRelief.ttf", "ComicRelief");
                fonts.AddFont("CrimsonText.ttf", "CrimsonText");
                fonts.AddFont("FiraSans.ttf", "FiraSans");
                fonts.AddFont("AnonymousPro.ttf", "AnonymousPro");
                fonts.AddFont("DMSans.ttf", "DMSans");
                fonts.AddFont("Chorus.otf", "Chorus");
            })
            .ConfigureMauiHandlers(handlers =>
            {
#if ANDROID
                handlers.AddHandler(typeof(CamNav), typeof(CamNavHandler));
                handlers.AddHandler(typeof(CamMenu), typeof(CamMenuHandler));
#endif
            });

        return builder.Build();
    }
}
