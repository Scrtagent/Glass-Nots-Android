namespace NotsAndroid;

// Nota basılı tutunca açılan cam menü
public class CamMenu : View
{
    public static readonly BindableProperty FavoriMiProperty =
        BindableProperty.Create(nameof(FavoriMi), typeof(bool), typeof(CamMenu), false);

    public bool FavoriMi
    {
        get => (bool)GetValue(FavoriMiProperty);
        set => SetValue(FavoriMiProperty, value);
    }

    // Menü satırlarının etiketleri (boşluk listesi); índice sabittir:
    // 0 = favori, 1 = düzenle, 2 = kopyala, 3 = sil, 4 = sabitle, 5 = klasöre taşı, 6 = etiketler, 7 = paylaş
    public static readonly BindableProperty SeceneklerProperty =
        BindableProperty.Create(nameof(Secenekler), typeof(List<string>), typeof(CamMenu), new List<string>());

    public List<string> Secenekler
    {
        get => (List<string>)GetValue(SeceneklerProperty);
        set => SetValue(SeceneklerProperty, value);
    }

    // -1 = boşluğa dokunuldu
    public event Action<int>? Secildi;

    public void Bildir(int secim) => Secildi?.Invoke(secim);

    public void Ac()
    {
        Handler?.Invoke(nameof(Ac));   // önce arkanın görüntüsünü al
        IsVisible = true;
    }
}

#if ANDROID
public class CamMenuHandler : Microsoft.Maui.Handlers.ViewHandler<CamMenu, CamMenuView>
{
    public static readonly IPropertyMapper<CamMenu, CamMenuHandler> Mapper =
        new PropertyMapper<CamMenu, CamMenuHandler>(Microsoft.Maui.Handlers.ViewHandler.ViewMapper)
        {
            [nameof(CamMenu.FavoriMi)] = (h, v) => { if (h.PlatformView != null) h.PlatformView.FavoriMi = v.FavoriMi; },
            [nameof(CamMenu.Secenekler)] = (h, v) => { if (h.PlatformView != null) h.PlatformView.Secenekler = v.Secenekler; }
        };

    public static readonly CommandMapper<CamMenu, CamMenuHandler> Komutlar =
        new(Microsoft.Maui.Handlers.ViewHandler.ViewCommandMapper)
        {
            [nameof(CamMenu.Ac)] = (h, v, a) => h.PlatformView?.Hazirla()
        };

    public CamMenuHandler() : base(Mapper, Komutlar) { }

    protected override CamMenuView CreatePlatformView() => new CamMenuView(Context);

    protected override void ConnectHandler(CamMenuView platformView)
    {
        base.ConnectHandler(platformView);
        platformView.SecimYapildi = i => VirtualView?.Bildir(i);
    }
}

public class CamMenuView : Android.Views.View
{
    // Cam: kenarda ışığı büker, renkleri canlandırır, kenarına ışık vurur
    const string CamKodu = @"
uniform shader content;
uniform float2 merkez;
uniform float2 yari;
uniform float yaricap;
uniform float dp;

half4 main(float2 koord) {
    float2 p = koord - merkez;
    float2 q = abs(p) - yari + yaricap;
    float2 dis = max(q, 0.0);
    float d = length(dis) + min(max(q.x, q.y), 0.0) - yaricap;
    if (d > 0.0) return half4(0.0);

    float2 yon = sign(p) * dis;
    if (length(yon) < 0.001) yon = q.x > q.y ? float2(sign(p.x), 0.0) : float2(0.0, sign(p.y));
    yon = yon / max(length(yon), 0.001);

    float kenar = clamp(1.0 + d / (26.0 * dp), 0.0, 1.0);
    float bukme = kenar * kenar * kenar;
    float2 kaynak = koord + yon * bukme * 30.0 * dp;
    float2 kayma = yon * bukme * 5.0 * dp;

    float3 renk = float3(content.eval(kaynak + kayma).r,
                         content.eval(kaynak).g,
                         content.eval(kaynak - kayma).b);

    float gri = dot(renk, float3(0.299, 0.587, 0.114));
    renk = mix(float3(gri), renk, 1.35);
    renk = mix(renk, float3(1.0), 0.11 + 0.06 * (1.0 - (p.y + yari.y) / (2.0 * yari.y)));

    float cizgi = smoothstep(-2.2 * dp, -0.4 * dp, d);
    float yonlu = pow(abs(dot(yon, normalize(float2(-0.45, -0.9)))), 2.0);
    renk += cizgi * (0.16 + 0.70 * yonlu);
    renk += kenar * kenar * 0.14 * yonlu;

    float a = clamp(-d, 0.0, 1.0);
    return half4(half3(clamp(renk, 0.0, 1.0)) * a, a);
}";

