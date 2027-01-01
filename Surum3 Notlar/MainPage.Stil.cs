using Microsoft.Maui.Controls.Shapes;

namespace NotsAndroid;

// "Not stili" ekranı: kâğıt, düzen, kapak, PDF
public partial class MainPage
{
    static readonly (string Ad, int[] No)[] Kategoriler =
    {
        ("Temel", new[] { 0, 1, 2, 3, 4, 5, 6 }),
        ("Akademik", new[] { 7, 1, 4 }),
        ("Planlayıcılar", new[] { 8, 9, 10 }),
        ("Günlükler", new[] { 11, 6, 1 }),
    };
    static readonly (string Ad, float Oran)[] Duzenler = { ("Portre", 1.414f), ("Yatay", 0.707f), ("Uzun", 2.1f) };
    static readonly string[] KagitAdlari = { "Beyaz", "Krem", "Siyah" };

    View? stilEkrani;
    int stilKategori, stilSablon, stilRenk, stilDuzen;
    string stilKapak = "";

    void StilAc()
    {
        if (editorAcik) ListeGoster(favoriModu);
        Nav.Secili = 1;
        stilKategori = stilSablon = stilRenk = stilDuzen = 0;
        stilKapak = "";
        StilCiz();
    }

    void StilKapat()
    {
        if (stilEkrani != null) Kok.Children.Remove(stilEkrani);
        stilEkrani = null;
        Nav.Secili = favoriModu ? 2 : 0;
        if (AyarPaneli.IsVisible) Nav.Secili = 3;
    }

    void StilCiz()
    {
        if (stilEkrani != null) Kok.Children.Remove(stilEkrani);

        var liste = new VerticalStackLayout { Spacing = 10 };

        var ust = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        ust.Add(new Label { Text = Dil.T("Not stili"), TextColor = Colors.White, FontSize = 24, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center }, 0, 0);
        ust.Add(Dugmecik("✕", StilKapat), 1, 0);
        liste.Add(ust);

        var ekler = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap };
        ekler.Add(Dugmecik("🖼 " + Dil.T("Kapak ekle"), async () =>
        {
            stilKapak = await DosyaKopyala(FilePickerFileType.Images, "kapak", ".jpg") ?? stilKapak;
            StilCiz();
        }, stilKapak != ""));
        ekler.Add(Dugmecik("📄 " + Dil.T("PDF içe aktar"), async () => await PdfIceAktar()));
        liste.Add(ekler);

        liste.Add(StilSatiri(Duzenler.Select(d => d.Ad).ToArray(), stilDuzen, i => stilDuzen = i));
        liste.Add(StilSatiri(KagitAdlari, stilRenk, i => stilRenk = i));
        liste.Add(StilSatiri(Kategoriler.Select(k => k.Ad).ToArray(), stilKategori, i => stilKategori = i));

