namespace NotsAndroid;

// Alt navigasyon çubuğu (görünümü Android tarafında çiziliyor)
public class CamNav : View
{
    public static readonly BindableProperty SeciliProperty =
        BindableProperty.Create(nameof(Secili), typeof(int), typeof(CamNav), 0);

    public int Secili
    {
        get => (int)GetValue(SeciliProperty);
        set => SetValue(SeciliProperty, value);
    }

    public event Action<int>? Dokunuldu;

    public void Bildir(int sekme) => Dokunuldu?.Invoke(sekme);
}

#if ANDROID
public class CamNavHandler : Microsoft.Maui.Handlers.ViewHandler<CamNav, CamNavView>
{
    public static readonly IPropertyMapper<CamNav, CamNavHandler> Mapper =
        new PropertyMapper<CamNav, CamNavHandler>(Microsoft.Maui.Handlers.ViewHandler.ViewMapper)
        {
            [nameof(CamNav.Secili)] = (h, v) => h.PlatformView?.SecimAyarla(v.Secili)
        };

    public CamNavHandler() : base(Mapper) { }

    protected override CamNavView CreatePlatformView() => new CamNavView(Context);

    protected override void ConnectHandler(CamNavView platformView)
    {
        base.ConnectHandler(platformView);
        platformView.SekmeSecildi = i => VirtualView?.Bildir(i);
    }
}

public class CamNavView : Android.Views.View
{
    // Cam mercek: büyütür, kenarlarda ışığı kırar ve renkleri ayırır (Android 13+)
    const string MercekKodu = @"
uniform shader content;
uniform float2 merkez;
uniform float2 yari;
uniform float guc;

half4 main(float2 koord) {
    float2 p = koord - merkez;
    float r = yari.y;
    float2 q = abs(p) - yari + r;
    float2 dis = max(q, 0.0);
    float d = length(dis) + min(max(q.x, q.y), 0.0) - r;
    if (d > 0.0) return content.eval(koord);

    float kenar = clamp(1.0 + d / (r * 0.6), 0.0, 1.0);
    kenar = kenar * kenar;
    float2 yon = sign(p) * dis;
    if (length(yon) < 0.001) yon = float2(0.0, sign(p.y));
    yon = yon / max(length(yon), 0.001);

    float2 kaynak = merkez + p * (1.0 - 0.17 * guc) + yon * kenar * r * 0.42 * guc;
    float2 kayma = yon * kenar * r * 0.16 * guc;

    half4 kirmizi = content.eval(kaynak + kayma);
    half4 yesil = content.eval(kaynak);
    half4 mavi = content.eval(kaynak - kayma);
    half4 renk = half4(kirmizi.r, yesil.g, mavi.b, max(yesil.a, max(kirmizi.a, mavi.a)));
    float parlak = (0.13 + 0.09 * kenar) * guc;
    return renk * (1.0 - parlak) + half4(parlak);
}";

    static readonly string[] Adlar = { "Notlar", "Yeni", "Favoriler", "Ayarlar" };

    public Action<int>? SekmeSecildi;

    readonly float dp;
    readonly Android.Graphics.Paint boya = new(Android.Graphics.PaintFlags.AntiAlias);
    readonly Android.Graphics.RenderNode? katman;
    readonly Android.Graphics.RuntimeShader? mercek;

    int secili;
    bool basili;
    float x = -1, hedefX, hiz;      // merceğin yeri ve hızı
    float kalkma, kalkmaHizi;       // 0 = düz hap, 1 = havada cam balon
    long sonZaman;