    public Action<int>? SecimYapildi;
    public bool FavoriMi;
    public List<string> Secenekler = new();

    readonly float dp;
    readonly Android.Graphics.Paint boya = new(Android.Graphics.PaintFlags.AntiAlias);
    Android.Graphics.RenderNode? arka;

    int uzerinde = -1;
    float hapY, hapHedef;
    long acilis;

    public CamMenuView(Android.Content.Context context) : base(context)
    {
        dp = context.Resources!.DisplayMetrics!.Density;
    }

    float Genislik => 250 * dp;
    float Satir => 56 * dp;
    // Menü yüksekliği satır sayısına göre dinamik büyür
    float Yukseklik => Satir * Math.Max(Secenekler.Count, 1) + 16 * dp;
    float Sol => (Width - Genislik) / 2;
    float Ust => (Height - Yukseklik) / 2;

    // Menü görünmeden hemen önce sayfanın resmini çeker
    public void Hazirla()
    {
        uzerinde = -1;
        acilis = Android.OS.SystemClock.UptimeMillis();
        if (OperatingSystem.IsAndroidVersionAtLeast(29) &&
            Parent is Android.Views.View sayfa && sayfa.Width > 0 && sayfa.Height > 0)
        {
            var resim = new Android.Graphics.RenderNode("arka");
            resim.SetPosition(0, 0, sayfa.Width, sayfa.Height);
            sayfa.Draw(resim.BeginRecording(sayfa.Width, sayfa.Height));
            resim.EndRecording();
            arka = resim;
        }
        Invalidate();
    }

    int SatirBul(float px, float py)
    {
        if (px < Sol || px > Sol + Genislik || py < Ust || py > Ust + Yukseklik) return -1;
        return Math.Clamp((int)((py - Ust - 8 * dp) / Satir), 0, Math.Max(Secenekler.Count - 1, 0));
    }

    public override bool OnTouchEvent(Android.Views.MotionEvent? e)
    {
        if (e == null) return false;
        int satir = SatirBul(e.GetX(), e.GetY());

        switch (e.ActionMasked)
        {
            case Android.Views.MotionEventActions.Down:
            case Android.Views.MotionEventActions.Move:
                if (satir >= 0)
                {
                    hapHedef = Ust + 8 * dp + satir * Satir;
                    if (uzerinde < 0) hapY = hapHedef;
                }
                uzerinde = satir;
                break;
            case Android.Views.MotionEventActions.Up:
                uzerinde = -1;
                if (satir >= 0 && Ayarlar.Titresim) PerformHapticFeedback(Android.Views.FeedbackConstants.ContextClick);
                SecimYapildi?.Invoke(satir);
                break;
            case Android.Views.MotionEventActions.Cancel:
                uzerinde = -1;
                break;
        }
        Invalidate();
        return true;
    }

