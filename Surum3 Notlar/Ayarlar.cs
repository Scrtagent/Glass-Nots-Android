namespace NotsAndroid;

// Kullanıcının seçtikleri telefonda saklanır
public static class Ayarlar
{
    public static int Tema { get => Al(nameof(Tema), 0); set => Yaz(nameof(Tema), value); }
    public static int YaziTipi { get => Al(nameof(YaziTipi), 0); set => Yaz(nameof(YaziTipi), value); }
    public static int YaziRengi { get => Al(nameof(YaziRengi), 0); set => Yaz(nameof(YaziRengi), value); }
    public static int CamRengi { get => Al(nameof(CamRengi), 0); set => Yaz(nameof(CamRengi), value); }
    public static int Siralama { get => Al(nameof(Siralama), 0); set => Yaz(nameof(Siralama), value); }

    public static double YaziBoyu { get => Al(nameof(YaziBoyu), 15.0); set => Yaz(nameof(YaziBoyu), value); }
    public static double CamYogunlugu { get => Al(nameof(CamYogunlugu), 40.0); set => Yaz(nameof(CamYogunlugu), value); }
    public static double Kose { get => Al(nameof(Kose), 24.0); set => Yaz(nameof(Kose), value); }
    public static double Karartma { get => Al(nameof(Karartma), 0.3); set => Yaz(nameof(Karartma), value); }
    public static double Mercek { get => Al(nameof(Mercek), 1.0); set => Yaz(nameof(Mercek), value); }
    public static double CubukKoyulugu { get => Al(nameof(CubukKoyulugu), 215.0); set => Yaz(nameof(CubukKoyulugu), value); }

    public static bool Daireler { get => Preferences.Default.Get(nameof(Daireler), true); set => Preferences.Default.Set(nameof(Daireler), value); }
    public static bool Titresim { get => Preferences.Default.Get(nameof(Titresim), true); set => Preferences.Default.Set(nameof(Titresim), value); }
    public static bool TarihGoster { get => Preferences.Default.Get(nameof(TarihGoster), true); set => Preferences.Default.Set(nameof(TarihGoster), value); }

    public static string Resim { get => Preferences.Default.Get(nameof(Resim), ""); set => Preferences.Default.Set(nameof(Resim), value); }

    public static readonly string[] Fontlar = Yazilar.Liste.Select(y => y.Aile).ToArray();

    static int Al(string ad, int yoksa) => Preferences.Default.Get(ad, yoksa);
    static double Al(string ad, double yoksa) => Preferences.Default.Get(ad, yoksa);
    static void Yaz(string ad, int deger) => Preferences.Default.Set(ad, deger);
    static void Yaz(string ad, double deger) => Preferences.Default.Set(ad, deger);

#if ANDROID
    // Alt çubuk ve cam menüdeki yazı tipi
    public static Android.Graphics.Typeface? Harf =>
        Yazilar.Harf(Fontlar[Math.Clamp(YaziTipi, 0, Fontlar.Length - 1)], true);
#endif
}
