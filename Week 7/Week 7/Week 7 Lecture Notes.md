# Week 7 — Introduction to MAUI (MAUI Blazor Hybrid)

**Module:** CS6004NI Application Development
**Week 7 of:** C# 14 on .NET 10

> **Toolchain note:** these notes assume the .NET 10 SDK and VS Code setup from [CSharp-DotNet-Setup.md](../Week%201/CSharp-DotNet-Setup.md). If you are translating from Java, keep [CSharp-Java-Syntax-Cheatsheet.md](../Week%201/CSharp-Java-Syntax-Cheatsheet.md) open beside this file. The worked project for this week is `MauiBlazorHybrid/`, and the tasks are in [Week 7 Workshop - MAUI Blazor Hybrid.md](Week%207%20Workshop%20-%20MAUI%20Blazor%20Hybrid.md).
>
> **Classroom setup:** mixed **Windows** and **Mac** machines, and **everyone uses Visual Studio Code — no other IDE on either OS**. Every install, create, build and run command below is the **.NET CLI**, which is *identical* on both operating systems. The only thing that differs is the **run target**: `net10.0-windows10.0.19041.0` on Windows, `net10.0-maccatalyst` on Mac.

---

## Previously

Last week we covered [Week 6 — Delegates, Lambda and LINQ](../Week%206/Week%206%20Lecture%20Notes.md): delegates, lambdas, and querying collections declaratively.

One thing to carry forward: **all of your C# still applies this week, unchanged**. What is new is a *layer on top* — markup and platform. You are moving from console output to a real interface that runs on a phone, a tablet, a Mac and a Windows PC, and the interface language is HTML/CSS (plus a little XML/XAML for the native shell). Same language, first screen.

---

## Overview of this week

- **Two UI tracks:** XML-based markup (XAML) and Razor-based markup (HTML + `@`) — and which one MAUI uses.
- **Razor, Razor Pages and Blazor:** what each one actually is, and how they differ.
- **.NET MAUI:** cross-platform native apps in C# and XAML, one shared codebase.
- **MAUI vs Razor Pages:** app or website — how to choose.
- **.NET MAUI Blazor Hybrid:** native power + web UI in one app.
- **Installation:** the MAUI workload, via the .NET CLI (the same command on Windows and Mac).
- **Creating a project, project structure, program flow, Razor pages, directives.**
- **Workshop:** four tasks — installation, a simple Razor page, variables, and `@if`/`@foreach` (90 minutes).

---

## 1. Two UI tracks: XML vs XAML, HTML vs Razor

There are **two markup tracks** in the .NET world. Both look like tags, but they come from different base languages and lead to different frameworks.

| Layer | Track A — XML family | Track B — HTML family |
| --- | --- | --- |
| **Base markup** | XML | HTML |
| **.NET dialect** | **XAML** (eXtensible Application Markup Language) | **Razor** (`@`-glue syntax) |
| **Frameworks** | WPF, WinUI, **MAUI** | **Razor Pages**, MVC, **Blazor** |

### 1.1 XML vs XAML

- **XML** is a *universal* format: you invent the tags yourself (`<book>`, `<shelf>`, `<price>`), and nothing more is implied — a parser just sees elements and attributes.
- **XAML** is a *dialect* of XML where **the tags map to live C# UI objects**. `<Button>` is not an invented tag — it *is* a `System.Windows.Controls.Button` instance. The XAML parser constructs the object, sets its properties, and wires up event handlers.

```xml
<!-- XAML: every tag is a real C# object -->
<VerticalStackLayout Spacing="12">
    <Label Text="Hello MAUI" FontSize="24" />
    <Button Text="Tap me" Clicked="OnClicked" />
</VerticalStackLayout>
```

So: XML is the *syntax*; XAML is XML *with a type system behind it*.

### 1.2 HTML vs Razor

- **HTML** is the base markup of the web: tags describe content and structure, and it carries no C#.
- **Razor** is a *syntax* (a `.cshtml` / `.razor` file) that lets you drop C# into that markup using `@`. It is **not a framework** — it is the glue that lets a C# file emit HTML.

```razor
<h1>Hello @name, today is @DateTime.Now.ToShortDateString()</h1>
```

Anything after `@` is C#; everything else is markup. That single idea powers **Razor Pages**, **MVC views** and **Blazor components** alike.

> **Takeaway:** track A = XML → XAML → WPF / WinUI / MAUI. Track B = HTML → Razor → Razor Pages / MVC / Blazor. This week uses **both**: XAML for the native shell, Razor for the UI inside it.

---

## 2. Razor, Razor Pages and Blazor

Three names that are easy to confuse. They are layers, not alternatives.

### 2.1 Razor (the syntax)

Razor is the `@`-glue described above. It exists inside files: `.cshtml` for server-rendered pages and views, `.razor` for Blazor components. No Razor file runs by itself — a framework always hosts it.

### 2.2 Razor Pages (the server-side framework)

