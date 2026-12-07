# Week 5 — OOP Principles: Encapsulation, Inheritance, Polymorphism, Abstraction

**Module:** CS6004NI Application Development
**Week 5 of:** C# 14 on .NET 10

> **Toolchain note:** these notes assume the .NET 10 SDK and VS Code setup from [CSharp-DotNet-Setup.md](../Week%201/CSharp-DotNet-Setup.md). If you are translating from Java, keep [CSharp-Java-Syntax-Cheatsheet.md](../Week%201/CSharp-Java-Syntax-Cheatsheet.md) open beside this file. The worked project for this week is `OOPPrinciples/`, and the tasks are in [Week 5 Workshop - OOP Principles.md](Week%205%20Workshop%20-%20OOP%20Principles.md).

---

## Previously

Last week we covered [Week 4 — Classes, Constructors, Methods and Debugging](../Week%204/Week%204%20Lecture%20Notes.md): how to **build** objects with fields, methods and constructors.

One thing to carry forward: you can already create a class and give it data and behaviour. This week is about using those objects **well** in larger systems — protecting their data, sharing code between classes, letting one method name do different jobs, and hiding implementation details behind a simple interface.

---

## Overview of this week

- **Encapsulation:** private fields, public properties, validation in setters, access modifiers.
- **Inheritance:** base and derived classes, code reuse, types of inheritance, `sealed`.
- **Polymorphism:** compile-time (overloading) and runtime (overriding) with `virtual` / `override`.
- **Abstraction:** abstract classes and methods, concrete vs abstract members.
- **Interfaces:** 100% abstraction, contracts, multiple inheritance of type.
- **Workshop:** five tasks — BankAccount, Vehicle hierarchy, Printer/Teacher, abstract Vehicle, and a combined ElectronicsStore exercise.

---

## 1. What OOP is for

Object-Oriented Programming is a paradigm that designs programs around **classes and objects**.

> **Goal:** model real-world concepts (people, cars, bank accounts) as reusable software components.

| Without OOP (procedural growth) | With OOP |
| --- | --- |
| Logic scattered across functions | Related data and behaviour live in one class |
| Hard to reuse | Inheritance and composition reuse code |
| Hard to debug as size grows | Encapsulation limits where bugs can start |

Last week you learned to build objects. This week: the **Four Pillars**.

| Pillar | One-line question it answers |
| --- | --- |
| Encapsulation | How do I **protect** an object's data? |
| Inheritance | How do I **reuse** and extend an existing class? |
| Polymorphism | How can one name **behave differently** by context? |
| Abstraction | How do I **hide complexity** and show only what matters? |

---

## 2. Encapsulation

### 2.1 Definition

> **Encapsulation** means hiding an object's internal state from the outside world, and exposing access only through controlled methods or properties.

In C#:

1. Make fields **`private`**.
2. Expose them with **public properties** (`get` / `set`).
3. Put **validation** inside the setter.

Fields are private **by default** in C# if you omit an access modifier — but write `private` explicitly when teaching, so intent is obvious.

### 2.2 Why we need it — the bank vault analogy

- You cannot walk into the vault (private data) and take money.
- You go to a teller (public property/method).
- The teller follows rules (validation) so the bank's data stays valid.

**Without encapsulation**, any code can do this:

```csharp
account.Balance = -9999;   // corrupted state
```

**With encapsulation**, the setter rejects it:

```csharp
public class BankAccount
{
    private double balance;

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Rejected: balance cannot be negative or zero.");
            }
            else
            {
                balance = value;
            }
        }
    }
}
```

> The goal is **not** to block access forever — it is to make every access **controlled and validated**.

### 2.3 Properties

A property looks like a field from outside, but is really two methods:

| Accessor | Runs when | Role |
| --- | --- | --- |
| `get` | Code **reads** the value | Getter |
| `set` | Code **assigns** a value | Setter; `value` is the incoming assignment |

```csharp
public string AccountNumber
{
    get { return accountNumber; }   // read-only for callers
}

public double Balance
{
    get { return balance; }
    private set { /* validation then assign */ }
}
```

Conventions:

- **PascalCase** for property names (`Balance`, not `balance`).
- `value` is only meaningful inside `set`.
- Assignment `myAccount.Balance = 1000` calls `set`; reading `myAccount.Balance` calls `get`.

