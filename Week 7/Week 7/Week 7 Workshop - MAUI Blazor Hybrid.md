# Workshop 7 — MAUI Blazor Hybrid

**Module:** CS6004NI Application Development
**Duration:** 90 minutes of student tasks (we debrief after each task)

In this workshop you will build **one MAUI Blazor Hybrid app** — a native app whose UI is written with Razor components. Complete all four tasks **individually**, in the order given. Tasks 1–4 all live in the same project, `MauiBlazorHybrid/`.

> The concepts are explained in [Week 7 Lecture Notes.md](Week%207%20Lecture%20Notes.md). A reference solution is in `MauiBlazorHybrid/`, and the full solution is also reproduced at the end of this document for checking.

---

## Task overview

| Task | Topic | Time |
| --- | --- | --- |
| 1 | Installation — MAUI workload, then create the project | 30 min |
| 2 | Simple Razor page — `IntroPage.razor` | 10 min |
| 3 | Use variables — `Profile.razor` | 20 min |
| 4 | `@if` and `@foreach` — `Monkeys.razor` | 30 min |
| | **Total student task time** | **90 min** |

---

## Before you start

1. Open the `Week 7` folder in **VS Code** (File → Open Folder, or `code .` from a terminal). All commands below go in the **VS Code integrated terminal** (**Terminal → New Terminal**, shortcut `` Ctrl+` ``).
2. Make sure the **.NET 10 SDK** is installed and the **C# Dev Kit** extension is present in VS Code — that is the [Week 1 setup](../Week%201/CSharp-DotNet-Setup.md). The .NET CLI commands are **identical on Windows and on Mac**; only the run targets in the last section differ.
3. Every code block below names the **file** it belongs to. UI work has no console output — after each task, check your work with the checkboxes instead.
4. **Save is not automatic in your head:** after every edit press `Ctrl+S` (Windows) / `⌘S` (Mac). An unsaved file simply does not exist for the build.

### New to Razor / Blazor? (60-second primer)

- A **`.razor` file** is a *component*: HTML you already know, plus C# introduced by `@`. Everything outside `@…` is markup; everything after `@` is C#.
- **`@page "/intro"`** on the first line **registers the route** — it is what makes the URL `/intro` open this file. No `@page` → the router shows "not found".
- **`@code { … }`** is the C# half of the component: the variables and methods your markup uses. Declare `private string studentName = "…";` there, then write `@studentName` in the markup to print it.
- **A page is just a component with a route.** All pages live in `Components/Pages/`; the side menu is `Components/Layout/NavMenu.razor`.
- **Nothing here is a website.** The app is a native window; its UI is drawn by Razor components inside a native `BlazorWebView`.
- Workflow for every task: create the file in the Explorer → paste the code → **save** → run (see *How to run*) → click the new menu entry → tick the checkboxes.

> If `MauiBlazorHybrid` already exists (it holds the reference solution), rename it first — e.g. to `MauiBlazorHybrid-reference` — so you can compare your work with it at the end. Task 1 creates a fresh one.

---

## Task 1 — Installation [30 minutes]

**Goal:** install the .NET MAUI workload and create the project, using **VS Code + the .NET CLI** — the same commands on Windows and on Mac.

### Why this task exists

The **MAUI workload** is the set of native platform SDKs (Android, iOS, Windows, macOS) that let .NET build real apps. The .NET SDK ships without them, so a MAUI project will not build until you install the workload. It is a large download — start it early and let it finish.

### Requirements

> **Task 1: Installation** — install the **.NET MAUI** and **Blazor** workloads.

### Step 1 — Check your prerequisites (both OSes)

Do these five checks before installing anything (step 5 is Mac only). Everything runs in the **VS Code integrated terminal**.

**1 — Open the right folder:** File → Open Folder… → `Week 7`.

**2 — Open the terminal:** Terminal → New Terminal (`` Ctrl+` ``).

**3 — Check the .NET 10 SDK** (expect a `10.x.x` line):

```bash
dotnet --list-sdks
```

**4 — Check the extension:** Extensions view (`Ctrl+Shift+X` on Windows, `⇧⌘X` on Mac) → search **C# Dev Kit** → it must say *Installed*.

**5 — Mac only: check Xcode** (Windows students: skip this step):

```bash
xcode-select -p
xcodebuild -version
```

**Xcode not installed?** (`xcode-select -p` prints nothing, or `xcodebuild` says `command not found`)

1. Open the **App Store** → search **Xcode** → **Install**.
2. **Open Xcode once** and let its extra components finish installing — that alone takes several minutes.
3. If it prompts you, run these two in the **VS Code terminal** (Mac) and enter your password when asked:

```bash
sudo xcodebuild -runFirstLaunch
sudo xcodebuild -license accept
```

**Xcode installed but older than 27.3** (for example `Xcode 26.6`) → you are fine for class: your first run just needs two extra flags (see *How to run* at the end of this document).

**Xcode 27.3 or newer** → nothing else to do.

