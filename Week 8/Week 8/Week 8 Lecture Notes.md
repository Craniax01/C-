# Week 8 — More on MAUI Blazor

**Module:** CS6004NI Application Development
**Week 8 of:** C# 14 on .NET 10

> **Toolchain note:** these notes assume the .NET 10 SDK and VS Code setup from [CSharp-DotNet-Setup.md](../Week%201/CSharp-DotNet-Setup.md). If you are translating from Java, keep [CSharp-Java-Syntax-Cheatsheet.md](../Week%201/CSharp-Java-Syntax-Cheatsheet.md) open beside this file. The MAUI workload is already installed from Week 7 — do **not** run the workload install again. This week you create the project fresh: `dotnet new maui-blazor -n MauiBlazorUi` from the `Week 8` folder (named for this week's UI topics — layouts, binding, events, CSS). The tasks are in [Week 8 Workshop - More on MAUI Blazor.md](Week%208%20Workshop%20-%20More%20on%20MAUI%20Blazor.md).
>
> **Classroom setup:** mixed **Windows** and **Mac** machines, and **everyone uses Visual Studio Code — no other IDE on either OS**. Every install, create, build and run command below is the **.NET CLI**, which is *identical* on both operating systems. The only thing that differs is the **run target**: `net10.0-windows10.0.19041.0` on Windows, `net10.0-maccatalyst` on Mac.

---

## Previously

Last week we covered [Week 7 — Introduction to MAUI (MAUI Blazor Hybrid)](../Week%207/Week%207%20Lecture%20Notes.md): the MAUI workload, the `maui-blazor` template, the project structure, the program flow, `@page`, `@code`, `@if` and `@foreach`.

Everything you built last week still works unchanged. This week is about **doing it properly**: the pages you wrote each carried their own copy of the same HTML — a **layout** removes that duplication. The markup and the C# sat in one file — a **component** with **parameters** lets you build reusable UI, and a **partial class** lets you split the C# back out. You displayed variables and clicked buttons; now you learn the two formal directions of **data binding** and the full set of **events**, plus how **CSS** is applied globally and per component.

---

## Overview of this week

- **Layout** — shared page structure: `LayoutComponentBase`, `@Body`, and `@layout` for a per-page layout.
- **Component** — the reusable building block: what goes in a `.razor` file and why some components have no `@page`.
- **Parameters in a component** — `[Parameter]`: passing data from a parent component to a child one.
- **Data binding** — connecting HTML to C# variables: **one-way** (`@variable`) and **two-way** (`@bind`).
- **Event handling** — mouse, keyboard and form events wired to C# methods.
- **Handling CSS** — global styles in `wwwroot/` and component-scoped styles in `Component.razor.css`.
- **Partial class** — moving a component's `@code` block into a `.razor.cs` code-behind file.
- **Workshop:** four tasks — a user input form, a login with its own layout, a reusable card component, and sorting a list with LINQ (100 minutes).

---

## 1. Layout

> **A layout in Blazor is a shared page structure used across multiple components/pages.** It is a **master page** or template. In .NET MAUI Blazor Hybrid we have already seen one: `MainLayout.razor`.

A layout contains the UI that every (or many) pages should share:

- Header
- Navigation menu
- Footer
- Repeating UI elements

### 1.1 Why use a layout?

- **Avoid repeating the same HTML** in every component.
- **Ensure a consistent look & feel** across the app.
- **Easier maintenance** — update the layout once → all pages update.
- **Cleaner code and better separation of concerns** — pages contain only what is unique to them.

You already have this in the template: `MainLayout.razor` wraps every page in `<div class="page">` with the sidebar and the top bar, and drops the page's own content into `@Body`. Without it, every single page would need to re-declare the sidebar.

### 1.2 Creating a Blazor layout

A layout is an ordinary Razor component — `MainLayout.razor` — with two special ingredients:

1. **`@inherits LayoutComponentBase`** — any Razor file we intend to act as a layout template for pages **must inherit** the `LayoutComponentBase` class. That base class is what gives it the `Body` property and lets the router treat it as a layout.
2. **`@Body`** — the placeholder that marks **where the content of the current page appears**. The child page gets rendered right there.

```razor
@* Components/Layout/MainLayout.razor *@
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

| Piece | What it does |
| --- | --- |
| `@inherits LayoutComponentBase` | makes this component a **layout** (gives it `Body`) |
| `<NavMenu />` | the shared sidebar — one definition, every page |
| `@Body` | the placeholder where the **requested page** is injected |

Everything outside `@Body` is drawn once and stays put while the user navigates; only the content inside `@Body` changes.

### 1.3 Setting the layout on a page

**By default, all pages use the layout defined in `Routes.razor`:**

```razor
@* Components/Routes.razor (extract) *@
<RouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)" />
```

`DefaultLayout="typeof(Layout.MainLayout)"` is the fallback for every route. To apply a **different** layout to a **specific** page, use the **`@layout`** directive at the top of that page:

```razor
@* Components/Pages/Login.razor *@
@page "/login"
@layout LoginLayout

