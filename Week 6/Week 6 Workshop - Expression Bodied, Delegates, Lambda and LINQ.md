# Workshop 6 — Expression Bodied, Delegates, Lambda and LINQ

**Module:** CS6004NI Application Development
**Duration:** 110 minutes of student tasks (teacher debrief after each task + 10-minute review)

In this workshop you will build **one console project** covering expression-bodied members, LINQ queries, custom delegates and built-in delegates. Complete all seven tasks **individually**, in the order given. Tasks 1–7 add code to the same project.

> The concepts are explained in [Week 6 Lecture Notes.md](Week%206%20Lecture%20Notes.md). A reference solution is in `DelegatesAndLINQ/`, and the full solution is also reproduced at the end of this document for checking.

---

## Task overview

| Task | Topic | Time |
| --- | --- | --- |
| 1 | Expression-bodied members — `Rectangle` properties and methods | 10 min |
| 2 | LINQ basics — projection, filtering, sorting | 15 min |
| 3 | LINQ continued — aggregation, quantifiers, element operators | 15 min |
| 4 | LINQ filtering — tour bookings | 20 min |
| 5 | LINQ report — project, sort and display | 20 min |
| 6 | Custom delegates — `Calculate` and `DiscountStrategy` | 20 min |
| 7 | Built-in `Func` delegate — `ProcessNumbers` | 10 min |

---

## Before you start

1. Open a terminal in the `Week 6` folder (`/Users/rocco/Documents/C#/Week 6` on this machine).
2. Run exactly this command to create a fresh project:

   ```bash
   dotnet new console -n DelegatesAndLINQ --framework net10.0
   ```

   If `DelegatesAndLINQ` already exists (it holds the reference solution), rename it first — e.g. to `DelegatesAndLINQ-reference` — so you can compare your work with it at the end.

3. Open `DelegatesAndLINQ/Program.cs`. Replace the template line, `Console.WriteLine("Hello, World!");`, with the structure below:

   ```csharp
   namespace DelegatesAndLINQ
   {
       class Program
       {
           static void Main()
           {
               // Add Task 1 to Task 7 here, in this order.
           }
       }
   }
   ```

4. Keep the namespace exactly as shown. Add each new class as a **separate file** in the project folder.

5. After each task, check that it compiles: run `dotnet build` from inside the `DelegatesAndLINQ` folder. When all seven tasks are done, run everything from the `Week 6` folder:

   ```bash
   dotnet run --project DelegatesAndLINQ/DelegatesAndLINQ.csproj
   ```

---

## Task 1 — Expression-bodied members (Rectangle) — 10 minutes

**Goal:** convert block-bodied properties and methods into expression-bodied members, and add a new method.

### Requirements (from the slides)

The class below calculates the area of a rectangle. Convert **both properties and methods** into expression-bodied members. Also **add a method** to calculate its perimeter.

```csharp
public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get { return length; }
        set { length = value; }
    }

    public double Breadth
    {
        get { return breadth; }
        set { breadth = value; }
    }

    public double GetArea()
    {
        return length * breadth;
    }

    public string ShowDetails()
    {
        return $"Length: {length}, Breadth: {breadth}";
    }
}
```

### Step 1 — Create `Rectangle.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class Rectangle
    {
        // TODO 1: private double length; private double breadth;
        // TODO 2: Length property — get and set as expression bodies
        // TODO 3: Breadth property — get and set as expression bodies
        // TODO 4: GetArea() => ...
        // TODO 5: GetPerimeter() => ...   (new method: 2 * (length + breadth))
        // TODO 6: ShowDetails() => ...
    }
}
```

### Step 2 — Fill in the class

<details>
<summary>Hint — Rectangle.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class Rectangle
    {
        private double length;
        private double breadth;

        public double Length
        {
            get => length;
            set => length = value;
        }

        public double Breadth
        {
            get => breadth;
            set => breadth = value;
        }

        public double GetArea() => length * breadth;

        public double GetPerimeter() => 2 * (length + breadth);

        public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
    }
}
```

`get => length;` replaces `get { return length; }` — the `return` and the braces are gone. `set => length = value;` replaces `set { length = value; }`. The new `GetPerimeter()` follows the same pattern as `GetArea()`.

</details>

### Step 3 — Use it in `Program.cs`

```csharp
// ---- Task 1 ----
Rectangle rectangle = new Rectangle();
rectangle.Length = 10;
rectangle.Breadth = 5;

Console.WriteLine(rectangle.ShowDetails());
Console.WriteLine($"Area: {rectangle.GetArea()}");
Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");
Console.WriteLine();
```

