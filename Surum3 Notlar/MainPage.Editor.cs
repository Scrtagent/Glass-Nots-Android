using Microsoft.Maui.Controls.Shapes;
// Liquid Glass editör katmanı: tam ekran kâğıt + açılır cam kalem kutusu

namespace NotsAndroid;

// Not yazma ekranı
public partial class MainPage
{
    // Klasör listesi kullanıcı tanımlıdır: MainPage.Klasorler.cs (KlasorAdlari)
    static readonly string[] NotRenkleri = { "", "#E5484D", "#F5A623", "#30A46C", "#0091FF", "#8E4EC6" };
    static readonly string[] KalemRenkleri = { "#111111", "#FFFFFF", "#E5484D", "#0091FF", "#30A46C", "#F5A623", "#8E4EC6" };
    static readonly float[] Kalinliklar = { 2, 4, 8, 14 };
    // Fırça tipleri (ibisPaint X stüdyosu): Cizim.cs içinde farklı çizilir
    static string[] FirtAdlari => new[]
    {
        "✒️ " + Dil.T("Kalem"), "🖊 " + Dil.T("İnce"), "🖌 " + Dil.T("Fırça"), "🖍 " + Dil.T("Marker")
    };

    // İki modlu editörün sabit etiketlerini seçili dile göre uygular
    void ModEtiketleri()
    {
        BaslikEntry.Placeholder = Dil.T("Not başlığı...");
        IcerikEditor.Placeholder = Dil.T("Buraya notunu yaz...");
        GeriAlYazi.Text = "↶ " + Dil.T("Geri al");
        IleriAlYazi.Text = "↷ " + Dil.T("İleri al");
        StResimYazi.Text = "🖼 " + Dil.T("Resim");
        MetinModuYazi.Text = "Aa " + Dil.T("Metin");
        ListeYazi.Text = "☑ " + Dil.T("Liste");
        BicimResimYazi.Text = "🖼 " + Dil.T("Resim");
        StilYazi.Text = "🎨 " + Dil.T("Kağıt rengi");
        KalinlikYazi.Text = Dil.T("Kalınlık");
        OpaklikYazi.Text = Dil.T("Opaklık");
        RenkYazi.Text = "🎨 " + Dil.T("Renk");
        // Alt barda yalnızca ikon: genişlik daraldığı için yazı yerine ok simgesi
        PanelGizleYazi.Text = "↓";
        PanelGosterYazi.Text = "↑ " + Dil.T("Paneli göster");
    }

    readonly CizimKagidi kagit = new();
    // Metin modunun tam ekran kâğıt arka planı (seçilen renk + çizgi/kare şablonu)
    readonly CizimKagidi metinKagit = new() { TamEkran = true };
    List<Madde> maddeler = new();
    List<string> fotolar = new();

    bool editorAcik;
    bool sabit, kilitli, cizimModu, silgi;
    string klasor = "Genel";
    string notRengi = "";
    string kalemRengi = "#111111";
    int kalinlik = 1;
    Cizgi? aktifCizgi;
    List<Sayfa> sayfalar = new() { new Sayfa() };
    int sayfaNo;
    int editorSablon, editorKagit;
    float editorOran = 1.414f;
    string editorKapak = "";
    string editorKagitGorsel = "";   // kâğıt arka planı: galeriden seçilen özel görsel
    bool editorKagitKoyu;            // özel görsel koyu mu (yazı okunabilirliği için)
    bool klavyeModu, yaziDolduruluyor, kalin, italik;
    float opaklik = 1f;                       // fırça opaklığı (0.1–1)
    int firtTipi;                             // fırça tipi índice
    readonly List<Cizgi> yiginIleri = new();  // İleri Al (redo) yığını
    string editorFont = "";
    double editorBoy;

    string Aile => editorFont != "" ? editorFont : Ayarlar.Fontlar[Math.Clamp(Ayarlar.YaziTipi, 0, Ayarlar.Fontlar.Length - 1)];
    double Boy => editorBoy > 0 ? editorBoy : Ayarlar.YaziBoyu;
    FontAttributes Bicim => (kalin ? FontAttributes.Bold : FontAttributes.None) | (italik ? FontAttributes.Italic : FontAttributes.None);

