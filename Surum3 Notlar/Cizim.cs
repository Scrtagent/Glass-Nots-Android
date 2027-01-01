using Microsoft.Maui.Graphics.Platform;

namespace NotsAndroid;

// Not kâğıdı: şablon + (varsa) PDF sayfası + el yazısı
public class CizimKagidi : IDrawable
{
    public const float En = 360;
    public static readonly string[] Sablonlar =
    {
        "Boş sayfa", "Çizgili", "Çizgili (dar)", "Çizgili (geniş)", "Kareli", "Kareli (küçük)",
        "Noktalı", "Cornell", "Günlük plan", "Haftalık plan", "Yapılacaklar", "Günlük"
    };
    public static readonly string[] KagitRenkleri = { "#FAF9F4", "#F6EBCB", "#101114" };

    public Sayfa Sayfa { get; set; } = new();
    public int Sablon { get; set; }
    public int KagitRengi { get; set; }
    public float Oran { get; set; } = 1.414f;
    // Metin modu: kâğıt ortalanmak yerine tüm editör alanını doldurur
    public bool TamEkran { get; set; }
    // Notun kâğıt arka planı için galeriden seçilen özel görsel (editör > Kağıt rengi menüsü)
    public string KagitYolu { get; set; } = "";

    Microsoft.Maui.Graphics.IImage? resim;
    string resimYolu = "";
    Microsoft.Maui.Graphics.IImage? kagitResim;
    string kagitResimYolu = "";

    // Özel kâğıt görselini yükler (yol değişmedikçe önbellekten kullanır)
    Microsoft.Maui.Graphics.IImage? OzelKagitYukle()
    {
        if (KagitYolu == "") return null;
        if (kagitResimYolu != KagitYolu || kagitResim == null)
        {
            if (!File.Exists(KagitYolu)) return null;
            using var akis = File.OpenRead(KagitYolu);
            kagitResim = PlatformImage.FromStream(akis);
            kagitResimYolu = KagitYolu;
        }
        return kagitResim;
    }

    // Kâğıdın ekrandaki yeri ve ölçeği
    public (float Olcek, float X, float Y) Yerlestir(float genislik, float yukseklik)
    {
        float boy = En * Oran;
        float olcek = Math.Min(genislik / En, yukseklik / boy);
        return (olcek, (genislik - En * olcek) / 2, (yukseklik - boy * olcek) / 2);
    }