### Step 4 — Check your work

```text
Length: 10, Breadth: 5
Area: 50
Perimeter: 30
```

- ☐ `Length` and `Breadth` use `get =>` and `set =>` (no braces, no `return`).
- ☐ `GetArea()` and `ShowDetails()` are expression-bodied.
- ☐ `GetPerimeter()` is new and returns `30` for 10 × 5.
- ☐ The program still compiles with `dotnet build`.

---

## Task 2 — LINQ basics — 15 minutes

**Goal:** projection (`Select`), filtering (`Where`) and sorting (`OrderBy`) on three small datasets.

### Part A — Projection (5 minutes)

In `Program.cs`, create a list of integers: `[1, 2, 3, 4, 5]`. Use LINQ to **square each number** into a new collection, then print it.

<details>
<summary>Hint — Part A</summary>

```csharp
List<int> numbers = [1, 2, 3, 4, 5];

var squaredNumbers = numbers.Select(n => n * n);

Console.WriteLine($"Squared: {string.Join(", ", squaredNumbers)}");
```

`Select(n => n * n)` transforms every element — this is the **projection** operator. `string.Join` prints the whole sequence on one line.

Query-syntax equivalent: `var squaredNumbers = from n in numbers select n * n;`

</details>

### Part B — Filtering (5 minutes)

A bookstore wants to find its premium books. Use LINQ to extract all books **priced above Rs. 1000**.

> Create `Book.cs` first. The hint contains the class **and** the sample data — the expected output below assumes exactly this data.

<details>
<summary>Hint — Book.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class Book
    {
        public string Title { get; set; } = "";
        public double Price { get; set; }

        public Book(string title, double price)
        {
            Title = title;
            Price = price;
        }
    }
}
```

And in `Program.cs`:

```csharp
List<Book> books =
[
    new Book("Clean Code", 2500),
    new Book("The Pragmatic Programmer", 3200),
    new Book("Head First C#", 950),
    new Book("LINQ in Action", 1100),
    new Book("C# 14 in Depth", 800)
];

var premiumBooks = books.Where(b => b.Price > 1000);

Console.WriteLine("Premium books (Rs. 1000+):");
foreach (Book book in premiumBooks)
{
    Console.WriteLine($"  {book.Title} — Rs. {book.Price}");
}
```

`Where(b => b.Price > 1000)` keeps only the books whose price satisfies the condition.

</details>

### Part C — Sorting (5 minutes)

Islington college is about to award 10 students AAA scholarship awards. Sort their **names alphabetically**.

> Create `Student.cs` first. The hint contains the class **and** the ten student names — the expected output assumes exactly this data.

<details>
<summary>Hint — Student.cs and the query</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class Student
    {
        public string Name { get; set; } = "";

        public Student(string name)
        {
            Name = name;
        }
    }
}
```

And in `Program.cs`:

```csharp
List<Student> students =
[
    new Student("Shyam"),
    new Student("Hari"),
    new Student("Ram"),
    new Student("Aashish"),
    new Student("Rasmita"),
    new Student("Nisha"),
    new Student("Manish"),
    new Student("Gita"),
    new Student("Bikash"),
    new Student("Chandra")
];

var sortedNames = students
    .Select(s => s.Name)
    .OrderBy(name => name);

Console.WriteLine($"AAA scholarship order: {string.Join(", ", sortedNames)}");
```

`OrderBy(name => name)` sorts ascending by the key you give it — use `s.Name` directly if you prefer to sort the objects: `students.OrderBy(s => s.Name)`.

</details>

### Check your work (Task 2)

```text
Squared: 1, 4, 9, 16, 25
Premium books (Rs. 1000+):
  Clean Code — Rs. 2500
  The Pragmatic Programmer — Rs. 3200
  LINQ in Action — Rs. 1100
AAA scholarship order: Aashish, Bikash, Chandra, Gita, Hari, Manish, Nisha, Ram, Rasmita, Shyam
```

- ☐ Squared list is `1, 4, 9, 16, 25` (produced with `Select`).
- ☐ Only books above Rs. 1000 appear (produced with `Where`).
- ☐ Ten names come out in alphabetical order (produced with `OrderBy`).
- ☐ `Book` and `Student` live in their own files.

---

## Task 3 — LINQ continued — 15 minutes

**Goal:** aggregation (`Count`/`Sum`/`Max`/`Min`/`Average`), quantifiers (`Any`/`All`) and element operators (`First`/`Last`/`FirstOrDefault`).

### Part A — Aggregation operators (5 minutes)