- Files are `.cshtml`, **server-rendered**: the server assembles the full HTML and sends it to the browser.
- Every navigation is a **full page reload** (a round trip to the server).
- The natural choice for a traditional website: forms, auth, SEO-friendly pages.

### 2.3 Blazor (the frontend framework)

The definition to remember:

> **Blazor** is a .NET frontend web framework that supports both server-side rendering and client interactivity in a single programming model.

- Build interactive UIs using **C# instead of JavaScript**.
- Core concept: **Razor components (`.razor`) combine C# + HTML** in one file.
- Features:
  - Component-based architecture
  - Dependency injection
  - Reusable code and UI libraries
  - Share logic between client and server
  - Data binding & event handling

Where Razor Pages re-renders the whole page, Blazor renders **components** and patches only the parts of the DOM that changed — no full reload, no JavaScript required of you.

### 2.4 The three in one line

| Name | What it is | File | Rendered |
| --- | --- | --- | --- |
| Razor | `@` syntax for C# in markup | `.cshtml` / `.razor` | by a host framework |
| Razor Pages | server website framework | `.cshtml` | full HTML per request, full reload |
| Blazor | .NET frontend framework | `.razor` components | DOM patched in place, no reload |

---

## 3. .NET MAUI

> **.NET MAUI** (Multi-platform App UI) is a cross-platform framework for creating **native** mobile and desktop apps. MAUI can target **Android, iOS, Windows and macOS**.

<img src="images/DotNet_MAUI.jpeg" alt=".NET MAUI supported platforms" width="620" />

- Build cross-platform apps in **C# and XAML**.
- A **single shared codebase**.
- Share **UI layout and design** across platforms.
- Share **code, tests and business logic** across platforms.
- Replaces **Xamarin.Forms** with a modern, unified framework.

"Native" matters: the app is compiled to a real platform binary and uses the platform's own controls — it is not a website in a browser window.

<img src="images/DotNet_MAUI_App_Architecture.jpeg" alt=".NET MAUI app architecture" width="620" />

The architecture picture shows the shape of every MAUI app: one shared project containing your pages, views and models, with `Platforms/` holding the small amount of code that genuinely differs per OS (Android activities, iOS app delegate, Windows windowing, macOS essentials).

---

## 4. MAUI vs Razor Pages — which to pick

| | **Razor Pages** | **.NET MAUI** |
| --- | --- | --- |
| **Purpose** | Websites and web apps | Standalone apps for phones, tablets and desktops |
| **UI built with** | HTML + CSS + Razor | C# + XAML (or Blazor components in a hybrid app) |
| **Where it runs** | A browser, on any OS, from a URL | Installed natively on Android / iOS / Windows / macOS |
| **Hardware access** | Through the browser sandbox (camera, GPS, files — limited and permission-gated) | Full device APIs via **MAUI Essentials** (camera, sensors, files, notifications) |

**Decision guide:**

- **Razor Pages** — you want a fast, traditional website that anyone can open with a link.
- **MAUI** — you want an app-store, standalone, installable app with real device access.
- **MAUI Blazor Hybrid** — you want an app *and* you already know HTML, CSS and Razor: you reuse all of it and skip XAML entirely.

---

## 5. .NET MAUI Blazor Hybrid

> **.NET MAUI Blazor** lets you build hybrid cross-platform apps using web technologies (HTML, CSS, and optionally JS).
>
> - Combine the power of **native apps (MAUI)** with **web UI using Blazor**.
> - Main concept: render **Razor components inside a native MAUI view**.
> - Advantages:
>   - Use existing Blazor components inside mobile/desktop apps
>   - Share **UI + logic** across Web + Android + iOS + Desktop
>   - Access device APIs through **MAUI Essentials**

<img src="images/DotNet_Hybrid_Architecture.jpeg" alt=".NET MAUI Blazor Hybrid architecture" width="620" />

The hybrid architecture picture shows exactly what happens: MAUI provides the native shell (window, navigation, device APIs) and hosts a **`BlazorWebView`** — a native control whose content is your Blazor app. Your Razor components render *inside* that native view.

Two facts worth pinning down:

- **The UI is web-tech, but the app is native.** There is **no web target** for MAUI Hybrid — nothing is published to a website. HTML/CSS/Razor is the *rendering language*, and the shell is a real platform binary. (Publishing a Blazor app to the web is a different template, Blazor WebAssembly, and is out of scope this week.)
- **This is why we learn it first:** your web skills become mobile and desktop skills. One set of `.razor` components, one set of C# models, four platforms.

---

## 6. Installation

Everything in this section runs in the **VS Code integrated terminal**, and the commands are **the same on Windows and on Mac**. This is a **one-time, machine-wide install** — once it succeeds you never repeat it for the rest of the module.

### 6.1 What a workload is