    public void Draw(ICanvas canvas, RectF alan)
    {
        if (TamEkran)
        {
            // Tam ekran dolgu: kâğıt genişliği ekran genişliğine eşitlenir,
            // şablon (çizgi/kare/nokta) tüm yüksekliğe yayılır; kağıt gibi görünür.
            float o = alan.Width / En;
            float b = alan.Height / o;
            canvas.Scale(o, o);
            canvas.ClipRectangle(0, 0, En, b);

            canvas.FillColor = Color.FromArgb(KagitRenkleri[KagitRengi]);
            canvas.FillRectangle(0, 0, En, b);

            // Özel kâğıt görseli tüm ekranı doldurur, şablon üstünde kalır
            var ozel = OzelKagitYukle();
            if (ozel != null) canvas.DrawImage(ozel, 0, 0, En, b);

            var dolguCizgiRengi = Color.FromArgb(KagitRengi == 2 ? "#45FFFFFF" : "#8894A8C0");
            canvas.FillColor = dolguCizgiRengi;
            canvas.StrokeColor = dolguCizgiRengi;
            canvas.StrokeSize = 1;
            SablonCiz(canvas, b);
            return;
        }

        var (olcek, x, y) = Yerlestir(alan.Width, alan.Height);
        float boy = En * Oran;
        bool koyu = KagitRengi == 2;

        canvas.SaveState();
        canvas.Translate(x, y);
        canvas.Scale(olcek, olcek);
        canvas.ClipRectangle(0, 0, En, boy);

        canvas.FillColor = Color.FromArgb(KagitRenkleri[KagitRengi]);
        canvas.FillRectangle(0, 0, En, boy);

        var cizgiRengi = Color.FromArgb(koyu ? "#45FFFFFF" : "#8894A8C0");
        canvas.FillColor = cizgiRengi;
        canvas.StrokeColor = cizgiRengi;
        canvas.StrokeSize = 1;
        SablonCiz(canvas, boy);

        // Özel kâğıt arka planı (galeriden seçilmişse) kâğıdın tamamını kaplar
        var ozelKagit = OzelKagitYukle();
        if (ozelKagit != null) canvas.DrawImage(ozelKagit, 0, 0, En, boy);

        if (Sayfa.Zemin != "" && File.Exists(Sayfa.Zemin))
        {
            if (resimYolu != Sayfa.Zemin)
            {
                using var akis = File.OpenRead(Sayfa.Zemin);
                resim = PlatformImage.FromStream(akis);
                resimYolu = Sayfa.Zemin;
            }
            if (resim != null) canvas.DrawImage(resim, 0, 0, En, boy);
        }

        canvas.StrokeLineCap = LineCap.Round;
        canvas.StrokeLineJoin = LineJoin.Round;
        foreach (var c in Sayfa.Cizgiler)
        {
            var n = c.Noktalar;
            if (n.Count < 2) continue;
            var yol = new PathF();
            yol.MoveTo(n[0], n[1]);
            if (n.Count == 2) yol.LineTo(n[0] + 0.1f, n[1]);
            for (int i = 2; i + 1 < n.Count; i += 2)
                yol.LineTo(n[i], n[i + 1]);
            // ibisPaint X stüdyosu: çizgi başına opaklık ve fırça tipi (1=ince kalem, 2=fırça, 3=marker)
            canvas.Alpha = Math.Clamp(c.Opaklik, 0.05f, 1f);
            canvas.StrokeSize = c.Kalinlik * (c.Tip == 1 ? 0.5f : c.Tip == 2 ? 1.7f : 1f);
            canvas.StrokeLineCap = c.Tip == 3 ? LineCap.Square : LineCap.Round;
            canvas.StrokeLineJoin = c.Tip == 3 ? LineJoin.Miter : LineJoin.Round;
            canvas.StrokeColor = Color.FromArgb(c.Renk);
            canvas.DrawPath(yol);
        }
        canvas.Alpha = 1f;
        canvas.RestoreState();
    }

    void SablonCiz(ICanvas c, float boy)
    {
        void Yatay(float bas, float aralik, float sol = 0, float sag = En)
        {
            for (float y = bas; y < boy; y += aralik) c.DrawLine(sol, y, sag, y);
        }
        void Kare(float aralik)
        {
            Yatay(aralik, aralik);
            for (float x = aralik; x < En; x += aralik) c.DrawLine(x, 0, x, boy);
        }

        switch (Sablon)
        {
            case 1: Yatay(32, 28); break;
            case 2: Yatay(24, 19); break;
            case 3: Yatay(48, 44); break;
            case 4: Kare(24); break;
            case 5: Kare(15); break;
            case 6:
                for (float y = 20; y < boy; y += 20)
                    for (float x = 20; x < En; x += 20)
                        c.FillCircle(x, y, 1.2f);
                break;
            case 7: // Cornell
                Yatay(60, 28, 100);
                c.StrokeSize = 2;
                c.DrawLine(0, 44, En, 44);
                c.DrawLine(100, 44, 100, boy - 90);
                c.DrawLine(0, boy - 90, En, boy - 90);
                break;
            case 8: // Günlük plan
                c.DrawRoundedRectangle(16, 14, En - 32, 36, 8);
                c.DrawLine(70, 62, 70, boy - 12);
                Yatay(84, 30, 16, En - 16);
                break;
            case 9: // Haftalık plan
                float kutu = (boy - 24) / 4;
                for (int i = 0; i < 4; i++)
                    for (int j = 0; j < 2; j++)
                        c.DrawRoundedRectangle(10 + j * 173, 10 + i * kutu, 167, kutu - 8, 10);
                break;
            case 10: // Yapılacaklar
                for (float y = 40; y < boy - 10; y += 32)
                {
                    c.DrawRoundedRectangle(20, y - 16, 16, 16, 4);
                    c.DrawLine(48, y, En - 20, y);
                }
                break;
            case 11: // Günlük
                c.DrawRoundedRectangle(16, 14, 110, 30, 8);
                for (int i = 0; i < 5; i++) c.DrawCircle(210 + i * 30, 29, 11);
                Yatay(76, 28, 16, En - 16);
                break;
        }
    }
}