    // Kâğıt üstünde okunabilirlik: koyu kâğıt/görsel → beyaz yazı, açık → koyu yazı
    bool KagitKoyu => editorKagitGorsel != "" ? editorKagitKoyu : editorKagit == 2;
    Color MetinYazisi => Color.FromArgb(KagitKoyu ? "#FFFFFF" : "#111111");
    Color MetinIpucu => Color.FromArgb(KagitKoyu ? "#80FFFFFF" : "#80000000");

    // Özel kâğıt görselinin ortalama parlaklığını örnekler: koyuysa beyaz yazı kullanılır
    static bool KagitKoyuMu(string yol)
    {
#if ANDROID
        try
        {
            if (yol == "" || !File.Exists(yol)) return false;
            using var bmp = Android.Graphics.BitmapFactory.DecodeFile(yol);
            if (bmp == null) return false;
            int adim = Math.Max(1, bmp.Width / 16);
            float toplam = 0;
            int sayac = 0;
            for (int y = 0; y < bmp.Height; y += adim)
                for (int x = 0; x < bmp.Width; x += adim)
                {
                    int piksel = bmp.GetPixel(x, y);
                    // Ağırlıklı parlaklık (0–255): 0.299R + 0.587G + 0.114B
                    toplam += 0.299f * ((piksel >> 16) & 0xFF)
                            + 0.587f * ((piksel >> 8) & 0xFF)
                            + 0.114f * (piksel & 0xFF);
                    sayac++;
                }
            return sayac > 0 && toplam / sayac < 128;
        }
        catch { return false; }
#else
        return false;
#endif
    }

    // Seçilen yazı tipini bütün yazı alanlarına uygular
    void YaziUygula()
    {
        foreach (var alan in new[] { IcerikEditor, YaziKutusu })
        {
            alan.FontFamily = Aile;
            alan.FontSize = Boy;
            alan.FontAttributes = Bicim;
        }
        BaslikEntry.FontFamily = Aile;
        KagitYazisi.FontFamily = Aile;
        KagitYazisi.FontAttributes = Bicim;

        // Metin modu kâğıt arka planı: tüm yazılar seçilen kâğıda göre okunaklı olur
        Color yazi = MetinYazisi, ipucu = MetinIpucu;
        BaslikEntry.TextColor = yazi;
        BaslikEntry.PlaceholderColor = ipucu;
        IcerikEditor.TextColor = yazi;
        IcerikEditor.PlaceholderColor = ipucu;
        SayacYazi.TextColor = yazi;
        KalinYazi.TextColor = yazi;
        ItalikYazi.TextColor = yazi;
        ListeYazi.TextColor = yazi;
        BicimResimYazi.TextColor = yazi;
        StilYazi.TextColor = yazi;

        KagitYazisiGoster();
    }

    // Klavyeyle yazılanları kâğıdın üstünde gösterir
    void KagitYazisiGoster()
    {
        if (CizimTuvali.Width <= 0 || CizimTuvali.Height <= 0) return;
        var (olcek, x, y) = kagit.Yerlestir((float)CizimTuvali.Width, (float)CizimTuvali.Height);

        string metin = kagit.Sayfa.Yazi;
        if (sayfaNo == 0)
        {
            var satirlar = new List<string>();
            if (!string.IsNullOrEmpty(IcerikEditor.Text)) satirlar.Add(IcerikEditor.Text);
            satirlar.AddRange(maddeler.Where(m => m.Yazi != "").Select(m => (m.Tamam ? "☑ " : "☐ ") + m.Yazi));
            metin = string.Join("\n", satirlar);
        }

        KagitYazisi.Margin = new Thickness(x, y);
        KagitYazisi.Padding = new Thickness(14 * olcek);
        KagitYazisi.FontSize = Math.Max(6, Boy * olcek);
        KagitYazisi.TextColor = Color.FromArgb(KagitKoyu ? "#FFFFFF" : "#111111");
        KagitYazisi.Text = metin;
    }

