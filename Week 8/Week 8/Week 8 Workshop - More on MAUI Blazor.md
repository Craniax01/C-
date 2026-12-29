# Workshop 8 — More on MAUI Blazor

**Module:** CS6004NI Application Development
**Duration:** 100 minutes of student tasks (20 min debrief before, 15 min review after)

In this workshop you will extend **one MAUI Blazor Hybrid app** — a native app whose UI is written with Razor components — with a bound input form, a login screen that has its own layout, a reusable card component, and LINQ sorting. Complete all four tasks **individually**, in the order given. Tasks 1–4 all live in the same project, `MauiBlazorUi/`.

> The concepts are explained in [Week 8 Lecture Notes.md](Week%208%20Lecture%20Notes.md). The complete final version of every file you create is reproduced at the end of this document, so you can check your own work against it.

---

## Task overview

| Task | Topic | Time |
| --- | --- | --- |
| 1 | User input form — `@bind` and a live preview | 20 min |
| 2 | User login — a new layout with `@layout` | 30 min |
| 3 | Reusing components — `ItemCard` + `[Parameter]` | 30 min |
| 4 | Sort by name or price — event handlers + LINQ | 20 min |
| | **Total student task time** | **100 min** |

---

## Before you start

1. Open the `Week 8` folder in **VS Code** (File → Open Folder, or `code .` from a terminal). All commands below go in the **VS Code integrated terminal** (**Terminal → New Terminal**, shortcut `` Ctrl+` ``).
2. **Create this week's project** — you built the MAUI workload and the project once in Week 7; you do **not** install anything again. From the `Week 8` folder (the folder that contains this document), run in the terminal:

   ```bash
   dotnet new maui-blazor -n MauiBlazorUi
   ```

   The build commands later all run from **inside the project** with `cd MauiBlazorUi` (see *How to run*). Keep the project name **`MauiBlazorUi`** — chosen for this week's UI content, and deliberately different from Week 7's `MauiBlazorHybrid` so both projects can sit side by side. Tasks 1–4 only need the template's own pages (`Home`, `Counter`, `Weather`) — you do not need to copy anything from last week.
3. **Pin the patched validation package** (the Week 7 fix — a fresh project needs it again). Open `MauiBlazorUi/MauiBlazorUi.csproj` and add this line inside the `<ItemGroup>` that already holds the `<PackageReference>` lines:

   ```xml
        <PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />
   ```

   Save. Without it the build still succeeds but reports `warning NU1903` (a known vulnerability in 10.0.0); the success checks below expect **0 warnings**.
4. Every code block below names the **file** it belongs to. UI work has no console output — after each task, check your work with the checkboxes instead.
5. **Save is not automatic in your head:** after every edit press `Ctrl+S` (Windows) / `⌘S` (Mac). An unsaved file simply does not exist for the build.
6. Build after every task (see *How to run*) — a mistake in Task 1 is cheapest to fix before Task 2 piles on top of it.
7. **Mac only — Xcode pre-flight** (the MacCatalyst target needs Apple's build tools):

   ```bash
   xcode-select -p
   xcodebuild -version
   ```

   Both must print something (a path and a version). If `xcode-select -p` prints nothing, install **Xcode** from the App Store and **open it once** — the full walkthrough is in Week 7 Task 1. Windows students: skip this step.

### New to Razor / Blazor? (60-second primer)

- A **`.razor` file** is a *component*: HTML you already know, plus C# introduced by `@`. Everything outside `@…` is markup; everything after `@` is C#.
- **`@page "/userform"`** on the first line **registers the route** — it is what makes the URL `/userform` open this file. No `@page` → the router shows "not found".
- **`@code { … }`** is the C# half of the component: the variables and methods your markup uses.
- **`@bind="name"`** on an input = two-way data binding: the input writes into the C# variable, and the C# variable writes into the input. **`@name`** in markup = one-way display.
- **`@onclick="Method"`** wires a click to a C# method. After it runs, Blazor re-renders the component for you.
- **A page is a component with a route** (`Components/Pages/`); a **component without `@page`** (like `ItemCard`) can only be embedded in other components. The side menu is `Components/Layout/NavMenu.razor`.
- **Nothing here is a website.** The app is a native window; its UI is drawn by Razor components inside a native `BlazorWebView`.
- Workflow for every task: create the file in the Explorer → paste the code → **save** → run (see *How to run*) → click the new menu entry → tick the checkboxes.

---

## Task 1 — User Input Form [20 minutes]

**Goal:** three inputs bound to C# variables with `@bind`, feeding a live preview that updates as you type.

### Requirements

> **Task 1: User Input Form** — create a Razor component named **`UserForm.razor`** with three input fields (**Full name**, **Email**, **Favourite programming language**), bind each input to a variable using **`@bind`**, and below the form show a **live preview** section with all three variables that updates automatically. Add simple styling using **CSS or Bootstrap**.

### Step 1 — Create the component

In VS Code's Explorer: right-click `Components/Pages` → **New File** → name it exactly `UserForm.razor`.

Paste this (file: **`Components/Pages/UserForm.razor`**):

```razor
@page "/userform"

<h1>User Input Form</h1>

<div class="card p-3 mb-3" style="max-width: 480px;">
    <div class="mb-2">
        <label class="form-label">Full name</label>
        <input type="text" class="form-control" @bind="fullName" />
    </div>

    <div class="mb-2">
        <label class="form-label">Email</label>
        <input type="email" class="form-control" @bind="email" />
    </div>

    <div class="mb-3">
        <label class="form-label">Favourite programming language</label>
        <input type="text" class="form-control" @bind="favouriteLanguage" />
    </div>
</div>

<div class="card p-3" style="max-width: 480px; border: 2px solid #512BD4;">
    <h3>Live preview</h3>
    <p><strong>Full name:</strong> @fullName</p>
    <p><strong>Email:</strong> @email</p>
    <p><strong>Favourite language:</strong> @favouriteLanguage</p>
</div>

@code {
    private string fullName = "";
    private string email = "";
    private string favouriteLanguage = "";
}
```

### Step 2 — Understand what each piece does

| Piece | Meaning |
| --- | --- |
| `@page "/userform"` | registers the route `/userform` |
| `@bind="fullName"` | **two-way binding** — typing writes into the C# variable |
| `@fullName` in the preview | **one-way display** — the variable written into the HTML |
| `class="card" / "form-control"` | **Bootstrap** styling (already included in the project) |
| `@code { … }` | the three variables the whole page shares |

Type in a box → the preview below updates **on every keystroke**, because `@bind` keeps the variable and the input in sync and Blazor re-renders.

### Step 3 — Add a menu entry (optional but recommended)

File: **`Components/Layout/NavMenu.razor`** — copy one existing `<div class="nav-item px-3">…</div>` block and change it to:

```razor
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="userform">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> User Form
            </NavLink>
        </div>
```

### Check

- [ ] `dotnet build` reports **0 errors**
- [ ] The side menu shows **User Form**; clicking it opens the page
- [ ] Typing in any of the three inputs updates the **Live preview** section instantly
- [ ] The preview starts empty (all three variables begin as `""`)

<details>
<summary>Hint — the preview does not update</summary>

Make sure the preview uses **`@fullName`** (one-way), not the literal text `fullName`, and that the input really has **`@bind="fullName"`** — same spelling of the variable in both places. Also confirm you saved the file (`Ctrl+S` / `⌘S`) and rebuilt.

</details>

<details>
<summary>Hint — where the styling comes from</summary>

`wwwroot/app.css` and Bootstrap (referenced from `wwwroot/index.html`) are **global** styles — every component gets them. Component-specific rules would go in `UserForm.razor.css` next to the component (scoped CSS, lecture §6.2). Either is acceptable for this task.

</details>

---

## Task 2 — User Login [30 minutes]

**Goal:** a login page that **opts out** of the sidebar layout — its own `LoginLayout`, applied with `@layout`.

### Requirements

> **Task 2: User Login** — create a new razor component named **`Login.razor`**. Create a login form with input fields for **username** and **password** and bind them with variables `username` and `password`. Use a **completely new layout `LoginLayout.razor`**, add some basic styling to it, and use the layout in `Login.razor`. Create two variables that will contain the valid credentials: **`validUsername`** and **`validPassword`**. Add a **button** that checks whether the respective values match. If the username and password match, show a message accordingly. *(You will need an empty `message` variable and append the message once login is executed.)*

### Step 1 — Create the new layout

Right-click `Components/Layout` → **New File** → `LoginLayout.razor`.

Paste this (file: **`Components/Layout/LoginLayout.razor`**):

```razor
@inherits LayoutComponentBase

<div class="login-wrapper d-flex justify-content-center align-items-center" style="min-height: 100vh; background-color: #f0f2f5;">
    <div class="card shadow p-4" style="width: 380px;">
        <a href="" class="mb-2 d-inline-block">← Back to home</a>
        @Body
    </div>
</div>
```

Two ingredients make it a layout — exactly as in lecture §1:

1. `@inherits LayoutComponentBase` — the file is a **layout**, not a page.
2. `@Body` — where the page that uses this layout is injected.

There is **no sidebar and no `NavMenu`** — that is the point: a login screen should not show the app's navigation. Because the layout replaced `MainLayout`, the menu is gone — so the layout itself provides the way back with the **"← Back to home"** link (`href=""` navigates to the root route, same trick `NavMenu` uses for Home). A layout owns the chrome around the page: navigation links belong here, form fields belong in `Login.razor`.

### Step 2 — Create the login page

Right-click `Components/Pages` → **New File** → `Login.razor`.

Paste this (file: **`Components/Pages/Login.razor`**):

```razor
@page "/login"
@layout LoginLayout

<h1 class="mb-3">Login</h1>

<div class="mb-2">
    <label class="form-label">Username</label>
    <input type="text" class="form-control" @bind="username" />
</div>

<div class="mb-3">
    <label class="form-label">Password</label>
    <input type="password" class="form-control" @bind="password" />
</div>

<button class="btn btn-primary" @onclick="CheckLogin">Login</button>

@if (!string.IsNullOrEmpty(message))
{
    <p class="mt-3 @(isLoggedIn ? "text-success" : "text-danger")">@message</p>
}

@code {
    private string username = "";
    private string password = "";
    private string message = "";
    private bool isLoggedIn = false;

    private string validUsername = "admin";
    private string validPassword = "password123";

    private void CheckLogin()
    {
        message = "";

        if (username == validUsername && password == validPassword)
        {
            isLoggedIn = true;
            message += "Login successful. Welcome, " + validUsername + "!";
        }
        else
        {
            isLoggedIn = false;
            message += "Login failed: invalid username or password.";
        }
    }
}
```

| Piece | What it does |
| --- | --- |
| `@page "/login"` | the route `/login` |
| `@layout LoginLayout` | **this page** uses the new layout — no sidebar |
| `@bind="username"` / `@bind="password"` | the two inputs write into the C# variables |
| `validUsername` / `validPassword` | the credentials the button checks against |
| `message = ""` then `message += …` | the **empty message variable**, appended to on each attempt |
| `@onclick="CheckLogin"` | the button runs the C# method |
| `@if (!string.IsNullOrEmpty(message))` | the message area only appears once there is something to show |

### Step 3 — Add a menu entry

File: **`Components/Layout/NavMenu.razor`** — add:

```razor
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="login">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Login
            </NavLink>
        </div>
```

### Check

- [ ] `dotnet build` reports **0 errors**
- [ ] Clicking **Login** in the sidebar opens a page with **no sidebar** — a centered card on a grey background (the `LoginLayout`)
- [ ] Username `admin`, password `password123` → green message: *Login successful. Welcome, admin!*
- [ ] Any other combination → red message: *Login failed: invalid username or password.*
- [ ] **← Back to home** link at the top of the card returns to the main layout (this is your way out — the sidebar is intentionally absent here)
- [ ] Navigate to any other page → the normal `MainLayout` with sidebar is back

<details>
<summary>Hint — "The type or namespace name 'LoginLayout' could not be found"</summary>

Create `Components/Layout/LoginLayout.razor` **before** building a page that references it, and check the spelling in `@layout LoginLayout` matches the file name exactly.

</details>

<details>
<summary>Hint — the sidebar is still there on the login page</summary>

`@layout LoginLayout` must be **inside `Login.razor`**, below `@page "/login"` and above the markup. Putting `@layout` on the layout itself does nothing — the directive belongs to the page that opts in.

</details>

---

## Task 3 — Reusing Components [30 minutes]

**Goal:** one card component, parameterised, rendered once per list entry by a parent page.

### Requirements

> **Task 3: Reusing Components** — create a component **`ItemCard.razor`** which contains the information of a **food item**. This component will show the values of **Name, Ingredients and Price** — use **`[Parameter]`** for name, ingredient and price, as values will be passed from another component. Add proper **border** and other CSS or Bootstrap styling. Create another component called **`Menu.razor`**. Inside the component create a **list of `Item`** which has **Name, Ingredients and Price** as properties. Using **`@foreach`**, display each item in the list using `ItemCard.razor`.

### Step 1 — Create the card component

Right-click `Components` (the **folder**, not `Pages`) → **New File** → `ItemCard.razor`.

> **Why `Components/` and not `Components/Pages/`?** `ItemCard` has **no `@page`** — it is not a destination, it is furniture for other components (lecture §2.2). Pages get routes; embedded components do not.

Paste this (file: **`Components/ItemCard.razor`**):

```razor
<div class="card mb-3 p-3" style="border: 2px solid #512BD4; border-radius: 8px; max-width: 480px;">
    <h3>@Name</h3>
    <p><strong>Ingredients:</strong> @Ingredients</p>
    <p><strong>Price:</strong> $@Price.ToString("0.00")</p>
</div>

@code {
    [Parameter]
    public string? Name { get; set; }

    [Parameter]
    public string? Ingredients { get; set; }

    [Parameter]
    public double Price { get; set; }
}
```

| Piece | What it does |
| --- | --- |
| `[Parameter]` | marks the property as **settable from the parent** |
| `public … { get; set; }` | Blazor needs a public property with a setter |
| `string?` | nullable — no value until the parent passes one |
| `double Price` | **numeric** so Task 4 can sort it properly (a string `"9.50"` sorts before `"12"` — lexical, not numeric) |

### Step 2 — Create the menu page

Right-click `Components/Pages` → **New File** → `Menu.razor`.

Paste this (file: **`Components/Pages/Menu.razor`**):

```razor
@page "/menu"

<h1>Menu</h1>

@foreach (var item in items)
{
    <ItemCard Name="@item.Name" Ingredients="@item.Ingredients" Price="@item.Price" />
}

@code {
    private List<Item> items = new()
    {
        new Item { Name = "Margherita Pizza", Ingredients = "Tomato, mozzarella, basil", Price = 9.50 },
        new Item { Name = "Chicken Momo", Ingredients = "Chicken, flour, spices", Price = 6.00 },
        new Item { Name = "Veg Burger", Ingredients = "Bun, patty, lettuce, cheese", Price = 7.25 },
        new Item { Name = "Caesar Salad", Ingredients = "Lettuce, croutons, parmesan", Price = 8.00 },
        new Item { Name = "Fish and Chips", Ingredients = "Fish, potatoes, peas", Price = 11.50 }
    };

    private class Item
    {
        public string Name { get; set; } = "";
        public string Ingredients { get; set; } = "";
        public double Price { get; set; }
    }
}
```

The flow, in one line: **`Menu` owns the data → `@foreach` walks it → each pass renders one `ItemCard` with three attributes → `[Parameter]` receives them → the card prints them.**

### Step 3 — Add a menu entry

File: **`Components/Layout/NavMenu.razor`** — add:

```razor
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="menu">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Menu
            </NavLink>
        </div>
```

### Check

- [ ] `dotnet build` reports **0 errors**
- [ ] The **Menu** page shows **5 bordered cards**, one per list entry
- [ ] Each card shows Name, Ingredients and Price with the purple border
- [ ] Removing one entry from the `items` list and rebuilding removes exactly one card

<details>
<summary>Hint — `ItemCard` cannot be found / renders nothing</summary>

`ItemCard.razor` must be in `Components/` (next to `Layout/` and `Pages/`), and `_Imports.razor` already has `@using MauiBlazorUi.Components` so the tag `<ItemCard … />` resolves. Check the file name spelling — the tag must match the file exactly.

</details>

<details>
<summary>Hint — parameters arrive empty</summary>

Each property needs **`[Parameter]`** and must be `public` with `{ get; set; }`. Missing `[Parameter]` fails *silently*: no error, just blank text on the card.

</details>

---

## Task 4 — Sort List by Name or Price [20 minutes]

**Goal:** two buttons, two event handlers, LINQ reordering the list — and the UI following along.

### Requirements

> **Task 4: Sort List by Name or Price** — in the existing program from Task 3, add 2 new buttons: **"Sort by Price"** and **"Sort by Name"**. In both buttons add an **event handler** which will call the **`SortByPrice`** and **`SortByName`** methods. Add those two new methods which will use **LINQ** to sort the list based on price and name of the items list.

### Step 1 — Add the buttons to `Menu.razor`

Edit **`Components/Pages/Menu.razor`**: insert this block between the `<h1>` and the `@foreach`:

```razor
<div class="mb-3">
    <button class="btn btn-primary me-2" @onclick="SortByPrice">Sort by Price</button>
    <button class="btn btn-secondary" @onclick="SortByName">Sort by Name</button>
</div>
```

### Step 2 — Add the two methods

Still in **`Components/Pages/Menu.razor`**, inside the `@code` block (after `items`, before the `Item` class):

```razor
    private void SortByPrice()
    {
        items = items.OrderBy(i => i.Price).ToList();
    }

    private void SortByName()
    {
        items = items.OrderBy(i => i.Name).ToList();
    }
```

> **The trap to avoid:** `OrderBy` **returns a new sequence** — it does not rearrange the list in place. You must **assign the result back** (`items = items.OrderBy(…).ToList()`). Forget the assignment and the buttons will appear to do nothing.

### Step 3 — What just happened

```
click → @onclick="SortByPrice" → LINQ OrderBy re-sorts → items reassigned → Blazor re-renders → @foreach walks the new order
```

- `OrderBy(i => i.Price)` — ascending by price (numeric, because `Price` is a `double`).
- `OrderBy(i => i.Name)` — ascending alphabetically by name.
- `.ToList()` — turns the sorted sequence back into a `List<Item>` so it fits the `items` field.
- `using System.Linq` is already available (`.NET` implicit usings) — no import needed.

### Check

- [ ] `dotnet build` reports **0 errors**
- [ ] **Sort by Price** → cheapest item first (Chicken Momo, $6.00 … Fish and Chips, $11.50)
- [ ] **Sort by Name** → alphabetical (Caesar Salad, Chicken Momo, Fish and Chips, Margherita Pizza, Veg Burger)
- [ ] Clicking the same button twice keeps the same order (sorting an already-sorted list is stable)

<details>
<summary>Hint — buttons do nothing</summary>

Three things to check: (1) `@onclick="SortByPrice"` matches the method name exactly; (2) the method is inside the `@code` block; (3) the method **assigns** the result — `items = items.OrderBy(...).ToList();`, not just `items.OrderBy(...)`.

</details>

<details>
<summary>Hint — prices sort as if they were text</summary>

`Price` must be a `double` (Task 3). If you declared it `string`, `"11.50"` sorts before `"6.00"` — change the property type, the `Item` class, and the `ItemCard` parameter together.

</details>

---

## How to run (VS Code, both OSes)

All commands run in the **VS Code integrated terminal**, **from inside the `MauiBlazorUi/` folder** — use `cd MauiBlazorUi` if the terminal opened in `Week 8`. Pick the target for **your OS** — never build the other OS's target, it will fail.

**Windows:**

```bash
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

**Mac:**

```bash
dotnet build -f net10.0-maccatalyst
dotnet run -f net10.0-maccatalyst
```

- The **full** target name matters on Windows: the shorthand `-f net10.0-windows` means `net10.0-windows7.0` and fails with `NETSDK1135`.
- No Windows target on a Mac (and no MacCatalyst target on Windows) — use your own OS's target only.
- **Android** (optional, only if you installed the Android SDK/emulator): `dotnet build -f net10.0-android` then `dotnet run -f net10.0-android`.
- **F5 debugging** works in VS Code via the C# Dev Kit extension, but the terminal commands above are the reliable classroom path.
- Expect `0 Error(s)` (and `0 Warning(s)`) after each task.
- **See `warning NU1903` about `Microsoft.Extensions.Validation` 10.0.0?** Your `MauiBlazorUi.csproj` is missing the pin — add `<PackageReference Include="Microsoft.Extensions.Validation" Version="10.0.16" />` next to the other `PackageReference` lines (step 3 of *Before you start*) and rebuild.

---

## Full solution

The final version of every file this workshop asks you to create. Check your own work against these — nothing here exists in your project until you build it.

### `Components/Pages/UserForm.razor`

```razor
@page "/userform"

<h1>User Input Form</h1>

<div class="card p-3 mb-3" style="max-width: 480px;">
    <div class="mb-2">
        <label class="form-label">Full name</label>
        <input type="text" class="form-control" @bind="fullName" />
    </div>

    <div class="mb-2">
        <label class="form-label">Email</label>
        <input type="email" class="form-control" @bind="email" />
    </div>

    <div class="mb-3">
        <label class="form-label">Favourite programming language</label>
        <input type="text" class="form-control" @bind="favouriteLanguage" />
    </div>
</div>

<div class="card p-3" style="max-width: 480px; border: 2px solid #512BD4;">
    <h3>Live preview</h3>
    <p><strong>Full name:</strong> @fullName</p>
    <p><strong>Email:</strong> @email</p>
    <p><strong>Favourite language:</strong> @favouriteLanguage</p>
</div>

@code {
    private string fullName = "";
    private string email = "";
    private string favouriteLanguage = "";
}
```

### `Components/Layout/LoginLayout.razor`

```razor
@inherits LayoutComponentBase

<div class="login-wrapper d-flex justify-content-center align-items-center" style="min-height: 100vh; background-color: #f0f2f5;">
    <div class="card shadow p-4" style="width: 380px;">
        <a href="" class="mb-2 d-inline-block">← Back to home</a>
        @Body
    </div>
</div>
```

### `Components/Pages/Login.razor`

```razor
@page "/login"
@layout LoginLayout

<h1 class="mb-3">Login</h1>

<div class="mb-2">
    <label class="form-label">Username</label>
    <input type="text" class="form-control" @bind="username" />
</div>

<div class="mb-3">
    <label class="form-label">Password</label>
    <input type="password" class="form-control" @bind="password" />
</div>

<button class="btn btn-primary" @onclick="CheckLogin">Login</button>

@if (!string.IsNullOrEmpty(message))
{
    <p class="mt-3 @(isLoggedIn ? "text-success" : "text-danger")">@message</p>
}

@code {
    private string username = "";
    private string password = "";
    private string message = "";
    private bool isLoggedIn = false;

    private string validUsername = "admin";
    private string validPassword = "password123";

    private void CheckLogin()
    {
        message = "";

        if (username == validUsername && password == validPassword)
        {
            isLoggedIn = true;
            message += "Login successful. Welcome, " + validUsername + "!";
        }
        else
        {
            isLoggedIn = false;
            message += "Login failed: invalid username or password.";
        }
    }
}
```

### `Components/ItemCard.razor`

```razor
<div class="card mb-3 p-3" style="border: 2px solid #512BD4; border-radius: 8px; max-width: 480px;">
    <h3>@Name</h3>
    <p><strong>Ingredients:</strong> @Ingredients</p>
    <p><strong>Price:</strong> $@Price.ToString("0.00")</p>
</div>

@code {
    [Parameter]
    public string? Name { get; set; }

    [Parameter]
    public string? Ingredients { get; set; }

    [Parameter]
    public double Price { get; set; }
}
```

### `Components/Pages/Menu.razor`

```razor
@page "/menu"

<h1>Menu</h1>

<div class="mb-3">
    <button class="btn btn-primary me-2" @onclick="SortByPrice">Sort by Price</button>
    <button class="btn btn-secondary" @onclick="SortByName">Sort by Name</button>
</div>

@foreach (var item in items)
{
    <ItemCard Name="@item.Name" Ingredients="@item.Ingredients" Price="@item.Price" />
}

@code {
    private List<Item> items = new()
    {
        new Item { Name = "Margherita Pizza", Ingredients = "Tomato, mozzarella, basil", Price = 9.50 },
        new Item { Name = "Chicken Momo", Ingredients = "Chicken, flour, spices", Price = 6.00 },
        new Item { Name = "Veg Burger", Ingredients = "Bun, patty, lettuce, cheese", Price = 7.25 },
        new Item { Name = "Caesar Salad", Ingredients = "Lettuce, croutons, parmesan", Price = 8.00 },
        new Item { Name = "Fish and Chips", Ingredients = "Fish, potatoes, peas", Price = 11.50 }
    };

    private void SortByPrice()
    {
        items = items.OrderBy(i => i.Price).ToList();
    }

    private void SortByName()
    {
        items = items.OrderBy(i => i.Name).ToList();
    }

    private class Item
    {
        public string Name { get; set; } = "";
        public string Ingredients { get; set; } = "";
        public double Price { get; set; }
    }
}
```

### `Components/Layout/NavMenu.razor` (complete file — the three new entries sit after Weather)

```razor
<div class="top-row ps-3 navbar navbar-dark">
    <div class="container-fluid">
        <a class="navbar-brand" href="">MauiBlazorUi</a>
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
            <NavLink class="nav-link" href="userform">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> User Form
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="login">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Login
            </NavLink>
        </div>
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="menu">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Menu
            </NavLink>
        </div>
    </nav>
</div>
```

### Bonus (optional) — partial class: `Counter.razor` + `Counter.razor.cs`

The lecture's final topic (§7), applied to **your** template's `Counter`: move the `@code` block into a code-behind file. **Behaviour is unchanged** — the app must still count exactly as before. Three steps:

1. Create a new file `Components/Pages/Counter.razor.cs` and paste in the C# block below.
2. Delete the whole `@code { … }` block from `Components/Pages/Counter.razor`.
3. Build and click the counter button to confirm it still works.

Your final files:

**`Components/Pages/Counter.razor`** (markup only):

```razor
@page "/counter"

<h1>Counter</h1>

<p role="status">Current count: @currentCount</p>

<button class="btn btn-primary" @onclick="IncrementCount">Click me</button>
```

**`Components/Pages/Counter.razor.cs`** (the logic):

```csharp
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

The three rules of the split: **`partial`** on the class, **same class name and namespace** as the `.razor` file, and the member declared in **exactly one** of the two files.

### Run instructions (both OSes)

Same as *How to run* above — Windows `dotnet run -f net10.0-windows10.0.19041.0`, Mac `dotnet run -f net10.0-maccatalyst`.