<h1>Login</h1>
...
```

```razor
@* Components/Layout/LoginLayout.razor — a layout with no sidebar *@
@inherits LayoutComponentBase

<div class="login-wrapper d-flex justify-content-center align-items-center" style="min-height: 100vh; background-color: #f0f2f5;">
    <div class="card shadow p-4" style="width: 380px;">
        <a href="" class="mb-2 d-inline-block">← Back to home</a>
        @Body
    </div>
</div>
```

Note the back link: this layout **replaced** `MainLayout`, so the sidebar (and its way out) is gone. The layout owns the chrome around the page — so the way back belongs **here**, not in the login form. `href=""` navigates to the root route, exactly how `NavMenu`'s Home link works.

Two rules worth memorising:

- **`@layout` goes on the page, not on the layout.** The layout itself only needs `@inherits LayoutComponentBase` and `@Body`.
- **The layout must exist before the page uses it** — create `LoginLayout.razor` first, otherwise the build fails with "The type or namespace name 'LoginLayout' could not be found".

> **Takeaway:** a layout = `LayoutComponentBase` + `@Body`; a page opts in with `@layout`, and gets `MainLayout` by default from `Routes.razor`. This is exactly what the workshop's Task 2 asks for.

---

## 2. Component

> In Blazor, we can create components and reuse them in different pages.
> **A Blazor component is the fundamental building block of a Blazor application — essentially a reusable piece of UI and its associated logic.**

- Written using **`.razor` files**.
- Every page in your project is a component — the template's `Home`, `Counter`, `Weather`, plus the `IntroPage`, `Profile`, `Monkeys` pages you wrote in Week 7 (in last week's project). The difference between a *page* and an ordinary *component* is one directive: `@page`.

### 2.1 Component structure

Each Blazor component contains:

| Part | What it is |
| --- | --- |
| **HTML + Razor syntax** | the markup, with `@` introducing C# |
| **C# logic** | inline in `@code { … }`, or in a separate code-behind file (§7) |
| **Parameters** | properties that receive data from the parent (§3) |
| **Events** | methods the parent can react to (§5) |

### 2.2 Creating a component

```razor
@* Components/MessageCard.razor — no @page! *@
<div class="card" style="border:1px solid #ccc; padding:1rem; margin:.5rem 0;">
    <h3>@Title</h3>
    <p>@Message</p>
</div>