The .NET 10 SDK you installed in Week 1 gives you the compiler, the runtime and the web templates. It deliberately does **not** ship the native platform packs (Android, iOS, Windows, macOS) — those arrive as a **workload**: an optional set of components you add with `dotnet workload`.

- **One install covers every project** on that machine, not just this week's.
- The MAUI workload is what lets `dotnet build` produce a real Windows `.exe`, a macOS app, an Android `.apk` and so on.
- Blazor comes in with the web/ASP.NET pieces the workload pulls in — you do **not** install Blazor separately.

### 6.2 Before you begin — check the prerequisites

**1 — Open the right folder.** In VS Code: **File → Open Folder…** and pick the `Week 7` folder (or run `code .` from a terminal already inside `Week 7`).

**2 — Open the integrated terminal:** **Terminal → New Terminal** (shortcut `` Ctrl+` `` on both Windows and Mac). Every command below goes in *that* terminal, not in a separate system terminal — that way VS Code inherits the same environment.

**3 — Check the SDK:**

```bash
dotnet --list-sdks
```

Expect a line starting with `10.` (for example `10.0.404 [...]`). If the command is not found, or you only see `8.x`/`9.x`, stop and redo the [Week 1 setup](../Week%201/CSharp-DotNet-Setup.md) — this week needs the **.NET 10 SDK**.

**4 — Check the extension:** open the **Extensions** view (`Ctrl+Shift+X` on Windows, `⇧⌘X` on Mac) and search **C# Dev Kit** — it must say *Installed*. It is part of the [Week 1 setup](../Week%201/CSharp-DotNet-Setup.md).

**5 — Mac only: check Xcode** (Windows students: skip this step):

```bash
xcode-select -p
xcodebuild -version
```

Expected output:

```text
/Applications/Xcode.app/Contents/Developer
Xcode 27.3
```

- **`xcode-select -p` prints nothing, or `xcodebuild` says `command not found`:** Xcode is not installed. Install it from the **App Store** (search **Xcode** → **Install**), then **open Xcode once** and let its extra components finish — that alone takes several minutes. If it prompts you, run these two in the **VS Code terminal** (Mac) and enter your password:

```bash
sudo xcodebuild -runFirstLaunch
sudo xcodebuild -license accept
```

- **Version older than 27.3** (for example `Xcode 26.6`): you are fine for this week — the first run simply uses two extra flags, shown in the Xcode block in §7.3 below.
- **Version 27.3 or newer:** nothing else to do — you are ready for §6.3.

### 6.3 Install the workload (both OSes — one command)

```bash
dotnet workload install maui
```

- **What it installs:** the **.NET Multi-platform App UI (MAUI)** workload — the native platform SDKs — plus **ASP.NET and Web Development**, which brings the Blazor pieces.
- **How long:** several hundred MB; typically 5–20 minutes depending on your connection. Progress streams into the terminal.
- **Do not press `Ctrl+C` and do not close the terminal** while it runs. If it is interrupted or the network drops, just run the **same command again** — it resumes and repairs rather than starting from zero.
- **Permissions:** the workload is written into the .NET SDK folder. If you see `Permission denied` or `Access to the path … is denied`, re-run the same command with `sudo` on Mac (`sudo dotnet workload install maui`) or from an **Administrator** terminal on Windows.
- **VS Code's part:** there is no workload-installer UI in VS Code — **the CLI *is* the installation**. The **C# Dev Kit** extension is what makes VS Code understand the project you are about to create.

### 6.4 Verify (both OSes)

```bash
dotnet workload list
dotnet new list maui
```

`dotnet workload list` must include a `maui` row — for example:

```text
Installed Workload Id      Manifest Version       Installation Source
---------------------------------------------------------------------
maui                       10.0.110/10.0.100      SDK 10.0.400
```

`dotnet new list maui` must list the MAUI templates. Two rows matter to you:

```text
.NET MAUI App                maui            [C#]   MAUI/Android/iOS/macOS/...
.NET MAUI Blazor Hybrid App  maui-blazor     [C#]   MAUI/...Blazor/Blazor Hybrid/...
```

> ⚠️ This week uses **`maui-blazor`**. The same list also contains `maui-blazor-web`, which is a *different* template with a web target — do not use it.

If either command comes up empty, the workload install did not finish: re-run `dotnet workload install maui` and let it complete.

---

## 7. Creating a project

### 7.1 Create (both OSes — CLI)

Run from inside the `Week 7` folder (the one that contains these notes) so the project lands next to them:

```bash
dotnet new maui-blazor -n MauiBlazorHybrid
code MauiBlazorHybrid        # open the new project in VS Code
```

- `-n MauiBlazorHybrid` sets the folder **and** the project name — keep it exactly as shown, because the workshop and these notes refer to that folder.
- Success looks like: `The template ".NET MAUI Blazor Hybrid App" was created successfully.`
- If `dotnet new` reports that no template matches, the workload is missing — go back to §6.3 and re-run `dotnet workload install maui`.
- `code MauiBlazorHybrid` opens the project in a new VS Code window (or use **File → Open Folder…**).

### 7.2 What the template gives you — every file

`dotnet new maui-blazor` writes a complete, already-runnable app. You do not have to type any of it — this is the inventory you start from:

```text
MauiBlazorHybrid/
├── MauiBlazorHybrid.csproj      project file: target framework, MAUI + BlazorWebView packages
├── MauiProgram.cs               entry point: builds the MAUI app, registers the Blazor services
├── App.xaml / App.xaml.cs       application object: resources + the app itself
├── MainPage.xaml / MainPage.xaml.cs   the native page that hosts the <BlazorWebView>
├── Components/
│   ├── _Imports.razor           @using statements shared by every .razor file
│   ├── Routes.razor             the <Router>: maps URLs to components, picks the layout
│   ├── Layout/
│   │   ├── MainLayout.razor     master template (sidebar + the @Body placeholder)
│   │   ├── MainLayout.razor.css scoped CSS for the layout
│   │   ├── NavMenu.razor        the side menu built from <NavLink> entries
│   │   └── NavMenu.razor.css    scoped CSS for the menu
│   └── Pages/
│       ├── Home.razor           route "/" — the "Hello, world!" screen
│       ├── Counter.razor        route "/counter" — @code + @onclick demo
│       ├── Weather.razor        route "/weather" — @if/@foreach + async data demo
│       └── NotFound.razor       rendered when the URL matches no route
├── wwwroot/                     the web root: everything the Blazor UI can load
│   ├── index.html               the HTML page the BlazorWebView loads first
│   ├── app.css                  global styles
│   ├── lib/bootstrap/           Bootstrap CSS (card/table/grid classes you will use)
│   └── images/                  your images — college.png and student1.jpg ship here
├── Platforms/                   the small amount of code that genuinely differs per OS
│   ├── Android/                 MainActivity.cs, MainApplication.cs, AndroidManifest.xml
│   ├── iOS/                     AppDelegate, SceneDelegate, Info.plist, privacy manifest
│   ├── MacCatalyst/             AppDelegate, Program, SceneDelegate, entitlements
│   └── Windows/                 App.xaml, Package.appxmanifest, app.manifest
├── Resources/                   app icon, splash screen, fonts, raw assets
├── Properties/launchSettings.json   launch profiles used by the IDE debugger
└── .gitignore
```

Three groups to remember:

| Group | Files | Role |
| --- | --- | --- |
| **Native shell** | `MauiProgram.cs`, `App.xaml`, `MainPage.xaml`, `Platforms/` | starts the app and gives it a real window |
| **Blazor UI** | `Components/` + `wwwroot/` | the actual screens — **this is where you work** |
| **Assets** | `Resources/`, `wwwroot/lib/`, `wwwroot/images/` | icons, fonts, CSS, images |

This week you will only ever touch `Components/Pages/` (new pages) and `Components/Layout/NavMenu.razor` (new menu entries).

### 7.3 Run it for the first time (per OS)

From inside the `MauiBlazorHybrid/` folder, in the VS Code integrated terminal — **pick the target for your operating system**:

**Windows:**

```bash
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

> ⚠️ The Windows target's full name **includes the Windows SDK version**. Plain `-f net10.0-windows` means Windows **7.0** and stops with `error NETSDK1135` — always use the full name above.

**Mac:**

```bash
dotnet build -f net10.0-maccatalyst
dotnet run -f net10.0-maccatalyst
```

- The **first** build takes a minute or two (NuGet restore + compile); later builds are much faster.
- A successful build ends with `Build succeeded.` / `0 Warning(s)` / `0 Error(s)`.
- `dotnet run` opens the app window on **Home — "Hello, world!"** with the side menu (Home, Counter, Weather). Stop the app with `Ctrl+C` in the terminal, or just close the window.
- **Windows:** if the app refuses to start or shows an empty window, install the **WebView2 Runtime** (evergreen, free) — the hybrid shell is hosted by WebView2.
- **Mac — the build stops on Xcode?** Use the *Xcode problems* block right below; do not delete or rename anything in your project.
- **Never build the other OS's target** — `-f net10.0-windows10.0.19041.0` fails on a Mac and `-f net10.0-maccatalyst` fails on Windows. That is not an error in your code.
- **Optional — Android:** `dotnet build -f net10.0-android` additionally needs the **Android SDK** and **JDK 21** (JDK 25 fails with `XA0030`). Android is optional for this module; the Windows and Mac targets are enough to complete every task.

**Mac — Xcode problems, and what to run instead**

The Mac target needs **Xcode**, Apple's build tools — and there is **no command that builds it without Xcode**. Check which case you're in first (install steps are in §6.2, step 5):

```bash
xcodebuild -version
```

*Xcode is installed but older than the SDK expects* (e.g. 26.6 when `… requires Xcode 27.3`): the **same two commands with two extra flags** — they only skip the version check, so the app builds and runs normally:

```bash
dotnet build -f net10.0-maccatalyst -p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly
dotnet run   -f net10.0-maccatalyst -p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly
```

*No Xcode at all on your Mac*: install Xcode from the App Store and open it once, **or run the Android target instead** — Android needs the Android SDK + JDK 21, not Xcode:

```bash
dotnet build -f net10.0-android
dotnet run   -f net10.0-android
```

Both cases are also in the §14 errors table, and the workshop's *How to run* section repeats these commands.

---

## 8. Project structure

Inside `MauiBlazorHybrid/` (the full annotated tree is in §7.2):

| Folder / file | Contains |
| --- | --- |
| `MauiBlazorHybrid.csproj` | the project file: target framework, `UseMaui`, and the package references for the shell + `BlazorWebView` |
| `MauiProgram.cs` | the project **entry point**, where MAUI services are initialised and configured — the equivalent of `Program.cs` |
| `App.xaml` / `App.xaml.cs` | application-level resources and the app object that decides the first page |
| `MainPage.xaml` / `MainPage.xaml.cs` | renders the Blazor UI inside the native shell using the **BlazorWebView** control (XAML + code-behind pair) |
| `Components/_Imports.razor` | `@using` statements applied to **every** `.razor` file — add a using here once instead of per file |
| `Components/Routes.razor` | the `<Router>`: turns the current URL into a component and chooses the layout |
| `Components/Layout/` | shared pieces — `MainLayout.razor` (master template with `@Body`) and `NavMenu.razor` (the `<NavLink>` menu), each with a scoped `.razor.css` |
| `Components/Pages/` | the **routable** components/pages (`Home.razor`, `Counter.razor`, `Weather.razor`, `NotFound.razor`); they hold the HTML for the UI and may hold an `@code` block. **Your new pages go here** |
| `wwwroot/` | static web assets — `index.html`, `app.css`, `lib/bootstrap/`, `images/`. The standard web folder |
| `Platforms/` | platform-specific code (Android, iOS, Windows, macOS) — activities, app delegates, manifests |
| `Resources/` | app icons, fonts, images, splash screens, style XAMLs, raw assets (`.txt`, `.json`) |
| `Properties/launchSettings.json` | launch profiles used when the IDE starts the app |

Razor files live in `Components/` on purpose: `Components/Layout/` for shared pieces (master layout, nav menu), `Components/Pages/` for the routable screens. Two folders, two jobs — if you can route to it, it belongs in `Components/Pages/`.

---

## 9. Program flow

Follow one launch of the app, file by file:

```text
MauiProgram (MauiProgram.cs)
  → App (App.xaml.cs)
    → MainPage (MainPage.xaml)
      → BlazorWebView  ── hosts ──>  wwwroot/index.html
                                       → Routes.razor   (<Router>, the routing engine)
                                         → MainLayout.razor  (master template, @Body)
                                           → NavMenu.razor   (the <NavLink> menu)
                                           → Pages:  /  (Home)  /counter  (Counter)  /weather  (Weather)
```

Per-file roles:

- **`MauiProgram.cs`** — entry point; builds the host and registers MAUI + Blazor services.
- **`App.xaml.cs`** — creates the first page/window of the app.
- **`MainPage.xaml`** — contains the **`<BlazorWebView>`** control, the native component responsible for rendering the Blazor content. It specifies `wwwroot/index.html` as the root HTML container and the main components to load into it.
- **`wwwroot/index.html`** — the root HTML file: it is the container Blazor components render into, and it references the global CSS (Bootstrap, Tailwind or your own). *This is where the Blazor UI actually appears.*
- **`Routes.razor`** — using the `<Router>` component, this is the **routing engine**: it decides which component should be displayed for the current URL path, and directs the app to the appropriate layout and then to the requested component.
- **`MainLayout.razor`** — the master template (see next section).
- **`NavMenu.razor`** — the navigation links.
- **`Components/Pages/Home.razor`, `Counter.razor`, `Weather.razor`** — the pages behind `/`, `/counter` and `/weather`.

> **Key idea:** the shell is native, the content is web-tech. That single hand-off — `MainPage.xaml` → `BlazorWebView` → `index.html` — is the whole idea of MAUI Blazor Hybrid.

---

## 10. Razor pages in the hybrid app

### 10.1 `MainLayout.razor` — the master template

`MainLayout.razor` represents the **master page/template for the entire application**. It contains the main structural HTML — header, sidebar, navigation menu, footer — so you never repeat that boilerplate in every page.

The most crucial part is the **`@Body`** placeholder: it is where the content of the currently selected page component (the one chosen by the router) is rendered.

```razor
@* Layout/MainLayout.razor — structural shell *@
<div class="page">
    <NavMenu />            @* the navigation component *@
    <main>
        @Body             @* the current page renders here *@
    </main>
</div>
```

### 10.2 `NavMenu.razor` — the links

`<NavLink>` is a built-in Blazor component that renders as an HTML anchor (`<a>`) but adds **routing intelligence and state awareness** (it knows which link is active). The `href` sets the navigation target:

| `href` | Goes to |
| --- | --- |
| `href=""` | `Home.razor` (the root) |
| `href="counter"` | `Counter.razor` |
| `href="weather"` | `Weather.razor` |

You can add or remove `<NavLink>` entries from `NavMenu.razor` based on your requirements — this is how new pages join the menu.

### 10.3 `Pages/` — the pages themselves

The template ships `Home.razor`, `Counter.razor` and `Weather.razor` (plus `NotFound.razor`) in `Components/Pages/`. These are the actual components rendered in `@Body` of `MainLayout.razor`. Add or remove `.razor` files there as your app grows.

### 10.4 `@page` — registering a route

When the Blazor compiler meets a file with the **`@page`** directive it generates the code that registers that component with the routing system (the one managed by `Routes.razor`). The string in parentheses is the **route template** — the URL path.

```razor
@page "/"          @* Home.razor — maps to the root URL *@
@page "/counter"   @* Counter.razor — maps to /counter *@
```

### 10.5 `Counter.razor` — the anatomy

```razor
@page "/counter"

<h1>Counter</h1>
<p role="status">Current count: @currentCount</p>
<button class="btn btn-primary" @onclick="IncrementCount">Click me</button>

@code {
    private int currentCount = 0;

    private void IncrementCount()
    {
        currentCount++;
    }
}
```

| Piece | What it is |
| --- | --- |
| `@page "/counter"` | registers the `/counter` route |
| `@currentCount` | **data binding** — the value is written into the markup |
| `@onclick="IncrementCount"` | **button event listener** — C# runs on click |
| `@code { ... }` | the **C# code block** for this component |

One file: markup, state and behaviour together.

---

## 11. Blazor directives

Blazor directives are the core syntax elements that let us blend C# and HTML inside a `.razor` file. **They all start with `@`**, which tells the Razor compiler that what follows is C# code or a special instruction rather than plain HTML.

You have already met **`@page`** and **`@code`**.

### 11.1 `@if` — conditional rendering

`@if` is the primary way to implement conditional rendering: include or exclude markup based on a boolean condition evaluated at runtime.

```razor
@if (currentCount % 2 == 0)
{
    <p>Current count is an even number.</p>
}
else
{
    <p>Current count is an odd number.</p>
}
```

### 11.2 `@foreach` — looping

`@foreach` iterates over a collection (a `List`, array or any `IEnumerable`) and renders the enclosed markup **once per item**.

```razor
@foreach (var todo in TodoList)
{
    <div>
        <label>
            <input type="checkbox" checked="@todo.IsDone" /> @todo.TaskName |
            <small>@todo.DueDate.ToShortDateString()</small>
        </label>
    </div>
}
```

### 11.3 More to come

We will learn more directives in the coming weeks. Reference: [Razor syntax / directives (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor?view=aspnetcore-6.0#directives).

---

## 12. Lecture quiz (with answers)

**Q1) What is the difference between XML and XAML?**

- A. They are the same thing under different names
- B. XML is a universal invented-tag format; XAML is an XML dialect whose tags map to live C# UI objects
- C. XAML is HTML with C# in it
- D. XML can only be used on Windows

> **Answer: B.** XML lets you invent tags with no meaning beyond structure; XAML is XML with a type system behind it — `<Button>` *is* a C# `Button`.

**Q2) A student wants to ship a fast traditional website that anyone opens from a link. Which should they pick, and why?**

- A. MAUI — it is newer
- B. MAUI Blazor Hybrid — it uses HTML
- C. Razor Pages — server-rendered pages, full reload per navigation, no install needed
- D. A console app

> **Answer: C.** Razor Pages is the website track: server-rendered HTML in a browser. MAUI (with or without Blazor Hybrid) is for an installed, standalone app with device access.

**Q3) What does the `@page` directive do in a `.razor` file?**

- A. Sets the page's CSS
- B. Registers the component with the routing system under the given route template (e.g. `"/counter"`)
- C. Renders the page immediately
- D. Declares a C# class

> **Answer: B.** Without `@page` the router cannot find the component — you get a 404-style "not found" page instead of your content.

**Q4) What is the role of `BlazorWebView`?**

- A. It opens the app in the default web browser
- B. It is a native MAUI control that hosts and renders the Blazor components inside the native shell
- C. It downloads the UI from a server
- D. It converts XAML to HTML

> **Answer: B.** It is the hand-off point: a real native control whose content is your web-tech UI. It does not mean the app is a website — there is no web target.

**Q5) What does a MAUI Blazor Hybrid app share across platforms?**