A supermarket collected daily sales from its cashiers. Using LINQ, calculate:

- Total number of cashiers and total sales of the day
- Highest, lowest and average sales

> Create `CashierSales.cs` first. The hint contains the class **and** the sample sales data — the expected output assumes exactly this data.

<details>
<summary>Hint — CashierSales.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class CashierSales
    {
        public string CashierName { get; set; } = "";
        public double SalesAmount { get; set; }

        public CashierSales(string cashierName, double salesAmount)
        {
            CashierName = cashierName;
            SalesAmount = salesAmount;
        }
    }
}
```

And in `Program.cs`:

```csharp
List<CashierSales> sales =
[
    new CashierSales("Anita", 12500),
    new CashierSales("Bikash", 9800),
    new CashierSales("Chandra", 15400),
    new CashierSales("Deepa", 7200),
    new CashierSales("Esan", 11100)
];

Console.WriteLine($"Cashiers: {sales.Count()}, Total sales: Rs. {sales.Sum(s => s.SalesAmount)}");
Console.WriteLine($"Highest: Rs. {sales.Max(s => s.SalesAmount)}, " +
                  $"Lowest: Rs. {sales.Min(s => s.SalesAmount)}, " +
                  $"Average: Rs. {sales.Average(s => s.SalesAmount):F2}");
```

Each aggregation takes a **key selector** lambda (`s => s.SalesAmount`) because the list holds objects, not raw numbers.

</details>

### Part B — Quantifier operators (5 minutes)

You are working in the Election Commission office. Check:

- Are there any applicants under 18?
- Are all applicants above 16?

> Create `Applicant.cs` first. The hint contains the class **and** the sample applicants — the expected output assumes exactly this data.

<details>
<summary>Hint — Applicant.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class Applicant
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public Applicant(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
```

And in `Program.cs`:

```csharp
List<Applicant> applicants =
[
    new Applicant("Abinash", 17),
    new Applicant("Binita", 22),
    new Applicant("Chetan", 15),
    new Applicant("Diksha", 19)
];

bool anyUnder18 = applicants.Any(a => a.Age < 18);
bool allAbove16 = applicants.All(a => a.Age > 16);

Console.WriteLine($"Any applicant under 18: {anyUnder18}");
Console.WriteLine($"Every applicant above 16: {allAbove16}");
```

`Any()` and `All()` both return a single `bool` — that is why they are called **quantifiers**.

</details>

### Part C — Element operators (5 minutes)

A music app stores song duration in seconds. Using LINQ, find:

- First song and last song
- First song with duration above 4 minutes (240 seconds)
- A safe result for the first song longer than 10 minutes (600 seconds — use `FirstOrDefault`)

> Create `Song.cs` first (with the `Describe()` helper). The hint contains the class **and** the sample songs — the expected output assumes exactly this data.

<details>
<summary>Hint — Song.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class Song
    {
        public string Title { get; set; } = "";
        public int DurationSeconds { get; set; }

        public Song(string title, int durationSeconds)
        {
            Title = title;
            DurationSeconds = durationSeconds;
        }

        public string Describe() => $"{Title} ({DurationSeconds / 60}m {DurationSeconds % 60}s)";
    }
}
```

And in `Program.cs`:

```csharp
List<Song> songs =
[
    new Song("Brown Munde", 182),
    new Song("Sajna", 245),
    new Song("Aaj Ki Raat", 300),
    new Song("Interstellar Theme", 420),
    new Song("Deep Focus", 750)
];

Console.WriteLine($"First song: {songs.First().Describe()}");
Console.WriteLine($"Last song: {songs.Last().Describe()}");
Console.WriteLine($"First song above 4 minutes: " +
                  $"{songs.FirstOrDefault(s => s.DurationSeconds > 240)?.Describe() ?? "none"}");
Console.WriteLine($"Safe pick above 10 minutes: " +
                  $"{songs.FirstOrDefault(s => s.DurationSeconds > 600)?.Describe() ?? "none"}");