    void KlavyeAyarla(bool acik)
    {
        klavyeModu = acik;
        KlavyeAlani.IsVisible = acik;
        if (acik)
        {
            KlavyeAlani.BackgroundColor = Color.FromArgb(KagitKoyu ? "#101114" : CizimKagidi.KagitRenkleri[editorKagit]);
            YaziKutusu.TextColor = Color.FromArgb(KagitKoyu ? "#FFFFFF" : "#111111");
            YaziKutusu.PlaceholderColor = Color.FromArgb("#808080");
            YaziKutusu.Placeholder = Dil.T("Buraya notunu yaz...");
            yaziDolduruluyor = true;
            YaziKutusu.Text = sayfaNo == 0 ? IcerikEditor.Text : kagit.Sayfa.Yazi;
            yaziDolduruluyor = false;
            YaziKutusu.Focus();
        }
        else
        {
            YaziKutusu.Unfocus();
            KagitYazisiGoster();
        }
    }

    // FontPaneliKur kaldırıldı: yazı boyu/biçemi artık Metin modunun yüzen biçimlendirme barında

    void SayfaSec(int no)
    {
        sayfaNo = Math.Clamp(no, 0, sayfalar.Count - 1);
        kagit.Sayfa = sayfalar[sayfaNo];
        kagit.Sablon = editorSablon;
        kagit.KagitRengi = editorKagit;
        kagit.KagitYolu = editorKagitGorsel;
        kagit.Oran = editorOran;
        aktifCizgi = null;
        yiginIleri.Clear();
        CizimTuvali.Invalidate();
        KagitYazisiGoster();
    }

    // Parmağın yerini kâğıt üzerindeki yere çevirir
    PointF Kagitta(PointF p)
    {
        var (olcek, x, y) = kagit.Yerlestir((float)CizimTuvali.Width, (float)CizimTuvali.Height);
        return new PointF((p.X - x) / olcek, (p.Y - y) / olcek);
    }

    static List<Sayfa> Kopyala(List<Sayfa> kaynak) =>
        kaynak.Select(s => new Sayfa { Zemin = s.Zemin, Yazi = s.Yazi, Cizgiler = s.Cizgiler.ToList() }).ToList();

    static void Dokun(View gorunum, Action islem)
    {
        var dokunma = new TapGestureRecognizer();
        dokunma.Tapped += (s, e) => islem();
        gorunum.GestureRecognizers.Add(dokunma);
    }

    Border Dugmecik(string yazi, Action islem, bool secili = false)
    {
        var hap = Hap(yazi);
        if (secili) hap.BackgroundColor = Color.FromArgb("#9000D2FF");
        Dokun(hap, islem);
        return hap;
    }

    void EditorKur()
    {
        CizimTuvali.Drawable = kagit;
        MetinKagitArka.Drawable = metinKagit;

        CizimTuvali.StartInteraction += (s, e) =>
        {
            var p = Kagitta(e.Touches[0]);
            if (silgi) { Sil_Nokta(p); return; }
            aktifCizgi = new Cizgi { Renk = kalemRengi, Kalinlik = Kalinliklar[kalinlik], Opaklik = opaklik, Tip = firtTipi };
            yiginIleri.Clear();
            aktifCizgi.Noktalar.Add(p.X);
            aktifCizgi.Noktalar.Add(p.Y);
            kagit.Sayfa.Cizgiler.Add(aktifCizgi);
            CizimTuvali.Invalidate();
        };
        CizimTuvali.DragInteraction += (s, e) =>
        {
            var p = Kagitta(e.Touches[0]);
            if (silgi) { Sil_Nokta(p); return; }
            if (aktifCizgi == null) return;
            aktifCizgi.Noktalar.Add(p.X);
            aktifCizgi.Noktalar.Add(p.Y);
            CizimTuvali.Invalidate();
        };
        CizimTuvali.EndInteraction += (s, e) => aktifCizgi = null;

        IcerikEditor.TextChanged += (s, e) => SayacGoster();
        CizimTuvali.SizeChanged += (s, e) => KagitYazisiGoster();
        YaziKutusu.TextChanged += (s, e) =>
        {
            if (yaziDolduruluyor) return;
            if (sayfaNo == 0) IcerikEditor.Text = e.NewTextValue;
            else kagit.Sayfa.Yazi = e.NewTextValue ?? "";
        };

        // ibisPaint X tarzı sürgüler: fırça kalınlığı ve opaklık
        KalinlikKaydirici.ValueChanged += (s, e) => kalinlik = Math.Clamp((int)Math.Round(e.NewValue), 0, Kalinliklar.Length - 1);
        OpaklikKaydirici.ValueChanged += (s, e) => opaklik = Math.Clamp((float)e.NewValue, 0.1f, 1f);
    }