| Prerequisite | Check | If it fails |
| --- | --- | --- |
| .NET 10 SDK | `dotnet --list-sdks` shows `10.x.x` | Install it from the [Week 1 setup](../Week%201/CSharp-DotNet-Setup.md), then **restart VS Code** |
| VS Code + **C# Dev Kit** | Extensions view shows *Installed* | Install it from the [Week 1 setup](../Week%201/CSharp-DotNet-Setup.md) |
| Integrated terminal | Terminal → New Terminal opens a prompt | Reopen the folder in VS Code; never use a separate system terminal for these commands |
| **Xcode (Mac only)** | `xcode-select -p` prints a path and `xcodebuild -version` prints a version | Not installed → step 5 above (App Store → open once). Older than 27.3 → fine, first run uses two flags. Windows: not applicable |

VS Code has no workload-installer UI — **the CLI *is* the installation**.

### Step 2 — Install the workload (both OSes — identical command)

Run this **in the VS Code integrated terminal**, from the `Week 7` folder:

```bash
dotnet workload install maui
```

- **What it downloads:** the **.NET Multi-platform App UI (MAUI)** workload — the native platform SDKs — plus **ASP.NET and Web Development**, which brings the Blazor pieces.
- **How long:** several hundred MB, typically 5–20 minutes. Progress bars stream into the terminal.
- **Do not press `Ctrl+C` and do not close the terminal.** If it is interrupted, run the **same command again** — it resumes and repairs rather than starting over.
- **See `Permission denied` / `Access to the path … is denied`?** The workload goes into the SDK folder: re-run with `sudo dotnet workload install maui` on Mac, or from an **Administrator** terminal on Windows.
- This is a **one-time, machine-wide** install — you will not repeat it for any other project.

### Step 3 — Check it worked (both OSes — identical commands)

```bash
dotnet workload list
dotnet new list maui
```

<details>
<summary>Hint — what you should see</summary>

`dotnet workload list` must contain a `maui` row, for example:

```text
Installed Workload Id      Manifest Version       Installation Source
---------------------------------------------------------------------
maui                       10.0.110/10.0.100      SDK 10.0.400
```

`dotnet new list maui` must list the templates — the two rows that matter:

```text
.NET MAUI App                maui            [C#]   MAUI/Android/iOS/macOS/...
.NET MAUI Blazor Hybrid App  maui-blazor     [C#]   MAUI/...Blazor/Blazor Hybrid/...
```

> ⚠️ This week uses **`maui-blazor`**. The list also contains `maui-blazor-web` — a different template with a web target. Do not use it.

If either command comes up empty, the workload install did not finish — re-run `dotnet workload install maui` and let it complete.

</details>

### Step 4 — Create the project (both OSes — identical command)

From the `Week 7` folder (the folder that contains this document):

```bash
dotnet new maui-blazor -n MauiBlazorHybrid
code MauiBlazorHybrid
```

- `-n MauiBlazorHybrid` sets the folder **and** the project name — keep it exactly as shown; these instructions refer to that folder.
- Success looks like: `The template ".NET MAUI Blazor Hybrid App" was created successfully.`
- `dotnet new list maui` already told you the template short name is `maui-blazor` — that is the **.NET MAUI Blazor Hybrid App** template.
- `code MauiBlazorHybrid` opens the project in VS Code (or use File → Open Folder…).

### What the template gives you — the files you start with

Nothing below needs to be typed: `dotnet new maui-blazor` wrote a complete, already-runnable app.

```text
MauiBlazorHybrid/
├── MauiBlazorHybrid.csproj      project file: target framework, MAUI + BlazorWebView packages
├── MauiProgram.cs               entry point: builds the app, registers the Blazor services
├── App.xaml / App.xaml.cs       application object: resources + the app itself
├── MainPage.xaml / MainPage.xaml.cs   the native page hosting the <BlazorWebView>
├── Components/
│   ├── _Imports.razor           @using statements shared by every .razor file
│   ├── Routes.razor             the <Router>: URL → component, picks the layout
│   ├── Layout/
│   │   ├── MainLayout.razor     master template (sidebar + the @Body placeholder)
│   │   ├── MainLayout.razor.css scoped CSS for the layout
│   │   ├── NavMenu.razor        the side menu built from <NavLink> entries
│   │   └── NavMenu.razor.css    scoped CSS for the menu
│   └── Pages/
│       ├── Home.razor           route "/" — the "Hello, world!" screen
│       ├── Counter.razor        route "/counter" — @code + @onclick demo
│       ├── Weather.razor        route "/weather" — @if/@foreach demo
│       └── NotFound.razor       shown when the URL matches no route
├── wwwroot/                     the web root: what the Blazor UI can load
│   ├── index.html               the HTML page the BlazorWebView loads first
│   ├── app.css                  global styles
│   ├── lib/bootstrap/           Bootstrap CSS (card/table/grid classes you will use)
│   └── images/                  your images — college.png and student1.jpg ship here
├── Platforms/                   code that genuinely differs per OS
│   ├── Android/                 MainActivity, AndroidManifest, colors
│   ├── iOS/                     AppDelegate, SceneDelegate, Info.plist
│   ├── MacCatalyst/             AppDelegate, Program, entitlements
│   └── Windows/                 App.xaml, Package.appxmanifest, app.manifest
├── Resources/                   app icon, splash screen, fonts, raw assets
├── Properties/launchSettings.json   launch profiles used by the IDE debugger
└── .gitignore
```