```

`First()` **throws** on an empty result; `FirstOrDefault()` returns `null` instead — the `?.` and `??` operators then fall back to `"none"` if nothing matched.

</details>

### Check your work (Task 3)

```text
Cashiers: 5, Total sales: Rs. 56000
Highest: Rs. 15400, Lowest: Rs. 7200, Average: Rs. 11200.00
Any applicant under 18: True
Every applicant above 16: False
First song: Brown Munde (3m 2s)
Last song: Deep Focus (12m 30s)
First song above 4 minutes: Sajna (4m 5s)
Safe pick above 10 minutes: Deep Focus (12m 30s)
```

- ☐ `Count`, `Sum`, `Max`, `Min`, `Average` all produce single numbers.
- ☐ `Any` and `All` both produce a `bool`.
- ☐ `First`/`Last` pick ends of the list; `FirstOrDefault` handles "maybe nothing".
- ☐ Every class is in its own file.

---

## Task 4 — LINQ filtering (tour bookings) — 20 minutes

**Goal:** filter a list of tour bookings on two different conditions.

### Requirements (from the slides)

A travel company stores a list of tour bookings. Each booking contains:

| Field | Type |
| --- | --- |
| `CustomerName` | `string` |
| `Destination` | `string` |
| `Price` | `double` |
| `DurationInDay` | `int` |
| `IsInternational` | `bool` |

**Scenario:** the company wants to prepare a summary report for market analysis. Using LINQ, perform the following filters:

- Tours **above Rs. 10,000**
- Tour duration **more than 4 days**

### Step 1 — Create `TourBooking.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class TourBooking
    {
        // TODO 1: properties CustomerName, Destination, Price, DurationInDay, IsInternational
        // TODO 2: constructor taking all five values
    }
}
```

### Step 2 — Fill in the class

<details>
<summary>Hint — TourBooking.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public class TourBooking
    {
        public string CustomerName { get; set; } = "";
        public string Destination { get; set; } = "";
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }

        public TourBooking(string customerName, string destination, double price, int durationInDay, bool isInternational)
        {
            CustomerName = customerName;
            Destination = destination;
            Price = price;
            DurationInDay = durationInDay;
            IsInternational = isInternational;
        }
    }
}
```

</details>

### Step 3 — In `Program.cs`, build the data and filter it

```csharp
// ---- Task 4 ----
List<TourBooking> bookings =
[
    new TourBooking("Nisha", "Pokhara", 8500, 3, false),
    new TourBooking("Rajan", "Dubai", 45000, 6, true),
    new TourBooking("Sita", "Chitwan", 12500, 5, false),
    new TourBooking("Tek", "Bali", 78000, 9, true),
    new TourBooking("Manish", "Lumbini", 6000, 2, false),
    new TourBooking("Priya", "Bangkok", 35000, 4, true)
];

var expensiveTours = bookings.Where(b => b.Price > 10000);
var longTours = bookings.Where(b => b.DurationInDay > 4);
var premiumTours = bookings.Where(b => b.Price > 10000 && b.DurationInDay > 4);

Console.WriteLine($"Tours above Rs. 10,000: {string.Join(", ", expensiveTours.Select(b => b.Destination))}");
Console.WriteLine($"Tours longer than 4 days: {string.Join(", ", longTours.Select(b => b.Destination))}");
Console.WriteLine();
```

Two separate `Where` calls give two separate views of the data; `premiumTours` combines both conditions with `&&` — you will need it in Task 5.

### Step 4 — Check your work

```text
Tours above Rs. 10,000: Dubai, Chitwan, Bali, Bangkok
Tours longer than 4 days: Dubai, Chitwan, Bali
```

- ☐ Each booking has all five fields.
- ☐ Two filters run independently, plus one combined filter.
- ☐ `Lumbini` (Rs. 6000, 2 days) appears in neither list.

---

## Task 5 — LINQ report: project, sort, display — 20 minutes

**Goal:** project filtered bookings into anonymous types, sort by category then price, and display a clean report.

### Requirements (from the slides)

Transform (project) the **combined** filtered list `premiumTours` from Task 4 (price above Rs. 10,000 **and** more than 4 days) into a new list which will contain:

- `CustomerName`
- `Destination`
- `Category`: `"International"` or `"Domestic"` based on `IsInternational`
- `Price` (needed for the second sort and the display)

Then:

1. Sort the result based on **Category** (display **Domestic category first**, then International).
2. Then sort the list based on **price** as well.
3. Display each element of the list in a clean format.

### Step 1 — In `Program.cs`, project with `Select` and an anonymous type

```csharp
// ---- Task 5 ----
var report = premiumTours
    .Select(b => new
    {
        b.CustomerName,
        b.Destination,
        Category = b.IsInternational ? "International" : "Domestic",
        b.Price
    })
    .OrderBy(r => r.Category)      // Domestic before International (alphabetical)
    .ThenBy(r => r.Price);         // secondary sort: cheapest first
```

<details>
<summary>Why this works</summary>

