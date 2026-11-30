# Week 4 — Classes, Constructors, Methods and Debugging

**Module:** CS6004NI Application Development
**Week 4 of:** C# 14 on .NET 10

> **Toolchain note:** these notes assume the .NET 10 SDK and VS Code setup from [CSharp-DotNet-Setup.md](../Week%201/CSharp-DotNet-Setup.md). If you are translating from Java, keep [CSharp-Java-Syntax-Cheatsheet.md](../Week%201/CSharp-Java-Syntax-Cheatsheet.md) open beside this file. The worked project for this week is `ClassObjectMethods/`, and the tasks are in [Week 4 Workshop - Class Object Method Constructor.md](Week%204%20Workshop%20-%20Class%20Object%20Method%20Constructor.md).

---

## Previously

Last week we covered [Week 3 — Operators, Control Flow and Exception Handling](../Week%203/Week%203%20Lecture%20Notes.md): operators, `if` / `switch`, loops and `try` / `catch`. You wrote programs that made decisions and repeated work.

One thing to carry forward: a variable is a named box with a type. This week you stop scattering related boxes across `Main` and start bundling them into your own types. A class is a new box that can hold several values **and** the code that works with them.

---

## Overview of this week

- **Classes and members:** fields, properties, methods; the difference between a blueprint and an object.
- **Fields:** instance, `static`, `const` and `readonly`.
- **Methods:** return types, `void`, parameters and arguments, calling instance and static methods.
- **Parameter kinds:** value (default), `ref`, `out`, `params`, optional and named parameters.
- **Local and recursive functions:** methods nested in methods, and methods that call themselves.
- **Constructors:** default, parameterized and C# 12 primary constructors.
- **`enum` and `record`:** named constants and immutable data models.
- **Debugging basics:** breakpoints, stepping (F5 / F10), Watch and Immediate windows.
- **Workshop:** seven tasks in one console project, ending with an integer-division bug you reproduce in the debugger.

---

## 1. Classes and objects

### 1.1 What a class is

> **Analogy:** a class is a blueprint for a house. The blueprint is not a house; it describes what every house built from it will contain. Each house built from the same blueprint is a separate, real object.

```csharp
// 1. Define the class
public class House
{
    // 2. Members go here: fields, properties, methods
}
```

A class groups **data** (fields) and **behaviour** (methods) into one unit.

| Point from the lecture | Meaning |
| --- | --- |
| `class` keyword | Required to declare a class |
| PascalCase name | `Student`, `CustomerAccount` — not `student` |
| One file, many classes | A single `.cs` file can contain more than one class |
| Access specifier | `public`, `private`, `internal`, `protected` control visibility |

> **Terminology:** an *access specifier* is one kind of *modifier*. `public`, `private`, `protected` and `internal` control visibility; `static`, `readonly`, `abstract`, `virtual`, `override` and `sealed` are other modifiers. That is why the field syntax below says `<Access Specifier>` while the method syntax in §3 says `<Modifiers>` — the method placeholder is broader because methods often combine visibility with `static`, `abstract`, etc.

### 1.2 Why we need a class

Without a class, storing three students means separate variables for every value:

```csharp
string name1 = "Amina"; int age1 = 20; string course1 = "Computing";
string name2 = "Ravi";  int age2 = 21; string course2 = "Business";
string name3 = "Mei";   int age3 = 19; string course3 = "Engineering";
```

This becomes messy and error-prone:

- The data for one student is scattered across three unrelated variables.
- Passing a student to a method means passing three separate arguments.
- Adding a fourth student means inventing three more names.

A class bundles the related data into a single, cohesive unit — the way a book object holds its title, author and price together.

Classes also hold **behaviour**. If we need to know whether a student has paid their fee, the class can contain a method that answers that question, instead of leaving each caller to write its own check.

### 1.3 What an object is

> An object is the instance created from a class. It is the actual thing that exists in memory. You write **one** class, but you can create **many** unique objects from it.

The `new` keyword creates an object:

```csharp
// Syntax: <ClassName> <variableName> = new <ClassName>();
Student student1 = new Student();

// From C# 9, the target-typed form is allowed:
Student student2 = new();
```

| Concept | Role |
| --- | --- |
| Class | The template: what data and behaviour every object will have |
| Object / instance | One concrete thing created from that template |
| `new` | Allocates the object and runs its constructor |
| Reference variable | `student1` holds a reference to the object, not the object itself |

The relationship is simple: **the object stores the data; the class says what the object can store**. You need a class before you can create an object of that class.

### 1.4 A first complete class

```csharp
public class Student
{
    // Fields: data each student object carries
    public string Name = "";
    public int Age;
    public string Course = "";

    // Method: behaviour related to that data
    public void Introduce()
    {
        Console.WriteLine($"I am {Name}, {Age}, studying {Course}.");
    }
}
```

```csharp
Student student1 = new Student();
student1.Name = "Amina";
student1.Age = 20;
student1.Course = "Computing";
student1.Introduce();       // I am Amina, 20, studying Computing.

Student student2 = new Student();
student2.Name = "Ravi";
student2.Age = 21;
student2.Course = "Business";
student2.Introduce();       // I am Ravi, 21, studying Business.
```

Two objects, one class, two independent sets of values.

---

## 2. Fields (variables in a class)

### 2.1 Definition

> In OOP, a **field** is a variable declared directly inside a class (or struct). It is a member of the class that holds the state or data for an object, or for the class itself.

Rules:

- Fields store data **inside** the class.
- They are declared inside the class but **outside** methods and constructors.
- Fields are also called *instance variables* when they belong to an object.

### 2.2 Instance fields

An instance field belongs to a **specific object**. Every object gets its own separate copy, so its value can differ from object to object.

```csharp
// Syntax: <Access Specifier> <Data Type> variableName;
public string name;
```

Instance fields are used to store an object's data, so they are initialized during or after object creation. Because they belong to an object, you must create an object before you can access them:

```csharp
Student student = new Student();
student.name = "Amina";                // accessed through the object
Console.WriteLine(student.name);
```

### 2.3 Static fields

A `static` field belongs to the **class itself**, not to any one object. There is only **one copy**, shared by all objects created from the class.

```csharp
// Syntax: <Access specifier> static <Data Type> variableName;
public static int age;
```

You can use a static field without creating an object — access it through the class name:

```csharp
public class Student
{
    public string Name = "";
    public static int StudentCount;
}

Student.StudentCount = 2;              // no object required
Console.WriteLine(Student.StudentCount);
```

| | Instance field | Static field |
| --- | --- | --- |
| Belongs to | One object | The class |
| Copies | One per object | One total |
| Access | `object.Field` | `ClassName.Field` |
| Object needed? | Yes | No |
| Example | `public string Name;` | `public static int Count;` |

### 2.4 `const` and `readonly`

| Keyword | Meaning | Example |
| --- | --- | --- |
| `const` | Compile-time constant. Must be initialized at declaration and is implicitly `static`. | `public const double PI = 3.14;` |
| `readonly` | Can be initialized at declaration **or** in a constructor. Can be instance or static. | `public readonly int Id;` |

```csharp
public class Circle
{
    public const double PI = 3.14159;   // implicitly static; never changes
    public readonly int Id;             // assigned once, in the constructor

    public Circle(int id)
    {
        Id = id;                        // legal: a readonly field may be assigned in a constructor
        // Id = 99;                     // legal here too (same constructor), but no later assignment is allowed
    }
}
```

Assigning to a `const` (`Circle.PI = 3.2;`) is a compile-time error. A `readonly` field can be set in the constructor but not later by ordinary code.

### 2.5 Field types at a glance

| Field type | Description | Example |
| --- | --- | --- |
| Instance field | Belongs to an object; each object has its own copy | `public string Name;` |
| Static field | Shared by all objects; belongs to the class | `public static int Count;` |
| Constant field (`const`) | Cannot change after compilation; assigned at declaration | `public const double PI = 3.14;` |
| Read-only field (`readonly`) | Assigned only once, at declaration or in a constructor | `public readonly int Id;` |