@code {
    [Parameter]
    public string? Title { get; set; }

    [Parameter]
    public string? Message { get; set; }
}
```

> **Note:** the `MessageCard` component does **not** use the `@page` directive, because it is designed to be **embedded inside other pages, not navigated to directly**. `MessageCard` is the slides' running example — the workshop builds its real counterpart, `ItemCard.razor`, in Task 3.

`@page` registers a route. A card, a nav bar, a dialog — none of them are destinations, so none of them get `@page`. Without it the router never sees the component, and it can only appear where some other component renders it.

### 2.3 Using a component

Once the file exists, **using it is just writing its tag name** — exactly like an HTML tag:

```razor
@* any page's markup, e.g. Components/Pages/Home.razor *@
<MessageCard Title="Welcome" Message="Hello from a reusable component!" />
```

Rendered output — one card from that single line:

```text
Welcome
Hello from a reusable component!
```

Because `Components/` is in the project, and `_Imports.razor` already contains `@using MauiBlazorUi.Components`, the tag resolves with no extra import. Two components in the same folder/namespace just work.

---

## 3. Parameters in a component

> A **parameter** is a special property used to pass data **from a parent component/page to a child component**.
> Defined using the **`[Parameter]`** attribute. They allow components to be dynamic, reusable and configurable — like method parameters, but for UI components.

Without parameters, a component is a fixed poster: it can only ever show the same thing. With parameters, the parent decides what goes in — one component, many different renderings.

### 3.1 Defining parameters in a component

```razor
@* Components/MessageCard.razor *@
@code {
    [Parameter]
    public string? Title { get; set; }

    [Parameter]
    public string? Message { get; set; }
}
```

- The **`[Parameter]`** attribute (from `Microsoft.AspNetCore.Components`) marks the property as settable from markup.
- The property must be **`public`** and have a **getter and setter** — Blazor sets it through the setter when the component is created.
- Use `string?` (nullable) for text: a parameter has no value until the parent passes one.

### 3.2 Passing data to the component from the page

```razor
@* The parent page: attributes on the component tag = arguments *@
<MessageCard Title="Exam result" Message="You scored 85%." />
<MessageCard Title="Reminder" Message="Submit the coursework." />
```

Rendered output — two independent cards from the same component definition:

```text
[ Exam result ]
You scored 85%.

[ Reminder ]
Submit the coursework.
```

The syntax mirrors HTML attributes — `Title="…"` sets the C# property `Title`. **One component definition, two completely different cards on screen at once.** That is the whole point: the child owns *how* it renders, the parent owns *what* it says.

> **Takeaway:** `[Parameter]` on the child, attribute on the parent's tag. Miss the attribute and the property silently stays `null` (§11 has that error).

---

## 4. Data Binding

We have developed and implemented dynamic web pages in the **Advanced Programming Technologies** module — there we used directives provided by **JSP** for accessing and displaying values. In C#, we have a similar concept called **data binding**.

> **Data binding is the process of connecting our HTML with C# variables** — linking values fetched from the business logic layer to the presentation layer.

In Blazor the connection is written with `@`, and it comes in **two directions**:

| Type | Direction | Syntax | Use for |
| --- | --- | --- | --- |
| **One-way** | C# → HTML | `@variable` | read-only display |
| **Two-way** | C# ↔ HTML | `@bind="variable"` | inputs the user edits |

### 4.1 One-way data binding

- Done for variables that **only need to be displayed** — read-only purpose.
- Shows the value of the variable in the UI **without affecting** the C# variable.
- Access any variable initialised in C# from HTML with **`@variable_name`**.

**Achieving one-way data binding** — displaying a name initialised in the C# code. We use one-way binding because this page does not need to modify the value:

```razor
@* Week 7 project, Components/Pages/Profile.razor (extract) *@
<h1>Student profile</h1>

<p><strong>Student name:</strong> @studentName</p>
<p><strong>Course name:</strong> @courseName</p>

@code {
    private string studentName = "Student Name";
    private string courseName = ".NET MAUI Hybrid Training";
}
```

Rendered output (you built this page last week — it still lives in your Week 7 project):

```text
Student name: Student Name
Course name: .NET MAUI Hybrid Training
```

Every re-render re-reads `studentName` and writes it into the HTML. Nothing in the markup can write back — that is what "one-way" means.

### 4.2 Two-way data binding

- In two-way binding, **values can be changed from both the UI and C#**.
- Use the **`@bind`** attribute on an HTML element.
- Two-way binding keeps the **UI and the C# variable in sync** — in both directions, automatically.

```html
<input type="text" @bind="variable_name">
```

**Achieving two-way data binding** — if we change `name` in the input field, the value updates **in every place where `name` is called**. That is how they stay in sync.

*Example use case:* the user chooses to update their profile data, and we also need to show the existing data.

```razor
@* example component — Workshop Task 1 builds the same idea with three fields *@
<input type="text" @bind="name" />

<p>Hello @name!</p>