- `new { ... }` creates an **anonymous type** — the compiler generates a class with exactly these properties, so no `ReportRow` class is needed.
- `Category = b.IsInternational ? "..." : "..."` computes a new property from an existing one (the ternary `? :` operator).
- `OrderBy(r => r.Category)` sorts `"Domestic"` before `"International"` because alphabetical order puts **D** before **I** — exactly what the slides ask for.
- `ThenBy(r => r.Price)` applies only **within** each category, so the price sort does not destroy the category sort.

</details>

### Step 2 — Display the report

```csharp
Console.WriteLine("--- Market analysis report ---");
foreach (var row in report)
{
    Console.WriteLine($"{row.CustomerName,-8} {row.Destination,-10} {row.Category,-14} Rs. {row.Price}");
}
Console.WriteLine();
```

The `,-8` / `,-10` / `,-14` format specifiers pad each field to a fixed width so the columns line up.

### Step 3 — Check your work

```text
--- Market analysis report ---
Sita     Chitwan    Domestic       Rs. 12500
Rajan    Dubai      International  Rs. 45000
Tek      Bali       International  Rs. 78000
```

- ☐ Only bookings from `premiumTours` (Task 4) appear — Pokhara, Lumbini and Bangkok are excluded.
- ☐ Domestic rows come before international rows.
- ☐ Within each category the cheaper tour comes first.
- ☐ No `class` keyword was needed for the report rows.

---

## Task 6 — Custom delegates — 20 minutes

**Goal:** declare your own delegate types, assign methods to them, and pass a discount strategy as a parameter — including a lambda.

### Part 1 — Delegate `Calculate` (10 minutes)

1. Create a delegate named **`Calculate`** that accepts two integers and returns an integer.
2. Write two methods: **`Add()`** and **`Subtract()`**.
3. In `Program.cs`, use the delegate to call both methods.

> Both parts of this task live in **one new file**: create `DelegateDemo.cs`.

<details>
<summary>Hint — DelegateDemo.cs (part 1)</summary>

```csharp
namespace DelegatesAndLINQ
{
    // 1. the delegate declaration — the contract
    public delegate int Calculate(int a, int b);

    public static class Calculator
    {
        public static int Add(int a, int b) => a + b;

        public static int Subtract(int a, int b) => a - b;
    }
}
```

And in `Program.cs`:

```csharp
// ---- Task 6, part 1 ----
Calculate calc = Calculator.Add;
Console.WriteLine($"Add(10, 5) = {calc(10, 5)}");

calc = Calculator.Subtract;                 // same variable, new behaviour
Console.WriteLine($"Subtract(10, 5) = {calc(10, 5)}");
```

`Calculate calc = Calculator.Add` stores a **reference** to the method (no parentheses — you are passing the method itself). `calc(10, 5)` invokes it. Reassigning `calc` switches the behaviour without changing any other code.

</details>

### Part 2 — Delegate `DiscountStrategy` (10 minutes)

1. Define a delegate named **`DiscountStrategy`** that takes a **price (`double`)** and returns the discounted price.
2. Create **three discount methods**:
   - `FestivalDiscount` → 20% off
   - `SeasonalDiscount` → 10% off
   - `NoDiscount` → returns price as it is
3. Create a method `CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)` that applies the strategy and returns the final price.
4. In `Program.cs`, call `CalculateFinalPrice` with **each discount method** in turn.
5. Then call it again with an original value and a **lambda that gives 30% off**.

> Add this to the **same** `DelegateDemo.cs` from Part 1, inside the existing namespace block.

<details>
<summary>Hint — DelegateDemo.cs (part 2)</summary>

```csharp
namespace DelegatesAndLINQ
{
    // the contract: price in, discounted price out
    public delegate double DiscountStrategy(double price);

    public static class Discount
    {
        public static double FestivalDiscount(double price) => price * 0.80;   // 20% off

        public static double SeasonalDiscount(double price) => price * 0.90;   // 10% off

        public static double NoDiscount(double price) => price;                // as it is
    }

    public static class Pricing
    {
        // the strategy arrives AS A PARAMETER — the method itself never changes
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }
}
```

And in `Program.cs`:

```csharp
// ---- Task 6, part 2 ----
double originalPrice = 5000;
Console.WriteLine($"Original price: Rs. {originalPrice}");
Console.WriteLine($"Festival (20% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.FestivalDiscount)}");
Console.WriteLine($"Seasonal (10% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.SeasonalDiscount)}");
Console.WriteLine($"No discount: Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.NoDiscount)}");
Console.WriteLine($"Lambda (30% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, p => p * 0.70)}");
Console.WriteLine();
```

The last line passes a **lambda** instead of a named method: `p => p * 0.70` *is* a `DiscountStrategy` — same signature, written inline, no extra method needed.

