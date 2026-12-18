# Week 6 — Expression-Bodied Members, Delegates, Lambda and LINQ

**Module:** CS6004NI Application Development
**Week 6 of:** C# 14 on .NET 10

> **Toolchain note:** these notes assume the .NET 10 SDK and VS Code setup from [CSharp-DotNet-Setup.md](../Week%201/CSharp-DotNet-Setup.md). If you are translating from Java, keep [CSharp-Java-Syntax-Cheatsheet.md](../Week%201/CSharp-Java-Syntax-Cheatsheet.md) open beside this file. The worked project for this week is `DelegatesAndLINQ/`, and the tasks are in [Week 6 Workshop - Expression Bodied, Delegates, Lambda and LINQ.md](Week%206%20Workshop%20-%20Expression%20Bodied,%20Delegates,%20Lambda%20and%20LINQ.md).

---

## Previously

Last week we covered [Week 5 — OOP Principles](../Week%205/Week%205%20Lecture%20Notes.md): encapsulation, inheritance, polymorphism, abstraction and interfaces — how to **structure** classes well.

One thing to carry forward: you can already design good classes. This week is about writing **concise** code (expression-bodied members), passing **behaviour** around as data (delegates and lambdas), and querying **collections** declaratively (LINQ). These three topics are one story: C# giving you a functional style on top of your objects.

---

## Overview of this week

- **Expression-bodied members:** `=>` syntax for methods, properties and constructors that are a single expression.
- **Delegates:** type-safe function pointers; anonymous methods and lambda expressions as inline implementations.
- **Built-in delegates:** `Action`, `Func`, `Predicate` — no need to declare your own.
- **LINQ:** query syntax vs method syntax; filtering, sorting, projection, aggregation, quantifier and element operators.
- **Workshop:** seven tasks — Rectangle, LINQ basics, aggregation/quantifiers/elements, tour-booking report, custom delegates, and a `Func` exercise.

---

## 1. Expression-bodied members

### 1.1 Definition

> **Expression-bodied members (EBMs)** let you define the implementation of a method, property or constructor using a **single expression**, replacing the need for explicit curly braces `{}` and the `return` keyword.

- **Goal:** highly concise, functional code where the member's purpose is simply to return the result of an expression.
- **Key operator:** the lambda operator `=>` (read "produces" or "goes to").
- Introduced in **C# 6** and enhanced in later versions (constructors and finalizers in C# 7).

### 1.2 Syntax

```text
Member Signature => Expression
```

The single expression on the right is executed when the member is called.

### 1.3 Expression-bodied methods

For methods that contain a **single line of logic**:

```csharp
// Before — traditional block body
public int Add(int a, int b)
{
    return a + b;
}

// After — expression body: braces and return are gone
public int Add(int a, int b) => a + b;
```

It works for `void` methods too — a single statement counts as the expression:

```csharp
public void Log(string message) => Console.WriteLine(message);
```

Both forms compile to exactly the same IL; the expression form is just shorter.

### 1.4 Expression-bodied properties

A property with only a `get` accessor (or a `get` and a simple `set`) can be written in one line:

```csharp
private string name;

// Before
public string Name
{
    get { return name; }
    set { name = value; }
}

// After
public string Name
{
    get => name;
    set => name = value;
}
```

When **both** accessors are expression-bodied you can use the shorthand form:

```csharp
public string Name
{
    get => name;
    set => name = value;
}
```

Read-only (get-only) properties are the most common use:

```csharp
public string AccountNumber => accountNumber;
```

Constructors work the same way:

```csharp
public Point(int x, int y) => (X, Y) = (x, y);
```

### 1.5 When to use — and when not to

| Use an expression body when | Keep a block body when |
| --- | --- |
| The body is one expression | The logic has several statements |
| The intent is "return this" | You need `if`/`loops`/`try` |
| It makes the member shorter and clearer | The expression would be long and cryptic |

> **Rule of thumb:** if you have to scroll or squint, use braces. Concision is the *goal*, not the *rule*.

### 1.6 Key takeaways

- `=>` replaces `{ return ...; }` for single-expression members.
- Applies to methods, properties, accessors and constructors.
- Reduces boilerplate and improves readability.
- Same behaviour as the block form — purely a style choice the compiler supports.

---

## 2. Delegates

### 2.1 Definition

> A **delegate** is a type that represents references to methods with a particular **parameter list** and **return type**. It can also be called a **type-safe function pointer**.

- The delegate defines the **signature** of the methods it can point to — that is what makes it type-safe.
- Delegates provide a way to treat **methods as objects**, which enables event handling, callbacks and function-style programming.

