using Microsoft.Maui.Controls.Shapes;

namespace NotsAndroid;

// Ayarlar ekranı
public partial class MainPage
{
    // Her tema: zeminin 3 rengi + üst daire + alt daire
    static readonly (string Ad, string[] Renk)[] Temalar =
    {
        ("Okyanus", new[] { "#021B33", "#064A6E", "#0A7C8C", "#5000C8FF", "#402E6BD0" }),
        ("Gece", new[] { "#000000", "#020309", "#070A16", "#30202C58", "#28241640" }),
        ("Gün batımı", new[] { "#2A0E45", "#8E2F55", "#D9642F", "#60FFB03A", "#50E0447A" }),
        ("Orman", new[] { "#03140A", "#0B3A1F", "#1F6036", "#453FC878", "#409AB030" }),
        ("Mor", new[] { "#150530", "#3E1680", "#6E2FB5", "#50A55CFF", "#40E050E0" }),
        ("Gül", new[] { "#2B0512", "#7A1038", "#B8325E", "#50FF6E9C", "#40FF9A80" }),
        ("Gri", new[] { "#101113", "#272A30", "#464B55", "#40909AAC", "#355C6470" }),
    };
    static readonly string[] DuzRenkler =
    {
        "#000000", "#121212", "#2B2B2B", "#4A4A4A", "#6B7280", "#0B1D3A",
        "#1E3A8A", "#2563EB", "#0284C7", "#0E7490", "#0F766E", "#065F46",
        "#15803D", "#4D7C0F", "#A16207", "#C2410C", "#B91C1C", "#7F1D1D",
        "#BE185D", "#9D174D", "#86198F", "#6D28D9", "#4338CA", "#5B3A29",
    };

    static string DuzRenk
    {
        get => Preferences.Default.Get("DuzRenk", "");
        set => Preferences.Default.Set("DuzRenk", value);
    }

    static readonly string[] FontAdlari = Yazilar.Liste.Select(f => f.Ad).ToArray();
    static readonly (string Ad, string Renk)[] YaziRenkleri =
        { ("Beyaz", "#FFFFFF"), ("Krem", "#FFF1D0"), ("Buz", "#CFF4FF"), ("Pembe", "#FFD1E3"), ("Nane", "#D2FFE4") };
    static readonly (string Ad, string Renk)[] CamRenkleri =
        { ("Saydam", "#FFFFFF"), ("Mavi", "#40B4FF"), ("Pembe", "#FF5CA8"), ("Yeşil", "#4CE0A0"), ("Altın", "#FFC94D"), ("Siyah", "#000000") };
    static readonly string[] Siralamalar = { "En yeni", "En eski", "A → Z" };

    readonly List<Action> secimGuncelle = new();

    void AyarlariUygula()
    {
        var tema = Temalar[Ayarlar.Tema];
        Kok.Background = new LinearGradientBrush(new GradientStopCollection
        {
            new GradientStop(Color.FromArgb(tema.Renk[0]), 0f),
            new GradientStop(Color.FromArgb(tema.Renk[1]), 0.5f),
            new GradientStop(Color.FromArgb(tema.Renk[2]), 1f),
        }, new Point(0, 0), new Point(1, 1));

        bool resimVar = File.Exists(Ayarlar.Resim);
        bool duzVar = !resimVar && DuzRenk != "";
        if (duzVar) Kok.Background = new SolidColorBrush(Color.FromArgb(DuzRenk));
        ArkaResim.Source = resimVar ? ImageSource.FromFile(Ayarlar.Resim) : null;
        Karartma.BackgroundColor = Colors.Black;
        Karartma.IsVisible = resimVar;
        Karartma.Opacity = Ayarlar.Karartma;
        // Fotoğraf veya düz renk seçiliyken daireler görünmez
        Daire1.IsVisible = Daire2.IsVisible = Ayarlar.Daireler && !resimVar && !duzVar;
        Daire1.Fill = new SolidColorBrush(Color.FromArgb(tema.Renk[3]));
        Daire2.Fill = new SolidColorBrush(Color.FromArgb(tema.Renk[4]));

        Resources["YaziTipi"] = Ayarlar.Fontlar[Ayarlar.YaziTipi];
        Resources["YaziRengi"] = Color.FromArgb(YaziRenkleri[Ayarlar.YaziRengi].Renk);
        Resources["IcerikBoyu"] = Ayarlar.YaziBoyu;
        Resources["BaslikBoyu"] = Ayarlar.YaziBoyu + 3;
        Resources["CamDolgu"] = Color.FromArgb(CamRenkleri[Ayarlar.CamRengi].Renk)
            .WithAlpha((float)(Ayarlar.CamYogunlugu / 255));
        Resources["CamSekil"] = new RoundRectangle { CornerRadius = Ayarlar.Kose };

        // Dile göre sabit yazılar
        FlowDirection = Dil.SagdanSola ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        NotlarListesi.EmptyView = Dil.T("Henüz not yok");
        BaslikEntry.Placeholder = Dil.T("Not başlığı...");
        IcerikEditor.Placeholder = Dil.T("Buraya notunu yaz...");
        KaydetYazi.Text = "✓ " + Dil.T("Kaydet");

        // Alt çubuk yeniden çizilsin
        Nav.Handler?.UpdateValue(nameof(CamNav.Secili));
        KlasorDurumuGuncelle();
        Yenile();
    }