</details>

### Check your work (Task 6)

```text
Add(10, 5) = 15
Subtract(10, 5) = 5
Original price: Rs. 5000
Festival (20% off): Rs. 4000
Seasonal (10% off): Rs. 4500
No discount: Rs. 5000
Lambda (30% off): Rs. 3500
```

- ☐ `Calculate` is declared with `delegate int Calculate(int a, int b)`.
- ☐ The same `calc` variable calls `Add` and then `Subtract`.
- ☐ `CalculateFinalPrice` takes a `DiscountStrategy` parameter, not a hardcoded discount.
- ☐ The 30% discount comes from a **lambda**, not a named method.
- ☐ Assigning a method with the wrong signature (e.g. `Discount.FestivalDiscount` to `Calculate`) fails to compile — try it.

---

## Task 7 — Built-in `Func` delegate — 10 minutes

**Goal:** use the built-in `Func<int, bool>` instead of declaring your own delegate.

### Requirements (from the slides)

Create a method:

```csharp
void ProcessNumbers(int[] numbers, Func<int, bool> condition)
```

Use it to print:

- Only even numbers
- Only numbers greater than 10

(Pass a `Func` delegate for the condition.)

### Step 1 — Create `NumberProcessor.cs`

```csharp
namespace DelegatesAndLINQ
{
    public static class NumberProcessor
    {
        // TODO: ProcessNumbers(int[] numbers, Func<int, bool> condition)
        //       loop the array, print each number where condition(number) is true
    }
}
```

<details>
<summary>Hint — NumberProcessor.cs</summary>

```csharp
namespace DelegatesAndLINQ
{
    public static class NumberProcessor
    {
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}
```

No `delegate` keyword was needed — `Func<int, bool>` is already declared for you: takes an `int`, returns a `bool`. That is exactly the shape of a filter.

</details>

### Step 2 — In `Program.cs`, call it twice with different conditions

```csharp
// ---- Task 7 ----
int[] sampleNumbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16];

Console.WriteLine("Even numbers:");
NumberProcessor.ProcessNumbers(sampleNumbers, n => n % 2 == 0);

Console.WriteLine("Numbers greater than 10:");
NumberProcessor.ProcessNumbers(sampleNumbers, n => n > 10);
```

One method, two behaviours — both supplied as lambdas at the call site.

### Step 3 — Check your work

```text
Even numbers:
2
4
6
8
10
12
14
16
Numbers greater than 10:
11
12
13
14
15
16
```

- ☐ `ProcessNumbers` takes a `Func<int, bool>` — you did **not** declare a new delegate type.
- ☐ The same method prints evens and then numbers > 10.
- ☐ Each condition is a one-line lambda.

---

## Full solution

The files below are the completed version in `DelegatesAndLINQ/`. Compare them with your own work after you have attempted each task.

### `DelegatesAndLINQ.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>DelegatesAndLINQ</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

### `Rectangle.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class Rectangle
    {
        private double length;
        private double breadth;

        public double Length
        {
            get => length;
            set => length = value;
        }

        public double Breadth
        {
            get => breadth;
            set => breadth = value;
        }

        public double GetArea() => length * breadth;

        public double GetPerimeter() => 2 * (length + breadth);

        public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
    }
}
```

### `Book.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class Book
    {
        public string Title { get; set; } = "";
        public double Price { get; set; }

        public Book(string title, double price)
        {
            Title = title;
            Price = price;
        }
    }
}
```

### `Student.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class Student
    {
        public string Name { get; set; } = "";

        public Student(string name)
        {
            Name = name;
        }
    }
}
```

### `CashierSales.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class CashierSales
    {
        public string CashierName { get; set; } = "";
        public double SalesAmount { get; set; }

        public CashierSales(string cashierName, double salesAmount)
        {
            CashierName = cashierName;
            SalesAmount = salesAmount;
        }
    }
}
```

### `Applicant.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class Applicant
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public Applicant(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
```

### `Song.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class Song
    {
        public string Title { get; set; } = "";
        public int DurationSeconds { get; set; }

        public Song(string title, int durationSeconds)
        {
            Title = title;
            DurationSeconds = durationSeconds;
        }

        public string Describe() => $"{Title} ({DurationSeconds / 60}m {DurationSeconds % 60}s)";
    }
}
```

### `TourBooking.cs`

```csharp
namespace DelegatesAndLINQ
{
    public class TourBooking
    {
        public string CustomerName { get; set; } = "";
        public string Destination { get; set; } = "";
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }

        public TourBooking(string customerName, string destination, double price, int durationInDay, bool isInternational)
        {
            CustomerName = customerName;
            Destination = destination;
            Price = price;
            DurationInDay = durationInDay;
            IsInternational = isInternational;
        }
    }
}
```

### `DelegateDemo.cs`

```csharp
namespace DelegatesAndLINQ
{
    // ---- Task 6, part 1: custom delegate Calculate ----
    // 1. the delegate declaration — the contract
    public delegate int Calculate(int a, int b);

    public static class Calculator
    {
        public static int Add(int a, int b) => a + b;

        public static int Subtract(int a, int b) => a - b;
    }

    // ---- Task 6, part 2: DiscountStrategy ----
    // the contract: price in, discounted price out
    public delegate double DiscountStrategy(double price);

    public static class Discount
    {
        public static double FestivalDiscount(double price) => price * 0.80;   // 20% off

        public static double SeasonalDiscount(double price) => price * 0.90;   // 10% off

        public static double NoDiscount(double price) => price;                // as it is
    }

    public static class Pricing
    {
        // the strategy arrives AS A PARAMETER — the method itself never changes
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }
}
```

### `NumberProcessor.cs`

```csharp
namespace DelegatesAndLINQ
{
    public static class NumberProcessor
    {
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}
```

### `Program.cs`

```csharp
namespace DelegatesAndLINQ
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: Expression-bodied members (Rectangle) ----
            Rectangle rectangle = new Rectangle();
            rectangle.Length = 10;
            rectangle.Breadth = 5;

            Console.WriteLine(rectangle.ShowDetails());
            Console.WriteLine($"Area: {rectangle.GetArea()}");
            Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");
            Console.WriteLine();

            // ---- Task 2: LINQ basics ----
            List<int> numbers = [1, 2, 3, 4, 5];
            var squaredNumbers = numbers.Select(n => n * n);
            Console.WriteLine($"Squared: {string.Join(", ", squaredNumbers)}");

            List<Book> books =
            [
                new Book("Clean Code", 2500),
                new Book("The Pragmatic Programmer", 3200),
                new Book("Head First C#", 950),
                new Book("LINQ in Action", 1100),
                new Book("C# 14 in Depth", 800)
            ];

            var premiumBooks = books.Where(b => b.Price > 1000);
            Console.WriteLine("Premium books (Rs. 1000+):");
            foreach (Book book in premiumBooks)
            {
                Console.WriteLine($"  {book.Title} — Rs. {book.Price}");
            }

            List<Student> students =
            [
                new Student("Shyam"),
                new Student("Hari"),
                new Student("Ram"),
                new Student("Aashish"),
                new Student("Rasmita"),
                new Student("Nisha"),
                new Student("Manish"),
                new Student("Gita"),
                new Student("Bikash"),
                new Student("Chandra")
            ];

            var sortedNames = students
                .Select(s => s.Name)
                .OrderBy(name => name);

            Console.WriteLine($"AAA scholarship order: {string.Join(", ", sortedNames)}");
            Console.WriteLine();

            // ---- Task 3: Aggregation, quantifiers, element operators ----
            List<CashierSales> sales =
            [
                new CashierSales("Anita", 12500),
                new CashierSales("Bikash", 9800),
                new CashierSales("Chandra", 15400),
                new CashierSales("Deepa", 7200),
                new CashierSales("Esan", 11100)
            ];

            Console.WriteLine($"Cashiers: {sales.Count()}, Total sales: Rs. {sales.Sum(s => s.SalesAmount)}");
            Console.WriteLine($"Highest: Rs. {sales.Max(s => s.SalesAmount)}, " +
                              $"Lowest: Rs. {sales.Min(s => s.SalesAmount)}, " +
                              $"Average: Rs. {sales.Average(s => s.SalesAmount):F2}");