    // Silgi: dokunduğu çizgiyi tamamen siler
    void Sil_Nokta(PointF p)
    {
        int silinen = kagit.Sayfa.Cizgiler.RemoveAll(c =>
        {
            for (int i = 0; i + 1 < c.Noktalar.Count; i += 2)
            {
                float dx = c.Noktalar[i] - p.X, dy = c.Noktalar[i + 1] - p.Y;
                if (dx * dx + dy * dy < 18 * 18) return true;
            }
            return false;
        });
        if (silinen > 0) { yiginIleri.Clear(); CizimTuvali.Invalidate(); }
    }

    void EditorGoster(NotModel? n)
    {
        TaslagiKaydet();

        duzenlenen = n;
        editorAcik = true;
        cizimModu = silgi = false;
        KlavyeAyarla(false);
        opaklik = 1f;
        firtTipi = 0;
        yiginIleri.Clear();
        editorFont = n?.YaziTipi ?? "";
        editorBoy = n?.YaziBoyu ?? 0;
        kalin = n?.Kalin ?? false;
        italik = n?.Italik ?? false;
        SayfaBasligi.IsVisible = false;
        sabit = n?.Sabit ?? false;
        kilitli = n?.Kilitli ?? false;
        klasor = n?.Klasor ?? (KlasorAdlari.Contains(klasorFiltresi) ? klasorFiltresi : "Genel");
        notRengi = n?.Renk ?? "";
        maddeler = n?.Maddeler.Select(m => new Madde { Yazi = m.Yazi, Tamam = m.Tamam }).ToList() ?? new();
        fotolar = n?.Fotolar.ToList() ?? new();
        sayfalar = n != null && n.Sayfalar.Count > 0 ? Kopyala(n.Sayfalar) : new() { new Sayfa() };
        editorSablon = n?.Sablon ?? 0;
        editorKagit = n?.KagitRengi ?? 0;
        editorOran = n?.Oran ?? 1.414f;
        editorKapak = n?.Kapak ?? "";
        editorKagitGorsel = n?.KagitGorsel ?? "";
        editorKagitKoyu = KagitKoyuMu(editorKagitGorsel);
        kalemRengi = KagitKoyu ? "#FFFFFF" : "#111111";
        SayfaSec(0);
        // Kâğıtlı ve PDF notlar doğrudan kâğıtta açılır
        cizimModu = n != null && (editorSablon != 0 || sayfalar.Any(s => s.Zemin != ""));

        SayfaBasligi.Text = Dil.T(n == null ? "Yeni Not" : "Düzenle");
        BaslikEntry.Text = n?.Baslik ?? "";
        IcerikEditor.Text = n?.Icerik ?? "";

        // Ana sayfa kapsayıcısı editör açıkken kesinlikle gizlenir;
        // NotlarListesi ayrıca gizlenir ki Android'de liste kartları/klasör şeritleri
        // editörün üzerine binmesin (native RecyclerView artefaktları dahil).
        ListeAlani.IsVisible = false;
        NotlarListesi.IsVisible = false;
        AyarPaneli.IsVisible = false;
        EditorPaneli.IsVisible = true;
        Nav.Secili = 1;
        Nav.IsVisible = false;
        KlasorDurumuGuncelle();

        ModEtiketleri();
        YaziUygula();
        AraclariKur();
        MaddeleriKur();
        FotolariKur();
        ModGoster();
        SayacGoster();
    }

