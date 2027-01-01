using System.Text.Json;

namespace NotsAndroid;

// Klasör yönetimi: kullanıcı tanımlı klasörler, ekleme/düzenleme/silme
public partial class MainPage
{
    string klasorDosyaYolu = Path.Combine(FileSystem.AppDataDirectory, "klasorler.json");
    List<KlasorModel> klasorler = new();

    static readonly string[] EmojiPasifi = { "📁", "💼", "🎓", "🏠", "💡", "📚", "✈️", "🛒", "❤️", "⚽", "🎵", "💰" };
    static readonly string[] KlasorRenkleri = { "#0091FF", "#E5484D", "#30A46C", "#F5A623", "#8E4EC6", "#0EA5B7" };

    // Klasör adları ("Tümü" ve "Çöp kutusu" sanal klasörlerdir, listede yok)
    string[] KlasorAdlari => klasorler.Select(k => k.Ad).ToArray();

    void KlasorleriYukle()
    {
        if (File.Exists(klasorDosyaYolu))
            klasorler = JsonSerializer.Deserialize<List<KlasorModel>>(File.ReadAllText(klasorDosyaYolu)) ?? new();

        // İlk açılış: dört varsayılan klasör oluşturulur
        if (klasorler.Count == 0)
            klasorler = new()
            {
                new() { Ad = "Genel", Emoji = "📁" },
                new() { Ad = "İş", Emoji = "💼" },
                new() { Ad = "Okul", Emoji = "🎓" },
                new() { Ad = "Kişisel", Emoji = "🏠" },
            };

        // "Genel" yedek klasördür, hiçbir koşulda eksik kalamaz
        if (!klasorler.Any(k => k.Ad == "Genel"))
            klasorler.Insert(0, new KlasorModel { Ad = "Genel", Emoji = "📁" });

        KlasorleriKaydet();
    }

    void KlasorleriKaydet() => File.WriteAllText(klasorDosyaYolu, JsonSerializer.Serialize(klasorler));

    // Tek satırlık metin sorar (DisplayPromptAsync yalnızca parola girişi içindir)
    async Task<string?> MetinSor(string baslik, string ipucu)
    {
        var kutu = new Entry
        {
            TextColor = Colors.White, PlaceholderColor = Color.FromArgb("#80FFFFFF"),
            Placeholder = Dil.T(ipucu)
        };
        return await Pencere(Dil.T(baslik), "", new[] { Dil.T("İptal"), Dil.T("Tamam") }, kutu) == 1
            ? (kutu.Text ?? "").Trim() : null;
    }

    async Task KlasorEkle()
    {
        string? ad = await MetinSor("Yeni klasör", "Klasör adı");
        if (string.IsNullOrWhiteSpace(ad)) return;
        if (klasorler.Any(k => k.Ad.Equals(ad, StringComparison.CurrentCultureIgnoreCase)))
        {
            await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Bu klasör zaten var."), Dil.T("Tamam"));
            return;
        }

        int i = klasorler.Count;
        klasorler.Add(new KlasorModel
        {
            Ad = ad,
            Emoji = EmojiPasifi[i % EmojiPasifi.Length],
            Renk = KlasorRenkleri[i % KlasorRenkleri.Length]
        });
        KlasorleriKaydet();
        KlasorYenile();
    }

    // Klasör hapına dokunma/basılı tutma: yeniden adlandır / emoji değiştir / sil
    async Task KlasorDuzenle(KlasorModel k)
    {
        string adlandir = Dil.T("Yeniden adlandır"), emojiAd = Dil.T("Emoji değiştir"), sil = Dil.T("Sil");
        string baslik = k.Emoji + " " + Dil.T(k.Ad);

        // "Genel" ne adlandırılır ne silinir; yalnızca emojisi değişebilir
        string? secim = k.Ad == "Genel"
            ? await DisplayActionSheetAsync(baslik, Dil.T("İptal"), null, emojiAd)
            : await DisplayActionSheetAsync(baslik, Dil.T("İptal"), sil, adlandir, emojiAd);

        if (secim == adlandir) await KlasorYenidenAdlandir(k);
        else if (secim == emojiAd) await KlasorEmojiSec(k);
        else if (secim == sil) await KlasorSil(k);
    }

    async Task KlasorYenidenAdlandir(KlasorModel k)
    {
        string? ad = await MetinSor("Yeniden adlandır", "Klasör adı");
        if (string.IsNullOrWhiteSpace(ad) || ad == k.Ad) return;
        if (klasorler.Any(x => x.Ad.Equals(ad, StringComparison.CurrentCultureIgnoreCase)))
        {
            await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Bu klasör zaten var."), Dil.T("Tamam"));
            return;
        }

        // Notların klasör bağlantısı da taşınır
        string eski = k.Ad;
        foreach (var n in notlar.Where(n => n.Klasor == eski)) n.Klasor = ad;
        k.Ad = ad;
        if (klasorFiltresi == eski) klasorFiltresi = ad;
        KlasorleriKaydet();
        DosyayaYaz();
        KlasorYenile();
    }