```csharp
public delegate void NotifyUser(string message);   // declares the shape
```

| Piece | Meaning |
| --- | --- |
| `void` | Methods it points to must return nothing |
| `string message` | Methods it points to must take one `string` |
| `NotifyUser` | The new type's name (PascalCase, like a class) |

### 2.2 Why delegates?

Delegate makes the program **flexible**: the method stored in the delegate can be **changed later without modifying the rest of the code**.

```csharp
public class DelegateExample
{
    // delegate declaration
    public delegate void NotifyUser(string message);

    public static void Main()
    {
        // create delegate object and assign method
        NotifyUser notify;

        notify = SendEmail;
        notify("Your order has been shipped.");
    }

    // methods matching the delegate signature
    public static void SendEmail(string msg)
    {
        Console.WriteLine("Email: " + msg);
    }
}
```

What happens here: `notify = SendEmail` makes the delegate **point at** `SendEmail`. Calling `notify(...)` runs the method inside the delegate object.

### 2.3 One delegate, many behaviours

A single delegate variable can **switch between different behaviours at runtime**. Instead of being tied to one fixed method, the delegate can point at **any method that matches its signature**:

```csharp
public delegate void NotifyUser(string message);

public static void Main()
{
    NotifyUser notify;

    notify = SendEmail;
    notify("Your order has been shipped");

    notify = SendSMS;
    notify("Your payment is received");

    notify = ShowPopup;
    notify("Your download is complete");
}

public static void SendEmail(string msg)  => Console.WriteLine("Email: " + msg);
public static void SendSMS(string msg)    => Console.WriteLine("SMS: " + msg);
public static void ShowPopup(string msg)  => Console.WriteLine("Popup: " + msg);
```

> This is the whole point: the **caller decides** which behaviour runs; the calling code (`notify(...)`) never changes.

### 2.4 Anonymous methods

> An **anonymous method** is a method **without a name**, defined using the `delegate` keyword. Introduced in **C# 2.0** to enhance the use of delegates.

- Lets developers **inline the implementation directly at the point of use**.
- Useful for event handling and one-time delegate assignment.

```csharp
// delegate declaration
delegate void GreetDelegate(string name);

// anonymous method assigned to delegate
GreetDelegate greet = delegate (string name)
{
    Console.WriteLine("Hello, " + name);
};
```

You write the body once, where you need it — no separate named method to declare.

### 2.5 Lambda expressions

> A **lambda** is a much advanced and highly preferred version over anonymous methods. It is an anonymous function that **accepts parameters and returns a value**.

```csharp
// delegate declaration
delegate int MathOperation(int x, int y);

public void Run()
{
    // lambda assigned to a delegate
    MathOperation add = (a, b) => a + b;
    MathOperation multiply = (a, b) => a * b;

    Console.WriteLine("Add: " + add(5, 3));        // output: 8
    Console.WriteLine("Multiply: " + multiply(5, 3)); // output: 15
}
```

The same thing as an anonymous method, shrunk down:

```csharp
// anonymous method                // lambda
MathOperation add = delegate (int x, int y) { return x + y; };
MathOperation add = (x, y) => x + y;
```

- **Expression body:** `(parameters) => expression` — the expression's value is returned.
- **Statement body:** `(parameters) => { statements; }` — enclose multiple statements in `{ }` (a `return` is then required if the delegate returns a value).
- Lambdas are what make LINQ method syntax possible — you will use them constantly from here on.

### 2.6 Key takeaways