@code {
    private string name = "World";
}
```

Rendered output — the input and the paragraph always agree:

```text
Before typing:   [ World  ]   →   Hello World!

After typing:    [ Blazor ]   →   Hello Blazor!
```

Type in the box → the `<p>` updates on every keystroke (Blazor re-renders the component when the bound value changes). Edit the paragraph's source in C# → the box updates too.

> **The following change in the input field will also affect the value stored in the C# variable. But the initial value will be restored once the app is restarted.**
> Binding keeps UI and memory in sync — it does **not** persist anything. The value lives in a field of the component; restart the app and the field is initialised again. Persistence (a database, a file, `Preferences`) is a separate concern.

**Which one do I use?**

| Situation | Use |
| --- | --- |
| Text/number you only display (a label, a heading, a computed stat) | one-way — `@value` |
| A field the user types into (text box, checkbox, select) | two-way — `@bind="value"` |

---

## 5. Event Handling

- **Event handling lets your UI respond to user actions** — clicks, typing, selection, form submission, and so on.
- Events **trigger a C# method (delegate)** inside your Razor components.
- Event handling simply means: **define what to do when an event occurs.**

### 5.1 Common UI events in Blazor

| Category | Attributes |
| --- | --- |
| **Mouse** | `@onclick`, `@ondblclick`, `@onmouseover` |
| **Keyboard** | `@oninput`, `@onkeydown`, `@onkeyup` |
| **Form & change** | `@onchange`, `@onsubmit` |

Each attribute takes the **name of a C# method** — no `()` in the markup; Blazor supplies the event argument itself.

### 5.2 Handling an event

```razor
@* Components/Pages/Counter.razor — as the template ships it (§7 splits it into two files) *@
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

Here the **`@onclick`** attribute handles the button's click event. When the user clicks "Click Me", it triggers the C# method **`IncrementCount`**, which increases `currentCount`. **Blazor then automatically updates the UI** to reflect the new value — you never touch the DOM.

Rendered output — before and after one click:

```text
Before click:   Current count: 0
After click:    Current count: 1
```

The full loop, which is the heartbeat of every interactive component:

```
user action → @event fires your method → state changes → Blazor re-renders → HTML updated
```

You have used this since Week 7 — what is new this week is the *menu* of events (`@oninput`, `@onchange`, `@onkeydown` …) and the knowledge that the same pattern scales to any interaction.

---

## 6. Handling CSS

Styling can be applied at **two levels**:

| Level | Scope | Where |
| --- | --- | --- |
| **Global** | all Razor components | an external CSS file in `wwwroot/` |
| **Component (scoped)** | one specific component | `MyComponent.razor.css` next to the component |

### 6.1 Global CSS

For the global level we need an external CSS file placed inside the **`wwwroot`** folder. In the default template the global stylesheet is **`wwwroot/app.css`** — it sits directly in `wwwroot/` (there is no `css/` subfolder).

You can also place frameworks here — **Bootstrap** (added by default under `lib/`), Tailwind, or your own custom CSS file.

```text
wwwroot/
├── app.css               ← global styles
├── index.html            ← references the CSS files
└── lib/
    └── bootstrap/        ← Bootstrap, added by default
```

**Applying global CSS:** reference the CSS file in **`wwwroot/index.html`** — that single `<link>` makes the styles available to every Razor component the app renders.

```html
@* wwwroot/index.html (extract) *@
<link rel="stylesheet" href="lib/bootstrap/dist/css/bootstrap.min.css" />
<link rel="stylesheet" href="app.css" />
```

> The third stylesheet link in that file, `MauiBlazorUi.styles.css`, is **generated by the build** from every `*.razor.css` file (see §6.2). Never edit it by hand — it is overwritten on each build.

### 6.2 Component scoped CSS

Use **CSS Isolation** for component-specific styles. For a component named `MyComponent.razor`, create a corresponding file **`MyComponent.razor.css` in the same directory**. Your template already ships two real examples to open first: **`Components/Layout/MainLayout.razor.css`** and **`Components/Layout/NavMenu.razor.css`**. As an example, a scoped file for `Counter.razor` would look like this:

```css
/* Components/Pages/Counter.razor.css — only affects Counter.razor */
h1 {
    color: darkslateblue;
}

button {
    letter-spacing: 1px;
}
```

At build time the compiler **renames your selectors** (appends a hash like `h1-b3f2a1`) so they can only match elements rendered by *that* component. Other components' `<h1>`s are untouched — no global leakage, no `#counter-page h1` selector gymnastics.

Three rules:

1. **The file name must match exactly** — `Counter.razor` ↔ `Counter.razor.css`, same folder. Mismatch = styles silently do nothing.
2. **`.razor` and `.razor.css` are a pair.** Delete the component → delete its `.css` too, then rebuild. If a stale generated file (`obj/…/Component.razor.rz.scp.css`) survives a manual delete and the build complains, run **`dotnet clean`** (or delete `obj/` and `bin/`) and build again — the error disappears, nothing is actually broken.
3. Global styles still win where they conflict unless the scoped rule is more specific — put shared look-and-feel in `app.css`, component furniture in `.razor.css`.

> **Takeaway:** `app.css` (via `index.html`) = the whole app; `Component.razor.css` = one component. The workshop's Task 1 and Task 2 styling can live in either — scoped is the tidier habit.

---

## 7. Partial Class

**Partial classes** let us split the definition of a class over multiple `.cs` files. Using this feature, we can **split the `@code` block out to a separate `.cs` file**.

In MAUI Blazor Hybrid a component is defined by two main parts:

| Part | Where it lives |
| --- | --- |
| **UI markup / renderer** | the `.razor` file (HTML, Razor syntax, component calls) |
| **Code / logic** | the `@code { … }` block inside the `.razor` file, **or** a separate code-behind file |

To separate the logic of a Blazor component (`MyComponent.razor`) into a partial class, create **`MyComponent.razor.cs` in the same folder**.

**Benefit: cleaner separation of concerns.** The markup stays focused on the UI and the C# file stays focused purely on logic, making large components much easier to read and maintain.

### 7.1 Before — UI and C# in one file

In `Counter.razor` we have both the UI part and the C# part in the `@code` block:

```razor
@* Components/Pages/Counter.razor *@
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

### 7.2 After — move the `@code` block to `Counter.razor.cs`

```csharp
// Components/Pages/Counter.razor.cs
namespace MauiBlazorUi.Components.Pages;

public partial class Counter
{
    private int currentCount = 0;

    private void IncrementCount()
    {
        currentCount++;
    }
}
```

```razor
@* Components/Pages/Counter.razor — markup only now *@
@page "/counter"

<h1>Counter</h1>
<p role="status">Current count: @currentCount</p>
<button class="btn btn-primary" @onclick="IncrementCount">Click me</button>
```

The three pieces that make the split work:

1. **`partial`** on the class — the compiler merges `Counter.razor`'s generated class and `Counter.razor.cs` into **one** class. Miss it → `CS0260: Missing partial modifier`.
2. **Same class name, same namespace** — `Counter` in `MauiBlazorUi.Components.Pages` on both sides.
3. **No duplicated members** — the `@code` block and the `.cs` file must not declare the same field twice.

The behaviour is **identical**: `@currentCount` and `@onclick="IncrementCount"` in the markup resolve against the merged class exactly as they did against the `@code` block. Only the file layout changed.

> **The workshop's optional bonus task** applies this section to your own `Counter`: you split `Counter.razor` into `Counter.razor` + `Counter.razor.cs` and compare the two files side by side.
>
> **Which should you use?** Small component (a few lines of state) → `@code` is fine and keeps everything in one place. Anything growing past that, anything you want to unit-test, or anything with logic worth reading without skimming HTML → code-behind.

---

## 8. Build and run (VS Code, both OSes)

Everything below runs in the **VS Code integrated terminal**, from **inside the `MauiBlazorUi/` folder** — use `cd MauiBlazorUi` if the terminal opened in `Week 8`. The .NET CLI commands are **identical on Windows and on Mac** — only the **run target** differs.

**Windows:**

```bash
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