### 2.4 Auto-implemented properties

When you need no custom validation yet:

```csharp
public string Name { get; set; }
```

The compiler creates a hidden private field for you. You can restrict one side:

```csharp
public string Name { get; private set; }   // readable outside, settable only inside the class
```

### 2.5 Access modifiers

| Modifier | Accessible from | Typical use |
| --- | --- | --- |
| `private` | Same class only | Fields, helpers |
| `protected` | Same class + derived classes | Members for children |
| `internal` | Same project/assembly | Project-wide types |
| `protected internal` | Same assembly **or** derived classes | |
| `private protected` | Derived classes in the same assembly only | |
| `public` | Anywhere | The class's public API |

### 2.6 Key takeaways

- Encapsulation = protect data + control access.
- Use **private fields** + **public properties**.
- Validation belongs **inside the setter** (and constructors/methods can enforce rules too).
- Without it: no validation, inconsistent state, easy bugs.

---

## 3. Inheritance

### 3.1 Definition

> **Inheritance** lets a new class reuse, extend or modify behaviour defined in another class.

| Role | Keyword / name | Example |
| --- | --- | --- |
| Base (parent / super) | The class being inherited **from** | `Animal` |
| Derived (child / sub) | The class that inherits | `Dog` |

```csharp
public class Animal
{
    public string Name = "";
    public void Eat() => Console.WriteLine($"{Name} is eating.");
}

public class Dog : Animal
{
    public void Bark() => Console.WriteLine("Woof!");
}
```

`Dog` gets `Name` and `Eat()` without rewriting them, and adds `Bark()`.

### 3.2 Why we need it

Problems without inheritance:

- Duplicated logic across similar classes.
- Hard maintenance (change the same method in five places).
- Poor structure as the app grows.

What inheritance gives you:

| Benefit | Meaning |
| --- | --- |
| **DRY** (Don't Repeat Yourself) | Shared logic lives once in the base class |
| Maintainability | Fix the base class → all children update |
| Reusability | Base class is a building block |
| Extensibility | Add new child classes without editing old code |

> Example from the lecture: `Vehicle` holds `Speed`, `Start()`, `Stop()` — `Car`, `Truck` and `Bike` inherit them instead of copy-paste.

### 3.3 Types of inheritance

| Type | Shape | C# notes |
| --- | --- | --- |
| **Single** | A → B | Common and fully supported |
| **Hierarchical** | A → B, A → C | One base, many children |
| **Multilevel** | A → B → C | Grandchild relationships |
| **Multiple** | A → C, B → C (`class C : A, B`) | **Not supported** for classes in C# — use **interfaces** |

**Why no multiple inheritance of classes?** The **diamond problem**: if `C` inherits from both `A` and `B` (`class C : A, B`) and they define conflicting members (or shared base state), the compiler has no single answer. Interfaces avoid this by supplying contracts without (usually) shared state.

### 3.4 `sealed`

The `sealed` keyword **prevents further inheritance** (on a class) or **prevents overriding** (on a method that already overrides a base member).

```csharp
public sealed class User { }          // cannot be a base class

public class Base
{
    public virtual void Show() { }
}

public class Mid : Base
{
    public sealed override void Show() { }   // final override here
}

public class Leaf : Mid
{
    // public override void Show() { }       // ERROR: sealed
}
```

Use case: freeze a design you never want extended (e.g. a simple `User` type).

> **Note:** `sealed` on a method only applies when that method is an `override`. A plain non-`virtual` method simply cannot be overridden at all — children never get an entry point for it.

### 3.5 Key takeaways

- Inheritance = reuse and extend; base defines shared members, derived adds or overrides.
- Prefer composition when "has-a" is more accurate than "is-a".
- C# classes: single / hierarchical / multilevel only; multiple inheritance via interfaces.
- `sealed` locks the hierarchy when you need a final implementation.

---

## 4. Polymorphism

> From Greek: **many forms**. One interface/method name, different behaviours by context.

Two kinds in C#:

| Kind | Also called | Mechanism | When decided |
| --- | --- | --- | --- |
| Compile-time | Method **overloading** | Same name, different parameters | Compiler picks overload |
| Runtime | Method **overriding** | Base `virtual`, derived `override` | Depends on object's real type |

### 4.1 Compile-time — method overloading

Same method name, different **number or types** of parameters:

```csharp
public class Printer
{
    public void Print(string message) { ... }
    public void Print(int number) { ... }
    public void Print(string message, int count) { ... }
}
```

```csharp
printer.Print("Hi");
printer.Print(42);
printer.Print("Hi", 3);
```

The compiler matches the call to the correct signature. Return type alone is **not** enough to overload.

### 4.2 Runtime — method overriding

Base class marks a method `virtual`; derived class redefines it with `override` (same name, return type and parameters).

```csharp
public class Teacher
{
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("NepaliTeacher teaches in Nepali");
    }
}
```

Rules:

| Keyword | Meaning |
| --- | --- |
| `virtual` | Allow children to override |
| `override` | Provide a new implementation of the base method |
| `sealed` (on override) | Stop further overrides |
| No `virtual` | Method **cannot** be overridden |

Signature must match: return type, name and parameters.

### 4.3 Why it matters

- Call sites stay simple: `teacher.Teaching()` — which body runs depends on the object.
- You can add new behaviours without rewriting client code.
- Works together with inheritance: without `virtual`/`override`, you only get hiding, not polymorphism.

---

## 5. Abstraction

### 5.1 Definition

> **Abstraction** shows only the essential features to the user and hides non-essential implementation details.

**ATM analogy:** you insert card, enter PIN, take cash. You do not see the internal mechanism.

### 5.2 Abstract classes and methods

> An **abstract class** is a class marked `abstract` that cannot be instantiated. It can hold abstract members (no body — children must implement) and concrete members (with a body — inherited as-is). It is a partial base template.

```csharp
public abstract class Vehicle
{
    public abstract void StartEngine();   // no body — semicolon only
    public abstract void StopEngine();

    public void Display()                 // concrete: has a body
    {
        Console.WriteLine("This is a vehicle");
    }
}
```

| Rule | Detail |
| --- | --- |
| `abstract` method | **No** `{ }` body; ends with `;` |
| Class with any abstract method | Must itself be `abstract` |
| Abstract class | **Cannot** be instantiated (`new Vehicle()` is illegal) |
| Concrete child | **Must** implement every abstract member |
| Mixed members | Abstract classes can also hold normal implemented methods |

```csharp
public class Car : Vehicle
{
    public override void StartEngine()
        => Console.WriteLine("Car engine started");

    public override void StopEngine()
        => Console.WriteLine("Car engine stopped");
}
```

### 5.3 When to use abstract classes

- You have an **is-a** relationship and shared code for the base.
- You must **force** children to supply specific behaviour.
- You need some shared state or non-virtual helpers as well as the contract.

**Advantages:** less complexity for the caller, less duplication, better security of internal design.

### 5.4 Abstraction vs encapsulation

| | Encapsulation | Abstraction |
| --- | --- | --- |
| Focus | Protecting **one object's** data | Hiding **how** something is done |
| Main tool | `private` + properties | `abstract` / interfaces |
| Question | Who can touch this field? | What does the user need to see? |

They complement each other: encapsulation is often how you implement an abstraction.

---

## 6. Interfaces

### 6.1 What an interface is

> An interface is a **contract**: only abstract members (methods, properties — no ordinary instance fields). Every class that implements it must provide the implementations.

```csharp
public interface IMovable
{
    void Move(int distance);     // public and abstract by default
}
```

Conventions and rules:

- Name starts with **`I`**: `IMovable`, `IReservable`.
- Members are **public abstract** by default; you cannot add `private` instance members (modern C# allows default interface methods in some cases, but stick to the lecture model while learning).
- No instance fields; properties and constants/statics are allowed as appropriate.
- A class can implement **multiple** interfaces: `class Robot : IMovable, IChargeable`.
- That is how C# gets **multiple inheritance of type** without the diamond problem.

### 6.2 Implementing

```csharp
public class Car : IMovable
{
    public void Move(int distance)
    {
        Console.WriteLine($"Car moved {distance} m");
    }
}
```

If you miss a member, you get a compile error — the contract is enforced.

### 6.3 Abstract class vs interface

| | Abstract class | Interface |
| --- | --- | --- |
| Members | Abstract **and** concrete | Contract (typically abstract) |
| Fields | Can have instance fields | No instance fields |
| Inheritance | One base class | Many interfaces |
| Use when | Shared implementation + is-a | Capability / role, multiple inheritance |

**When to choose which**

Default to an interface for defining capabilities; save abstract classes for sharing actual code among tightly coupled objects.

- **Abstract class** — a family of closely related objects (**is-a**). Example: `Dog` and `Cat` are both `Animal` and share fields like `Age` and methods like `Sleep()`.
- **Interface** — a capability across unrelated classes (**can-do**). Example: `Bird`, `Airplane` and `Superhero` are completely different, yet all can implement `IFlyable`.
- **Both** — shared state alongside flexible behavior. A class inherits its core foundation from one abstract class and adopts extra abilities from several interfaces.

### 6.4 Research: SOLID

The lecture ends with **SOLID** (Robert C. Martin) as a research topic:

1. **S**ingle Responsibility Principle  
2. **O**pen/Closed Principle  
3. **L**iskov Substitution Principle  
4. **I**nterface Segregation Principle  
5. **D**ependency Inversion Principle  

Find good and bad code examples for each — that is the gap between code that *runs* and code that *scales*.

---

## 7. If you know Java

| Java | C# | Note |
| --- | --- | --- |
| `extends` | `:` | `class Dog : Animal` |
| `implements` | `:` | Same colon for interfaces |
| `@Override` | `override` keyword | Required in C# on the overriding method |
| `abstract void f();` | `abstract void F();` | Same idea; no body |
| `final` class/method | `sealed` class/method | C# `sealed` replaces Java `final` for classes |
| Getters/setters | Properties `{ get; set; }` | C# properties are first-class |
| Interface methods (pre-8) | Interface members | Public abstract by default in both |
| Multiple interfaces | Multiple interfaces | Both allow; neither allows multiple class inheritance |
| `System.out.println` | `Console.WriteLine` | |
| `instanceof` | `is` / `as` | `if (device is Laptop laptop)` |

---

## 8. Common compiler errors

| Message | Cause | Fix |
| --- | --- | --- |
| `CS0534` | Concrete class does not implement abstract members | Implement or mark the class `abstract` |
| `CS0531` | Abstract member has a body | Abstract methods end with `;` only |
| `CS0117` | Cannot create an instance of an abstract class | Instantiate a concrete derived class |
| `CS0506` | `override` of a non-virtual/non-abstract member | Mark the base method `virtual` or `abstract` |
| `CS0115` | No suitable method to override | Signature mismatch, or base is not `virtual` |
| `CS0238` | `sealed` on a non-override | Only `sealed override` is legal on methods |
| `CS0737` | Interface member not implemented | Implement every interface member |
| `CS0528` | Current class cannot inherit from interface the same way | Check base list syntax |
| Cannot access private field | Outside the class | Use a property or method |

---

## 9. Summary

- **Encapsulation:** private fields, public properties, validation in setters; access modifiers control visibility.
- **Inheritance:** `:` base class; single/hierarchical/multilevel in C#; `sealed` stops extension; interfaces give multiple inheritance of type.
- **Polymorphism:** overloading (compile-time, different parameters) and overriding (runtime, `virtual` / `override`).
- **Abstraction:** `abstract` classes and methods; children must implement the contract; cannot instantiate the abstract base.
- **Interfaces:** contracts starting with `I`; implement many; no instance fields; power multiple inheritance of type.
- See [the workshop](Week%205%20Workshop%20-%20OOP%20Principles.md) for five tasks that use every one of these ideas.

---

## References

- [Previous week: Classes, Constructors, Methods and Debugging](../Week%204/Week%204%20Lecture%20Notes.md)
- [Previous week: Workshop 4](../Week%204/Week%204%20Workshop%20-%20Class%20Object%20Method%20Constructor.md)
- [Week 1: C# / Java syntax cheatsheet](../Week%201/CSharp-Java-Syntax-Cheatsheet.md)
- [Object-oriented programming (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/)
- [Properties (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties)
- [Inheritance (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/inheritance)
- [Polymorphism (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/polymorphism)
- [Abstract and sealed classes (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
- [Interfaces (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