| Group | Files | What it does |
| --- | --- | --- |
| **Native shell** | `MauiProgram.cs`, `App.xaml`, `MainPage.xaml`, `Platforms/` | starts the app and gives it a real window |
| **Blazor UI** | `Components/` + `wwwroot/` | the actual screens — **the only folders you edit this week** |
| **Assets** | `Resources/`, `wwwroot/lib/`, `wwwroot/images/` | icons, fonts, CSS, images |

**Where your work goes:** new pages in `Components/Pages/`, new menu entries in `Components/Layout/NavMenu.razor`. Everything else stays untouched.

### Step 5 — Make the build warning-free (both OSes)

A fresh `dotnet new maui-blazor` project restores one package with a published security advisory, so your first build shows `warning NU1903`. Fix it now — it is one line:

1. In the Explorer open `MauiBlazorHybrid` → `MauiBlazorHybrid.csproj`.
2. Inside the `<ItemGroup>` that already holds the `PackageReference` lines, add this line:

```xml
        <PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />
```

3. **Save** (`Ctrl+S` / `⌘S`).

**What this does:** the project pulls `Microsoft.Extensions.Validation` **10.0.0** (via `Microsoft.AspNetCore.Components.Forms`), which carries the advisory [GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53); **10.0.16** is the patched patch release. Your csproj now matches the reference solution exactly, and `dotnet build` really does end with `0 Warning(s)` — which is what the success check below expects. (Skip this step and the build still succeeds; you just carry one warning.)

### Step 6 — Build and run it for the first time (per OS)

From inside the `MauiBlazorHybrid/` folder, in the VS Code integrated terminal — if the terminal still shows `Week 7`, first run `cd MauiBlazorHybrid`. **Pick the target for your operating system**:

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

- The **first** build takes a minute or two (NuGet restore + compile); later builds are much faster. Success ends with `Build succeeded.` / `0 Warning(s)` / `0 Error(s)`.
- `dotnet run` opens the app window on **Home — "Hello, world!"**, with the side menu (Home, Counter, Weather). Stop it with `Ctrl+C` in the terminal, or close the window.
- **Mac, build stops with `Xcode not found` or `… requires Xcode 27.3`?** You are not done — go straight to **How to run (VS Code, both OSes) → Mac students — check Xcode before you build** at the end of this document: no Xcode → run the Android target instead; older Xcode → the same commands with two extra flags.
- Full troubleshooting, the Android target and the *expected state after all four tasks* are in **How to run (VS Code, both OSes)** at the end of this document.

### Check your work (Task 1)

- ☐ `dotnet --list-sdks` shows a `10.x.x` SDK.
- ☐ **C# Dev Kit** shows *Installed* in the Extensions view.
- ☐ `dotnet workload list` shows a `maui*` workload.
- ☐ `dotnet new list maui` shows the `maui` and `maui-blazor` templates.
- ☐ **Mac:** `xcodebuild -version` prints a version (installed from the App Store and opened once). Windows: not applicable.
- ☐ `MauiBlazorHybrid/` exists and opens in VS Code.
- ☐ `MauiBlazorHybrid/MauiBlazorHybrid.csproj` mentions `Microsoft.Maui.Controls` and `Microsoft.AspNetCore.Components.WebView.Maui` — shell and WebView in one project.
- ☐ `MauiBlazorHybrid.csproj` pins `Microsoft.Extensions.Validation` to `10.0.16`, so the build reports **no `NU1903` warning**.
- ☐ The app builds with `0 Warning(s)` / `0 Error(s)` and the window opens on **Home**.

---

## Task 2 — Simple Razor Page [10 minutes]

**Goal:** create a routable Razor page with a heading, an image and a paragraph, then add it to the navigation menu.

### Requirements

> **Task 2: Simple Razor Page** — create a page `IntroPage.razor` that shows:
>
> - A heading: **“Welcome to Informatics College Pokhara”**
> - Your college's photo (e.g. `wwwroot/images/college.png`, or an online image link)
> - A short paragraph describing the college

### Step 1 — Create `Components/Pages/IntroPage.razor`

1. In the VS Code **Explorer**, expand `MauiBlazorHybrid` → `Components` → `Pages`.
2. Right-click the **Pages** folder → **New File…** → type the name exactly: `IntroPage.razor` (`.razor`, no spaces).
3. Paste the code below, then **save** (`Ctrl+S` / `⌘S`).

The template puts routable pages inside `Components/`. This is a **routable** page, so it starts with `@page`:

```razor
@page "/intro"

<h1>Welcome to Informatics College Pokhara</h1>

<img src="images/college.png" alt="Informatics College Pokhara campus" width="400" />

<p>
    Informatics College Pokhara is an IT and computing college in Pokhara. We offer
    industry-focused programmes in software development, networking and
    cloud computing, taught by practising professionals.
</p>
```

What each part does:

- `@page "/intro"` — registers the route, so the URL `/intro` opens this file. Miss it and the router shows "not found".
- `<h1>…</h1>` — the heading, exactly as written in HTML.
- `<img src="images/college.png" …>` — `src` is **relative to `wwwroot/`**: the file lives at `wwwroot/images/college.png`, so the path is `images/college.png`. A full `https://…` URL works too.
- `<p>…</p>` — the short paragraph describing the college.