**Mac — Xcode pre-flight first** (the MacCatalyst target needs Apple's build tools):

```bash
xcode-select -p
xcodebuild -version
```

Both must print something. If `xcode-select -p` prints nothing: install **Xcode** from the App Store, **open it once**, then `sudo xcodebuild -runFirstLaunch` and `sudo xcodebuild -license accept`. Then:

```bash
dotnet build -f net10.0-maccatalyst
dotnet run -f net10.0-maccatalyst
```

- **Never build the other OS's target** — `net10.0-maccatalyst` fails on Windows and `net10.0-windows10.0.19041.0` fails on Mac.
- On Windows, use the **full** target name: the shorthand `-f net10.0-windows` means `net10.0-windows7.0` and fails with `NETSDK1135`.
- **Android** is optional (needs the Android SDK): `dotnet build -f net10.0-android` on either OS.
- Expect **`0 Error(s)` and `0 Warning(s)`**. A `NU1903` warning about `Microsoft.Extensions.Validation` 10.0.0 means the pin `<PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />` is missing from `MauiBlazorUi.csproj` — add it (workshop *Before you start*, step 3) and rebuild.
- F5 debugging works via the **C# Dev Kit** extension, but the terminal commands are the reliable classroom path.

---

## 9. Lecture quiz (with answers)

**Q1) What are the two ingredients that make a Razor file a layout?**

- A. `@page` and `@code`
- B. `@inherits LayoutComponentBase` and `@Body`
- C. `@bind` and `@onclick`
- D. `@layout` and `@model`

> **Answer: B.** `LayoutComponentBase` gives the component the `Body` property and tells the router it is a layout; `@Body` is the placeholder where the current page's content is injected.

**Q2) A page needs a full-screen layout with no sidebar. How does it get it?**

- A. Rename `MainLayout.razor`
- B. Put `@layout LoginLayout` on the **page** (after `@page`); the default comes from `Routes.razor`'s `DefaultLayout`
- C. Add `@layout` to `LoginLayout.razor`
- D. It cannot be done — every page uses `MainLayout`

> **Answer: B.** `@layout` sits on the page that opts in. The layout itself only needs `@inherits LayoutComponentBase` and `@Body`.

**Q3) Which is the correct pairing of binding syntax and purpose?**

- A. `@variable` — two-way, for inputs; `@bind="variable"` — one-way, for labels
- B. `@variable` — one-way display (C# → HTML); `@bind="variable"` — two-way sync (HTML ↔ C#)
- C. Both are two-way
- D. Neither works without JavaScript

> **Answer: B.** One-way writes the value into the markup and cannot write back; `@bind` keeps the input and the C# field in sync in both directions — and neither persists across a restart.

**Q4) What does `[Parameter]` do, and what happens if you forget it?**

- A. Makes the property public; nothing else
- B. Marks a property as settable from the parent's markup — without it the value passed by the parent is ignored and the property keeps its default (usually `null`)
- C. Registers a route for the component
- D. Binds the property two-way to an input

> **Answer: B.** `[Parameter]` is the contract that lets Blazor set the property from an attribute on the parent's tag. Forgetting it is a silent failure: no error, just `null` on screen.

**Q5) Where does component-scoped CSS go, and what must match?**

- A. Any `.css` file in `wwwroot/`
- B. `Component.razor.css` — same folder **and same base name** as the `.razor` file (e.g. `Counter.razor` ↔ `Counter.razor.css`)
- C. Inline `style=` attributes only
- D. Inside the `@code` block

> **Answer: B.** The build isolates it by exact file pairing; a mismatched name or folder means the styles are silently never applied.

**Q6) You move `@code { private int count; }` into `Counter.razor.cs`. Which is required?**

- A. `public class Counter` (no modifier)
- B. `public partial class Counter`, same namespace, and no duplicate declarations in either file
- C. Deleting `Counter.razor`
- D. The `@code` block must stay as well

> **Answer: B.** `partial` lets the compiler merge the generated `.razor` class with your `.cs` file into one type. Same name + same namespace + `partial` = the split works with identical behaviour.

---

## 10. If you know Java / JavaScript