            List<Applicant> applicants =
            [
                new Applicant("Abinash", 17),
                new Applicant("Binita", 22),
                new Applicant("Chetan", 15),
                new Applicant("Diksha", 19)
            ];

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);
            Console.WriteLine($"Any applicant under 18: {anyUnder18}");
            Console.WriteLine($"Every applicant above 16: {allAbove16}");

            List<Song> songs =
            [
                new Song("Brown Munde", 182),
                new Song("Sajna", 245),
                new Song("Aaj Ki Raat", 300),
                new Song("Interstellar Theme", 420),
                new Song("Deep Focus", 750)
            ];

            Console.WriteLine($"First song: {songs.First().Describe()}");
            Console.WriteLine($"Last song: {songs.Last().Describe()}");
            Console.WriteLine($"First song above 4 minutes: " +
                              $"{songs.FirstOrDefault(s => s.DurationSeconds > 240)?.Describe() ?? "none"}");
            Console.WriteLine($"Safe pick above 10 minutes: " +
                              $"{songs.FirstOrDefault(s => s.DurationSeconds > 600)?.Describe() ?? "none"}");
            Console.WriteLine();

            // ---- Task 4: LINQ filtering (tour bookings) ----
            List<TourBooking> bookings =
            [
                new TourBooking("Nisha", "Pokhara", 8500, 3, false),
                new TourBooking("Rajan", "Dubai", 45000, 6, true),
                new TourBooking("Sita", "Chitwan", 12500, 5, false),
                new TourBooking("Tek", "Bali", 78000, 9, true),
                new TourBooking("Manish", "Lumbini", 6000, 2, false),
                new TourBooking("Priya", "Bangkok", 35000, 4, true)
            ];

            var expensiveTours = bookings.Where(b => b.Price > 10000);
            var longTours = bookings.Where(b => b.DurationInDay > 4);
            var premiumTours = bookings.Where(b => b.Price > 10000 && b.DurationInDay > 4);

            Console.WriteLine($"Tours above Rs. 10,000: {string.Join(", ", expensiveTours.Select(b => b.Destination))}");
            Console.WriteLine($"Tours longer than 4 days: {string.Join(", ", longTours.Select(b => b.Destination))}");
            Console.WriteLine();

            // ---- Task 5: Project, sort and display the summary report ----
            var report = premiumTours
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .OrderBy(r => r.Category)          // Domestic before International
                .ThenBy(r => r.Price);

            Console.WriteLine("--- Market analysis report ---");
            foreach (var row in report)
            {
                Console.WriteLine($"{row.CustomerName,-8} {row.Destination,-10} {row.Category,-14} Rs. {row.Price}");
            }
            Console.WriteLine();

            // ---- Task 6: Custom delegates ----
            Calculate calc = Calculator.Add;
            Console.WriteLine($"Add(10, 5) = {calc(10, 5)}");

            calc = Calculator.Subtract;
            Console.WriteLine($"Subtract(10, 5) = {calc(10, 5)}");

            double originalPrice = 5000;
            Console.WriteLine($"Original price: Rs. {originalPrice}");
            Console.WriteLine($"Festival (20% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.FestivalDiscount)}");
            Console.WriteLine($"Seasonal (10% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.SeasonalDiscount)}");
            Console.WriteLine($"No discount: Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.NoDiscount)}");
            Console.WriteLine($"Lambda (30% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, p => p * 0.70)}");
            Console.WriteLine();

            // ---- Task 7: Built-in Func delegate ----
            int[] sampleNumbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16];

            Console.WriteLine("Even numbers:");
            NumberProcessor.ProcessNumbers(sampleNumbers, n => n % 2 == 0);

            Console.WriteLine("Numbers greater than 10:");
            NumberProcessor.ProcessNumbers(sampleNumbers, n => n > 10);
        }
    }
}
```

### Expected full output

```text
Length: 10, Breadth: 5
Area: 50
Perimeter: 30

Squared: 1, 4, 9, 16, 25
Premium books (Rs. 1000+):
  Clean Code — Rs. 2500
  The Pragmatic Programmer — Rs. 3200
  LINQ in Action — Rs. 1100
AAA scholarship order: Aashish, Bikash, Chandra, Gita, Hari, Manish, Nisha, Ram, Rasmita, Shyam

Cashiers: 5, Total sales: Rs. 56000
Highest: Rs. 15400, Lowest: Rs. 7200, Average: Rs. 11200.00
Any applicant under 18: True
Every applicant above 16: False
First song: Brown Munde (3m 2s)
Last song: Deep Focus (12m 30s)
First song above 4 minutes: Sajna (4m 5s)
Safe pick above 10 minutes: Deep Focus (12m 30s)

Tours above Rs. 10,000: Dubai, Chitwan, Bali, Bangkok
Tours longer than 4 days: Dubai, Chitwan, Bali

--- Market analysis report ---
Sita     Chitwan    Domestic       Rs. 12500
Rajan    Dubai      International  Rs. 45000
Tek      Bali       International  Rs. 78000

Add(10, 5) = 15
Subtract(10, 5) = 5
Original price: Rs. 5000
Festival (20% off): Rs. 4000
Seasonal (10% off): Rs. 4500
No discount: Rs. 5000
Lambda (30% off): Rs. 3500

Even numbers:
2
4
6
8
10
12
14
16
Numbers greater than 10:
11
12
13
14
15
16
```
