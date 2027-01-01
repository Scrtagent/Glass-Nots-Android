#if ANDROID
using ABitmap = Android.Graphics.Bitmap;
using ACanvas = Android.Graphics.Canvas;
using AColor = Android.Graphics.Color;
using APaint = Android.Graphics.Paint;
using APath = Android.Graphics.Path;
#endif

namespace NotsAndroid;

// PDF açma ve PDF olarak dışa aktarma
public static class Pdf
{
    // PDF'in her sayfasını resme çevirir
    public static List<Sayfa> Ac(string pdfYolu, out float oran)
    {
        var sayfalar = new List<Sayfa>();
        oran = 1.414f;
#if ANDROID
        using var dosya = new Java.IO.File(pdfYolu);
        using var tanim = Android.OS.ParcelFileDescriptor.Open(dosya, Android.OS.ParcelFileMode.ReadOnly)!;
        using var okuyucu = new Android.Graphics.Pdf.PdfRenderer(tanim);
        for (int i = 0; i < Math.Min(okuyucu.PageCount, 40); i++)
        {
            var sayfa = okuyucu.OpenPage(i)!;
            int en = 1080, boy = en * sayfa.Height / sayfa.Width;
            using var resim = ABitmap.CreateBitmap(en, boy, ABitmap.Config.Argb8888!)!;
            resim.EraseColor(AColor.White);
            sayfa.Render(resim, null, null, Android.Graphics.Pdf.PdfRenderMode.ForDisplay);
            if (i == 0) oran = (float)boy / en;
            sayfa.Close();

            string yol = System.IO.Path.Combine(FileSystem.AppDataDirectory, $"pdf_{DateTime.Now.Ticks}_{i}.jpg");
            using (var akis = File.Create(yol))
                resim.Compress(ABitmap.CompressFormat.Jpeg!, 90, akis);
            resim.Recycle();
            sayfalar.Add(new Sayfa { Zemin = yol });
        }
        okuyucu.Close();
#endif
        return sayfalar;
    }

    public static string Olustur(NotModel n)
    {
        string yol = System.IO.Path.Combine(FileSystem.CacheDirectory, $"not_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
#if ANDROID
        using var belge = new Android.Graphics.Pdf.PdfDocument();
        var boya = new APaint(Android.Graphics.PaintFlags.AntiAlias);
        int no = 1;

        // Yazılı bölüm
        var satirlar = new List<string>();
        satirlar.AddRange(n.Icerik.Replace("\r", "\n").Split('\n'));
        satirlar.AddRange(n.Maddeler.Select(m => (m.Tamam ? "☑ " : "☐ ") + m.Yazi));
        satirlar.AddRange(n.Sayfalar.Where(s => s.Yazi != "").SelectMany(s => s.Yazi.Replace("\r", "\n").Split('\n')));

        bool yaziVar = satirlar.Any(s => s != "");
        bool cizimVar = n.Sayfalar.Any(s => s.Zemin != "" || s.Cizgiler.Count > 0);

        if (yaziVar || !cizimVar)
        {
            var bilgi = new Android.Graphics.Pdf.PdfDocument.PageInfo.Builder(595, 842, no++).Create()!;
            var sayfa = belge.StartPage(bilgi)!;
            var c = sayfa.Canvas!;
            boya.Color = AColor.Black;
            boya.TextSize = 22;
            boya.SetTypeface(Yazilar.Harf(n.Aile, n.Kalin));
            float y = 60;
            c.DrawText(n.Baslik, 40, y, boya);
            y += 34;
            boya.TextSize = 13;

            foreach (var satir in satirlar)
            {
                string kalan = satir;
                do
                {
                    if (y > 800)
                    {
                        belge.FinishPage(sayfa);
                        bilgi = new Android.Graphics.Pdf.PdfDocument.PageInfo.Builder(595, 842, no++).Create()!;
                        sayfa = belge.StartPage(bilgi)!;
                        c = sayfa.Canvas!;
                        y = 60;
                    }
                    int sigan = kalan.Length == 0 ? 0 : Math.Max(1, boya.BreakText(kalan, true, 515, null));
                    if (sigan < kalan.Length)
                    {
                        int bosluk = kalan.LastIndexOf(' ', sigan - 1);
                        if (bosluk > 0) sigan = bosluk + 1;
                    }
                    c.DrawText(kalan.Substring(0, sigan), 40, y, boya);
                    kalan = kalan.Substring(sigan);
                    y += 20;
                } while (kalan.Length > 0);
            }
            belge.FinishPage(sayfa);
        }

        // Kâğıt sayfaları
        if (cizimVar)
        {
            float boy = CizimKagidi.En * n.Oran;
            foreach (var s in n.Sayfalar)
            {
                var bilgi = new Android.Graphics.Pdf.PdfDocument.PageInfo.Builder(
                    (int)CizimKagidi.En, (int)boy, no++).Create()!;
                var sayfa = belge.StartPage(bilgi)!;
                var c = sayfa.Canvas!;
                c.DrawColor(AColor.ParseColor(CizimKagidi.KagitRenkleri[n.KagitRengi]));

                // Özel kâğıt arka planı (galeriden seçilmişse) sayfanın tamamını kaplar
                if (n.KagitGorsel != "" && File.Exists(n.KagitGorsel))
                {
                    using var ozelResim = Android.Graphics.BitmapFactory.DecodeFile(n.KagitGorsel)!;
                    c.DrawBitmap(ozelResim, null, new Android.Graphics.RectF(0, 0, CizimKagidi.En, boy), boya);
                }

                if (s.Zemin != "" && File.Exists(s.Zemin))
                {
                    using var resim = Android.Graphics.BitmapFactory.DecodeFile(s.Zemin)!;
                    c.DrawBitmap(resim, null, new Android.Graphics.RectF(0, 0, CizimKagidi.En, boy), boya);
                }

                boya.SetStyle(APaint.Style.Stroke);
                boya.StrokeCap = APaint.Cap.Round;
                boya.StrokeJoin = APaint.Join.Round;
                foreach (var cizgi in s.Cizgiler)
                {
                    var p = cizgi.Noktalar;
                    if (p.Count < 2) continue;
                    using var iz = new APath();
                    iz.MoveTo(p[0], p[1]);
                    iz.LineTo(p[0] + 0.1f, p[1]);
                    for (int i = 2; i + 1 < p.Count; i += 2) iz.LineTo(p[i], p[i + 1]);
                    boya.Color = AColor.ParseColor(cizgi.Renk);
                    boya.StrokeWidth = cizgi.Kalinlik;
                    c.DrawPath(iz, boya);
                }
                boya.SetStyle(APaint.Style.Fill);
                belge.FinishPage(sayfa);
            }
        }

        using (var akis = File.Create(yol))
            belge.WriteTo(akis);
        belge.Close();
#endif
        return yol;
    }
}