    async Task KlasorEmojiSec(KlasorModel k)
    {
        string? secim = await DisplayActionSheetAsync(Dil.T("Emoji değiştir"), Dil.T("İptal"), null, EmojiPasifi.Take(8).ToArray());
        if (secim == null) return;
        k.Emoji = secim;
        KlasorleriKaydet();
        KlasorYenile();
    }

    async Task KlasorSil(KlasorModel k)
    {
        if (!await DisplayAlertAsync(Dil.T("Sil"),
                Dil.T("Klasör silinsin mi?") + "\n" + Dil.T("Notlar \"Genel\" klasörüne taşınacak."),
                Dil.T("Evet"), Dil.T("İptal"))) return;

        foreach (var n in notlar.Where(n => n.Klasor == k.Ad)) n.Klasor = "Genel";
        klasorler.Remove(k);
        if (klasorFiltresi == k.Ad) klasorFiltresi = "Tümü";
        KlasorleriKaydet();
        DosyayaYaz();
        KlasorYenile();
    }

    // Klasör seçici (editör araç çubuğu ve bağlam menüsü ortak kullanır)
    async Task<string?> KlasorSecAsync(string baslik)
    {
        if (klasorler.Count == 0) return null;
        var adlar = klasorler.Select(k => k.Emoji + " " + Dil.T(k.Ad)).ToArray();
        string? secim = await DisplayActionSheetAsync(Dil.T(baslik), Dil.T("İptal"), null, adlar);
        if (secim == null) return null;
        int i = Array.IndexOf(adlar, secim);
        return i < 0 ? null : klasorler[i].Ad;
    }

    // Bağlam menüsündeki "Klasöre taşı"
    async Task KlasoreTasi(NotModel n)
    {
        string? ad = await KlasorSecAsync("Klasöre taşı");
        if (ad == null || ad == n.Klasor) return;
        n.Klasor = ad;
        DosyayaYaz();
        Yenile();
    }

    // Etiket düzenleme (virgülle ayrılmış; Faz 5'teki arama için temel)
    async Task EtiketDuzenle(NotModel n)
    {
        string? metin = await MetinSor("Etiketler", "Etiketleri virgülle ayır");
        if (metin == null) return;
        n.Etiketler = metin.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                           .Select(t => t.TrimStart('#')).Where(t => t != "")
                           .Distinct(StringComparer.CurrentCultureIgnoreCase)
                           .ToList();
        DosyayaYaz();
        Yenile();
    }

    // Liste çubuğu ve ayarlar ekranı klasör değişikliklerden sonra tazelenir
    void KlasorYenile()
    {
        Yenile();
        if (AyarPaneli.IsVisible) AyarlariKur();
    }

    // Listedeki klasör çubuğu (eski sabit sürünün dinamik hâli)
    void KlasorleriKur()
    {
        KlasorCubugu.Children.Clear();

        void Sanal(string yazi, string filtre)
        {
            var dugme = Dugmecik(yazi, () => { klasorFiltresi = filtre; Yenile(); }, klasorFiltresi == filtre);
            KlasorCubugu.Children.Add(dugme);
        }

        Sanal(Dil.T("Tümü"), "Tümü");

        foreach (var k in klasorler)
        {
            var dugme = Dugmecik(k.Emoji + " " + Dil.T(k.Ad),
                () => { klasorFiltresi = k.Ad; Yenile(); }, klasorFiltresi == k.Ad);
            dugme.Stroke = Color.FromArgb(k.Renk);
            dugme.StrokeThickness = klasorFiltresi == k.Ad ? 3 : 1.3;
            // Uzun basınca düzenleme menüsü açılır
            var basin = new LongPressGestureRecognizer();
            basin.LongPressed += (s, h) => _ = KlasorDuzenle(k);
            dugme.GestureRecognizers.Add(basin);
            KlasorCubugu.Children.Add(dugme);
        }

        Sanal("🗑 " + Dil.T("Çöp kutusu"), "Çöp kutusu");

        var ekle = Dugmecik("＋", async () => await KlasorEkle());
        KlasorCubugu.Children.Add(ekle);
    }

    // Ayarlar ekranındaki klasör hapsoları
    void KlasorHaplar()
    {
        var satir = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap };
        foreach (var k in klasorler)
        {
            var hap = Hap(k.Emoji + " " + Dil.T(k.Ad));
            hap.Stroke = Color.FromArgb(k.Renk);
            hap.StrokeThickness = 2;
            Dokun(hap, async () => await KlasorDuzenle(k));
            satir.Children.Add(hap);
        }
        AyarListesi.Children.Add(satir);
    }
}