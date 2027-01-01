<div align="center">

# 💎 Glass Notes

### Notes as light as glass, as warm as paper.

**v4.0.0 — Open Source Release**

[![License: MIT](https://img.shields.io/badge/License-MIT-22c55e.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-11.0-512bd4.svg)](https://dotnet.microsoft.com/)
[![MAUI](https://img.shields.io/badge/UI-.NET%20MAUI-512bd4.svg)](https://dotnet.microsoft.com/apps/maui)
[![Platform](https://img.shields.io/badge/Platform-Android%2024%2B-3ddc84.svg)](#)
[![Languages](https://img.shields.io/badge/Languages-14-f59e0b.svg)](#-available-in-14-languages)
[![Download](https://img.shields.io/badge/Download-GlassNotesV4.apk-7c3aed.svg)](#-download--install)

</div>

---

## ✨ What is Glass Notes?

Glass Notes is a note-taking application built with **.NET MAUI**, featuring a
*Liquid Glass* design language. It brings fast note-taking, drawing, folder
organization, and PDF export together under one roof. All of your data stays
**on your device** — no servers, no accounts, no tracking.

---

## 📥 Download & Install

Get the latest release in seconds:

1. Open the **[Releases](../../releases)** page of this repository.
2. Download **`GlassNotesV4.apk`** from the assets of the latest release.
3. On your Android device, allow installation from unknown sources if prompted,
   then open the APK and tap **Install**.

> Requires **Android 7.0 (API 24)** or newer.

---

## 🚀 What's New in v4.0.0

### 🖼 Customizable Backgrounds *(new)*
- **App-wide background photo:** pick any photo from your gallery in
  Settings → *Photo*.
- **Dimming slider (0 – 0.8):** adjust the opacity of your background image;
  it is reloaded automatically on every launch.
- **Reset to default:** restore the Liquid Glass wallpaper with a single tap.

### 🎨 Per-Note Custom Paper *(new)*
- The editor's **Paper color** menu now includes *Choose image from gallery*:
  give every note its own paper texture or photo.
- **Smart readability:** dark papers are detected automatically (luminance
  sampling) and the text & pen color switch to white; light papers keep dark ink.
- Custom paper is rendered consistently in the drawing studio, the fullscreen
  text mode, and **PDF exports**.

### 💎 Liquid Glass Interface
- Frosted-glass buttons, pill-shaped toolbars, and smooth transitions.
- The bottom toolbar and word counter are now **pinned to the very bottom** of
  the screen — the writing area stays uninterrupted and spacious.

### ✍️ Rich Text Editor
- Bold / italic formatting, **checklists** (☑ List), and photos embedded in notes.
- Live **word & character counter**.
- Draft autosave: whatever you typed is never lost, even if the app closes.

### 🖌 Drawing Studio
- ibisPaint-style fullscreen drawing mode: undo / redo, color palette,
  stroke width, and image insertion onto the canvas.

### 🗂 Organization & Safety
- Folders, long-press menus, and a **trash bin** (deleted notes are purged
  together with their attached images).
- **PDF export:** with the selected paper color/template and custom background image.

### 🌍 Available in 14 Languages
Turkish, English, German, French, Spanish, Italian, Portuguese, Russian,
Arabic, Persian, Hindi, Japanese, Korean, and Chinese — the interface language
is selected automatically from your device language and can be changed in Settings.

---

## 🛠 Build from Source

| Requirement | Version |
|---|---|
| .NET SDK | **11.0** |
| Workload | `dotnet workload install maui-android` |
| Target platform | Android 24+ (net11.0-android) |

```bash
# Build
dotnet build "Surum3 Notlar/Surum3 Notlar.csproj" -f net11.0-android

# Deploy to a device/emulator and run
dotnet build "Surum3 Notlar/Surum3 Notlar.csproj" -f net11.0-android -t:Run
```

> **Note:** The project targets `net11.0-android`; passing `-f net10.0-android`
> results in a NETSDK1005 error.

---

## 📁 Project Structure

```
Surum3 Notlar/
├── Surum3 Notlar.slnx           # Solution
└── Surum3 Notlar/
    ├── MainPage.xaml(.cs)       # Main UI (Liquid Glass)
    ├── MainPage.Editor.cs       # Text editor + paper logic
    ├── MainPage.Ayarlar.cs      # Settings, gallery picker, dimming
    ├── MainPage.GlassUI.cs      # Glass components & menus
    ├── MainPage.Klasorler.cs    # Folders & trash bin
    ├── Cizim.cs                 # Drawing studio + paper rendering
    ├── NotModel.cs              # Note data (incl. KagitGorsel)
    ├── Dil.cs                   # 14-language translations
    ├── Pdf.cs                   # PDF export
    └── Ayarlar.cs               # Preference persistence
```

Data is stored as `notlar.json` + preference keys inside `AppDataDirectory`;
background and paper images are copied into app-private storage.

---

## 🤝 Contributing

1. Fork the repo → 2. Create a feature branch (`git checkout -b feature/x`) →
3. Commit your changes (`git commit -m "Add feature: y"`) → 4. Push → open a PR.

Please use the issues section for bug reports and feature requests.

---

## 📬 Contact

Follow or reach out for feedback, ideas, and release announcements:

- **Instagram:** [@alyakujou_710](https://instagram.com/alyakujou_710)
- **TikTok:** [@alyakujou_710](https://tiktok.com/@alyakujou_710)

---

## 📄 License

This project is released under the **MIT License** — see the [LICENSE](LICENSE)
file for details. © 2027 Glass Notes Contributors.

<div align="center">

**Built with love and transparent-as-glass code. 💎**

</div>