# Workshop 4 — Class, Object, Method, Constructor

**Module:** CS6004NI Application Development
**Duration:** 90 minutes of student tasks (20-minute teacher debrief + 10-minute review = 120-minute session)

In this workshop you will build **one console project** with several classes. Complete all seven tasks **individually**, in the order given. Tasks 1–6 add code to the same project; Task 7 is a short written research answer.

> The concepts are explained in [Week 4 Lecture Notes.md](Week%204%20Lecture%20Notes.md). The finished project is at `ClassObjectMethods/`, and the full solution is reproduced at the end of this document for checking.

---

## Task overview

| Task | Topic | Time |
| --- | --- | --- |
| 1 | Class, Object & Fields — instance and `static` fields | 10 min |
| 2 | Methods & Return Types — `void`, `int`, optional parameter | 15 min |
| 3 | Parameter Types — `ref`, `out`, `params` | 15 min |
| 4 | Constructors — default and parameterized | 10 min |
| 5 | Enums and Records — `enum`, `with` expression, deconstruction | 15 min |
| 6 | Debugging — breakpoints, F5/F10, integer division bug | 15 min |
| 7 | Research activity — constructors or an OOP principle | 10 min |

---

## Before you start

1. Open a terminal in the `Week 4` folder (`/Users/rocco/Documents/C#/Week 4` on this machine).
2. Run exactly this command:

   ```bash
   dotnet new console -n ClassObjectMethods --framework net10.0
   ```

3. Open `ClassObjectMethods/Program.cs`. Replace the template line, `Console.WriteLine("Hello, World!");`, with the structure below:

   ```csharp
   namespace ClassObjectMethods
   {
       class Program
       {
           static void Main()
           {
               // Add Task 1 to Task 6 here, in this order.
           }
       }
   }
   ```

4. Keep the namespace exactly as shown. Add each new class as a **separate file** in the project folder: `Student.cs`, `Calculator.cs`, `ParameterDemo.cs`, `Player.cs`, `DayType.cs` and `Book.cs`.
5. Build after each task with `dotnet build` from the `ClassObjectMethods` folder, or run everything at the end with:

   ```bash
   dotnet run --project ClassObjectMethods/ClassObjectMethods.csproj
   ```

---

## Task 1 — Class, Object & Fields

**Goal:** declare a class with three instance fields and one static field, then create two objects with different values.

### Step 1 — Write the class

Create `Student.cs`:

```csharp
namespace ClassObjectMethods
{
    public class Student
    {
        // TODO 1: three instance fields for student details
        // TODO 2: one static field shared by all students
    }
}
```

Choose any three details you like — for example `Name`, `Age` and `Course`. The static field could count students or store a college name.

### Step 2 — Fill in the class

<details>
<summary>Hint — Student.cs</summary>

```csharp
namespace ClassObjectMethods
{
    public class Student
    {
        public string Name = "";
        public int Age;
        public string Course = "";

        public static int StudentCount;
    }
}
```

The `= ""` initializers keep non-nullable strings valid under the project's nullable setting.

</details>

### Step 3 — Use the class in `Program.cs`

```csharp
// ---- Task 1 ----
Student student1 = new Student();
student1.Name = "Amina";
student1.Age = 20;
student1.Course = "Computing";

Student student2 = new Student();       // try new() here as well
student2.Name = "Ravi";
student2.Age = 21;
student2.Course = "Business";

Student.StudentCount = 2;               // accessed through the class, not an object

Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
Console.WriteLine();
```

### Step 4 — Check your work

Expected output for Task 1:

```text
Student 1: Amina, 20, Computing
Student 2: Ravi, 21, Business
Static field Student.StudentCount: 2
```

- ☐ Three instance fields are declared inside `Student`, outside any method.
- ☐ One field uses the `static` keyword.
- ☐ Two objects were created with `new` and given different values.
- ☐ The static field was printed through the class name.

---

## Task 2 — Methods & Return Types

**Goal:** write a `void` method, an `int` method and a method with an optional parameter, then call all three.

### Step 1 — Write the class

Create `Calculator.cs`:

```csharp
namespace ClassObjectMethods
{
    public class Calculator
    {
        // TODO 1: void PrintWelcome() printing "Welcome to the Calculator"
        // TODO 2: int Add(int num1, int num2) returning the sum
        // TODO 3: int Multiply(int num1, int num2 = 1) returning the product
    }
}
```

### Step 2 — Fill in the methods

<details>
<summary>Hint — Calculator.cs</summary>