        var sablonlar = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap, JustifyContent = Microsoft.Maui.Layouts.FlexJustify.SpaceAround };
        foreach (int no in Kategoriler[stilKategori].No)
        {
            var onizleme = new GraphicsView
            {
                WidthRequest = 90, HeightRequest = 126, InputTransparent = true,
                Drawable = new CizimKagidi { Sablon = no, KagitRengi = stilRenk }
            };
            var cerceve = new Border
            {
                Content = onizleme, Padding = 3, StrokeThickness = no == stilSablon ? 3 : 1,
                Stroke = Color.FromArgb(no == stilSablon ? "#00D2FF" : "#50FFFFFF"),
                StrokeShape = new RoundRectangle { CornerRadius = 10 }
            };
            var oge = new VerticalStackLayout { Spacing = 4, Margin = new Thickness(0, 0, 0, 12), WidthRequest = 104 };
            oge.Add(cerceve);
            oge.Add(new Label { Text = Dil.T(CizimKagidi.Sablonlar[no]), TextColor = Colors.White, FontSize = 12, HorizontalTextAlignment = TextAlignment.Center });
            int secilenNo = no;
            Dokun(oge, () => { stilSablon = secilenNo; StilCiz(); });
            sablonlar.Add(oge);
        }
        liste.Add(sablonlar);

        var olustur = Dugmecik(Dil.T("Oluştur"), () =>
        {
            var kapak = stilKapak;
            int sablon = stilSablon, renk = stilRenk;
            float oran = Duzenler[stilDuzen].Oran;
            StilKapat();
            // Editör açılmadan önce ana sayfa kapsayıcısı ve not listesi kesinlikle gizlenir
            ListeAlani.IsVisible = false;
            NotlarListesi.IsVisible = false;
            EditorGoster(null);
            editorSablon = sablon;
            editorKagit = renk;
            editorOran = oran;
            editorKapak = kapak;
            SayfaSec(0);
            kalemRengi = renk == 2 ? "#FFFFFF" : "#111111";
            // Kâğıt seçildiyse doğrudan yazma kalemiyle aç
            cizimModu = sablon != 0 || renk != 0 || oran != 1.414f;
            YaziUygula();
            AraclariKur();
            ModGoster();
        }, true);

        var govde = new Grid { RowDefinitions = { new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) }, RowSpacing = 8 };
        govde.Add(new ScrollView { Content = liste }, 0, 0);
        govde.Add(olustur, 0, 1);

        var kart = new Border
        {
            Content = govde, Padding = 16, Margin = new Thickness(10, 40, 10, 16),
            BackgroundColor = Color.FromArgb("#F2161D28"), Stroke = Color.FromArgb("#70FFFFFF"),
            StrokeShape = new RoundRectangle { CornerRadius = 34 }
        };
        var katman = new Grid();
        katman.Add(new ContentView { BackgroundColor = Color.FromArgb("#01000000") });
        katman.Add(kart);
        stilEkrani = katman;
        Kok.Children.Add(katman);
    }

    FlexLayout StilSatiri(string[] adlar, int secili, Action<int> sec)
    {
        var satir = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap };
        for (int i = 0; i < adlar.Length; i++)
        {
            int no = i;
            satir.Add(Dugmecik(Dil.T(adlar[i]), () => { sec(no); StilCiz(); }, i == secili));
        }
        return satir;
    }

    async Task<string?> DosyaKopyala(FilePickerFileType tur, string ad, string uzanti)
    {
        try
        {
            var dosya = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = tur });
            if (dosya == null) return null;
            string hedef = System.IO.Path.Combine(FileSystem.AppDataDirectory, $"{ad}_{DateTime.Now.Ticks}{uzanti}");
            using (var kaynak = await dosya.OpenReadAsync())
            using (var yeni = File.Create(hedef))
                await kaynak.CopyToAsync(yeni);
            return hedef;
        }
        catch (Exception)
        {
            await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Dosya açılamadı."), Dil.T("Tamam"));
            return null;
        }
    }

    async Task PdfIceAktar()
    {
        string? pdf = await DosyaKopyala(FilePickerFileType.Pdf, "belge", ".pdf");
        if (pdf == null) return;
        try
        {
            float oran = 1.414f;
            var sayfalar = await Task.Run(() => Pdf.Ac(pdf, out oran));
            File.Delete(pdf);
            if (sayfalar.Count == 0) throw new InvalidDataException();

            StilKapat();
            // Editör açılmadan önce ana sayfa kapsayıcısı ve not listesi kesinlikle gizlenir
            ListeAlani.IsVisible = false;
            NotlarListesi.IsVisible = false;
            EditorGoster(null);
            BaslikEntry.Text = "PDF " + DateTime.Now.ToString("d/M HH:mm");
            editorOran = oran;
            editorKapak = sayfalar[0].Zemin;
            this.sayfalar = sayfalar;
            SayfaSec(0);
            cizimModu = true;
            AraclariKur();
            ModGoster();
            TaslagiKaydet();
        }
        catch (Exception)
        {
            await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Dosya açılamadı."), Dil.T("Tamam"));
        }
    }
}