<details>
<summary>Hint — Components/Pages/IntroPage.razor (complete file)</summary>

```razor
@page "/intro"

<h1>Welcome to Informatics College Pokhara</h1>

<img src="images/college.png" alt="Informatics College Pokhara campus" width="400" />

<p>
    Informatics College Pokhara is an IT and computing college in Pokhara. We offer
    industry-focused programmes in software development, networking and
    cloud computing, taught by practising professionals.
</p>
```

`@page "/intro"` registers the route — without it the router cannot find your page. The image path `images/college.png` is relative to `wwwroot/`, and the reference project ships a placeholder there (`wwwroot/images/college.png`). You can point `src` at an online image instead if you prefer.

</details>

### Step 2 — Add the link to `Components/Layout/NavMenu.razor`

1. In the Explorer open `Components/Layout/NavMenu.razor`.
2. Scroll to the entry that ends with `Weather` — you will add yours **after** it, still inside the same `<nav class="nav flex-column">` block.
3. Paste this block, matching the indentation of the existing entries, then **save**:

```razor
<div class="nav-item px-3">
    <NavLink class="nav-link" href="intro">
        <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Intro
    </NavLink>
</div>
```

- `href="intro"` matches the `@page "/intro"` route from Step 1 — the menu entry and the route must agree.
- `<NavLink>` is Blazor's navigation link: it behaves like an `<a>` and highlights itself when its route is active.
- Forgetting this step is the classic mistake: the page works at `/intro`, but there is no way to click to it.

<details>
<summary>Hint — the new block, exactly as it appears in the shipped NavMenu.razor</summary>

```razor
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="intro">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Intro
            </NavLink>
        </div>
```

Copy it with the surrounding indentation so it lines up with the Home / Counter / Weather entries.

</details>

### Step 3 — Run it and look at it

Build and run exactly as in **How to run (VS Code, both OSes)** at the end of this document (Windows → `-f net10.0-windows10.0.19041.0`, Mac → `-f net10.0-maccatalyst`), then:

- Click **Intro** in the side menu (there is no address bar in a native app — you navigate with the menu).
- You should see the heading, the photo and the paragraph.
- Stop the app with `Ctrl+C` in the terminal when you are done.

### Check your work (Task 2)

- ☐ `/intro` renders the heading “Welcome to Informatics College Pokhara”, the college photo and a paragraph.
- ☐ The **Intro** entry appears in the side menu and navigates to the page.
- ☐ No build errors (see *How to run* below).

---

## Task 3 — Use variables [20 minutes]

**Goal:** display a student profile from values stored in an `@code` block — the smallest useful Blazor component.

### Requirements

> **Task 3: Use variables** — create a Razor component named `Profile.razor` that displays a student's profile using static values stored in variables.
>
> Inside the page, store the following values in variables:
>
> | Variable | Value |
> | --- | --- |
> | `photoPath` | `"images/student1.jpg"` (or any online image link) |
> | `studentName` | `"Student Name"` |
> | `courseName` | `".NET MAUI Hybrid Training"` |
> | `batchYear` | `"2025"` |
>
> Display the profile information in the following order: **student photo → student name → course name → batch year**.
> Use only basic Razor, an `@code` block, variables, and standard HTML elements.

### Step 1 — Create `Components/Pages/Profile.razor`

1. Explorer → `Components` → `Pages` → right-click **Pages** → **New File…** → `Profile.razor`.
2. Paste this shell, then **save** (`Ctrl+S` / `⌘S`):

```razor
@page "/profile"

<h1>Student profile</h1>

<img src="@photoPath" alt="Student photo" width="200" />

<p><strong>Student name:</strong> @studentName</p>
<p><strong>Course name:</strong> @courseName</p>
<p><strong>Batch year:</strong> @batchYear</p>

@code {
    // TODO: declare photoPath, studentName, courseName, batchYear with the values above
}
```

How this works:

- **Markup first, C# second.** Everything above `@code` is HTML. `@photoPath`, `@studentName`, `@courseName`, `@batchYear` are **placeholders**: at render time Razor looks up a variable with exactly that name and writes its value into the page.
- **`@code { … }`** is the C# half of the component — here you declare those four variables. Until you do, the page will not compile: that is the TODO.
- **Names must match exactly**, character for character: `@photoPath` in the markup ↔ `private string photoPath` in `@code`.
- `@page "/profile"` registers the route, same as Task 2.

<details>
<summary>Hint — the `@code` block for Profile.razor</summary>

```razor
@code {
    private string photoPath = "images/student1.jpg";
    private string studentName = "Student Name";
    private string courseName = ".NET MAUI Hybrid Training";
    private string batchYear = "2025";
}
```

Each `@`-reference in the markup (`@photoPath`, `@studentName`, …) reads the variable with the **same name** from `@code`. The reference project ships a placeholder at `wwwroot/images/student1.jpg`; an online image link works too.

</details>

### Step 2 — Add the link to `Components/Layout/NavMenu.razor`

Open `Components/Layout/NavMenu.razor`, find the **Intro** entry you added in Task 2, and paste this block right after it (same indentation), then **save**:

```razor
<div class="nav-item px-3">
    <NavLink class="nav-link" href="profile">
        <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Profile
    </NavLink>
</div>
```