    public CamNavView(Android.Content.Context context) : base(context)
    {
        dp = context.Resources!.DisplayMetrics!.Density;
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            katman = new Android.Graphics.RenderNode("camnav");
            mercek = new Android.Graphics.RuntimeShader(MercekKodu);
        }
    }

    float Kenar => 14 * dp;
    float SekmeGenisligi => (Width - 2 * Kenar) / 4f;
    float SekmeMerkezi(int i) => Kenar + SekmeGenisligi * (i + 0.5f);
    int SekmeBul(float px) => Math.Clamp((int)((px - Kenar) / SekmeGenisligi), 0, 3);

    public void SecimAyarla(int yeni)
    {
        secili = yeni;
        if (Width > 0 && !basili) hedefX = SekmeMerkezi(yeni);
        Invalidate();
    }

    protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
    {
        base.OnSizeChanged(w, h, oldw, oldh);
        x = hedefX = SekmeMerkezi(secili);
    }

    public override bool OnTouchEvent(Android.Views.MotionEvent? e)
    {
        if (e == null) return false;
        float px = Math.Clamp(e.GetX(), SekmeMerkezi(0), SekmeMerkezi(3));

        switch (e.ActionMasked)
        {
            case Android.Views.MotionEventActions.Down:
                Parent?.RequestDisallowInterceptTouchEvent(true);
                basili = true;
                hedefX = px;
                break;
            case Android.Views.MotionEventActions.Move:
                hedefX = px;
                break;
            case Android.Views.MotionEventActions.Up:
                basili = false;
                secili = SekmeBul(px);
                hedefX = SekmeMerkezi(secili);
                if (Ayarlar.Titresim) PerformHapticFeedback(Android.Views.FeedbackConstants.ContextClick);
                SekmeSecildi?.Invoke(secili);
                break;
            case Android.Views.MotionEventActions.Cancel:
                basili = false;
                hedefX = SekmeMerkezi(secili);
                break;
        }
        Invalidate();
        return true;
    }

    // Yaylanma hareketi
    bool Ilerlet()
    {
        long simdi = Android.OS.SystemClock.UptimeMillis();
        float dt = sonZaman == 0 ? 0.016f : Math.Min((simdi - sonZaman) / 1000f, 0.032f);
        sonZaman = simdi;

        float hedefKalkma = basili || Math.Abs(hedefX - x) > SekmeGenisligi * 0.15f ? 1 : 0;

        for (int i = 0; i < 4; i++)
        {
            float adim = dt / 4;
            hiz += ((hedefX - x) * 320 - hiz * 27) * adim;
            x += hiz * adim;
            kalkmaHizi += ((hedefKalkma - kalkma) * 380 - kalkmaHizi * 25) * adim;
            kalkma += kalkmaHizi * adim;
        }

        bool durdu = Math.Abs(hedefX - x) < 0.5f && Math.Abs(hiz) < 5 &&
                     Math.Abs(hedefKalkma - kalkma) < 0.005f && Math.Abs(kalkmaHizi) < 0.05f;
        if (durdu)
        {
            x = hedefX;
            kalkma = hedefKalkma;
            hiz = kalkmaHizi = 0;
            sonZaman = 0;
        }
        return !durdu;
    }

    protected override void OnDraw(Android.Graphics.Canvas canvas)
    {
        base.OnDraw(canvas);
        if (Width == 0) return;
        bool devam = Ilerlet();

        float k = Math.Clamp(kalkma, 0, 1.15f);
        float esneme = Math.Min(Math.Abs(hiz) / (dp * 5000), 0.2f);
        float yariG = (SekmeGenisligi / 2 - 4 * dp + 14 * dp * k) * (1 + esneme);
        float yariY = (28 * dp + 17 * dp * k) * (1 - esneme * 0.6f);
        float cy = Height / 2f;

        if (katman != null && mercek != null && OperatingSystem.IsAndroidVersionAtLeast(33) &&
            canvas.IsHardwareAccelerated)
        {
            katman.SetPosition(0, 0, Width, Height);
            var c = katman.BeginRecording(Width, Height);
            CubukCiz(c, k, yariG, yariY);
            katman.EndRecording();

            if (k > 0.01f)
            {
                mercek.SetFloatUniform("merkez", x, cy);
                mercek.SetFloatUniform("yari", yariG, yariY);
                mercek.SetFloatUniform("guc", Math.Min(k, 1) * (float)Ayarlar.Mercek);
                katman.SetRenderEffect(Android.Graphics.RenderEffect.CreateRuntimeShaderEffect(mercek, "content"));
            }
            else katman.SetRenderEffect(null);

            canvas.DrawRenderNode(katman);
        }
        else CubukCiz(canvas, k, yariG, yariY);

        if (k > 0.01f) CerceveCiz(canvas, x, cy, yariG, yariY, Math.Min(k, 1), 1.6f * dp);

        if (devam) PostInvalidateOnAnimation();
    }

    void CubukCiz(Android.Graphics.Canvas c, float k, float yariG, float yariY)
    {
        float cy = Height / 2f;
        float sol = 8 * dp, sag = Width - 8 * dp, yariBar = 33 * dp;

        Dolgu(Android.Graphics.Color.Argb((int)Ayarlar.CubukKoyulugu, 12, 16, 20));
        c.DrawRoundRect(sol, cy - yariBar, sag, cy + yariBar, yariBar, yariBar, boya);
        CerceveCiz(c, Width / 2f, cy, (sag - sol) / 2, yariBar, 0.55f, 1.2f * dp);

        // Seçili sekmenin gri hapı (balon havalanınca kaybolur)
        Dolgu(Android.Graphics.Color.Argb((int)(60 * (1 - Math.Min(k, 1))), 255, 255, 255));
        c.DrawRoundRect(x - yariG, cy - yariY, x + yariG, cy + yariY, yariY, yariY, boya);

        for (int i = 0; i < 4; i++)
        {
            float mx = SekmeMerkezi(i);
            SimgeCiz(c, i, mx, cy - 9 * dp);

            Dolgu(Android.Graphics.Color.White);
            boya.TextSize = 12 * dp;
            boya.TextAlign = Android.Graphics.Paint.Align.Center;
            boya.SetTypeface(Ayarlar.Harf);
            // Uzun kelimeler sekmeye sığsın diye küçültülür
            string ad = Dil.T(Adlar[i]);
            float sigan = SekmeGenisligi - 4 * dp, olcu = boya.MeasureText(ad);
            if (olcu > sigan) boya.TextSize *= sigan / olcu;
            c.DrawText(ad, mx, cy + 21 * dp, boya);
        }
    }

    void SimgeCiz(Android.Graphics.Canvas c, int i, float mx, float my)
    {
        Dolgu(Android.Graphics.Color.White);
        boya.SetStyle(Android.Graphics.Paint.Style.Stroke);
        boya.StrokeWidth = 2.2f * dp;
        boya.StrokeCap = Android.Graphics.Paint.Cap.Round;
        boya.StrokeJoin = Android.Graphics.Paint.Join.Round;

        if (i == 0) // not kağıdı
        {
            c.DrawRoundRect(mx - 9 * dp, my - 11 * dp, mx + 9 * dp, my + 11 * dp, 4 * dp, 4 * dp, boya);
            c.DrawLine(mx - 4 * dp, my - 4 * dp, mx + 4 * dp, my - 4 * dp, boya);
            c.DrawLine(mx - 4 * dp, my + 2 * dp, mx + 4 * dp, my + 2 * dp, boya);
        }
        else if (i == 1) // artı
        {
            c.DrawCircle(mx, my, 11 * dp, boya);
            c.DrawLine(mx - 5 * dp, my, mx + 5 * dp, my, boya);
            c.DrawLine(mx, my - 5 * dp, mx, my + 5 * dp, boya);
        }
        else if (i == 3) // dişli
        {
            c.DrawCircle(mx, my, 4 * dp, boya);
            c.DrawCircle(mx, my, 8.5f * dp, boya);
            for (int n = 0; n < 8; n++)
            {
                double aci = n * Math.PI / 4;
                float cos = (float)Math.Cos(aci), sin = (float)Math.Sin(aci);
                c.DrawLine(mx + cos * 9 * dp, my + sin * 9 * dp, mx + cos * 12 * dp, my + sin * 12 * dp, boya);
            }
        }
        else // yıldız
        {
            var yol = new Android.Graphics.Path();
            for (int n = 0; n < 10; n++)
            {
                double aci = -Math.PI / 2 + n * Math.PI / 5;
                float r = (n % 2 == 0 ? 12f : 5.5f) * dp;
                float px = mx + r * (float)Math.Cos(aci);
                float py = my + r * (float)Math.Sin(aci);
                if (n == 0) yol.MoveTo(px, py); else yol.LineTo(px, py);
            }
            yol.Close();
            c.DrawPath(yol, boya);
        }
    }

    // Üstten ve alttan ışık vuran cam kenarı
    void CerceveCiz(Android.Graphics.Canvas c, float mx, float my, float yg, float yy, float guc, float kalinlik)
    {
        int Beyaz(int a) => Android.Graphics.Color.Argb((int)(a * guc), 255, 255, 255).ToArgb();

        Dolgu(Android.Graphics.Color.White);
        boya.SetStyle(Android.Graphics.Paint.Style.Stroke);
        boya.StrokeWidth = kalinlik;
        boya.SetShader(new Android.Graphics.LinearGradient(
            mx - yg * 0.3f, my - yy, mx + yg * 0.3f, my + yy,
            new[] { Beyaz(220), Beyaz(40), Beyaz(40), Beyaz(160) },
            new[] { 0f, 0.35f, 0.7f, 1f },
            Android.Graphics.Shader.TileMode.Clamp!));
        c.DrawRoundRect(mx - yg, my - yy, mx + yg, my + yy, yy, yy, boya);
        boya.SetShader(null);
    }

    void Dolgu(Android.Graphics.Color renk)
    {
        boya.SetShader(null);
        boya.SetStyle(Android.Graphics.Paint.Style.Fill);
        boya.Color = renk;
    }
}
#endif