---

## 3. Methods

### 3.1 Definition and syntax

> A method is a block of reusable code that performs a specific task. Other languages call it a *function*. It is declared inside a class and gives objects their behaviour.

```csharp
<Modifiers> <Return Type> <Method Name> (<Parameter List>)
{
    // Method body: code to be executed
    [return <Value>;]   // only when Return Type is not void
}
```

| Key component | Role | Example |
| --- | --- | --- |
| Modifiers | Visibility and other behaviour | `public`, `private`, `static`, `abstract` |
| Return type | What the method gives back | `int`, `string`, `void` |
| Method name | Identifier, normally PascalCase | `CalculateTotal` |
| Parameter list | Inputs the method accepts (optional) | `(int num1, int num2)` |

Why methods matter: reusable blocks, better organisation, modular programs and less duplicated code.

```csharp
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
}
```

### 3.2 Return types

The return type specifies what type of value the method sends back. It is written **before** the method name. The `return` statement sends the value back to the caller.

```csharp
public int Add(int a, int b)       // promises to return an int
{
    return a + b;                  // must return an int
}

public void PrintWelcome()         // returns nothing
{
    Console.WriteLine("Welcome");
    // no return statement needed
}
```

Rules:

- The return type must match the type of the value returned.
- If the return type is not `void`, every code path must reach a `return`.
- A `void` method does not return a value; assigning its result causes a compilation error.

### 3.3 Parameters and arguments

Sometimes a method needs extra data to do its job. `Add()` needs at least two values to sum.

- **Parameters** are variables declared in the method's parentheses. They are placeholders that receive values.
- **Arguments** are the actual values you pass when calling the method.

```csharp
public int Add(int num1, int num2)   // num1 and num2 are parameters
{
    return num1 + num2;
}

int result = calc.Add(7, 3);         // 7 and 3 are arguments
```

You can pass data to a method only if it declares parameters for that data.

---

## 4. Types of parameters

### 4.1 Value parameters (the default)

When no keyword is used, C# passes a **copy** of the argument's value. Changes to the parameter inside the method do **not** affect the original variable in the caller.

> **Reading `+=`:** `number += 10` is shorthand for `number = number + 10`. Both forms evaluate `number + 10` using the current value and store the result back in `number`. These notes use the expanded form so the evaluation is explicit.

```csharp
public void Increase(int number)
{
    number = number + 10;            // evaluates number + 10 and stores it back in the local copy
}

int score = 5;
demo.Increase(score);
Console.WriteLine(score);            // 5 — unchanged
```

| Argument type | What is copied | Observable effect |
| --- | --- | --- |
| Primitive / value type (`int`, `bool`, `float`) | The value itself | Original never changes |
| Reference type (class instance) | The reference (memory address) | Original variable still points to the same object, but that object **can be modified** through the copied reference |

```csharp
public void Rename(Student s)
{
    s.Name = "Changed";              // modifies the shared object
    s = new Student();               // only reassigns the local copy
}
```

### 4.2 Reference parameters (`ref`)

`ref` lets a method refer directly to the original variable. Changes inside the method affect the caller's variable.

- Use `ref` in **both** the method signature and the call.
- The variable must be initialized before it is passed as `ref`.

```csharp
public void Increase(ref int number)
{
    number = number + 10;            // evaluates number + 10 and stores it back in the caller's variable
}

int score = 5;
demo.Increase(ref score);
Console.WriteLine(score);            // 15
```

### 4.3 Output parameters (`out`)

`out` also passes by reference, but it is designed for returning **multiple values** from one method.

- Use `out` in both the signature and the call.
- The caller's variable does **not** need to be initialized first.
- The method **must** assign a value to every `out` parameter before returning.

```csharp
public void GetFullName(out string fullname)
{
    fullname = "Alex Morgan";        // assignment is mandatory
}

demo.GetFullName(out string name);   // no prior value needed
Console.WriteLine(name);             // Alex Morgan
```