`href="profile"` must match the `@page "/profile"` route from Step 1.

### Step 3 — Complete the `@code` block, then run it

1. Fill in the TODO with the four values from the table (the **Hint** in Step 1 has the exact block) and **save**.
2. Build and run as in **How to run (VS Code, both OSes)**, then click **Profile** in the side menu.
3. Check the order on screen: **photo → name → course → batch year**.

<details>
<summary>Hint — what you should see on /profile</summary>

- The student photo at the top (a placeholder ships at `wwwroot/images/student1.jpg`).
- Then `Student name: Student Name`.
- Then `Course name: .NET MAUI Hybrid Training`.
- Then `Batch year: 2025`.

If a value shows as blank, its variable name in `@code` does not match the `@name` used in the markup.

</details>

### Check your work (Task 3)

- ☐ `/profile` shows the photo first, then name, then course, then batch year — **in that order**.
- ☐ The four values come from `@code` variables, not hard-coded in the markup.
- ☐ The **Profile** entry appears in the side menu.
- ☐ `courseName` reads `.NET MAUI Hybrid Training` and `batchYear` reads `2025`.

---

## Task 4 — `@if` and `@foreach` [30 minutes]

**Goal:** render a list of monkeys as cards with `@foreach`, and handle the empty case with `@if`.

### Requirements