```csharp
public void PrintWelcome()
{
    Console.WriteLine("Welcome to the Calculator");
}

public int Add(int num1, int num2)
{
    return num1 + num2;
}

public int Multiply(int num1, int num2 = 1)
{
    return num1 * num2;
}
```

`num2 = 1` is an optional parameter: it must come after the required parameter.

</details>

### Step 3 — Call the methods

Add this block to `Main`, below Task 1:

```csharp
// ---- Task 2 ----
Calculator calc = new Calculator();
calc.PrintWelcome();

int sum = calc.Add(7, 3);
Console.WriteLine($"Add(7, 3): {sum}");
Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");   // uses default num2 = 1
Console.WriteLine();
```

### Step 4 — Check your work

```text
Welcome to the Calculator
Add(7, 3): 10
Multiply(6, 4): 24
Multiply(6): 6
```

- ☐ `PrintWelcome()` has return type `void` and no `return` statement.
- ☐ `Add` returns an `int` that matches its declared return type.
- ☐ `Multiply(6)` works without a second argument.
- ☐ An object was created before the methods were called.

---

## Task 3 — Parameter Types

**Goal:** change a caller's variable with `ref`, return a name through `out`, and sum any number of inputs with `params`.

### Step 1 — Write the class

Create `ParameterDemo.cs`:

```csharp
namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // TODO 1: void Increase(ref int number) — add 10 to number
        // TODO 2: void GetFullName(out string fullname) — assign your full name
        // TODO 3: int SumAll(params int[] numbers) — return the total
    }
}
```

### Step 2 — Fill in the methods

<details>
<summary>Hint — ParameterDemo.cs</summary>

```csharp
public void Increase(ref int number)
{
    number = number + 10;               // evaluates number + 10 and stores it back in the caller's variable
}

public void GetFullName(out string fullname)
{
    fullname = "Alex Morgan";           // the method must assign this
}

public int SumAll(params int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum = sum + number;             // evaluates sum + number and stores the result back in sum
    }
    return sum;
}
```

`ref` needs an initialized variable at the call site; `out` does not. `params` must be the last parameter.

</details>

### Step 3 — Call the methods correctly

```csharp
// ---- Task 3 ----
ParameterDemo demo = new ParameterDemo();

int score = 5;
demo.Increase(ref score);               // ref keyword required at the call
Console.WriteLine($"Score after Increase(ref): {score}");

demo.GetFullName(out string fullName);  // out keyword required at the call
Console.WriteLine($"Full name from out: {fullName}");

Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
Console.WriteLine();
```

### Step 4 — Check your work

```text
Score after Increase(ref): 15
Full name from out: Alex Morgan
SumAll(1, 2, 3, 4, 5): 15
```

- ☐ `ref` appears in both the signature and the call.
- ☐ `out` appears in both the signature and the call, and is assigned inside the method.
- ☐ `SumAll` accepts five separate arguments without building an array first.
- ☐ Try `demo.SumAll()` as well — it should return `0`.

---

## Task 4 — Constructors

**Goal:** create a class with a default constructor and a parameterized constructor, then create one object with each.

### Step 1 — Write the class

Create `Player.cs`:

```csharp
namespace ClassObjectMethods
{
    public class Player
    {
        // TODO 1: instance fields playerName, level, health
        // TODO 2: default constructor that only prints "Default constructor has been called"
        // TODO 3: parameterized constructor setting all three fields
    }
}
```

### Step 2 — Fill in the constructors

<details>
<summary>Hint — Player.cs</summary>

```csharp
public class Player
{
    public string PlayerName = "Unknown";
    public int Level = 1;
    public int Health = 100;

    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }

    public Player(string playerName, int level, int health)
    {
        PlayerName = playerName;
        Level = level;
        Health = health;
    }
}
```

Field initializers give the default-constructed object safe values, while the constructor body only prints the required message. Once you add the parameterized constructor, the compiler no longer supplies an implicit default one — this is why `Player()` is written explicitly.

</details>

### Step 3 — Create both objects

```csharp
// ---- Task 4 ----
Player defaultPlayer = new Player();
Player configuredPlayer = new Player("Amina", 3, 100);

Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
Console.WriteLine();
```

### Step 4 — Check your work

```text
Default constructor has been called
Default player: Unknown, level 1, health 100
Configured player: Amina, level 3, health 100
```

- ☐ Both constructors have the class name and no return type.
- ☐ The default constructor is still available after adding a parameterized one.
- ☐ All three fields are set by the parameterized constructor.

---

## Task 5 — Enums and Records