| Java / JavaScript world | .NET world | Note |
| --- | --- | --- |
| JSP scriptlets `<%= name %>` | Razor `@name` | drop a value into markup |
| JSP EL `${user.name}` | `@user.Name` / `@bind="user.Name"` | read (and with `@bind`, write) a value |
| JSP form + `request.getParameter` | `<input @bind="name">` | the framework does the round-trip for you |
| Servlet `doGet`/`doPost`, listener methods | `@onclick`, `@onchange` … methods | event → C# method, no `doGet` boilerplate |
| `<jsp:include page="card.jsp">` | `<MessageCard … />` | reusable fragment with attributes = `[Parameter]` |
| Tag files / Facelets `<ui:include>` with params | components + `[Parameter]` | same parent→child data flow |
| Per-page `<link rel="stylesheet">` blocks | `Component.razor.css` (scoped) | styles bound to one view, no global leakage |
| No direct equivalent — Java allows one top-level class per file | **partial class** `Counter.razor` + `Counter.razor.cs` | one class, two files |
| React/Vue component `props` | `[Parameter]` properties | the child declares, the parent passes |
| React `useState` + `setState` | field in `@code` + Blazor re-render | change the field; Blazor updates the DOM |
| React controlled input (`value` + `onChange`) | `<input @bind="x">` | `@bind` = value + change handler in one attribute |