That example has only one `out`, so it shows the **mechanics** rather than the main reason for `out`. Here is a method that really produces two values:

```csharp
public void GetNameParts(out string first, out string last)
{
    first = "Alex";                  // every out parameter must be assigned
    last = "Morgan";
}

demo.GetNameParts(out string firstName, out string lastName);
Console.WriteLine($"{firstName} {lastName}");   // Alex Morgan
```

Both variables are declared at the call site and assigned by the method. `ref` can also be used more than once, but it needs initialized inputs; `out` is the usual choice when the method's job is to **produce** values rather than read existing ones.

`ref` versus `out`: `ref` requires an initialized input and the method may leave it unchanged; `out` needs no initialized input but the method must assign it.

### 4.4 Parameter arrays (`params`)

`params` allows a method to accept a variable number of arguments of one type.

```csharp
public int SumAll(params int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers)
    {
        sum = sum + n;               // evaluates sum + n and stores the result back in sum
    }
    return sum;
}

int a = demo.SumAll(1, 2, 3);        // 6
int b = demo.SumAll(1, 2, 3, 4, 5);  // 15
int c = demo.SumAll();               // 0 — empty array
```

Rules:

- The `params` parameter must be a **single-dimensional array**.
- It must be the **last** parameter in the list.
- Only one `params` parameter per method.

### 4.5 Optional parameters (default values)

You can give a parameter a default value in the signature. If the caller omits that argument, the default is used.

```csharp
public int Multiply(int num1, int num2 = 1)
{
    return num1 * num2;
}

calc.Multiply(6, 4);                 // 24
calc.Multiply(6);                    // 6 — num2 uses the default 1
```

Rule: optional parameters must come **after** all required parameters.

```csharp
// Wrong: int Print(string name = "Guest", int age)
```

Why is that an error? C# cannot tell whether `Print(25)` is meant for `name` or `age`. Keeping required parameters first removes the ambiguity.

### 4.6 Named parameters

Named arguments let you specify the parameter name along with the value.

```csharp
public void Print(string name, int age)
{
    Console.WriteLine($"{name} is {age}");
}

calc.Add(num2: 3, num1: 5);          // order independent
Print(age: 20, name: "Amina");       // same as Print("Amina", 20)
```

Benefits: readability and out-of-order arguments. The safe rule taught in the lecture is to put **positional arguments first**:

```csharp
Print("Amina", age: 20);             // correct in every C# version
Print(name: "Amina", 20);            // works only in C# 7.2+ when the named argument is already in position
```

### 4.7 Summary of parameters

| Parameter type | Requirement | Effect |
| --- | --- | --- |
| Pass-by-value | No keyword | Sends a copy |
| `ref` | Must be initialized | Sends a reference; changes are visible |
| `out` | Must be assigned inside method | Sends a reference; used for multiple returns |
| Optional | Default value provided | Argument can be skipped |
| Named | Use parameter names | Order independent |
| `params` | One per method, last parameter only | Accepts multiple inputs |

---

## 5. Method calling

### 5.1 Defining is not enough

> Defining a method does not make it run. You call it by writing its name followed by parentheses `()`, supplying required values inside them.

```csharp
Calculator calc = new Calculator();
calc.PrintWelcome();                 // instance method: object first
```

### 5.2 Calling instance methods

An instance method belongs to an object, so you must create the object first:

```csharp
Calculator calc = new Calculator();
int sum = calc.Add(7, 3);
```

### 5.3 Calling static methods

A static method belongs to the class. Call it through the class name, without creating an object:

```csharp
public class Maths
{
    public static int Square(int x) => x * x;
}

int value = Maths.Square(5);         // 25
```

### 5.4 Arguments, return values and `void`

- Values passed must match the **type and order** of the parameters.
- Named arguments allow a different order: `calc.Add(num2: 3, num1: 5);`.
- Store a return value in a variable of the matching type: `int result = calc.Add(7, 3);`.
- Assigning a `void` method's result is a compile error: `int x = calc.PrintWelcome();` ❌

