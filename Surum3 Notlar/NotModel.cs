using System.Text.Json.Serialization;

namespace NotsAndroid;

public class Madde
{
    public string Yazi { get; set; } = "";
    public bool Tamam { get; set; }
}

public class Cizgi
{
    public string Renk { get; set; } = "#111111";
    public float Kalinlik { get; set; } = 3;
    public List<float> Noktalar { get; set; } = new();
    // ibisPaint X stüdyosu: çizgi başına opaklık (0.1–1) ve fırça tipi (0 kalem, 1 ince, 2 fırça, 3 marker)
    public float Opaklik { get; set; } = 1f;
    public int Tip { get; set; }
}

public class Sayfa
{
    public string Zemin { get; set; } = "";
    public string Yazi { get; set; } = "";
    public List<Cizgi> Cizgiler { get; set; } = new();
}

// Kullanıcı tanımlı klasör (klasorler.json dosyasında saklanır)
public class KlasorModel
{
    public string Ad { get; set; } = "";
    public string Emoji { get; set; } = "📁";
    public string Renk { get; set; } = "#0091FF";
    public DateTime Olusturma { get; set; } = DateTime.Now;
}

public class NotModel
{
    public List<Sayfa> Sayfalar { get; set; } = new();
    public int Sablon { get; set; }
    public int KagitRengi { get; set; }
    // Kağıt arka planı için galeriden seçilen özel görsel (editör > Kağıt rengi menüsü)
    public string KagitGorsel { get; set; } = "";
    public float Oran { get; set; } = 1.414f;
    public string Kapak { get; set; } = "";
    public string YaziTipi { get; set; } = "";
    public double YaziBoyu { get; set; }
    public bool Kalin { get; set; }
    public bool Italik { get; set; }

    [JsonIgnore]
    public string Aile => YaziTipi != "" ? YaziTipi : Ayarlar.Fontlar[Math.Clamp(Ayarlar.YaziTipi, 0, Ayarlar.Fontlar.Length - 1)];
    [JsonIgnore]
    public FontAttributes Biymetni => (Kalin ? FontAttributes.Bold : FontAttributes.None) | (Italik ? FontAttributes.Italic : FontAttributes.None);
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public bool Favori { get; set; }
    public bool Sabit { get; set; }
    public bool Kilitli { get; set; }
    public string Klasor { get; set; } = "Genel";
    public string Renk { get; set; } = "";
    public DateTime Tarih { get; set; }
    public DateTime? SilinmeTarihi { get; set; }
    public List<Madde> Maddeler { get; set; } = new();
    public List<Cizgi> Cizgiler { get; set; } = new();
    public List<string> Fotolar { get; set; } = new();
    public List<string> Etiketler { get; set; } = new();

    // Aşağıdakiler yalnızca ekranda gösterim içindir, dosyaya yazılmaz
    [JsonIgnore] public static Color VarsayilanCam { get; set; } = Color.FromArgb("#28FFFFFF");

    [JsonIgnore]
    public string GorunenBaslik => (Sabit ? "📌 " : "") + (Kilitli ? "🔒 " : "") + (Favori ? "★ " : "") + Baslik;

    [JsonIgnore]
    public string Onizleme
    {
        get
        {
            if (Kilitli) return "••••••";
            string metin = Icerik.Length > 140 ? Icerik.Substring(0, 140) + "…" : Icerik;
            var satirlar = new List<string>();
            if (metin != "") satirlar.Add(metin);
            if (Maddeler.Count > 0) satirlar.Add($"☑ {Maddeler.Count(m => m.Tamam)}/{Maddeler.Count}");
            if (Sayfalar.Any(s => s.Cizgiler.Count > 0 || s.Zemin != "")) satirlar.Add("✏️ " + Dil.T("Çizim") + " · " + Sayfalar.Count);
            return string.Join("\n", satirlar);
        }
    }

    [JsonIgnore] public bool FotoVar => !Kilitli && (Kapak != "" || Fotolar.Count > 0);
    [JsonIgnore] public string? IlkFoto => !FotoVar ? null : Kapak != "" ? Kapak : Fotolar[0];

    [JsonIgnore]
    public string AltYazi => Dil.T(Klasor) +
        (!Kilitli && Etiketler.Count > 0 ? " · 🏷 " + string.Join(", ", Etiketler) : "") +
        (Ayarlar.TarihGoster && Tarih != default ? " · " + Tarih.ToString("d MMMM yyyy, HH:mm", Dil.Kultur) : "");

    [JsonIgnore]
    public Color KartRengi => Renk == "" ? VarsayilanCam : Color.FromArgb(Renk).WithAlpha(0.45f);

    [JsonIgnore]
    public Microsoft.Maui.Controls.Shapes.RoundRectangle Sekil => new() { CornerRadius = Ayarlar.Kose };
}

