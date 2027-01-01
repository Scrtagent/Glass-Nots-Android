using System.Security.Cryptography;
// Liquid Glass ana akış: büyük Notlar ekranı, yatay cam klasörler, yüzen araç barı
using System.Text;
using System.Text.Json;

namespace NotsAndroid;

public partial class MainPage : ContentPage
{
    List<NotModel> notlar = new();
    NotModel? secilen;
    NotModel? duzenlenen;
    bool favoriModu;
    bool pencereBagli;
    string klasorFiltresi = "Tümü";
    string dosyaYolu = Path.Combine(FileSystem.AppDataDirectory, "notlar.json");

    public MainPage()
    {
        InitializeComponent();
        if (File.Exists(dosyaYolu))
            notlar = JsonSerializer.Deserialize<List<NotModel>>(File.ReadAllText(dosyaYolu)) ?? new();

        // Eski sürümdeki çizimleri ilk sayfaya taşı
        foreach (var n in notlar)
            if (n.Sayfalar.Count == 0 && n.Cizgiler.Count > 0)
            {
                n.Sayfalar.Add(new Sayfa { Cizgiler = n.Cizgiler });
                n.Cizgiler = new();
            }

        KlasorleriYukle();
        EditorKur();
        AyarlariKur();
        ListeGoster(false);
        AyarlariUygula();

        AramaKutusu.TextChanged += (s, e) => AramaFiltresiGuncelle();
        Menu.Secildi += Menu_Secildi;

        Nav.Dokunuldu += sekme =>
        {
            if (sekme == 0) ListeGoster(false);
            else if (sekme == 1) StilAc();
            else if (sekme == 2) ListeGoster(true);
            else AyarlarGoster();
        };
    }