    void AyarlariKur()
    {
        AyarListesi.Children.Clear();
        secimGuncelle.Clear();

        Baslik("Dil");
        Secenekler(Dil.Adlar, () => Dil.Secili, i =>
        {
            Dil.Secili = i;
            AyarlariKur();
            SayfaBasligi.Text = Dil.T("Ayarlar");
            // Dil değişince açık editörün etiketlerini de tazele
            if (editorAcik)
            {
                ModEtiketleri();
                if (cizimModu) StudyoGuncelle();
            }
        });

        Baslik("Temalar");
        Secenekler(Temalar.Select(t => t.Ad).ToArray(),
            () => File.Exists(Ayarlar.Resim) || DuzRenk != "" ? -1 : Ayarlar.Tema,
            i => { Ayarlar.Tema = i; Ayarlar.Resim = ""; DuzRenk = ""; });
        Anahtar("Daireler", Ayarlar.Daireler, v => Ayarlar.Daireler = v);

        Baslik("Düz renk");
        RenkPaleti();
        KendiRengin();

        Baslik("Fotoğraf");
        Dugme("🖼 " + Dil.T("Arka plan görseli seç"), async () => await ResimSec());
        Dugme("↩ " + Dil.T("Varsayılana sıfırla"), async () => await ArkaPlanSifirla());
        Surgu("Fotoğraf karartma", 0, 0.8, Ayarlar.Karartma, v => Ayarlar.Karartma = v);

        Baslik("Yazı tipi");
        Secenekler(FontAdlari, () => Ayarlar.YaziTipi, i => Ayarlar.YaziTipi = i, Ayarlar.Fontlar);
        Surgu("Yazı boyutu", 12, 24, Ayarlar.YaziBoyu, v => Ayarlar.YaziBoyu = v);
        Baslik("Yazı rengi");
        Secenekler(YaziRenkleri.Select(t => t.Ad).ToArray(), () => Ayarlar.YaziRengi, i => Ayarlar.YaziRengi = i);

        Baslik("Cam");
        Secenekler(CamRenkleri.Select(t => t.Ad).ToArray(), () => Ayarlar.CamRengi, i => Ayarlar.CamRengi = i);
        Surgu("Cam yoğunluğu", 10, 140, Ayarlar.CamYogunlugu, v => Ayarlar.CamYogunlugu = v);
        Surgu("Köşe yuvarlaklığı", 0, 36, Ayarlar.Kose, v => Ayarlar.Kose = v);
        Surgu("Mercek gücü", 0, 1.4, Ayarlar.Mercek, v => Ayarlar.Mercek = v);
        Surgu("Alt çubuk koyuluğu", 80, 255, Ayarlar.CubukKoyulugu, v => Ayarlar.CubukKoyulugu = v);

        Baslik("Klasörler");
        KlasorHaplar();
        Dugme("Yeni klasör", async () => await KlasorEkle());

        Baslik("Notlar");
        Secenekler(Siralamalar, () => Ayarlar.Siralama, i => Ayarlar.Siralama = i);
        Anahtar("Tarihi göster", Ayarlar.TarihGoster, v => Ayarlar.TarihGoster = v);
        Anahtar("Titreşim", Ayarlar.Titresim, v => Ayarlar.Titresim = v);

        Dugme("Varsayılana dön", () =>
        {
            int dil = Dil.Secili;
            string pin = Preferences.Default.Get("Pin", "");
            Preferences.Default.Clear();
            Dil.Secili = dil;
            Preferences.Default.Set("Pin", pin);
            AyarlariKur();
            AyarlariUygula();
            return Task.CompletedTask;
        });
    }