- A delegate type = a compile-time contract for methods (signature + return type).
- Assigning `notify = SendEmail` stores a **reference** to the method; calling `notify(...)` invokes it.
- Anonymous methods (`delegate { }`, C# 2.0) inline behaviour; lambdas (`=>`, C# 3.0) are the modern, shorter form.
- Because the stored method can be swapped, callers stay stable while behaviour changes.

---

## 3. Built-in delegate types

C# provides powerful built-in delegate types so you **don't need to create custom delegate definitions**. They reduce code and improve readability.

| Delegate | Highlight | Parameters | Returns |
| --- | --- | --- | --- |
| `Action` | Does something | 0 or more | `void` |
| `Func` | Returns a value | 0 or more; **last type parameter is the return type** | a value |
| `Predicate<T>` | Tests something | exactly 1 | `bool` |

### 3.1 `Action` — delegate that does something

- Enter 0 or more input parameters.
- Represents a method that **returns `void`**.
- Use it when a method should **perform an action but not return a result**.

```csharp
// Action delegate without any parameter
Action greet = () => Console.WriteLine("Hello student");

// Action delegate with parameters
Action<string, string> greet2Students = (name1, name2) =>
{
    Console.WriteLine($"Hello {name1} and {name2}");
};

greet();                     // Hello student
greet2Students("Ram", "Hari"); // Hello Ram and Hari
```

### 3.2 `Func` — delegate that returns a value

- The **last** type parameter defines the return type; everything before it are the input parameters.
- Can take 0 or more parameters; the body can be a single expression or multiple statements.

```csharp
// Func delegate examples
Func<int> getRandom = () => new Random().Next(1, 100);
Console.WriteLine($"Random number: {getRandom()}");

Func<int, int, int> add = (a, b) => a + b;
int sum = add(5, 10);
Console.WriteLine($"Sum: {sum}");
```

Reading the generics: `Func<int, int, int>` = takes `int`, takes `int`, **returns** `int`. `Func<int>` = takes nothing, returns `int`.

### 3.3 `Predicate<T>` — delegate that returns a boolean

- Accepts **only one input parameter** and always returns a `bool`.
- Very common in **searching, filtering and validation** — it is the shape of every LINQ `Where` condition.

```csharp
// predicate delegate example for checking even numbers
Predicate<int> isEven = n => n % 2 == 0;

bool result = isEven(10); // true
Console.WriteLine(result);
```

> **Note:** LINQ's `Where` takes a `Func<T, bool>` rather than `Predicate<T>` — they are the same shape, and a lambda written for one works for the other.

---

## 4. LINQ (Language Integrated Query)

### 4.1 What LINQ is

**LINQ = Language Integrated Query.** It enables querying arrays, lists, collections, databases, XML and JSON.

| Benefit | Meaning |
| --- | --- |
| **Unified syntax** | Write type-safe, readable queries directly in C# for objects, XML, SQL, JSON, lists — without switching languages |
| **Compile-time checking** | Unlike SQL inside string literals, LINQ queries are checked by the C# compiler |
| **IntelliSense support** | Full autocomplete in Visual Studio / VS Code |

### 4.2 Two syntax styles: query vs method

C# provides two ways to write LINQ queries. They compile to the **exact same code** (method syntax) but offer different readability benefits.

| Syntax type | Looks like | Inspired by |
| --- | --- | --- |
| Query syntax | Like SQL | Database style |
| Method syntax | Uses methods like `Where()`, `Select()` | Functional programming |

Both produce the same results of type `IEnumerable<T>` — only the style differs.

### 4.3 Query syntax (declarative)

- Resembles SQL; often easier to read for complex queries involving multiple sources (joins).
- **Structure:** always starts with `from` and ends with `select` or `group`.

```csharp
List<Student> students = [student1, student2, student3];

var filteredStudents = from s in students
                       where s.Age > 9
                       orderby s.Name
                       select s;

foreach (var s in filteredStudents)
{
    Console.WriteLine($"{s.Name} {s.Age}");
}
```

Output:

```text
Hari 14
Ram 12
Shyam 13
```

### 4.4 Method syntax

- Uses **extension methods** and **lambda expressions** — the "native" way C# compiles LINQ; often more concise for simple operations.
- **Structure:** fluent chaining of methods, using `=>`.

```csharp
var filteredStudents = students.Where(s => s.Age > 9)
                               .OrderBy(s => s.Name)
                               .Select(s => s);

foreach (var s in filteredStudents)
{
    Console.WriteLine($"{s.Name} {s.Age}");
}
```

Output is identical: `Hari 14`, `Ram 12`, `Shyam 13`.

> **Tip:** learn method syntax first — every operator below exists in both forms, and method syntax is what you will see in real C# code.

### 4.5 A note on deferred execution

A LINQ query does **not** run when you define it — it runs when you **enumerate** it (`foreach`, `ToList()`, `Count()`, ...). That is why `ToList()` exists: it forces the query now and stores the results in a `List<T>` (the subject of the lecture quiz below).

---

## 5. LINQ operators

### 5.1 Filtering — `Where`

Filtering **restricts the result set to elements that satisfy a specific condition**.

```csharp
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

// get only even numbers
var evenNumbers = numbers.Where(n => n % 2 == 0);
Console.WriteLine(string.Join(",", evenNumbers));   // 2,4,6,8
```

```csharp
var studentStartsWithR = students
    .Where(s => s.Name.StartsWith('R'));
```

Query syntax equivalent: `from s in students where s.Name.StartsWith('R') select s`.

### 5.2 Sorting — `OrderBy` / `OrderByDescending`

Sort elements based on a **key**, ascending or descending.

```csharp
int[] numbers = { 10, 6, 7, 1, 5, 12 };

var ascendingOrder = numbers.OrderBy(n => n);
Console.WriteLine(string.Join(",", ascendingOrder));   // 1,5,6,7,10,12

var descendingOrder = numbers.OrderByDescending(n => n);
Console.WriteLine(string.Join(",", descendingOrder));  // 12,10,7,6,5,1
```

Sort objects by a property with the same lambda shape: `students.OrderBy(s => s.Name)`.

### 5.3 Projection (transformation) — `Select`

`Select` **converts each item into a new form**:

```csharp
var doubled = numbers.Select(n => n * 2);
// 2,4,6,8,10,12,14,16,18
```

```csharp
// Transform List<Student> to List<string> (just names)
var names = students.Select(e => e.Name);
// results: ["Aashish", "Rasmita", "Hari"]
```

**Anonymous types** — `new { ... }`:

> An **anonymous type** is a class created by the **compiler**, without the developer explicitly defining its structure using the `class` keyword.

```csharp
// Transform to anonymous object — only the fields we want
var details = students.Select(s => new { s.Name, s.Address });
```

Here we only want `Name` and `Address`, not everything — the compiler generates a type with exactly those properties. This is how LINQ builds small report rows without declaring a class first.

### 5.4 Aggregation operators

These perform a mathematical operation on a sequence of numeric values and **return a single result**:

| Operator | Returns |
| --- | --- |
| `Count()` | The number of elements |
| `Sum()` | Adds values |
| `Min()` / `Max()` | Lowest / highest value |
| `Average()` | Arithmetic mean |

```csharp
var sales = new List<double> { 12500, 9800, 15400, 7200, 11100 };

Console.WriteLine(sales.Count());      // 5
Console.WriteLine(sales.Sum());        // 56000
Console.WriteLine(sales.Max());        // 15400
Console.WriteLine(sales.Min());        // 7200
Console.WriteLine(sales.Average());    // 11200
```

On objects, pass a key selector: `salesList.Sum(s => s.SalesAmount)`.

### 5.5 Quantifier operators

These return a **single `bool`** indicating whether a collection (or part of it) meets a condition:

| Operator | Description | Example (method syntax) |
| --- | --- | --- |
| `All()` | Every element satisfies the condition | `employees.All(e => e.Salary > 50000)` |
| `Any()` | At least one element satisfies it | `orders.Any(o => o.Status == "Pending")` |
| `Contains()` | The sequence contains a specific value | `names.Contains("Alice")` |

```csharp
bool anyUnder18 = applicants.Any(a => a.Age < 18);
bool allAbove16 = applicants.All(a => a.Age > 16);
```

`Any()` with no condition is the idiomatic "is the list empty?" check: `if (!orders.Any())`.

### 5.6 Element operators

These return a **single element** from a sequence:

| Operator | Description | Note |
| --- | --- | --- |
| `First()` | First element (optionally matching a condition) | **Throws** if the sequence is empty |
| `FirstOrDefault()` | First element or `default` | Safer than `First()` |
| `Last()` | Last element | **Throws** if empty |
| `LastOrDefault()` | Last element or `default` | Safer |
| `Single()` | The **only** element | Throws if empty **or** more than one |
| `SingleOrDefault()` | The only element or `default` | Still throws if more than one |

```csharp
var first = products.First(p => p.Price < 100.00);            // may throw
var safe  = products.FirstOrDefault(p => p.Price > 5000.00);  // null if none
var only  = users.Single(u => u.Id == 5);                    // exactly one, or throw
```

> `FirstOrDefault()` returns `null` for classes (or `0`/`false` for value types) — check for it before use. That "safe result" pattern is one of the workshop tasks.

### 5.7 Operator cheat sheet

| Goal | Method syntax | Query syntax |
| --- | --- | --- |
| Filter | `.Where(x => ...)` | `where ...` |
| Sort | `.OrderBy(x => ...)` / `.OrderByDescending(...)` | `orderby ...` / `orderby ... descending` |
| Transform | `.Select(x => ...)` | `select ...` |
| Count/Sum/Avg | `.Count()` / `.Sum(...)` / `.Average(...)` | usually method syntax |
| Any/All | `.Any(...)` / `.All(...)` | usually method syntax |
| First/Last | `.First(...)` / `.Last(...)` | usually method syntax |

---

## 6. Lecture quiz (with answers)

**Q1) What is the output type of `var result = from x in numbers select x;`?**