---

## 6. Local and recursive functions

### 6.1 Local functions

> A local function is a method nested inside another method. It behaves like a nested function and cannot be called outside the containing method.

```csharp
public int DoubleThenAdd(int value)
{
    int Double(int n)                // local function
    {
        return n * 2;
    }

    return Double(value) + 1;
}

// Double(5);                        // error: not in scope here
```

Local functions help make code clearer by grouping a related task next to the code that uses it. They can also capture variables from the enclosing method.

### 6.2 Recursive functions

> A recursive function is one that calls itself. It repeats the same logic on a smaller piece of data until it reaches a simple form.

Requirements:

| Part | Meaning |
| --- | --- |
| Base case | The condition that stops the recursion |
| Recursive case | The part that calls the method again with a smaller value |

```csharp
public int Factorial(int n)
{
    if (n <= 1)                      // base case
    {
        return 1;
    }

    return n * Factorial(n - 1);     // recursive case
}
```

`Factorial(5)` becomes `5 * 4 * 3 * 2 * 1 = 120`.

Recursion makes code clean and readable, but it generally uses more memory and runs more slowly than an equivalent loop because every call adds a stack frame. Without a reachable base case you get **infinite recursion**, which eventually causes a stack overflow and can crash the program.

> **Analogy from the lecture:** two parallel mirrors facing each other. An object between them is reflected again and again — the same pattern repeated on a smaller copy.

---

## 7. Constructors

### 7.1 Purpose

> A constructor is a special method that runs automatically when an object is created with `new`. Its purpose is to initialize fields and properties so the object is valid and usable from the moment it exists.

```csharp
Player player = new Player("Amina", 3, 100);   // constructor runs here
```

### 7.2 Key characteristics

| Characteristic | Rule |
| --- | --- |
| Name | Exactly the same as the class name |
| Return type | None — not even `void` |
| Access modifiers | `public`, `private`, `protected`, etc. A `private` constructor prevents direct external creation |
| Overloading | A class can have several constructors with different parameter lists |

### 7.3 The default constructor

If you write no constructor, C# supplies one automatically:

- It is parameterless.
- It is `public`.
- It initializes fields to their default values (`0`, `false`, `null`, etc.).

> ⚠️ It disappears the moment you add **any** other constructor. If you still need `new Player()`, you must write that parameterless constructor yourself.

### 7.4 Parameterized constructors

This is the most common kind. It accepts initial values when the object is created and ensures valid state.

```csharp
public class Player
{
    public string PlayerName;
    public int Level;
    public int Health;

    public Player()                          // written manually after adding another constructor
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

```csharp
Player first = new Player();                        // default
Player second = new Player("Amina", 3, 100);        // parameterized
```

### 7.5 Primary constructors (C# 12)

C# 12 lets you declare a constructor in the class header. Its parameters are in scope anywhere in the class body, which removes a lot of boilerplate.

```csharp
public class Player(string playerName, int level, int health)
{
    public void Print()
    {
        Console.WriteLine($"{playerName} — level {level}, health {health}");
    }
}

Player p = new Player("Ravi", 2, 90);
p.Print();
```

| Form | Where parameters live | When to use |
| --- | --- | --- |
| Default | Compiler-generated, no parameters | No initialization needed |
| Parameterized | Explicit constructor body | Validate or assign values explicitly |
| Primary (C# 12) | Class header; in scope for the whole class | Short classes that mostly use the values directly |

Note: a primary constructor parameter is not automatically a public field or property. Assign it to a field/property if callers need to read it — positional `record` types are the special case that generates properties for you.

---

## 8. Enums and records

### 8.1 Enums

> An `enum` is a value type defined by a set of named constants of an underlying integral numeric type. In plain terms: it gives names to numbers so code is easier to read.

```csharp
public enum Days
{
    Sunday,      // 0
    Monday,      // 1
    Tuesday,     // 2
    Wednesday,
    Thursday,
    Friday,
    Saturday
}
```

You write the name; C# stores a number:

```csharp
Days today = Days.Friday;
Console.WriteLine(today);                  // Friday
Console.WriteLine((int)today);             // 5
```

Benefits: readable code, a fixed list of constants, and type safety — you cannot assign an arbitrary `int` to a `Days` variable without a cast.

### 8.2 Records

> A `record` is a reference type designed for immutable data. Immutable data does not change after creation. It is a class with special syntax and behaviour for data models and DTOs.

Use a record when:

- Two objects should be considered equal when their **values** are equal.
- Values should not change after the object is created.

```csharp
public record Book(string Title, string Author, double Price);