    void DuzRenkSec(string renk)
    {
        DuzRenk = renk;
        Ayarlar.Resim = "";
        SecimleriGoster();
        AyarlariUygula();
    }

    void RenkPaleti()
    {
        var satir = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap };
        foreach (var renk in DuzRenkler)
        {
            var kutu = new Border
            {
                WidthRequest = 44, HeightRequest = 44, Margin = new Thickness(0, 0, 10, 10),
                BackgroundColor = Color.FromArgb(renk),
                StrokeShape = new RoundRectangle { CornerRadius = 22 }
            };
            var dokun = new TapGestureRecognizer();
            dokun.Tapped += (s, e) => DuzRenkSec(renk);
            kutu.GestureRecognizers.Add(dokun);
            secimGuncelle.Add(() =>
            {
                bool secili = DuzRenk == renk;
                kutu.Stroke = Color.FromArgb(secili ? "#FFFFFF" : "#60FFFFFF");
                kutu.StrokeThickness = secili ? 4 : 1;
            });
            satir.Children.Add(kutu);
        }
        AyarListesi.Children.Add(satir);
        SecimleriGoster();
    }

    // Üç sürgüyle istenen her renk
    void KendiRengin()
    {
        double ton = Preferences.Default.Get("Ton", 0.6);
        double canlilik = Preferences.Default.Get("Canlilik", 0.6);
        double parlaklik = Preferences.Default.Get("Parlaklik", 0.25);

        void Uygula()
        {
            Preferences.Default.Set("Ton", ton);
            Preferences.Default.Set("Canlilik", canlilik);
            Preferences.Default.Set("Parlaklik", parlaklik);
            DuzRenkSec(Color.FromHsla(ton, canlilik, parlaklik).ToArgbHex());
        }

        Surgu("Kendi rengin: ton", 0, 1, ton, v => { ton = v; Uygula(); });
        Surgu("Canlılık", 0, 1, canlilik, v => { canlilik = v; Uygula(); });
        Surgu("Parlaklık", 0, 0.7, parlaklik, v => { parlaklik = v; Uygula(); });
    }

    // Telefon galerisinden fotoğraf seçer (MediaPicker) ve uygulama belleğine kopyalar
    async Task<string?> GaleriResmiSec(string onad)
    {
        try
        {
#pragma warning disable CS0618 // PickPhotoAsync bilerek kullanılıyor (tek fotoğraf seçimi)
            var foto = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions { Title = Dil.T("Galeriden görsel seç") });
#pragma warning restore CS0618
            if (foto == null) return null;

            string hedef = System.IO.Path.Combine(FileSystem.AppDataDirectory, $"{onad}_{DateTime.Now.Ticks}.jpg");
            using (var kaynak = await foto.OpenReadAsync())
            using (var yeni = File.Create(hedef))
                await kaynak.CopyToAsync(yeni);
            return hedef;
        }
        catch (Exception)
        {
            await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Fotoğraf açılamadı."), Dil.T("Tamam"));
            return null;
        }
    }

    // Seçilen fotoğraf ayarlara kaydedilir; her açılışta ArkaResim katmanına otomatik yüklenir
    async Task ResimSec()
    {
        string? hedef = await GaleriResmiSec("arka");
        if (hedef == null) return;

        if (File.Exists(Ayarlar.Resim)) File.Delete(Ayarlar.Resim);
        Ayarlar.Resim = hedef;
        DuzRenk = "";
        SecimleriGoster();
        AyarlariUygula();
    }

    // Arka planı varsayılana döndürür: görsel silinir, karartma varsayılan değere çekilir
    async Task ArkaPlanSifirla()
    {
        if (File.Exists(Ayarlar.Resim)) File.Delete(Ayarlar.Resim);
        Ayarlar.Resim = "";
        DuzRenk = "";
        Ayarlar.Karartma = 0.3;
        AyarlariKur();
        AyarlariUygula();
        await Task.CompletedTask;
    }

    void SecimleriGoster()
    {
        foreach (var guncelle in secimGuncelle) guncelle();
    }

    void Baslik(string yazi) => AyarListesi.Children.Add(new Label
    {
        Text = Dil.T(yazi), TextColor = Colors.White, FontSize = 18,
        FontAttributes = FontAttributes.Bold, Margin = new Thickness(4, 10, 0, 0)
    });

    Border Hap(string yazi, string? font = null)
    {
        var etiket = new Label { Text = Dil.T(yazi), TextColor = Colors.White, FontSize = 14, HorizontalTextAlignment = TextAlignment.Center };
        if (font != null) etiket.FontFamily = font;
        return new Border
        {
            Content = etiket, Padding = new Thickness(12, 8), Margin = new Thickness(0, 0, 8, 8),
            StrokeThickness = 0, BackgroundColor = Color.FromArgb("#2CFFFFFF"),
            StrokeShape = new RoundRectangle { CornerRadius = 18 }
        };
    }

    void Secenekler(string[] adlar, Func<int> secili, Action<int> sec, string[]? fontlar = null)
    {
        var satir = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap };
        for (int i = 0; i < adlar.Length; i++)
        {
            int no = i;
            var hap = Hap(adlar[i], fontlar?[i]);
            var dokun = new TapGestureRecognizer();
            dokun.Tapped += (s, e) =>
            {
                sec(no);
                SecimleriGoster();
                AyarlariUygula();
            };
            hap.GestureRecognizers.Add(dokun);
            secimGuncelle.Add(() => hap.BackgroundColor = Color.FromArgb(secili() == no ? "#9000D2FF" : "#2CFFFFFF"));
            satir.Children.Add(hap);
        }
        AyarListesi.Children.Add(satir);
        SecimleriGoster();
    }

    void Dugme(string yazi, Func<Task> islem)
    {
        var hap = Hap(yazi);
        var dokun = new TapGestureRecognizer();
        dokun.Tapped += async (s, e) => await islem();
        hap.GestureRecognizers.Add(dokun);
        AyarListesi.Children.Add(hap);
    }

    void Surgu(string yazi, double en_az, double en_cok, double deger, Action<double> degisti)
    {
        AyarListesi.Children.Add(new Label { Text = Dil.T(yazi), TextColor = Colors.White, FontSize = 14, Margin = new Thickness(4, 0) });
        var surgu = new Slider { Maximum = en_cok, Minimum = en_az, Value = deger, MinimumTrackColor = Color.FromArgb("#00D2FF") };
        surgu.ValueChanged += (s, e) =>
        {
            degisti(e.NewValue);
            AyarlariUygula();
        };
        AyarListesi.Children.Add(surgu);
    }

    void Anahtar(string yazi, bool acik, Action<bool> degisti)
    {
        var satir = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            Margin = new Thickness(4, 0)
        };
        satir.Add(new Label { Text = Dil.T(yazi), TextColor = Colors.White, FontSize = 14, VerticalOptions = LayoutOptions.Center });
        var dugme = new Switch { IsToggled = acik, OnColor = Color.FromArgb("#00D2FF") };
        dugme.Toggled += (s, e) =>
        {
            degisti(e.Value);
            AyarlariUygula();
        };
        satir.Add(dugme, 1);
        AyarListesi.Children.Add(satir);
    }
}