    protected override void OnDraw(Android.Graphics.Canvas canvas)
    {
        base.OnDraw(canvas);
        if (Width == 0) return;

        // Açılırken yaylanarak büyüme
        float t = Math.Min((Android.OS.SystemClock.UptimeMillis() - acilis) / 320f, 1f);
        float u = t - 1;
        float olcek = 0.7f + 0.3f * (1 + 2.6f * u * u * u + 1.6f * u * u);

        float g = Genislik * olcek, y = Yukseklik * olcek;
        float mx = Width / 2f, my = Height / 2f;
        float l = mx - g / 2, ust = my - y / 2, sag = mx + g / 2, alt = my + y / 2;
        float r = 34 * dp;

        // Gölge (sadece panelin dışında)
        var sekil = new Android.Graphics.Path();
        sekil.AddRoundRect(l, ust, sag, alt, r, r, Android.Graphics.Path.Direction.Cw!);
        canvas.Save();
        canvas.ClipOutPath(sekil);
        Dolgu(Android.Graphics.Color.Black);
        boya.SetShadowLayer(28 * dp, 0, 12 * dp, Android.Graphics.Color.Argb(110, 0, 0, 0));
        canvas.DrawPath(sekil, boya);
        boya.ClearShadowLayer();
        canvas.Restore();

        if (arka != null && OperatingSystem.IsAndroidVersionAtLeast(33) && canvas.IsHardwareAccelerated)
        {
            var katman = new Android.Graphics.RenderNode("cammenu");
            katman.SetPosition(0, 0, Width, Height);
            var c = katman.BeginRecording(Width, Height);
            c.DrawRenderNode(arka);
            katman.EndRecording();

            var cam = new Android.Graphics.RuntimeShader(CamKodu);
            cam.SetFloatUniform("merkez", mx, my);
            cam.SetFloatUniform("yari", g / 2, y / 2);
            cam.SetFloatUniform("yaricap", r);
            cam.SetFloatUniform("dp", dp);

            var bulanik = Android.Graphics.RenderEffect.CreateBlurEffect(
                9 * dp, 9 * dp, Android.Graphics.Shader.TileMode.Clamp!);
            var efekt = Android.Graphics.RenderEffect.CreateRuntimeShaderEffect(cam, "content");
            katman.SetRenderEffect(Android.Graphics.RenderEffect.CreateChainEffect(efekt, bulanik));
            canvas.DrawRenderNode(katman);
        }
        else
        {
            Dolgu(Android.Graphics.Color.Argb(235, 52, 78, 90));
            canvas.DrawPath(sekil, boya);
        }

        canvas.Save();
        canvas.Scale(olcek, olcek, mx, my);

        // Parmağın altındaki cam hap (kayarak gelir)
        if (uzerinde >= 0)
        {
            hapY += (hapHedef - hapY) * 0.35f;
            float h1 = Sol + 8 * dp, h2 = Sol + Genislik - 8 * dp, yr = Satir / 2;
            Dolgu(Android.Graphics.Color.Argb(55, 255, 255, 255));
            canvas.DrawRoundRect(h1, hapY, h2, hapY + Satir, yr, yr, boya);
            Dolgu(Android.Graphics.Color.Argb(130, 255, 255, 255));
            boya.SetStyle(Android.Graphics.Paint.Style.Stroke);
            boya.StrokeWidth = 1.2f * dp;
            canvas.DrawRoundRect(h1, hapY, h2, hapY + Satir, yr, yr, boya);
        }

        // Satır etiketleri paylaşımlı taraftan gelir (Dil.T ile çevrilmiş); indeks 3 hâlâ kırmızı sil
        for (int i = 0; i < Secenekler.Count; i++)
        {
            var renk = i == 3 ? Android.Graphics.Color.Rgb(255, 130, 130) : Android.Graphics.Color.White;
            float cy = Ust + 8 * dp + Satir * (i + 0.5f);

            SimgeCiz(canvas, i, Sol + 36 * dp, cy, renk);

            Dolgu(renk);
            boya.TextSize = 17 * dp;
            boya.TextAlign = Android.Graphics.Paint.Align.Left;
            boya.SetTypeface(Ayarlar.Harf);
            float sigan = Genislik - 76 * dp, olcu = boya.MeasureText(Secenekler[i]);
            if (olcu > sigan) boya.TextSize *= sigan / olcu;
            canvas.DrawText(Secenekler[i], Sol + 62 * dp, cy + 6 * dp, boya);
        }
        canvas.Restore();

        if (t < 1 || (uzerinde >= 0 && Math.Abs(hapHedef - hapY) > 0.5f)) PostInvalidateOnAnimation();
    }

