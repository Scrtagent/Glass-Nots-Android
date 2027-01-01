using Microsoft.Maui.Controls.Shapes;

namespace NotsAndroid;

// Telefonun gri pencereleri yerine cam görünümlü pencereler.
// Aynı isimli metotlar sayesinde kodun geri kalanı bunları kullanır.
public partial class MainPage
{
    View? acikPencere;
    Action? pencereIptal;

    public new async Task<bool> DisplayAlertAsync(string baslik, string mesaj, string evet, string hayir) =>
        await Pencere(baslik, mesaj, new[] { hayir, evet }, null) == 1;

    public new async Task DisplayAlertAsync(string baslik, string mesaj, string tamam) =>
        await Pencere(baslik, mesaj, new[] { tamam }, null);

    public new async Task<string?> DisplayPromptAsync(string baslik, string mesaj, string tamam, string iptal,
        string? placeholder = null, int maxLength = -1, Keyboard? keyboard = null, string initialValue = "")
    {
        var kutu = new Entry
        {
            Keyboard = keyboard ?? Keyboard.Default, IsPassword = true, TextColor = Colors.White,
            MaxLength = maxLength < 0 ? 100 : maxLength, HorizontalTextAlignment = TextAlignment.Center, FontSize = 24
        };
        return await Pencere(baslik, mesaj, new[] { iptal, tamam }, kutu) == 1 ? kutu.Text ?? "" : null;
    }

    public new async Task<string?> DisplayActionSheetAsync(string baslik, string iptal, string? sil, params string[] secenekler)
    {
        var hepsi = secenekler.ToList();
        if (sil != null) hepsi.Add(sil);
        hepsi.Add(iptal);
        int no = await Pencere(baslik, "", hepsi.ToArray(), null);
        return no < 0 ? iptal : hepsi[no];
    }

    Task<int> Pencere(string baslik, string mesaj, string[] dugmeler, Entry? kutu)
    {
        pencereIptal?.Invoke();
        var sonuc = new TaskCompletionSource<int>();
        var katman = new Grid();

        void Kapat(int no)
        {
            kutu?.Unfocus();
            Kok.Children.Remove(katman);
            acikPencere = null;
            pencereIptal = null;
            sonuc.TrySetResult(no);
        }

        // Görünmez zemin: arkaya dokunulmasını engeller, gri gölge yapmaz
        var zemin = new ContentView { BackgroundColor = Color.FromArgb("#01000000") };
        Dokun(zemin, () => Kapat(-1));
        katman.Add(zemin);

        var icerik = new VerticalStackLayout { Spacing = 10 };
        icerik.Add(new Label { Text = baslik, TextColor = Colors.White, FontSize = 20, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center });
        if (mesaj != "")
            icerik.Add(new Label { Text = mesaj, TextColor = Color.FromArgb("#E0FFFFFF"), FontSize = 15, HorizontalTextAlignment = TextAlignment.Center });
        if (kutu != null) icerik.Add(kutu);

        bool yanYana = dugmeler.Length <= 2;
        var alan = new Grid { ColumnSpacing = 10, RowSpacing = 8, Margin = new Thickness(0, 8, 0, 0) };
        for (int i = 0; i < dugmeler.Length; i++)
        {
            int no = i;
            var dugme = new Border
            {
                Padding = new Thickness(10, 13), Stroke = Color.FromArgb("#60FFFFFF"),
                BackgroundColor = Color.FromArgb(dugmeler.Length > 1 && i == dugmeler.Length - 1 && yanYana ? "#7000B4FF" : "#25FFFFFF"),
                StrokeShape = new RoundRectangle { CornerRadius = 22 },
                Content = new Label { Text = dugmeler[i], TextColor = Colors.White, FontSize = 15, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center }
            };
            Dokun(dugme, () => Kapat(no));
            if (yanYana)
            {
                alan.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                alan.Add(dugme, i, 0);
            }
            else
            {
                alan.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                alan.Add(dugme, 0, i);
            }
        }
        icerik.Add(alan);

        var kart = new Border
        {
            Content = icerik, Padding = 20, Margin = 28, VerticalOptions = LayoutOptions.Center,
            BackgroundColor = Color.FromArgb("#E61A2633"), StrokeThickness = 1.4,
            StrokeShape = new RoundRectangle { CornerRadius = 34 },
            Stroke = new LinearGradientBrush(new GradientStopCollection
            {
                new GradientStop(Color.FromArgb("#C0FFFFFF"), 0f),
                new GradientStop(Color.FromArgb("#20FFFFFF"), 0.5f),
                new GradientStop(Color.FromArgb("#80FFFFFF"), 1f),
            }, new Point(0, 0), new Point(1, 1)),
            Scale = 0.85, Opacity = 0
        };
        katman.Add(kart);

        Kok.Children.Add(katman);
        acikPencere = katman;
        pencereIptal = () => Kapat(-1);
        _ = kart.FadeToAsync(1, 150);
        _ = kart.ScaleToAsync(1, 280, Easing.SpringOut);
        return sonuc.Task;
    }
}