    // Uygulama arka plana atılınca açık notu kaydet
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!pencereBagli && Window != null)
        {
            Window.Stopped += (s, e) => TaslagiKaydet();
            pencereBagli = true;
        }
    }

    // Telefonun geri tuşu uygulamadan çıkmak yerine listeye döner
    protected override bool OnBackButtonPressed()
    {
        if (acikPencere != null)
        {
            pencereIptal?.Invoke();
            return true;
        }
        if (stilEkrani != null)
        {
            StilKapat();
            return true;
        }
        if (Menu.IsVisible)
        {
            Menu.IsVisible = false;
            return true;
        }
        if (editorAcik || AyarPaneli.IsVisible)
        {
            ListeGoster(favoriModu);
            return true;
        }
        return base.OnBackButtonPressed();
    }

    void ListeGoster(bool favori)
    {
        EditorKapat();
        favoriModu = favori;
        SayfaBasligi.Text = Dil.T(favori ? "Favoriler" : "Notlar");
        AyarPaneli.IsVisible = false;
        ListeAlani.IsVisible = true;
        NotlarListesi.IsVisible = true;
        Nav.Secili = favori ? 2 : 0;
        Nav.IsVisible = true;
        KlasorDurumuGuncelle();
        Yenile();
    }

    void AyarlarGoster()
    {
        EditorKapat();
        SayfaBasligi.Text = Dil.T("Ayarlar");
        SayfaBasligi.IsVisible = true;
        ListeAlani.IsVisible = false;
        NotlarListesi.IsVisible = false;
        AyarPaneli.IsVisible = true;
        Nav.Secili = 3;
        Nav.IsVisible = true;
        KlasorDurumuGuncelle();
    }

    void Kaydet_Tapped(object sender, TappedEventArgs e) => ListeGoster(false);

    // KlasorleriKur artık MainPage.Klasorler.cs partial dosyasında (kullanıcı tanımlı klasörler)

    void Yenile()
    {
        AramaKutusu.Placeholder = "🔍 " + Dil.T("Ara...");
        KlasorleriKur();

        if (Resources.TryGetValue("CamDolgu", out var cam) && cam is Color renk)
            NotModel.VarsayilanCam = renk;

        bool cop = klasorFiltresi == "Çöp kutusu";
        var liste = notlar.Where(n => (n.SilinmeTarihi != null) == cop);
        if (!cop && klasorFiltresi != "Tümü") liste = liste.Where(n => n.Klasor == klasorFiltresi);
        if (!cop && favoriModu) liste = liste.Where(n => n.Favori);

        string aranan = AramaKutusu.Text?.Trim() ?? "";
        if (aranan != "")
        {
            bool Icinde(string metin) => metin.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
            // Kilitli notlarda yalnızca başlık aranır
            liste = liste.Where(n => Icinde(n.Baslik) ||
                (!n.Kilitli && (Icinde(n.Icerik) || n.Sayfalar.Any(p => Icinde(p.Yazi)) || n.Maddeler.Any(m => Icinde(m.Yazi)) ||
                    n.Etiketler.Any(t => Icinde(t)))));
        }

        if (Ayarlar.Siralama == 1) liste = liste.Reverse();
        if (Ayarlar.Siralama == 2) liste = liste.OrderBy(n => n.Baslik, StringComparer.CurrentCultureIgnoreCase);

        NotlarListesi.ItemsSource = liste.OrderByDescending(n => n.Sabit).ToList();
    }

    void DosyayaYaz()
    {
        File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(notlar));
    }

    // ---- Kilit ----
    static string PinOzeti(string pin) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("nots" + pin)));

    async Task<string?> PinSor(string baslik) =>
        await DisplayPromptAsync(baslik, "PIN", Dil.T("Tamam"), Dil.T("İptal"), maxLength: 4, keyboard: Keyboard.Numeric);

    async Task<bool> PinHazirla()
    {
        if (Preferences.Default.Get("Pin", "") != "") return true;
        string? pin = await PinSor(Dil.T("Yeni PIN belirle (4 rakam)"));
        if (pin == null || pin.Length != 4) return false;
        Preferences.Default.Set("Pin", PinOzeti(pin));
        return true;
    }

    async Task<bool> KilidiAc(NotModel n)
    {
        if (!n.Kilitli) return true;
        string? pin = await PinSor(Dil.T("PIN gir"));
        if (pin == null) return false;
        if (PinOzeti(pin) == Preferences.Default.Get("Pin", "")) return true;
        await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Yanlış PIN"), Dil.T("Tamam"));
        return false;
    }

    // ---- Nota dokunma ----
    async void Not_Dokunuldu(object sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not NotModel n) return;
        if (n.SilinmeTarihi != null) await CopMenusu(n);
        else if (await KilidiAc(n)) EditorGoster(n);
    }

    async void Not_BasiliTutuldu(object sender, LongPressedEventArgs e)
    {
        secilen = (sender as BindableObject)?.BindingContext as NotModel;
        if (secilen == null) return;
        if (secilen.SilinmeTarihi != null)
        {
            await CopMenusu(secilen);
            return;
        }
        Menu.FavoriMi = secilen.Favori;
        Menu.Secenekler = MenuEtiketleri(secilen);
        Menu.Ac();
    }

    async Task CopMenusu(NotModel n)
    {
        string geri = Dil.T("Geri yükle"), sil = Dil.T("Kalıcı sil");
        string? secim = await DisplayActionSheetAsync(n.Baslik, Dil.T("İptal"), sil, geri);
        if (secim == geri) n.SilinmeTarihi = null;
        else if (secim == sil)
        {
            if (!await KilidiAc(n)) return;
            foreach (var foto in n.Fotolar.Concat(n.Sayfalar.Select(p => p.Zemin)).Append(n.Kapak).Append(n.KagitGorsel).Distinct())
                if (File.Exists(foto)) File.Delete(foto);
            notlar.Remove(n);
        }
        else return;
        DosyayaYaz();
        Yenile();
    }

    async Task Paylas(NotModel n)
    {
        string yazi = Dil.T("Yazı olarak"), pdf = Dil.T("PDF olarak");
        string? secim = await DisplayActionSheetAsync(Dil.T("Paylaş"), Dil.T("İptal"), null, yazi, pdf);

        if (secim == pdf)
        {
            try
            {
                await Share.Default.RequestAsync(new ShareFileRequest { Title = n.Baslik, File = new ShareFile(Pdf.Olustur(n)) });
            }
            catch (Exception)
            {
                await DisplayAlertAsync(Dil.T("Olmadı"), Dil.T("Dosya açılamadı."), Dil.T("Tamam"));
            }
        }
        else if (secim == yazi)
        {
            var metin = new StringBuilder(n.Baslik).Append('\n').Append(n.Icerik);
            foreach (var m in n.Maddeler)
                metin.Append('\n').Append(m.Tamam ? "☑ " : "☐ ").Append(m.Yazi);
            await Share.Default.RequestAsync(new ShareTextRequest { Title = n.Baslik, Text = metin.ToString() });
        }
    }

    // Bağlam menüsü etiketleri: ilk dört índice eski sürümlle aynı kalır (0 favori, 1 düzenle, 2 kopyala, 3 sil)
    List<string> MenuEtiketleri(NotModel n) => new()
    {
        Dil.T(n.Favori ? "Favoriden çıkar" : "Favorilere ekle"),
        Dil.T("Düzenle"),
        Dil.T("Kopyala"),
        Dil.T("Sil"),
        Dil.T(n.Sabit ? "Sabiti kaldır" : "Sabitle"),
        Dil.T("Klasöre taşı"),
        Dil.T("Etiketler"),
        Dil.T("Paylaş")
    };

    async void Menu_Secildi(int secim)
    {
        Menu.IsVisible = false;
        if (secilen == null || secim < 0) return;

        if (secim == 0)
        {
            secilen.Favori = !secilen.Favori;
            DosyayaYaz();
            Yenile();
            return;
        }

        // Sabitleme, klasöre taşıma ve etiketler nota içeriğini açmadığı için PIN istemez
        if (secim == 4)
        {
            secilen.Sabit = !secilen.Sabit;
            DosyayaYaz();
            Yenile();
            return;
        }
        if (secim == 5) { await KlasoreTasi(secilen); return; }
        if (secim == 6) { await EtiketDuzenle(secilen); return; }

        if (!await KilidiAc(secilen)) return;

        if (secim == 1)
        {
            EditorGoster(secilen);
        }
        else if (secim == 2)
        {
            await Clipboard.Default.SetTextAsync($"{secilen.Baslik}\n{secilen.Icerik}");
        }
        else if (secim == 3)
        {
            if (!await DisplayAlertAsync(Dil.T("Sil"), Dil.T("Not çöp kutusuna taşınsın mı?"), Dil.T("Evet"), Dil.T("İptal"))) return;
            secilen.SilinmeTarihi = DateTime.Now;
            DosyayaYaz();
            Yenile();
        }
        else if (secim == 7)
        {
            await Paylas(secilen);
        }
    }

    void Bold_Tapped(object sender, EventArgs e)
    {
        if (secilen != null)
        {
            secilen.Kalin = !secilen.Kalin;
            DosyayaYaz();
            Yenile();
        }
    }

    void Italik_Tapped(object sender, EventArgs e)
    {
        if (secilen != null)
        {
            secilen.Italik = !secilen.Italik;
            DosyayaYaz();
            Yenile();
        }
    }

    void Checklist_Tapped(object sender, EventArgs e)
    {
        if (secilen != null)
        {
            if (nChecklistDurumlari == null || nChecklistDurumlari.Length <= secilen.Maddeler.Count)
            {
                if (nChecklistDurumlari == null)
                    nChecklistDurumlari = new bool[secilen.Maddeler.Count];

                int idx = secilen.Maddeler.Count - 1;
                if (idx >= 0 && idx < nChecklistDurumlari.Length)
                {
                    nChecklistDurumlari[idx] = !nChecklistDurumlari[idx];
                    Yenile();
                }
            }
            else
            {
                nChecklistDurumlari = new bool[] { false };
            }
            DosyayaYaz();
            Yenile();
        }
    }

    // ---- Faz 3: Kontrol Listesi (Checklist) ----
    void ChecklistDugme_Tapped(object sender, TappedEventArgs e)
    {
        var btn = sender as Border;
        if (btn?.BindingContext is NotModel n && nChecklistDurumlari != null)
        {
            int idx = Array.FindIndex(nChecklistDurumlari, x => true);
            if (idx >= 0)
            {
                nChecklistDurumlari[idx] = !nChecklistDurumlari[idx];
                Yenile();
            }
        }
    }

    // ---- Faz 4: Zengin Metin Biçimlendirme ----
    void BiymetniUygula(NotModel n)
    {
        n.Renk = Color.FromArgb("#28FFFFFF").ToArgbHex();
        DosyayaYaz();
        Yenile();
    }

    // ---- Faz 5: Kilitli Not Korumalı Gelişmiş Arama ----
    void AramaFiltresiGuncelle()
    {
        string aranan = (AramaKutusu.Text ?? "").Trim().ToLower();
        if (string.IsNullOrEmpty(aranan))
        {
            Yenile();
            return;
        }

        var filtrelenmis = notlar.Where(n =>
        {
            if (n.Kilitli)
            {
                return (n.Baslik ?? "").ToLower().Contains(aranan) ||
                       n.Etiketler.Any(t => t.ToLower().Contains(aranan)) ||
                       (n.GorunenBaslik ?? "").ToLower().Contains(aranan);
            }
            else
            {
                return (n.Baslik ?? "").ToLower().Contains(aranan) ||
                       (n.Icerik ?? "").ToLower().Contains(aranan) ||
                       n.Maddeler.Any(m => (m.Yazi ?? "").ToLower().Contains(aranan)) ||
                       n.Etiketler.Any(t => t.ToLower().Contains(aranan));
            }
        }).ToList();

        NotlarListesi.ItemsSource = filtrelenmis.OrderByDescending(n => n.Sabit).ToList();
    }

    // ---- Faz 6: Cam Bulanıklık, Kenar Parlaklığı ve Tema Özelleştirmeleri ----
    void TemaYenile()
    {
        string[] temaRenklari = { "#28FFFFFF", "#0091FF", "#E5484D", "#30A46C", "#F5A623" };
        if (Ayarlar.Tema >= 0 && Ayarlar.Tema < temaRenklari.Length)
        {
            if (Resources.TryGetValue("CamDolgu", out var cam) && cam is Color r)
                NotModel.VarsayilanCam = r.WithAlpha((float)Ayarlar.CamYogunlugu / 100f);
            AyarlariUygula();
        }
    }

    // Faz 3: Kontrol listesi durum dizisi
    bool[]? nChecklistDurumlari;
}
