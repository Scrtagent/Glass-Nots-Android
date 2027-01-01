namespace NotsAndroid;

// Glass UI yeniden tasarımı: cam üst bar, yüzen araç çubuğu ve klasör hapsi durumu.
// Mevcut tüm C# özellikleri aynen korunur; bu dosya yalnızca yeni XAML
// öğelerine bağlanan geri çağırımları içerir.
public partial class MainPage
{
    // ---- Cam üst bar ----
    void Geri_Tapped(object? sender, EventArgs e)
    {
        // Editörden çıkılırken ana sayfa kapsayıcısı ve not listesi kesinlikle görünür olur
        if (editorAcik)
        {
            ListeAlani.IsVisible = true;
            NotlarListesi.IsVisible = true;
        }
        OnBackButtonPressed();
    }

    async void KlasorHapi_Tapped(object? sender, EventArgs e)
    {
        string? secilenAd = await KlasorSecAsync(Dil.T("Klasör"));
        if (secilenAd == null) return;
        if (editorAcik) klasor = secilenAd;
        else
        {
            klasorFiltresi = secilenAd;
            Yenile();
        }
        KlasorDurumuGuncelle();
    }

    void Sabitle_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        sabit = !sabit;
        KlasorDurumuGuncelle();
    }

    async void Kilitle_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        if (!kilitli && !await PinHazirla()) return;
        kilitli = !kilitli;
        KlasorDurumuGuncelle();
    }

    async void Paylas_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        TaslagiKaydet();
        if (duzenlenen != null) await Paylas(duzenlenen);
    }

    // ---- Yüzen cam araç çubuğu: mod geçişleri ----
    void ModMetin_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        cizimModu = false;
        IcerikEditor.Unfocus();
        BaslikEntry.Unfocus();
        ModGoster();
    }

    void ModListe_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        maddeler.Add(new Madde());
        cizimModu = false;
        ModGoster();
        MaddeleriKur();
    }

    void ModCizim_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        cizimModu = !cizimModu;
        IcerikEditor.Unfocus();
        BaslikEntry.Unfocus();
        ModGoster();
    }

    async void ModResim_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        await FotoEkle();
    }

    // Kağıt rengi menüsü: Beyaz / Krem / Siyah + galeriden özel kağıt görseli
    async void ModStil_Tapped(object? sender, EventArgs e)
    {
        if (!editorAcik) return;
        var secenekler = new[] { Dil.T("Beyaz"), Dil.T("Krem"), Dil.T("Siyah"), "🖼 " + Dil.T("Galeriden görsel seç") };
        int secim = await Pencere(Dil.T("Kağıt rengi"), "", secenekler, null);
        if (secim < 0 || secim >= secenekler.Length) return;

        if (secim < 3)
        {
            editorKagit = secim;
            editorKagitGorsel = "";
            editorKagitKoyu = false;
        }
        else
        {
            string? yol = await GaleriResmiSec("kagit");
            if (yol == null) return;
            editorKagitGorsel = yol;
            editorKagitKoyu = KagitKoyuMu(yol);
        }
        // Yazı ve kalem rengi kâğıdın koyuluğuna göre uyarlanır
        kalemRengi = KagitKoyu ? "#FFFFFF" : "#111111";
        YaziUygula();
        ModGoster();
    }

    // ---- Durum senkronu: üst bar ve yüzen çubuğu görünene göre hazırlar ----
    void KlasorDurumuGuncelle()
    {
        EditorDugmeleri.IsVisible = editorAcik;
        GeriDugmesi.IsVisible = acikPencere != null || stilEkrani != null ||
            Menu.IsVisible || editorAcik || AyarPaneli.IsVisible;
        KlasorHapYazi.Text = "📁 " + Dil.T(editorAcik ? klasor : klasorFiltresi);
        SabitleDugmesi.Opacity = sabit ? 1 : 0.5;
        KilitleDugmesi.Opacity = kilitli ? 1 : 0.5;
        KilitIkon.Text = kilitli ? "🔒" : "🔓";
        StilGuncelle();
    }

    // Not rengi seçiliyse Stil düğmesi o renge boyanır
    void StilGuncelle()
    {
        if (Resources.TryGetValue("CamDolgu", out var cam) && cam is Color camRengi)
            StilDugmesi.BackgroundColor = notRengi == "" ? camRengi : Color.FromArgb(notRengi);
    }
}