    // Ekrandan çıkarken otomatik kaydeder
    void TaslagiKaydet()
    {
        if (!editorAcik) return;

        bool bos = string.IsNullOrWhiteSpace(BaslikEntry.Text) && string.IsNullOrWhiteSpace(IcerikEditor.Text) &&
                   maddeler.All(m => string.IsNullOrWhiteSpace(m.Yazi)) &&
                   fotolar.Count == 0 && editorKagitGorsel == "" &&
                   sayfalar.All(s => s.Cizgiler.Count == 0 && s.Zemin == "" && s.Yazi == "");
        if (duzenlenen == null && bos) return;

        var n = duzenlenen ?? new NotModel { Tarih = DateTime.Now };
        n.Baslik = string.IsNullOrWhiteSpace(BaslikEntry.Text) ? Dil.T("Başlıksız Not") : BaslikEntry.Text;
        n.Icerik = IcerikEditor.Text ?? "";
        n.Sabit = sabit;
        n.Kilitli = kilitli;
        n.Klasor = klasor;
        n.Renk = notRengi;
        n.Maddeler = maddeler.Where(m => !string.IsNullOrWhiteSpace(m.Yazi))
                             .Select(m => new Madde { Yazi = m.Yazi, Tamam = m.Tamam }).ToList();
        n.Fotolar = fotolar.ToList();
        n.Sayfalar = Kopyala(sayfalar);
        n.Cizgiler = new();
        n.Sablon = editorSablon;
        n.KagitRengi = editorKagit;
        n.Oran = editorOran;
        n.Kapak = editorKapak;
        n.KagitGorsel = editorKagitGorsel;
        n.YaziTipi = editorFont;
        n.YaziBoyu = editorBoy;
        n.Kalin = kalin;
        n.Italik = italik;

        if (duzenlenen == null)
        {
            notlar.Insert(0, n);
            duzenlenen = n;
        }
        DosyayaYaz();
    }

    void EditorKapat()
    {
        TaslagiKaydet();
        editorAcik = false;
        KlavyeAyarla(false);
        SayfaBasligi.IsVisible = true;
        EditorPaneli.IsVisible = false;
        // Editörden çıkınca ana sayfa kapsayıcısı ve liste kesinlikle görünür olur
        ListeAlani.IsVisible = true;
        NotlarListesi.IsVisible = true;
    }

    void AraclariKur()
    {
        AracCubugu.Children.Clear();

        AracCubugu.Children.Add(Dugmecik("☑", () =>
        {
            maddeler.Add(new Madde());
            cizimModu = false;
            ModGoster();
            MaddeleriKur();
        }));
        AracCubugu.Children.Add(Dugmecik("✏️", () =>
        {
            cizimModu = !cizimModu;
            IcerikEditor.Unfocus();
            BaslikEntry.Unfocus();
            AraclariKur();
            ModGoster();
        }, cizimModu));
        AracCubugu.Children.Add(Dugmecik("🖼", async () => await FotoEkle()));
        AracCubugu.Children.Add(Dugmecik("📌", () => { sabit = !sabit; AraclariKur(); }, sabit));
        AracCubugu.Children.Add(Dugmecik("📁 " + Dil.T(klasor), async () =>
        {
            // Eskiden tek dokunuşla sırayla dönüyordu; artık klasör seçici açılır
            string? secilenAd = await KlasorSecAsync("Klasör");
            if (secilenAd != null) { klasor = secilenAd; AraclariKur(); }
        }));

        var renkDugmesi = Dugmecik("🎨", () =>
        {
            notRengi = NotRenkleri[(Array.IndexOf(NotRenkleri, notRengi) + 1) % NotRenkleri.Length];
            AraclariKur();
        });
        if (notRengi != "") renkDugmesi.BackgroundColor = Color.FromArgb(notRengi);
        AracCubugu.Children.Add(renkDugmesi);

        AracCubugu.Children.Add(Dugmecik("🔒", async () =>
        {
            if (!kilitli && !await PinHazirla()) return;
            kilitli = !kilitli;
            AraclariKur();
        }, kilitli));
        AracCubugu.Children.Add(Dugmecik("📤", async () =>
        {
            TaslagiKaydet();
            if (duzenlenen != null) await Paylas(duzenlenen);
        }));
    }