**The mental model transfers wholesale:** components, props/parameters, state-driven re-render, event handlers, scoped styles. What changes is the language of the logic (C# not JavaScript) and that **no JavaScript of your own is required** — Blazor is your frontend framework.

---

## 11. Common compiler and runtime errors

| Symptom | Cause | Fix |
| --- | --- | --- |
| `The type or namespace name 'LoginLayout' could not be found` on a page | `@layout LoginLayout` references a layout that does not exist yet (or is in another namespace) | Create `Components/Layout/LoginLayout.razor` first with `@inherits LayoutComponentBase` and `@Body` |
| `@Body` renders nothing / build error about `Body` | The file is not a layout — `LayoutComponentBase` not inherited, or `@Body` misspelled (`@body`) | Add `@inherits LayoutComponentBase`; `@Body` is a **property**, so capital B |
| Page ignores my custom layout | `@layout` was put on the layout, or placed **below** other code instead of at the top of the page | Put `@page "/route"` then `@layout YourLayout` as the first lines of the **page** |
| Route shows "not found" for a component you can see in the Explorer | The component has no `@page "/route"` — it is a child component, not a page | Add `@page "/userform"` (etc.) if it should be navigable |
| A card/dialog became a navigable page | A child component was given `@page` by mistake | Remove `@page` from components meant to be embedded (§2.2) |
| Parameter arrives as `null` though the parent passes a value | The property is missing `[Parameter]`, is not `public`, or has no setter | `[Parameter] public string? Name { get; set; }` |
| Input edits but the label never changes (or vice versa) | One-way `@name` used where two-way was needed | Use `@bind="name"` on the input |
| `@bind` works but the value resets on restart | Expected — binding syncs UI and **memory**, it does not persist | Not a bug; add storage (e.g. `Preferences`) if you need persistence |
| Clicking the button does nothing | `@onclick="Method"` missing/misspelled, or the method has the wrong signature | `@onclick="IncrementCount"` → `private void IncrementCount()` |
| Event handler signature error (`CS1593`/delegate mismatch) | Passing an event-argument method where none is expected (or vice versa) | Use `private void OnClick()` for `@onclick`, or `private void OnChange(ChangeEventArgs e)` if you accept the args |
| Scoped CSS has no effect | File not named exactly `Component.razor.css`, or in a different folder, or stale `obj` after a manual file delete | Match name + folder; `dotnet clean` (or delete `obj/`) and rebuild |
| Build noise referencing a `.razor.css` you deleted | A generated `obj/…/X.razor.rz.scp.css` outlived its `.razor` source | `dotnet clean` — or delete `obj/` and `bin/` — then rebuild; nothing is actually broken |
| `CS0260: Missing partial modifier on type` | `.razor.cs` class is not declared `partial` | `public partial class Counter` |
| `CS0111` duplicate member / same field declared twice | Both the `@code` block and the `.cs` file declare the member | Keep the member in **one** place only — after the split, the `@code` block is gone |
| `The name 'currentCount' does not exist` in the markup after a split | Class name or namespace differs between `.razor` and `.razor.cs` | Same class name (`Counter`), same namespace (`MauiBlazorUi.Components.Pages`) |
| New page has no menu entry | No `<NavLink>` added to `NavMenu.razor` | Copy an existing `<div class="nav-item px-3">…</div>` block in `NavMenu.razor` and change its `href` and text (e.g. `href="login"`, `Login`) |
| **Wrong `-f` target for your OS** | Run targets are per OS | **Windows:** `-f net10.0-windows10.0.19041.0`. **Mac:** `-f net10.0-maccatalyst`. Never build the other OS's target |
| **Windows:** `NETSDK1135` SupportedOSPlatformVersion error | The shorthand `-f net10.0-windows` means `net10.0-windows7.0` | Use the full target name `net10.0-windows10.0.19041.0` |
| `warning NU1903` about `Microsoft.Extensions.Validation` 10.0.0 | Fresh template pulls the vulnerable patch | Keep the pin in `MauiBlazorUi.csproj`: `<PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />` → `0 Warning(s)` |
| Mac: Xcode errors building `net10.0-maccatalyst` | MacCatalyst target needs Apple's build tools | Install **Xcode** from the App Store, **open it once**, `sudo xcodebuild -runFirstLaunch` + `sudo xcodebuild -license accept`. Older than 27.3 → first run needs `-p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly` |

---

## 12. Summary

- **Layout** = shared page structure (master page). A layout is a Razor component with **`@inherits LayoutComponentBase`** and an **`@Body`** placeholder. Pages get `MainLayout` by default from `Routes.razor`'s `DefaultLayout`; override per page with **`@layout YourLayout`**.
- **Component** = a reusable piece of UI + logic in a `.razor` file. **Pages** have `@page`; **embedded components** (cards, menus) must not.
- **`[Parameter]`** properties pass data **parent → child**; set them as attributes on the component's tag.
- **Data binding** connects HTML to C#: **one-way** `@variable` (display only) and **two-way** `@bind="variable"` (inputs stay in sync with C# — in memory only).
- **Event handling** wires UI actions to C# methods: `@onclick`, `@ondblclick`, `@onmouseover`, `@oninput`, `@onkeydown`, `@onkeyup`, `@onchange`, `@onsubmit`. Blazor re-renders after the method runs — you never touch the DOM.
- **CSS** at two levels: global `wwwroot/app.css` referenced from `wwwroot/index.html`, and **scoped** `Component.razor.css` next to the component (exact name match; delete `.razor` and `.razor.css` together, `dotnet clean` if stale artifacts linger).
- **Partial class** moves a component's `@code` block into **`Component.razor.cs`** — `partial class`, same name and namespace, no duplicate members. The workshop's bonus task applies it to `Counter`.
- See [the workshop](Week%208%20Workshop%20-%20More%20on%20MAUI%20Blazor.md) for four tasks: a user input form, a login with its own layout, a reusable card component, and sorting a list with LINQ.

---

## References

- [Previous week: Introduction to MAUI (MAUI Blazor Hybrid)](../Week%207/Week%207%20Lecture%20Notes.md)
- [Previous week: Workshop 7](../Week%207/Week%207%20Workshop%20-%20MAUI%20Blazor%20Hybrid.md)
- [Week 6: Delegates, Lambda and LINQ](../Week%206/Week%206%20Lecture%20Notes.md) — event handlers are delegates; Task 4 is LINQ
- [Week 1: C# / .NET setup (VS Code)](../Week%201/CSharp-DotNet-Setup.md)
- [Week 1: C# / Java syntax cheatsheet](../Week%201/CSharp-Java-Syntax-Cheatsheet.md)
- [ASP.NET Core Blazor layouts (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/layouts)
- [ASP.NET Core Blazor components (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components)
- [ASP.NET Core Blazor data binding (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/data-binding)
- [ASP.NET Core Blazor event handling (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/event-handling)
- [ASP.NET Core Blazor CSS isolation (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation)
- [Razor syntax / directives (Microsoft Learn)](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor?view=aspnetcore-6.0#directives)