**Goal:** classify a day with an `enum`, create a `record`, copy it with `with`, and deconstruct it.

### Step 1 — Create the enum and record

`DayType.cs`:

```csharp
namespace ClassObjectMethods
{
    public enum DayType
    {
        Weekday,
        Weekend
    }
}
```

`Book.cs`:

```csharp
namespace ClassObjectMethods
{
    public record Book(string Title, string Author, double Price);
}
```

### Step 2 — Use them in `Program.cs`

```csharp
// ---- Task 5 ----
Console.Write("Enter a day (e.g. Sunday): ");
string? dayInput = Console.ReadLine();
string day = dayInput?.Trim() ?? "";

DayType dayType =
    day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
    day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
        ? DayType.Weekend
        : DayType.Weekday;

Console.WriteLine($"It is: {dayType}");

Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
Book secondBook = firstBook with
{
    Title = "The Lord of the Rings",
    Price = 19.99
};

Console.WriteLine($"First book: {firstBook}");
Console.WriteLine($"Second book: {secondBook}");

(string title, string author, double price) = secondBook;
Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
Console.WriteLine();
```

### Step 3 — Check your work

Run with `Friday`, then with `Sunday`:

```text
Enter a day (e.g. Sunday): Friday
It is: Weekend
First book: Book { Title = The Hobbit, Author = J.R.R. Tolkien, Price = 10.99 }
Second book: Book { Title = The Lord of the Rings, Author = J.R.R. Tolkien, Price = 19.99 }
Deconstructed: The Lord of the Rings | J.R.R. Tolkien | 19.99
```

- ☐ Friday and Saturday produce `Weekend`; every other input produces `Weekday`.
- ☐ The `with` expression changes only the title and price; the author is copied.
- ☐ `firstBook` still shows the original values after the copy.
- ☐ The second book is split into three variables with deconstruction.

---

## Task 6 — Debugging

**Goal:** reproduce the lecture's integer-division bug, inspect it with breakpoints, and correct it.

### Step 1 — Write the program

Add this block to `Main`. Keep the deliberately wrong line — you will inspect it in the debugger.

```csharp
// ---- Task 6 ----
int marks = ReadNumber("Enter marks: ");
int total = ReadNumber("Enter total: ");

if (total == 0)
{
    Console.WriteLine("Total must be greater than zero.");
}
else
{
    double buggyPercentage = marks / total * 100;          // BUG: integer division first
    double correctPercentage = (double)marks / total * 100;

    Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
    Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
    Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
}
Console.WriteLine();
Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

static int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}
```

`ReadNumber` is a **local function**: it is declared inside `Main` and cannot be called from outside it. `TryParse` returns `false` for invalid input instead of throwing an exception.

### Step 2 — Debug it

1. Put a breakpoint on the line containing `double buggyPercentage = ...`.
2. Press **F5** and enter `85` for marks and `100` for total.
3. When execution stops, look at `marks` and `total` in the **Locals** or **Watch** window.
4. Press **F10** once to execute the line, then inspect `buggyPercentage`: it is `0`, not `85`.
5. Step to the next line and inspect `correctPercentage`: it is `85`.
6. Optionally add a second breakpoint after the calculation and use the **Immediate** window to evaluate `marks / total` and `(double)marks / total` directly.

### Step 3 — Explain the result

`marks / total` divides two `int` values, so the fractional part is discarded before the multiplication by `100`: `85 / 100` → `0`, then `0 * 100` → `0`. Casting one operand to `double` **before** the division keeps the fraction.

### Step 4 — Check your work

```text
Enter marks: 85
Enter total: 100
Buggy percentage (integer division): 0
Correct percentage: 85.00%
Breakpoints: before and after the calculation; press F10 to step.
```

- ☐ Two breakpoints were set: one before and one after the calculation.
- ☐ F5 started debugging and F10 stepped through the lines.
- ☐ You can explain why the original output was `0`.
- ☐ The corrected expression casts before dividing.

---

## Task 7 — Research activity

Choose **one** of the two prompts below and write a short answer (a paragraph or two, with examples and sources).

### Option A — How constructors help software development

Explain how constructors contribute to:

- **Object initialization:** setting every field to a valid starting state before the object is used.
- **Code reliability:** making it impossible (or at least difficult) to create an incomplete object; reducing default-value bugs.
- **Maintainability:** centralizing setup in one place, so a change to initialization happens once rather than at every creation site.

Give **at least three real-world use cases** where a constructor is essential, for example:

1. A `BankAccount` requiring an owner and an opening balance, rejecting negative values.
2. An `HttpRequest` requiring a URL and method, with optional headers set to sensible defaults.
3. A `GameCharacter` requiring a name, level and health so it can never appear with zero health.
4. A database `Connection` requiring a validated connection string before any query can run.

### Option B — One OOP principle

Pick **Encapsulation, Inheritance, Abstraction or Polymorphism**. Explain the principle, explain how **classes and objects** relate to it, and give **at least two examples** of how you would use it in a program.

### Resources to cite

List the resources you used, for example:

- [Classes and objects (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/objects)
- [Constructors (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- [Object-oriented programming (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/)
- [Week 4 Lecture Notes](Week%204%20Lecture%20Notes.md)

---

## Full solution

The files below are the completed version in `ClassObjectMethods/`. Compare them with your own work after you have attempted each task.

### `ClassObjectMethods.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>ClassObjectMethods</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

### `Student.cs`

```csharp
namespace ClassObjectMethods
{
    public class Student
    {
        public string Name = "";
        public int Age;
        public string Course = "";

        public static int StudentCount;
    }
}
```

### `Calculator.cs`

```csharp
namespace ClassObjectMethods
{
    public class Calculator
    {
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
```

### `ParameterDemo.cs`

```csharp
namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        public void GetFullName(out string fullname)
        {
            fullname = "Alex Morgan";
        }

        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
            {
                sum = sum + number;
            }
            return sum;
        }
    }
}
```

### `Player.cs`

```csharp
namespace ClassObjectMethods
{
    public class Player
    {
        public string PlayerName = "Unknown";
        public int Level = 1;
        public int Health = 100;

        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        public Player(string playerName, int level, int health)
        {
            PlayerName = playerName;
            Level = level;
            Health = health;
        }
    }
}
```

### `DayType.cs`

```csharp
namespace ClassObjectMethods
{
    public enum DayType
    {
        Weekday,
        Weekend
    }
}
```

### `Book.cs`

```csharp
namespace ClassObjectMethods
{
    public record Book(string Title, string Author, double Price);
}
```

### `Program.cs`

```csharp
namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: Class, Object & Fields ----
            Student student1 = new Student();
            student1.Name = "Amina";
            student1.Age = 20;
            student1.Course = "Computing";

            Student student2 = new Student();
            student2.Name = "Ravi";
            student2.Age = 21;
            student2.Course = "Business";

            Student.StudentCount = 2;
            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");

            Console.WriteLine();

            // ---- Task 2: Methods & Return Types ----
            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(7, 3);
            Console.WriteLine($"Add(7, 3): {sum}");
            Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
            Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");

            Console.WriteLine();

            // ---- Task 3: Parameter Types ----
            ParameterDemo demo = new ParameterDemo();

            int score = 5;
            demo.Increase(ref score);
            Console.WriteLine($"Score after Increase(ref): {score}");

            demo.GetFullName(out string fullName);
            Console.WriteLine($"Full name from out: {fullName}");

            Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");

            Console.WriteLine();

            // ---- Task 4: Constructors ----
            Player defaultPlayer = new Player();
            Player configuredPlayer = new Player("Amina", 3, 100);
            Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
            Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");

            Console.WriteLine();

            // ---- Task 5: Enums and Records ----
            Console.Write("Enter a day (e.g. Sunday): ");
            string? dayInput = Console.ReadLine();
            string day = dayInput?.Trim() ?? "";

            DayType dayType =
                day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
                    ? DayType.Weekend
                    : DayType.Weekday;

            Console.WriteLine($"It is: {dayType}");

            Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            Book secondBook = firstBook with
            {
                Title = "The Lord of the Rings",
                Price = 19.99
            };

            Console.WriteLine($"First book: {firstBook}");
            Console.WriteLine($"Second book: {secondBook}");

            (string title, string author, double price) = secondBook;
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");

            Console.WriteLine();

            // ---- Task 6: Debugging ----
            int marks = ReadNumber("Enter marks: ");
            int total = ReadNumber("Enter total: ");

            if (total == 0)
            {
                Console.WriteLine("Total must be greater than zero.");
            }
            else
            {
                double buggyPercentage = marks / total * 100;          // BUG: integer division first
                double correctPercentage = (double)marks / total * 100;

                Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
                Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
                Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
            }

            Console.WriteLine();
            Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

            static int ReadNumber(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out int value) && value >= 0)
                    {
                        return value;
                    }
                    Console.WriteLine("Please enter a valid whole number.");
                }
            }
        }
    }
}
```