    // İki modlu editör: Metin Notu (Canva) ve Çizim Stüdyosu (ibisPaint X)
    // tam ekran arayüzleri arasında geçiş yapar
    void ModGoster()
    {
        if (!cizimModu) KlavyeAyarla(false);
        MetinModuAlani.IsVisible = !cizimModu;
        CizimStudyoAlani.IsVisible = cizimModu;
        CizimModuDugmesi.Opacity = cizimModu ? 1 : 0.5;   // üst bar kalem düğmesinin aktif durumu

        // Metin modu: seçilen kâğıt (renk + şablon + özel görsel) tam ekran arka planda yenilenir
        metinKagit.Sablon = editorSablon;
        metinKagit.KagitRengi = editorKagit;
        metinKagit.KagitYolu = editorKagitGorsel;
        kagit.KagitYolu = editorKagitGorsel;
        MetinKagitArka.Invalidate();
        CizimTuvali.Invalidate();

        if (cizimModu)
        {
            StudyoGuncelle();
            CizimTuvali.Invalidate();
            KagitYazisiGoster();
        }
    }

    // ---- ibisPaint X stüdyo kontrolleri ----

    // Alt kontrol alanının tüm durumunu (fırça/silgi, tip, renk, sayfa, klavye) yeniler
    void StudyoGuncelle()
    {
        FirtSilgiYazi.Text = silgi ? "🧽 " + Dil.T("Silgi") : "🖌 " + Dil.T("Fırça");
        FirtTipiYazi.Text = FirtAdlari[Math.Clamp(firtTipi, 0, FirtAdlari.Length - 1)];
        RenkKutusu.BackgroundColor = Color.FromArgb(kalemRengi);
        KatmanYazi.Text = $"{Dil.T("Sayfa")} {sayfaNo + 1}/{sayfalar.Count}";
        KlavyeDugmesi.Opacity = klavyeModu ? 1 : 0.5;
        FirtSilgiDugmesi.BackgroundColor = silgi ? Color.FromArgb("#9000D2FF") : Colors.Transparent;
    }

    // Geri Al: son çizgiyi/silme işlemini yığını geri alır
    void GeriAl_Tapped(object? sender, EventArgs e)
    {
        var cizgiler = kagit.Sayfa.Cizgiler;
        if (cizgiler.Count > 0)
        {
            yiginIleri.Add(cizgiler[cizgiler.Count - 1]);
            cizgiler.RemoveAt(cizgiler.Count - 1);
            CizimTuvali.Invalidate();
        }
    }

    // İleri Al: Geri Al ile alınan son çizgiyi geri koyar
    void IleriAl_Tapped(object? sender, EventArgs e)
    {
        if (yiginIleri.Count > 0)
        {
            var son = yiginIleri[yiginIleri.Count - 1];
            yiginIleri.RemoveAt(yiginIleri.Count - 1);
            kagit.Sayfa.Cizgiler.Add(son);
            CizimTuvali.Invalidate();
        }
    }

    // Fırça ⇄ Silgi geçişi
    void StSilgi_Tapped(object? sender, EventArgs e)
    {
        silgi = !silgi;
        StudyoGuncelle();
    }

    // Fırça tipi: Kalem → İnce → Fırça → Marker
    void StFirtTipi_Tapped(object? sender, EventArgs e)
    {
        firtTipi = (firtTipi + 1) % FirtAdlari.Length;
        StudyoGuncelle();
    }

    // Renk kutusu: paleti açar/kapatır
    async void StRenk_Tapped(object? sender, EventArgs e)
    {
        var adlar = KalemRenkleri.Select((r, i) => $"{i + 1}").ToArray();
        int no = await Pencere(Dil.T("Renk"), "", adlar, null);
        if (no >= 0 && no < KalemRenkleri.Length)
        {
            kalemRengi = KalemRenkleri[no];
            silgi = false;
            StudyoGuncelle();
        }
    }

    // Sayfa/Katman sayısı: dokunuş yeni sayfa, uzun basış önceki sayfa
    void StSayfa_Tapped(object? sender, EventArgs e)
    {
        KlavyeAyarla(false);
        sayfalar.Insert(sayfaNo + 1, new Sayfa());
        SayfaSec(sayfaNo + 1);
        StudyoGuncelle();
    }

    void StSayfaGeri_Tapped(object? sender, LongPressedEventArgs e)
    {
        if (sayfaNo == 0) return;
        KlavyeAyarla(false);
        SayfaSec(sayfaNo - 1);
        StudyoGuncelle();
    }

    // Kâğıt üstünde yazı için klavye alanını açar/kapatır
    void StKlavye_Tapped(object? sender, EventArgs e)
    {
        KlavyeAyarla(!klavyeModu);
        StudyoGuncelle();
    }