A. `int`  B. `List<int>`  C. `IEnumerable<int>`  D. `object`

> **Answer: C.** Query syntax produces `IEnumerable<T>` (lazily evaluated), not a `List<T>`.

**Q2) What does the `ToList()` method do in LINQ?**

A. Filters data  B. Converts the result into `List<T>`  C. Counts the elements  D. Adds elements into a list

> **Answer: B.** It executes the query immediately and materialises the results into a new `List<T>`.

---

## 7. If you know Java

| Java | C# | Note |
| --- | --- | --- |
| Lambda `x -> x + 1` | Lambda `x => x + 1` | Same idea, `=>` instead of `->` |
| Anonymous class | Anonymous type `new { ... }` | C# compiler-generated; Java needs a class |
| Method reference `String::length` | Method group `s.Length` | Passed as a delegate/`Func` |
| `Predicate<T>` / `Function<T,R>` / `Consumer<T>` | `Predicate<T>` / `Func<...,R>` / `Action<...>` | Built-in functional interface shapes |
| Streams: `.filter().map().collect()` | LINQ: `.Where().Select().ToList()` | Same pipeline thinking |
| `stream.sorted()` | `.OrderBy(x => ...)` | LINQ keeps ascending/descending explicit |
| `Optional<T>` from `findFirst()` | `FirstOrDefault()` + null check | Different safety story |
| `List.of(...)` / arrays | `List<T> = [ ... ]` collection expressions | C# 12+ literal syntax |