- A. Only the C# business logic
- B. Only the native XAML shell
- C. The UI **and** the logic — the same Razor components run on Web, Android, iOS and desktop, with device APIs reached through MAUI Essentials
- D. Nothing; each platform gets a separate codebase

> **Answer: C.** One shared codebase: Razor components + C# models everywhere, a thin native shell per platform, and MAUI Essentials for device APIs.

---

## 13. If you know Java / JavaScript

| Java / JavaScript world | .NET world | Note |
| --- | --- | --- |
| Servlets / middleware filters | ASP.NET middleware | request pipeline, both sides |
| JSP scriptlets `<%= ... %>` | Razor `@` | drop code into markup |
| JSP + Servlets together | **Razor Pages** | server-rendered pages, full reload per request |
| **React / Angular / Vue** | **Blazor** | component UI, but written in C# — no JavaScript of your own |
| XML config / layouts | XAML | XML dialect, tags map to objects |
| HTML templates | Razor markup | HTML + `@` C# glue |
| Java: `x -> x + 1` | C# lambda `x => x + 1` | `=>` instead of `->` — same idea from Week 6 |
| Android `setContentView(R.layout.main)` | XAML page + `MainPage.xaml` | layout declared as markup, bound to code-behind |
| Kotlin/Swift UI code per platform | **MAUI** one shared C# codebase | this week's framework |