    void SimgeCiz(Android.Graphics.Canvas c, int i, float x, float y, Android.Graphics.Color renk)
    {
        Dolgu(renk);
        boya.SetStyle(Android.Graphics.Paint.Style.Stroke);
        boya.StrokeWidth = 2 * dp;
        boya.StrokeCap = Android.Graphics.Paint.Cap.Round;
        boya.StrokeJoin = Android.Graphics.Paint.Join.Round;
        var yol = new Android.Graphics.Path();

        if (i == 0) // kalp
        {
            yol.MoveTo(x, y + 9 * dp);
            yol.CubicTo(x - 16 * dp, y - 1 * dp, x - 8 * dp, y - 14 * dp, x, y - 5 * dp);
            yol.CubicTo(x + 8 * dp, y - 14 * dp, x + 16 * dp, y - 1 * dp, x, y + 9 * dp);
            if (FavoriMi) boya.SetStyle(Android.Graphics.Paint.Style.FillAndStroke);
        }
        else if (i == 1) // kalem
        {
            yol.MoveTo(x - 9 * dp, y + 9 * dp);
            yol.LineTo(x - 7 * dp, y + 3 * dp);
            yol.LineTo(x + 5 * dp, y - 9 * dp);
            yol.LineTo(x + 9 * dp, y - 5 * dp);
            yol.LineTo(x - 3 * dp, y + 7 * dp);
            yol.Close();
        }
        else if (i == 2) // iki kağıt
        {
            c.DrawRoundRect(x - 4 * dp, y - 4 * dp, x + 9 * dp, y + 10 * dp, 3 * dp, 3 * dp, boya);
            yol.MoveTo(x - 8 * dp, y + 4 * dp);
            yol.LineTo(x - 8 * dp, y - 9 * dp);
            yol.LineTo(x + 4 * dp, y - 9 * dp);
        }
        else if (i == 3) // çöp kutusu
        {
            yol.MoveTo(x - 9 * dp, y - 6 * dp);
            yol.LineTo(x + 9 * dp, y - 6 * dp);
            yol.MoveTo(x - 3 * dp, y - 10 * dp);
            yol.LineTo(x + 3 * dp, y - 10 * dp);
            yol.MoveTo(x - 7 * dp, y - 6 * dp);
            yol.LineTo(x - 5 * dp, y + 10 * dp);
            yol.LineTo(x + 5 * dp, y + 10 * dp);
            yol.LineTo(x + 7 * dp, y - 6 * dp);
        }
        else if (i == 4) // atkı (sabit)
        {
            c.DrawCircle(x, y - 4 * dp, 5 * dp, boya);
            yol.MoveTo(x, y + 1 * dp);
            yol.LineTo(x, y + 10 * dp);
            yol.MoveTo(x - 4 * dp, y + 4 * dp);
            yol.LineTo(x + 4 * dp, y + 4 * dp);
        }
        else if (i == 5) // klasör
        {
            yol.MoveTo(x - 10 * dp, y - 5 * dp);
            yol.LineTo(x - 3 * dp, y - 5 * dp);
            yol.LineTo(x - 1 * dp, y - 8 * dp);
            yol.LineTo(x + 10 * dp, y - 8 * dp);
            yol.LineTo(x + 10 * dp, y + 8 * dp);
            yol.LineTo(x - 10 * dp, y + 8 * dp);
            yol.Close();
        }
        else if (i == 6) // etiket
        {
            yol.MoveTo(x - 9 * dp, y - 1 * dp);
            yol.LineTo(x - 1 * dp, y - 9 * dp);
            yol.LineTo(x + 9 * dp, y - 9 * dp);
            yol.LineTo(x + 9 * dp, y + 1 * dp);
            yol.LineTo(x + 1 * dp, y + 9 * dp);
            yol.Close();
            c.DrawCircle(x + 4.5f * dp, y - 4.5f * dp, 1.6f * dp, boya);
        }
        else // paylaş (üç düğüm + bağlantılar)
        {
            c.DrawCircle(x - 7 * dp, y, 3.2f * dp, boya);
            c.DrawCircle(x + 6 * dp, y - 8 * dp, 3.2f * dp, boya);
            c.DrawCircle(x + 6 * dp, y + 8 * dp, 3.2f * dp, boya);
            yol.MoveTo(x - 4 * dp, y - 1.6f * dp);
            yol.LineTo(x + 3 * dp, y - 6.4f * dp);
            yol.MoveTo(x - 4 * dp, y + 1.6f * dp);
            yol.LineTo(x + 3 * dp, y + 6.4f * dp);
        }
        c.DrawPath(yol, boya);
    }

    void Dolgu(Android.Graphics.Color renk)
    {
        boya.SetStyle(Android.Graphics.Paint.Style.Fill);
        boya.Color = renk;
    }
}
#endif