    // Paneli Gizle (↓): iki satırlık kontrol alanını dar bir hap olarak gizler
    void StPanelGizle_Tapped(object? sender, EventArgs e)
    {
        StudyoIcerik.IsVisible = false;
        PanelGosterDugmesi.IsVisible = true;
        StudyoKontrolAlani.Padding = new Thickness(10, 4);
    }

    void StPanelGoster_Tapped(object? sender, EventArgs e)
    {
        StudyoIcerik.IsVisible = true;
        PanelGosterDugmesi.IsVisible = false;
        StudyoKontrolAlani.Padding = new Thickness(10, 6);
    }

    // ---- Metin Notu (Canva) biçimlendirme barı ----

    void BicimKalin_Tapped(object? sender, EventArgs e)
    {
        kalin = !kalin;
        Kalindugmesi.Opacity = kalin ? 1 : 0.55;
        YaziUygula();
    }

    void BicimItalik_Tapped(object? sender, EventArgs e)
    {
        italik = !italik;
        Italikdugmesi.Opacity = italik ? 1 : 0.55;
        YaziUygula();
    }

    void MaddeleriKur()
    {
        MaddeListesi.Children.Clear();

        foreach (var madde in maddeler)
        {
            var satir = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 8
            };

            var kutu = new CheckBox { IsChecked = madde.Tamam, Color = Color.FromArgb("#00D2FF") };
            var yazi = new Entry
            {
                Text = madde.Yazi, Placeholder = "…", TextColor = MetinYazisi, FontFamily = Aile,
                Opacity = madde.Tamam ? 0.5 : 1
            };
            kutu.CheckedChanged += (s, e) => { madde.Tamam = e.Value; yazi.Opacity = e.Value ? 0.5 : 1; };
            yazi.TextChanged += (s, e) => madde.Yazi = e.NewTextValue ?? "";

            var kaldir = new Label { Text = "✕", TextColor = MetinYazisi, FontSize = 18, Padding = 8, VerticalOptions = LayoutOptions.Center };
            Dokun(kaldir, () => { maddeler.Remove(madde); MaddeleriKur(); });

            satir.Add(kutu, 0);
            satir.Add(yazi, 1);
            satir.Add(kaldir, 2);
            MaddeListesi.Children.Add(satir);
        }

        if (maddeler.Count > 0)
        {
            var ekle = Dugmecik("＋ " + Dil.T("Madde ekle"), () => { maddeler.Add(new Madde()); MaddeleriKur(); });
            if (ekle.Content is Label ekleYazi) ekleYazi.TextColor = MetinYazisi;
            MaddeListesi.Children.Add(ekle);
        }
    }

    void FotolariKur()
    {
        FotoListesi.Children.Clear();

        foreach (var yol in fotolar)
        {
            var resim = new Image { Source = ImageSource.FromFile(yol), HeightRequest = 220, Aspect = Aspect.AspectFit };
            Dokun(resim, async () =>
            {
                if (!await DisplayAlertAsync(Dil.T("Fotoğraf"), Dil.T("Fotoğraf kaldırılsın mı?"), Dil.T("Evet"), Dil.T("İptal"))) return;
                fotolar.Remove(yol);
                FotolariKur();
            });
            FotoListesi.Children.Add(resim);
        }
    }

    async Task FotoEkle()
    {
        try
        {
            var dosya = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images });
            if (dosya == null) return;

            string hedef = System.IO.Path.Combine(FileSystem.AppDataDirectory, $"foto_{DateTime.Now.Ticks}.jpg");
            using (var kaynak = await dosya.OpenReadAsync())
            using (var yeni = File.Create(hedef))
                await kaynak.CopyToAsync(yeni);

            fotolar.Add(hedef);
            cizimModu = false;
            AraclariKur();
            ModGoster();
            FotolariKur();
        }
        catch (Exception)
        {
            await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Fotoğraf açılamadı."), Dil.T("Tamam"));
        }
    }

    void SayacGoster()
    {
        string metin = IcerikEditor.Text ?? "";
        int kelime = metin.Split(new[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        SayacYazi.Text = $"{kelime} {Dil.T("kelime")} · {metin.Length} {Dil.T("karakter")}";
    }
}