The mental model transfers: both languages let you describe **what** you want from a collection instead of writing the loop.

---

## 8. Common compiler errors

| Message | Cause | Fix |
| --- | --- | --- |
| `CS0103` The name 'x' does not exist in the current context | Typo in a variable/method name, or the member is not in scope | Check spelling; check the class the member lives in |
| `CS0123` No overload for 'Method' matches delegate 'Delegate' | Assigned a method whose parameters/return type do not match the delegate signature | Match the signature exactly, or change the delegate |
| `CS1503` Cannot convert argument from 'X' to 'Y' | Passed a value (or method group) where a delegate is expected | Pass a method name, lambda or matching delegate instance |
| `CS0029` Cannot implicitly convert type 'void' to 'double' | A `Func<..., double>` was given a method/lambda that returns nothing | Return a value from the lambda, or use `Action` |
| `CS1660` Cannot convert lambda expression to type '...' because it is not a delegate type | Assigned a lambda to a non-delegate (e.g. a plain variable) | Assign it to a delegate type such as `Func<int,bool>` |
| `CS1061` 'X' does not contain a definition for 'Where'/'Select' | Calling a LINQ operator on a non-sequence, or missing `using System.Linq;` | Make sure the target is a collection and `System.Linq` is imported |
| `CS0161` Not all code paths return a value | A statement-bodied lambda/`Func` reached the end without `return` | Add `return` in every path, or switch to an expression body |
| `InvalidOperationException` (runtime) | `First()`, `Last()` or `Single()` on an empty sequence | Use `FirstOrDefault()` / `LastOrDefault()` and handle the default |

---

## 9. Summary

- **Expression-bodied members:** `Member => expression` replaces `{ return ...; }` for single-expression methods, properties and constructors.
- **Delegates:** type-safe function pointers — declare the signature, assign a matching method, invoke through the variable; swap the method without touching the caller.
- **Anonymous methods and lambdas:** inline behaviour where it is used; `(x, y) => x + y` is the modern default.
- **Built-in delegates:** `Action` (void), `Func` (returns a value — last type parameter is the return type), `Predicate<T>` (returns `bool`).
- **LINQ:** one type-safe query language over any sequence; query syntax reads like SQL, method syntax chains `Where`/`Select`/`OrderBy` with lambdas — both compile to the same thing.
- **Operators:** filter (`Where`), sort (`OrderBy`), transform (`Select`, anonymous types), aggregate (`Count`/`Sum`/`Min`/`Max`/`Average`), quantify (`Any`/`All`/`Contains`), pick (`First`/`Last`/`Single` + `OrDefault` variants).
- See [the workshop](Week%206%20Workshop%20-%20Expression%20Bodied,%20Delegates,%20Lambda%20and%20LINQ.md) for seven tasks covering all of these.

---

## References

- [Previous week: OOP Principles](../Week%205/Week%205%20Lecture%20Notes.md)
- [Previous week: Workshop 5](../Week%205/Week%205%20Workshop%20-%20OOP%20Principles.md)
- [Week 1: C# / Java syntax cheatsheet](../Week%201/CSharp-Java-Syntax-Cheatsheet.md)
- [Expression-bodied members (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/statements-expressions-operators/expression-bodied-members)
- [Delegates (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/delegates/)
- [Lambda expressions (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [LINQ overview (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/linq/)
- [LINQ operators (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/linq/standard-query-operators/)