> **Task 4: `@if` and `@foreach`** — create a Razor component named `Monkeys.razor` that displays a list of monkeys with their details using Razor looping and conditional rendering.
>
> Create a `List<Monkey>` containing the following data (it is often published as JSON — that is the **shape** of the data; in Razor you build the same data with a C# collection initializer):
>
> ```json
> [
>   {
>     "Name": "Baboon",
>     "Location": "Africa & Asia",
>     "Image": "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/baboon.jpg"
>   },
>   {
>     "Name": "Capuchin Monkey",
>     "Location": "Central & South America",
>     "Image": "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/capuchin.jpg"
>   },
>   {
>     "Name": "Blue Monkey",
>     "Location": "Central and East Africa",
>     "Image": "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/bluemonkey.jpg"
>   }
> ]
> ```
>
> Then:
>
> 1. Use a **`@foreach`** loop to display each monkey in a visually appealing **card-style layout** that includes: monkey **image**, monkey **name**, monkey **location**.
> 2. If the monkey list contains **zero items**, display **“No monkeys found”** — use an **`@if`** statement to handle this condition.

**More Monkeys on this link:** <https://montemagno.com/monkeys.json> — fetch it if you want to add more entries.

### Step 1 — Create `Components/Pages/Monkeys.razor`

1. Explorer → `Components` → `Pages` → right-click **Pages** → **New File…** → `Monkeys.razor`.
2. Paste this shell, then **save** (`Ctrl+S` / `⌘S`):

```razor
@page "/monkeys"

<h1>Monkeys</h1>

@if (monkeys.Count == 0)
{
    <p>No monkeys found</p>
}
else
{
    <div class="row">
        @* TODO: @foreach loop that renders one card per monkey *@
    </div>
}

@code {
    // TODO: the Monkey class, then List<Monkey> with the three entries above
}
```

How this works:

- **`@if (monkeys.Count == 0)`** is Razor's conditional: C# inside `@`, HTML inside the braces. Zero items → *"No monkeys found"*; otherwise the `else` branch renders the card grid.
- **`@foreach (var monkey in monkeys)`** (your TODO) runs the markup inside its braces **once per item** — that is how three cards appear from one piece of markup.
- **`@code`** will hold two things: the `Monkey` class (the shape of one animal) and the `List<Monkey> monkeys` that holds them.
- Note the C# uses `[ ]` collection expressions for the list — modern C# shorthand for "build a list from these items".

<details>
<summary>Hint — the `@foreach` card (inside the `else` block)</summary>

```razor
        @foreach (var monkey in monkeys)
        {
            <div class="col-md-4 mb-3">
                <div class="card">
                    <img src="@monkey.Image" class="card-img-top" alt="@monkey.Name" />
                    <div class="card-body">
                        <h5 class="card-title">@monkey.Name</h5>
                        <p class="card-text">@monkey.Location</p>
                    </div>
                </div>
            </div>
        }
```

Bootstrap is already bundled in `wwwroot/lib/bootstrap/`, so `card`, `col-md-4` and `row` give you the card layout for free. `@monkey.Image`, `@monkey.Name` and `@monkey.Location` are the three fields required here.

</details>

<details>
<summary>Hint — the data, as a C# collection initializer</summary>

```razor
    private List<Monkey> monkeys =
    [
        new Monkey
        {
            Name = "Baboon",
            Location = "Africa & Asia",
            Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/baboon.jpg"
        },
        new Monkey
        {
            Name = "Capuchin Monkey",
            Location = "Central & South America",
            Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/capuchin.jpg"
        },
        new Monkey
        {
            Name = "Blue Monkey",
            Location = "Central and East Africa",
            Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/bluemonkey.jpg"
        }
    ];
```

The class the list holds goes at the bottom of the same `@code` block:

```razor
    public class Monkey
    {
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public string Image { get; set; } = "";
    }
```

</details>

### Step 2 — Add the link to `Components/Layout/NavMenu.razor`

Open `Components/Layout/NavMenu.razor`, find the **Profile** entry from Task 3, and paste this block right after it (same indentation), then **save**:

```razor
<div class="nav-item px-3">
    <NavLink class="nav-link" href="monkeys">
        <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Monkeys
    </NavLink>
</div>
```

`href="monkeys"` must match the `@page "/monkeys"` route from Step 1.

### Step 3 — Run it and see the three cards

Fill in both TODOs (the two **Hints** in Step 1 have the exact code) and **save**. Then build and run as in **How to run (VS Code, both OSes)** and click **Monkeys**:

- You should get **three cards** — image, name, location — laid out in Bootstrap's `row` / `col-md-4` grid.
- **The card images need an internet connection** — they are downloaded from GitHub while the app runs. Without a network you still get three cards, just with broken image icons.
- If nothing renders, check the **Problems** panel (`View → Problems`): a missing `;`, a wrong variable name or a class declared in the wrong place all show up there.

### Step 4 — See the empty branch

To reach the `@if (monkeys.Count == 0)` branch, temporarily empty the list (edit `Monkeys.razor`, save, rebuild):

```razor
    private List<Monkey> monkeys = [];
```

Reload `/monkeys` → you should see **“No monkeys found”**. Put the three entries back afterwards and rebuild.

### Check your work (Task 4)

- ☐ `/monkeys` shows **three cards** — Baboon, Capuchin Monkey, Blue Monkey — each with image, name and location.
- ☐ The card images load (**this needs an internet connection**; they are fetched from GitHub at runtime).
- ☐ Emptying the list shows exactly **“No monkeys found”**; restoring it shows the three cards again.
- ☐ `Monkey` has `Name`, `Location` and `Image`, and the three `@page`/`NavLink` pieces line up.
- ☐ The **Monkeys** entry appears in the side menu.

---

## How to run (VS Code, both OSes)

All commands run in the **VS Code integrated terminal** (**Terminal → New Terminal**, `` Ctrl+` ``), from inside the `MauiBlazorHybrid/` folder — use `cd MauiBlazorHybrid` if the terminal opened in `Week 7`. **Pick the target for your operating system** — the CLI is identical, only the `-f` flag differs:

**Windows students:**

```bash
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

> ⚠️ The Windows target's full name **includes the Windows SDK version**. Plain `-f net10.0-windows` means Windows **7.0** and stops with `error NETSDK1135` — always use the full name above.

**Mac students:**

```bash
dotnet build -f net10.0-maccatalyst
dotnet run -f net10.0-maccatalyst
```

What a successful build looks like (both OSes):

```text
  MauiBlazorHybrid -> .../bin/Debug/net10.0-.../MauiBlazorHybrid.dll
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

- **`dotnet build`** compiles only — use it to check for errors quickly. **`dotnet run`** builds *and* starts the app.
- The **first** build takes a minute or two (NuGet restore + compile); later builds are a few seconds.
- `dotnet run` opens the app window on **Home — "Hello, world!"**. **Stop the app** with `Ctrl+C` in the terminal, or close the window. Run it again after every change.
- If the terminal says the app is still running / the port is busy, press `Ctrl+C` first, then run again.

**Optional — Android (either OS):** if you have the Android SDK and an emulator set up, you can also build and run the Android target:

```bash
dotnet build -f net10.0-android
dotnet run -f net10.0-android
```

Android needs two extra things the other targets do not: **JDK 21** (a newer JDK fails with `XA0030: Building with JDK version 25 … is not supported` — point `JAVA_HOME` at a JDK 21 install) and the **Android SDK** with API 36 (missing → `XA5207`). Check with `java -version`. Android is optional for this module — the Windows and Mac targets are enough for all four tasks.

- ☐ **Never build the other OS's target.** `-f net10.0-windows10.0.19041.0` fails on a Mac and `-f net10.0-maccatalyst` fails on Windows — that is not an error in your code.
- ☐ **Windows — `error NETSDK1135: … TargetPlatformVersion 7.0`?** You typed the shorthand `-f net10.0-windows`, which means Windows **7.0**. Use the full name: `-f net10.0-windows10.0.19041.0`.
- ☐ **Windows — `warning NU1903 … Microsoft.Extensions.Validation 10.0.0`?** Add the pin `<PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />` to `MauiBlazorHybrid.csproj` (step in Task 1) and rebuild.
- ☐ **Windows — the app will not start / opens empty?** Install the **WebView2 Runtime** (free, evergreen from Microsoft) and run again.
- ☐ **Errors you did not cause?** The full symptom → cause → fix table is in the lecture notes, §14.
- ☐ There is **no web target** for this app: the UI is web-tech, but it lives in a **native shell**. Nothing is published to a website.
- ☐ Pressing **F5** in VS Code starts debugging through the **C# Dev Kit** extension and works too — the terminal commands above are the reliable way to run it in class.

### Mac students — check Xcode before you build

The Mac target (`net10.0-maccatalyst`) needs **Xcode**, Apple's build tools (free from the App Store). Run these two first — they tell you which row of the table you're in:

```bash
xcode-select -p
xcodebuild -version
```

Two situations:

| Situation | What the build says | What to do |
| --- | --- | --- |
| **Xcode not installed** | `Xcode not found`, or a licence error | Go to **No Xcode at all?** below and run the Android target, or install Xcode (open it once so its components finish) and use the Mac commands above |
| **Xcode older than the .NET SDK expects** (e.g. 26.6 when 27.3 is required) | `This version of .NET for MacCatalyst … requires Xcode 27.3` | Either **update Xcode**, or use the two-flag commands right below — the app builds and runs normally with them |

Workaround when Xcode is installed but older — the **same two commands**, with two extra flags:

```bash
dotnet build -f net10.0-maccatalyst -p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly
dotnet run   -f net10.0-maccatalyst -p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly
```

These flags only skip the **version check** — they do not replace Xcode. That is why they cannot rescue a Mac with no Xcode at all; for that, use the target below.

### No Xcode at all? — start the app on Android instead

There is **no command that builds the Mac target without Xcode** (Apple's toolchain is mandatory for it). On a Mac with no Xcode, start the app with the **Android** target instead — it needs the Android SDK + JDK 21, not Xcode:

```bash
dotnet build -f net10.0-android
dotnet run   -f net10.0-android
```

Set `JAVA_HOME` to a JDK 21 install first if the build fails with `XA0030` (see the Android paragraph above). Windows students are unaffected either way — the Windows target never needs Xcode.

### Expected state after all four tasks

- ☐ Menu shows **Home, Counter, Weather, Intro, Profile, Monkeys**.
- ☐ `/` shows “Hello, world!”, `/counter` counts, `/weather` shows a table.
- ☐ `/intro` shows the college heading, photo and paragraph.
- ☐ `/profile` shows photo → name → course → batch.
- ☐ `/monkeys` shows three cards (internet required), and the empty branch shows “No monkeys found”.

---

## Full solution

The files below are the completed version in `MauiBlazorHybrid/`. Compare them with your own work after you have attempted each task. Template files that were **not** changed by this workshop (`MauiProgram.cs`, `MainPage.xaml`, `Components/Routes.razor`, `Components/Layout/MainLayout.razor`, `Components/Pages/Home.razor`, `Components/Pages/Counter.razor`, `Components/Pages/Weather.razor`, `wwwroot/index.html`) are listed first so you can confirm they are untouched.

### Template files (unchanged)

`MauiBlazorHybrid.csproj` differs from a fresh `dotnet new maui-blazor` project in exactly one place — a security pin added so `dotnet build` stays warning-free:

```xml
    <ItemGroup>
        <PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
        <PackageReference Include="Microsoft.AspNetCore.Components.WebView.Maui" Version="$(MauiVersion)" />
        <PackageReference Include="Microsoft.Extensions.Logging.Debug" Version="10.0.0" />
        <!-- Security fix: Microsoft.AspNetCore.Components.Forms 10.0.0 pulls in
             Microsoft.Extensions.Validation 10.0.0, which has a known high-severity
             vulnerability (GHSA-rqwp-67g9-2w53). Pinning the patched patch release
             keeps `dotnet build` warning-free. -->
        <PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />
    </ItemGroup>
```

Every other template file below is byte-for-byte what `dotnet new maui-blazor` produced.

### `MauiProgram.cs`

```csharp
using Microsoft.Extensions.Logging;

namespace MauiBlazorHybrid;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
```

### `MainPage.xaml`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:MauiBlazorHybrid"
             xmlns:components="clr-namespace:MauiBlazorHybrid.Components"
             x:Class="MauiBlazorHybrid.MainPage">

    <BlazorWebView x:Name="blazorWebView" HostPage="wwwroot/index.html">
        <BlazorWebView.RootComponents>
            <RootComponent Selector="#app" ComponentType="{x:Type components:Routes}" />
        </BlazorWebView.RootComponents>
    </BlazorWebView>

</ContentPage>
```

### `Components/Routes.razor`

```razor
<Router AppAssembly="typeof(MauiProgram).Assembly" NotFoundPage="typeof(Pages.NotFound)">
    <Found Context="routeData">
        <RouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)" />
        <FocusOnNavigate RouteData="routeData" Selector="h1" />
    </Found>
</Router>
```

### `Components/Layout/MainLayout.razor`

```razor
@inherits LayoutComponentBase

<div class="page">
    <div class="sidebar">
        <NavMenu />
    </div>

    <main>
        <div class="top-row px-4">
            <a href="https://learn.microsoft.com/aspnet/core/" target="_blank">About</a>
        </div>

        <article class="content px-4">
            @Body
        </article>
    </main>
</div>
```

### `Components/Pages/Home.razor`

```razor
@page "/"

<h1>Hello, world!</h1>

Welcome to your new app.
```

### `Components/Pages/Counter.razor`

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

### `Components/Pages/Weather.razor`

```razor
@page "/weather"

<h1>Weather</h1>

<p>This component demonstrates showing data.</p>

@if (forecasts == null)
{
    <p><em>Loading...</em></p>
}
else
{
    <table class="table">
        <thead>
            <tr>
                <th>Date</th>
                <th aria-label="Temperature in Celsius">Temp. (C)</th>
                <th aria-label="Temperature in Fahrenheit">Temp. (F)</th>
                <th>Summary</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var forecast in forecasts)
            {
                <tr>
                    <td>@forecast.Date.ToShortDateString()</td>
                    <td>@forecast.TemperatureC</td>
                    <td>@forecast.TemperatureF</td>
                    <td>@forecast.Summary</td>
                </tr>
            }
        </tbody>
    </table>
}

@code {
    private WeatherForecast[]? forecasts;

    protected override async Task OnInitializedAsync()
    {
        // Simulate asynchronous loading to demonstrate a loading indicator
        await Task.Delay(500);

        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
        forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = startDate.AddDays(index),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = summaries[Random.Shared.Next(summaries.Length)]
        }).ToArray();
    }

    private class WeatherForecast
    {
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public string? Summary { get; set; }
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }
}
```

### `wwwroot/index.html`

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no, viewport-fit=cover" />
    <title>MauiBlazorHybrid</title>
    <base href="/" />
    <link rel="stylesheet" href="lib/bootstrap/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="app.css" />
    <link rel="stylesheet" href="MauiBlazorHybrid.styles.css" />
    <link rel="icon" href="data:,">
</head>

<body>

    <div class="status-bar-safe-area"></div>

    <div id="app">Loading...</div>

    <div id="blazor-error-ui" data-nosnippet>
        An unhandled error has occurred.
        <a href="." class="reload">Reload</a>
        <span class="dismiss">🗙</span>
    </div>

    <script src="_framework/blazor.webview.js" autostart="false"></script>

</body>

</html>
```


### Workshop files

### `Components/Pages/IntroPage.razor`

```razor
@page "/intro"

<h1>Welcome to Informatics College Pokhara</h1>

<img src="images/college.png" alt="Informatics College Pokhara campus" width="400" />

<p>
    Informatics College Pokhara is an IT and computing college in Pokhara. We offer
    industry-focused programmes in software development, networking and
    cloud computing, taught by practising professionals.
</p>
```

### `Components/Pages/Profile.razor`

```razor
@page "/profile"

<h1>Student profile</h1>

<img src="@photoPath" alt="Student photo" width="200" />

<p><strong>Student name:</strong> @studentName</p>
<p><strong>Course name:</strong> @courseName</p>
<p><strong>Batch year:</strong> @batchYear</p>

@code {
    private string photoPath = "images/student1.jpg";
    private string studentName = "Student Name";
    private string courseName = ".NET MAUI Hybrid Training";
    private string batchYear = "2025";
}
```

### `Components/Pages/Monkeys.razor`

```razor
@page "/monkeys"

<h1>Monkeys</h1>

@if (monkeys.Count == 0)
{
    <p>No monkeys found</p>
}
else
{
    <div class="row">
        @foreach (var monkey in monkeys)
        {
            <div class="col-md-4 mb-3">
                <div class="card">
                    <img src="@monkey.Image" class="card-img-top" alt="@monkey.Name" />
                    <div class="card-body">
                        <h5 class="card-title">@monkey.Name</h5>
                        <p class="card-text">@monkey.Location</p>
                    </div>
                </div>
            </div>
        }
    </div>
}

@code {
    // The data is often published as JSON — the shape is the same,
    // but a C# collection initializer is what we actually use in Razor.
    private List<Monkey> monkeys =
    [
        new Monkey
        {
            Name = "Baboon",
            Location = "Africa & Asia",
            Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/baboon.jpg"
        },
        new Monkey
        {
            Name = "Capuchin Monkey",
            Location = "Central & South America",
            Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/capuchin.jpg"
        },
        new Monkey
        {
            Name = "Blue Monkey",
            Location = "Central and East Africa",
            Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/bluemonkey.jpg"
        }
    ];

    public class Monkey
    {
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public string Image { get; set; } = "";
    }
}
```

### `Components/Layout/NavMenu.razor`

```razor
<div class="top-row ps-3 navbar navbar-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="">MauiBlazorHybrid</a>
    </div>
</div>

<input type="checkbox" title="Navigation menu" class="navbar-toggler" />

<div class="nav-scrollable" onclick="document.querySelector('.navbar-toggler').click()">
    <nav class="nav flex-column">
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="" Match="NavLinkMatch.All">
                <span class="bi bi-house-door-fill-nav-menu" aria-hidden="true"></span> Home
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="counter">
                <span class="bi bi-plus-square-fill-nav-menu" aria-hidden="true"></span> Counter
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="weather">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Weather
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="intro">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Intro
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="profile">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Profile
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="monkeys">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Monkeys
            </NavLink>
        </div>
    </nav>
</div>
```

### Placeholder images

The reference project ships two generated placeholder images so the tasks work offline:

| File | Used by |
| --- | --- |
| `wwwroot/images/college.png` (400 × 300) | `IntroPage.razor` |
| `wwwroot/images/student1.jpg` (400 × 300) | `Profile.razor` |

Drop your own college photo and student photo over these two files — keep the same names (or change the `src` / `photoPath` values to match).


### Run instructions (per OS)

```bash
# Windows
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0

# Mac
dotnet build -f net10.0-maccatalyst
dotnet run -f net10.0-maccatalyst

# Optional — Android (either OS, requires the Android SDK)
dotnet build -f net10.0-android
dotnet run -f net10.0-android
```
