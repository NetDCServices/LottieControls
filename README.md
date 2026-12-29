# LottieControl

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2%20%7C%204.8%20%7C%204.8.1-512BD4?logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/language-VB.NET-004B87)
![UI](https://img.shields.io/badge/UI-WinForms-0078D4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![Control](https://img.shields.io/badge/control-PictureBox-6A737D)
![Dependencies](https://img.shields.io/badge/NuGet%20dependencies-need-brightgreen)
![Rendering](https://img.shields.io/badge/Rendering-SkiaSharp%20Skottie-orange)
![License](https://img.shields.io/badge/License-MIT-green)

<img width="692" height="320" alt="LottieControl" src="https://github.com/user-attachments/assets/31efc0ed-1aa5-4086-82a9-587b05d8ae9e" />

[English](#english) | [فارسی](#فارسی)

---

## English

A lightweight Windows Forms control that plays Lottie animations. It inherits from the standard .NET `PictureBox` and renders each frame natively with SkiaSharp's Skottie module, so no browser or WebView is required.

### Features

- Plays Lottie `.json` files and dotLottie `.lottie` files (ZIP archives; the first animation inside `animations/` or `a/` is used).
- Transparent background (frames are rendered with an alpha channel).
- Aspect ratio is preserved; resize the control at design time or run time and the animation scales with it.
- Time-based playback: the animation keeps its real speed regardless of the render FPS setting.
- Properties: `LottieFile`, `FPS`, `AutoStart`, `Loop`, `SizeMode`.
- Runtime API: `Play()`, `Stop()`, `Restart()`, `CurrentFrame`, `FrameCount`, `DurationSeconds`, `IsPlaying`, `LastError`.
- Events: `FrameChanged`, `AnimationCompleted`.
- Design-time support: a file picker filtered to `*.json` and `*.lottie`, plus a Smart Tag (Tasks) panel. At design time the control shows only a "Lottie Box" placeholder and does not load the animation.

### Requirements

- Visual Studio with .NET Framework 4.7.2 or later (4.8 and 4.8.1 are also supported targets).
- Target platform: x86 or x64 (or AnyCPU with "Prefer 32-bit" turned off), because SkiaSharp uses native libraries.

### References

Framework references (add them to the class library project):

- `System.Windows.Forms`
- `System.Drawing`
- `System.Design` (file-name editor and design-time Smart Tag)
- `System.IO.Compression` (reads `.lottie` archives)

NuGet packages (install the same version in the class library and in every application that uses it):

- `SkiaSharp`
- `SkiaSharp.Skottie`

The native Windows library (`libSkiaSharp.dll`) is delivered by SkiaSharp's native-assets package (`SkiaSharp.NativeAssets.Win32`). The application project must also have the NuGet packages installed so the native file is copied to its output folder.

### Usage

1. Add the control to the Toolbox (or drag it from your project) and drop it on a form.
2. Set `LottieFile` to the path of a `.json` or `.lottie` file, either in the Properties window or the Tasks panel. A relative path is resolved against the application folder.
3. Run the application. With `AutoStart = True` the animation starts automatically.

```vb
LottieBox1.LottieFile = "animations\loading.json"
LottieBox1.Loop = True
LottieBox1.Play()
```

### Limitations

- Skottie does not support every Lottie feature (for example, expressions). Complex animations may render differently from lottie-web.
- `.lottie` files with embedded external images are not supported.
- Only the first animation in a `.lottie` file is played.

---

<div dir="rtl">

## فارسی

یک کنترل سبک WinForms برای پخش انیمیشن‌های Lottie. این کنترل از `PictureBox` استاندارد دات‌نت ارث‌بری می‌کند و هر فریم را مستقیماً با ماژول Skottie از SkiaSharp رندر می‌کند؛ بنابراین به مرورگر یا WebView نیازی نیست.

### امکانات

- پخش فایل‌های `.json` (Lottie) و `.lottie` (dotLottie، یک فایل ZIP؛ اولین انیمیشن داخل پوشهٔ `animations/` یا `a/` استفاده می‌شود).
- پس‌زمینهٔ شفاف (فریم‌ها با کانال آلفا رندر می‌شوند).
- حفظ نسبت ابعاد؛ با تغییر اندازهٔ کنترل (در حالت طراحی یا اجرا) انیمیشن هم متناسب می‌شود.
- پخش مبتنی بر زمان: سرعت واقعی انیمیشن با تغییر FPS رندر تغییر نمی‌کند.
- خصوصیت‌ها: `LottieFile`، `FPS`، `AutoStart`، `Loop`، `SizeMode`.
- امکانات زمان اجرا: `Play()`، `Stop()`، `Restart()`، `CurrentFrame`، `FrameCount`، `DurationSeconds`، `IsPlaying`، `LastError`.
- رویدادها: `FrameChanged` و `AnimationCompleted`.
- پشتیبانی زمان طراحی: انتخاب فایل با فیلتر `*.json` و `*.lottie` و منوی Tasks (Smart Tag). در حالت طراحی فقط عبارت «Lottie Box» نمایش داده می‌شود و انیمیشن لود نمی‌شود.

### پیش‌نیازها

- Visual Studio با .NET Framework نسخهٔ 4.7.2 یا بالاتر (4.8 و 4.8.1 هم پشتیبانی می‌شوند).
- پلتفرم هدف: x86 یا x64 (یا AnyCPU با خاموش بودن «Prefer 32-bit»)، چون SkiaSharp از کتابخانه‌های Native استفاده می‌کند.

### Referenceها

Referenceهای Framework (به پروژهٔ Class Library اضافه شوند):

- `System.Windows.Forms`
- `System.Drawing`
- `System.Design` (انتخاب فایل و Smart Tag در زمان طراحی)
- `System.IO.Compression` (خواندن فایل‌های `.lottie`)

پکیج‌های NuGet (با یک نسخهٔ یکسان، هم در Class Library و هم در هر برنامه‌ای که از آن استفاده می‌کند):

- `SkiaSharp`
- `SkiaSharp.Skottie`

فایل Native ویندوز (`libSkiaSharp.dll`) از طریق پکیج `SkiaSharp.NativeAssets.Win32` همراه SkiaSharp می‌آید. پروژهٔ برنامه هم باید این پکیج‌های NuGet را نصب داشته باشد تا فایل Native در پوشهٔ خروجی کپی شود.

### نحوهٔ استفاده

1. کنترل را به Toolbox اضافه کن (یا از پروژه روی فرم بکش).
2. مقدار `LottieFile` را در پنجرهٔ Properties یا منوی Tasks برابر مسیر فایل `.json` یا `.lottie` قرار بده. مسیر نسبی نسبت به پوشهٔ برنامه بررسی می‌شود.
3. برنامه را اجرا کن. اگر `AutoStart = True` باشد انیمیشن خودکار شروع می‌شود.

```vb
LottieBox1.LottieFile = "animations\loading.json"
LottieBox1.Loop = True
LottieBox1.Play()
```

### محدودیت‌ها

- Skottie همهٔ قابلیت‌های Lottie (مثلاً Expressionها) را پشتیبانی نمی‌کند؛ انیمیشن‌های پیچیده ممکن است با lottie-web تفاوت داشته باشند.
- فایل‌های `.lottie` که تصویر خارجی داخل خود دارند پشتیبانی نمی‌شوند.
- فقط اولین انیمیشن داخل فایل `.lottie` پخش می‌شود.

</div>
