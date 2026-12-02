# Task 7 — How Constructors Help Software Development

**Option chosen:** Option A — How constructors help software development

---

## 1. Object Initialization

A **constructor** is a special method that runs automatically when an object is created with `new`. Its job is to give every field a valid starting value before the object is used.

In **Task 4**, I used two constructors in the `Player` class:

```csharp
Player defaultPlayer = new Player();                    // default constructor
Player configuredPlayer = new Player("Amina", 3, 100);  // parameterised constructor
```

- `new Player()` gives the player sensible default values.
- `new Player("Amina", 3, 100)` sets the name, level and health in one step.

Without a constructor, a programmer could create an object and forget to set a field. That field would keep C#'s default value (`null`, `0` or `false`), which is a common source of bugs.

---

## 2. Code Reliability

If a class only provides a constructor that **requires** certain values, it becomes impossible to create an incomplete object. The constructor can also **check** those values and reject bad ones:

```csharp
public class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string owner, decimal openingBalance)
    {
        if (string.IsNullOrWhiteSpace(owner))
            throw new ArgumentException("Owner is required.");

        if (openingBalance < 0)
            throw new ArgumentException("Opening balance cannot be negative.");

        Owner = owner;
        Balance = openingBalance;
    }
}
```

Because of this, a `BankAccount` can never exist with no owner or a negative balance.

---

## 3. Maintainability

All setup logic sits in **one place**: the constructor. If the initialization rules change (for example, every new player should start with 150 health instead of 100), the change is made **once** in the constructor, not at every place in the program where a `Player` is created.

---

## 4. Real-World Use Cases

| # | Class | What the constructor requires | Why it is essential |
|---|-------|-------------------------------|---------------------|
| 1 | `BankAccount` | Owner name and opening balance | Rejects negative balances, so an account never starts in an invalid state |
| 2 | `GameCharacter` / `Player` | Name, level and health | A character can never appear in the game with zero health or no name (see Task 4) |
| 3 | Database `Connection` | A validated connection string | Fails early with a clear error, instead of crashing later when a query runs |

---

## 5. Summary

Constructors make sure objects start in a **valid state**, stop incomplete objects from being created, and keep all setup code in **one place**. This makes programs more reliable and easier to maintain.

---

## Resources

- Microsoft Learn — [Constructors (C# programming guide)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- Microsoft Learn — [Objects: create instances of types](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/objects)
- Microsoft Learn — [Object-oriented programming (C#)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/)
- Week 4 Lecture Notes (module materials)