**Track mapping:** XML → XAML track (WPF, WinUI, MAUI) vs HTML → Razor track (Razor Pages, MVC, Blazor). If you have written a React component, a Blazor `.razor` file will feel familiar — the template, the state, the events; only the language of the logic changed (C# instead of JavaScript).

---

## 14. Common compiler and runtime errors

| Symptom | Cause | Fix |
| --- | --- | --- |
| `dotnet new maui-blazor` → "no template found" | The MAUI workload/templates are not installed yet | `dotnet workload install maui`, then check `dotnet new list maui` |
| Build fails asking for Android/MacCatalyst/Windows packs | Workload missing or incomplete | `dotnet workload install maui`; re-run `dotnet workload list` |
| **Wrong `-f` target for your OS** — Windows students building `net10.0-maccatalyst`, or Mac students building `net10.0-windows10.0.19041.0` | Run targets are per OS | **Windows:** `-f net10.0-windows10.0.19041.0`. **Mac:** `-f net10.0-maccatalyst`. Never build the other OS's target — it fails |
| **Windows:** `error NETSDK1135: SupportedOSPlatformVersion 10.0.17763.0 cannot be higher than TargetPlatformVersion 7.0` | The shorthand `-f net10.0-windows` actually means **`net10.0-windows7.0`** — TargetPlatformVersion 7.0 — while the project requires Windows 10.0.17763 or later | Use the full target name: `dotnet build -f net10.0-windows10.0.19041.0` (the version is part of the target, not optional) |
| `warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.0 has a known high severity vulnerability` | A fresh `dotnet new maui-blazor` pulls the vulnerable 10.0.0 patch; the warning is real but trivial to fix | In `MauiBlazorHybrid.csproj`, add `<PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />` next to the other `PackageReference` lines, then rebuild → `0 Warning(s)` |
| Route shows "not found" for your new page | The `@page "/..."` directive is missing or misspelled | Add `@page "/intro"` (etc.) at the top of the `.razor` file |
| `@code` or `@page` reported as invalid text | The file is a `.xaml` file, not `.razor` | Razor directives only parse in `.razor` files; XAML uses XML attributes |
| Razor treats `@` in an email or URL as code | `@` starts C# in Razor | Write `@@` for a literal `@` (e.g. `contact@@example.com`) |
| New page renders but has no menu entry | No `<NavLink>` was added to `NavMenu.razor` | Add `<NavLink href="intro">Intro</NavLink>` |
| `BlazorWebView` shows a blank screen / 404 | The `src` path to `index.html` in `MainPage.xaml` is wrong | It must point at `wwwroot/index.html` |
| An image in the app is broken (404) | The file is not under `wwwroot/`, or the path is wrong | Put assets in `wwwroot/images/...` and reference them as `images/...` |
| Namespace / type not found in a new `.razor` file | `_Imports.razor` usings do not cover your namespace | Add `@using MauiBlazorHybrid...` to `_Imports.razor` or to the file |
| Monkey card images do not appear | Those images are loaded from GitHub at runtime | Connect to the internet; this is a runtime asset, not a build error |
| Mac: `Xcode not found` / “Xcode not installed” when building `net10.0-maccatalyst` | The Mac/iOS target needs Apple's build tools, and they are not installed — there is no command that builds it without Xcode | Install **Xcode** from the App Store (free), **open it once** so its extra components finish installing, accept the licence (`sudo xcodebuild -license accept`), then rebuild. No Xcode and no time? Run the **Android** target instead — commands in §7.3 |
| Mac: “This version of .NET for MacCatalyst (…) requires Xcode 27.3. The current version of Xcode is …” | The Xcode installed on your Mac is older than the one the .NET SDK's MacCatalyst pack expects | Update Xcode (App Store, or developer.apple.com) and rebuild. Today, without an update, the same build works with `dotnet build -f net10.0-maccatalyst -p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly` |
| `dotnet: command not found` (Mac) or `'dotnet' is not recognized` (Windows) | The .NET 10 SDK is not installed, or the terminal was opened before it was installed | Install the SDK from the [Week 1 setup](../Week%201/CSharp-DotNet-Setup.md), then **close and reopen** VS Code so the terminal picks up the new `PATH` |
| `dotnet --list-sdks` shows only 8.x / 9.x | An older SDK is installed; this week needs .NET 10 | Install the .NET 10 SDK (Week 1 setup) alongside the older one — `dotnet` will use the newest by default |
| Workload install fails with `Permission denied` / `Access to the path … is denied` | The workload is written into the SDK folder, which may be owned by another user/admin | Re-run `sudo dotnet workload install maui` on Mac, or run the terminal **as Administrator** on Windows |
| Workload install stops midway (network drop, closed terminal) | The download was interrupted | Re-run `dotnet workload install maui` — it resumes and repairs; it does not start over |
| Windows: app will not start, or opens as an empty window | The **WebView2 Runtime** is missing (the hybrid shell is hosted by WebView2) | Install the free evergreen *WebView2 Runtime* from Microsoft, then run again |
| Android build fails with `XA0030: Building with JDK version 25.0.2 is not supported` | .NET Android requires **JDK 21**; the machine's default Java is newer | Install JDK 21 (e.g. Azul Zulu 21) and point `JAVA_HOME` at it: `export JAVA_HOME=$(/usr/libexec/java_home -v 21)` on Mac; on Windows set `JAVA_HOME` to the JDK 21 folder |
| Android build fails with `XA5207: Android SDK not found` | The Android SDK is not installed (Android is optional) | Install Android Studio/the Android SDK, or skip Android — use the Windows/Mac target instead |

---

## 15. Summary

- **Two UI tracks:** XML → **XAML** (WPF, WinUI, MAUI); HTML → **Razor** (Razor Pages, MVC, Blazor). XML is universal invented tags; XAML is a dialect whose tags map to live C# objects; Razor is `@`-glue syntax, not a framework.
- **Razor Pages** server-renders full pages with a reload per navigation; **Blazor** renders `.razor` components (C# + HTML) and patches the DOM — components, DI, reusable libraries, binding and events.
- **.NET MAUI** builds native Android/iOS/Windows/macOS apps from **one C# + XAML codebase**, replacing Xamarin.Forms.
- **MAUI Blazor Hybrid** puts Razor components inside a native **`BlazorWebView`** — native power + web UI, sharing **UI and logic** across platforms, with device APIs via **MAUI Essentials**. There is **no web target**: native shell + web UI.
- **Install** with `dotnet workload install maui` — identical on Windows and Mac; verify with `dotnet workload list` and `dotnet new list maui`.
- **Create** with `dotnet new maui-blazor -n MauiBlazorHybrid`, then `code MauiBlazorHybrid` — all in **VS Code + the integrated terminal**.
- **Run targets differ per OS:** `net10.0-windows10.0.19041.0` on Windows, `net10.0-maccatalyst` on Mac. Never build the other OS's target.
- **Flow:** `MauiProgram` → `App` → `MainPage.xaml` → `BlazorWebView` → `index.html` → `Routes.razor` → `MainLayout.razor` (`@Body`) → `NavMenu` + `Pages` (`Home` / `Counter` / `Weather`).
- **Directives** all start with `@`: `@page` (route), `@code` (C# block), `@if`, `@foreach` — and more coming in later weeks.
- See [the workshop](Week%207%20Workshop%20-%20MAUI%20Blazor%20Hybrid.md) for four tasks: installation, a simple Razor page, variables, and `@if`/`@foreach`.

---

## References

- [Previous week: Delegates, Lambda and LINQ](../Week%206/Week%206%20Lecture%20Notes.md)
- [Previous week: Workshop 6](../Week%206/Week%206%20Workshop%20-%20Expression%20Bodied,%20Delegates,%20Lambda%20and%20LINQ.md)
- [Week 1: C# / .NET setup (VS Code)](../Week%201/CSharp-DotNet-Setup.md)
- [Week 1: C# / Java syntax cheatsheet](../Week%201/CSharp-Java-Syntax-Cheatsheet.md)
- [.NET MAUI (Microsoft Learn)](https://learn.microsoft.com/dotnet/maui)
- [What is .NET MAUI? (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/maui/what-is-maui?view=net-maui-6.0)
- [Blazor Hybrid tutorial: MAUI (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/blazor/hybrid/tutorials/maui?view=aspnetcore-10.0)
- [BlazorWebView (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/blazorwebview?view=net-maui-6.0)
- [Razor syntax / directives (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor?view=aspnetcore-6.0#directives)
- [Monkeys JSON — the sample data used in the workshop](https://montemagno.com/monkeys.json)
