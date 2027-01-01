namespace NotsAndroid;

// Uygulamadaki bütün yazı tipleri
public static class Yazilar
{
    // (görünen ad, XAML adı, dosya ya da sistem adı)
    public static readonly (string Ad, string Aile, string Dosya)[] Liste =
    {
        ("Normal", "OpenSansRegular", "sans-serif"),
        ("Klasik", "serif", "serif"),
        ("Daktilo", "monospace", "monospace"),
        ("El yazısı", "cursive", "cursive"),
        ("Rahat", "casual", "casual"),
        ("Dar", "sans-serif-condensed", "sans-serif-condensed"),
        ("İnce", "sans-serif-light", "sans-serif-light"),
        ("Poppins", "Poppins", "Poppins.ttf"),
        ("Montserrat", "Montserrat", "Montserrat.ttf"),
        ("Lora", "Lora", "Lora.ttf"),
        ("Anton", "Anton", "Anton.ttf"),
        ("Archivo Black", "ArchivoBlack", "ArchivoBlack.ttf"),
        ("Bitter", "Bitter", "Bitter.ttf"),
        ("Cardo", "Cardo", "Cardo.ttf"),
        ("Comic", "ComicRelief", "ComicRelief.ttf"),
        ("Crimson", "CrimsonText", "CrimsonText.ttf"),
        ("Fira Sans", "FiraSans", "FiraSans.ttf"),
        ("Anonymous Pro", "AnonymousPro", "AnonymousPro.ttf"),
        ("DM Sans", "DMSans", "DMSans.ttf"),
        ("Kaligrafi", "Chorus", "Chorus.otf"),
    };

#if ANDROID
    public static Android.Graphics.Typeface? Harf(string aile, bool kalin = false)
    {
        var stil = kalin ? Android.Graphics.TypefaceStyle.Bold : Android.Graphics.TypefaceStyle.Normal;
        string dosya = Liste.FirstOrDefault(y => y.Aile == aile).Dosya ?? "sans-serif";
        if (!dosya.Contains('.'))
            return Android.Graphics.Typeface.Create(dosya, stil);
        var temel = Android.Graphics.Typeface.CreateFromAsset(Android.App.Application.Context.Assets, dosya);
        return Android.Graphics.Typeface.Create(temel, stil);
    }
#endif
}