Book first = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
Book copy = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);

Console.WriteLine(first == copy);          // True — value equality, unlike class reference equality
```

**`with` expressions.** Records are immutable, but you can create a modified copy:

```csharp
Book second = first with { Title = "The Lord of the Rings", Price = 19.99 };

Console.WriteLine(first);                  // unchanged
Console.WriteLine(second);                 // new title and price
```

**Deconstruction.** A positional record can be broken into separate variables:

```csharp
(string title, string author, double price) = second;
Console.WriteLine($"{title} by {author}: {price}");
```

`with` copies the original values and changes only the listed members; the original object is not mutated.

---

## 9. Debugging

### 9.1 What debugging is

> Debugging is the process of finding and removing faulty code (bugs). It helps you understand **what** went wrong and **where**, so you can correct it and improve reliability.

Use it when a program crashes, produces unexpected output or behaves strangely. It helps with logical errors and with identifying and handling exceptions.

### 9.2 Step-by-step in Visual Studio

1. **Set a breakpoint** before the suspicious line: click in the left margin of the code editor and a red circle appears (or press F9).
2. **Start debugging** with F5. Execution stops at the breakpoint.
3. **Inspect variables** in the Locals / Watch window, or type an expression in the Immediate window to evaluate it right there.
4. **Step** with F10 (step over) to move to the next line; F11 steps into a method call; Shift+F11 steps out.
5. Add **multiple breakpoints** when you want to compare values at several points, and use F10 to move between them.
6. Change the code, rebuild and repeat until the observed values are correct.

### 9.3 The lecture bug: integer division

```csharp
int marks = 85;
int total = 100;
double percentage = marks / total * 100;   // 0, not 85
```

Run the debugger and inspect `percentage`: it is `0`. Why? `marks` and `total` are both `int`, so `marks / total` performs **integer division** first (`85 / 100` → `0`) and only then is `0 * 100` assigned to the `double`.

Fix by making one operand a `double` **before** the division:

```csharp
double percentage = (double)marks / total * 100;   // 85
// or: double percentage = marks * 100.0 / total;
```

Also guard against a zero divisor and validate input with `TryParse`:

```csharp
if (int.TryParse(input, out int marks) && marks >= 0)
{
    // safe to use marks
}
```

`TryParse` returns `false` instead of throwing `FormatException` when the text is not a valid number.

---

## 10. If you know Java

| Java | C# | Note |
| --- | --- | --- |
| `class Student { }` | `class Student { }` | Same keyword; C# names use PascalCase by convention |
| `new Student()` | `new Student()` / `new()` | C# 9 target-typed `new()` |
| Field `private String name;` | `private string name;` | C# uses `string`; fields need explicit initialization under nullable |
| `static int count;` | `static int count;` | Same meaning: one copy per class |
| `final double PI = 3.14;` | `const double PI = 3.14;` | `readonly` is the closer match for constructor-assigned values |
| Method `int add(int a, int b)` | `int Add(int a, int b)` | PascalCase method names in C# |
| `void` | `void` | Same: no return value |
| No direct equivalent | `ref`, `out` | Java passes object references by value; C# can pass variables by reference |
| Varargs `int... nums` | `params int[] nums` | Must be last parameter |
| Overloaded methods | Overloaded methods | Same idea; constructors overload too |
| `enum Day { ... }` | `enum Day { ... }` | C# enums are integral value types |
| `record Point(...)` (Java 16+) | `record Point(...)` | C# records also provide `with` copies and value equality |
| `System.out.println(...)` | `Console.WriteLine(...)` | Same idea, different class |
| Debugger breakpoints / step over | Breakpoints / F10 | Visual Studio uses F5 to run, F10 to step over |

> **One thing to stop assuming:** in Java, fields are often private with getters/setters by default. C# commonly uses **properties** for public data (`public string Name { get; set; }`), while this week's lecture uses public **fields** to teach the underlying idea. Both are members; properties add controlled access.

---

## 11. Common compiler errors and runtime issues

| Message | Cause | Fix |
| --- | --- | --- |
| `CS0246` | Type or namespace not found | Check spelling and the `namespace` declaration |
| `CS1729` | No constructor takes the supplied arguments | Add a matching parameterized constructor |
| `CS0120` | Object reference required for a non-static member | Create an object, or make the member `static` |
| `CS0161` | Not all code paths return a value | Add `return` on every branch of a non-`void` method |
| `CS1503` | Argument type does not match parameter type | Parse or convert the argument first |
| `CS1615` | Argument may not be passed with `ref` or `out` | The parameter must declare the same keyword |
| `CS1620` | Argument must be passed with the `out` keyword | Add `out` at the call site |
| `CS0177` | `out` parameter must be assigned before control leaves the method | Assign it on every path |
| `CS1737` | Optional parameters must appear after all required parameters | Reorder the parameters |
| `CS0136` | A local name conflicts in the same scope | Rename one of the variables |
| `CS8602` | Dereference of a possibly null reference | Initialize the object or use `?.` / `??` |
| Wrong percentage (no compiler error) | `int / int` divides before the cast | Cast one operand to `double` before dividing |
| Stack overflow (runtime) | Recursive method has no reachable base case | Add and test the base case |
| `DivideByZeroException` (runtime) | Integer division by zero | Check the divisor before dividing |

A warning does not stop the build; an error does. Treat warnings as signals to make your intent explicit.

---

## 12. Summary

- A **class** is a blueprint; an **object** is an instance created with `new`. One class can produce many independent objects.
- **Fields** hold data: instance fields are per object, `static` fields are shared, `const` is a compile-time constant and `readonly` is assigned once.
- A **method** is reusable behaviour inside a class. Its return type must match what it returns; `void` returns nothing.
- Parameters default to **pass-by-value**. Use `ref` to change the caller's variable, `out` to return multiple values, `params` for a variable count, and optional/named parameters for flexible calls.
- **Local functions** live inside a method. **Recursive functions** call themselves and need a base case.
- A **constructor** runs on object creation: default (compiler-supplied), parameterized, or C# 12 primary. Adding a constructor removes the implicit default one.
- An **enum** names numbers; a **record** is an immutable, value-equal data type with `with` copies and deconstruction.
- Debug with breakpoints, F5 and F10, and the Watch/Immediate windows. Watch out for integer division when a `double` is expected.
- See [the workshop](Week%204%20Workshop%20-%20Class%20Object%20Method%20Constructor.md) for seven tasks that use every one of these ideas.

---

## References

- [Previous week: Operators, Control Flow and Exception Handling](../Week%203/Week%203%20Lecture%20Notes.md)
- [Previous week: Workshop 3](../Week%203/Week%203%20Workshop%20-%20Operators,%20Control%20Flow%20and%20Exception%20Handling.md)
- [Week 1: C# / Java syntax cheatsheet](../Week%201/CSharp-Java-Syntax-Cheatsheet.md)
- [Classes and objects (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/objects)
- [Fields (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/fields)
- [Methods (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/methods)
- [Passing parameters (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/passing-parameters)
- [Constructors (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- [Enumeration types (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum)
- [Records (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [Debugger basics in Visual Studio (Microsoft Learn)](https://learn.microsoft.com/en-us/visualstudio/debugger/debugger-feature-tour)
