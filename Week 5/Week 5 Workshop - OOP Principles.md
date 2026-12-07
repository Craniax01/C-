# Workshop 5 — OOP Principles

**Module:** CS6004NI Application Development
**Duration:** 90 minutes of student tasks (20-minute teacher debrief + 10-minute review = 120-minute session)

In this workshop you will build **one console project** covering the four pillars of OOP plus a combined exercise. Complete all five tasks **individually**, in the order given. Tasks 1–5 add code to the same project.

> The concepts are explained in [Week 5 Lecture Notes.md](Week%205%20Lecture%20Notes.md). The finished project is at `OOPPrinciples/`, and the full solution is reproduced at the end of this document for checking.

---

## Task overview

| Task | Topic | Time |
| --- | --- | --- |
| 1 | Encapsulation — `BankAccount` private fields and properties | 20 min |
| 2 | Inheritance — `Vehicle` base, `Car` and `Motorcycle` | 20 min |
| 3 | Polymorphism — `Printer` overloading + `Teacher` overriding | 20 min |
| 4 | Abstraction — abstract `Vehicle`, `Car` and `Bike` | 20 min |
| 5 | OOP combined — `ElectronicDevice` hierarchy and `ElectronicsStore` | 20 min |

---

## Before you start

1. Open a terminal in the `Week 5` folder (`/Users/rocco/Documents/C#/Week 5` on this machine).
2. Run exactly this command:

   ```bash
   dotnet new console -n OOPPrinciples --framework net10.0
   ```

3. Open `OOPPrinciples/Program.cs`. Replace the template line, `Console.WriteLine("Hello, World!");`, with the structure below:

   ```csharp
   namespace OOPPrinciples
   {
       class Program
       {
           static void Main()
           {
               // Add Task 1 to Task 5 here, in this order.
           }
       }
   }
   ```

4. Keep the namespace exactly as shown. Add each new class as a **separate file** in the project folder.

5. **Name clashes:** Tasks 2 and 4 both use `Vehicle` and `Car`. This solution puts Task 2 types in namespace `OOPPrinciples.VehicleDemo` and Task 4 types in `OOPPrinciples.AbstractionDemo`. If you put everything in one namespace, rename one set (e.g. `AbstractVehicle`) or use the two namespaces as below.

6. Build after each task with `dotnet build` from the `OOPPrinciples` folder, or run everything at the end with:

   ```bash
   dotnet run --project OOPPrinciples/OOPPrinciples.csproj
   ```

---

## Task 1 — Encapsulation (BankAccount) — 20 minutes

**Goal:** hide balance behind private fields and properties; validate deposits and withdrawals.

### Requirements (from the slides)

1. Private fields `accountNumber` and `balance`.
2. Public property `AccountNumber` — **get only** (value passed in the constructor).
3. Public property `Balance` — **get**; **private set** that rejects negative or zero values.
4. Methods `Deposit(double amount)` and `Withdraw(double amount)` change the private `balance`, with conditions that verify amounts.
5. In `Program.cs`: create an object, display the account number, deposit, withdraw, print remaining balance.

### Step 1 — Create `BankAccount.cs`

```csharp
namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        // TODO 3: public string AccountNumber { get; }
        // TODO 4: public double Balance { get; private set; } with validation in set
        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
    }
}
```

### Step 2 — Fill in the class

<details>
<summary>Hint — BankAccount.cs</summary>

```csharp
namespace OOPPrinciples
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;

            if (openingBalance <= 0)
            {
                Console.WriteLine("Opening balance must be positive. Setting balance to 0.");
                balance = 0;
            }
            else
            {
                balance = openingBalance;
            }
        }

        public string AccountNumber
        {
            get { return accountNumber; }
        }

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

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit rejected: amount must be positive.");
                return;
            }

            balance = balance + amount;
            Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal rejected: amount must be positive.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Withdrawal rejected: insufficient funds.");
                return;
            }

            balance = balance - amount;
            Console.WriteLine($"Withdrew {amount:C}. New balance: {balance:C}");
        }
    }
}
```

`AccountNumber` has no setter — callers can read it but not change it after construction. `Balance` uses a private setter so only this class assigns the field (here via `Deposit` / `Withdraw` directly on `balance`, which bypasses the property setter but still validates in the methods).

</details>

### Step 3 — Use it in `Program.cs`

```csharp
// ---- Task 1 ----
BankAccount account = new BankAccount("ACC-1001", 500);
Console.WriteLine($"Account: {account.AccountNumber}, Balance: {account.Balance:C}");

account.Deposit(250);
account.Withdraw(100);
account.Withdraw(1000);   // should be rejected
account.Deposit(-50);     // should be rejected

Console.WriteLine($"Final balance: {account.Balance:C}");
Console.WriteLine();
```

### Step 4 — Check your work

```text
Account: ACC-1001, Balance: NPR500.00
Deposited NPR250.00. New balance: NPR750.00
Withdrew NPR100.00. New balance: NPR650.00
Withdrawal rejected: insufficient funds.
Deposit rejected: amount must be positive.
Final balance: NPR650.00
```

- ☐ `accountNumber` and `balance` are `private`.
- ☐ `AccountNumber` has only `get`.
- ☐ `Balance` has `private set` with validation.
- ☐ Over-withdraw and negative deposit are rejected.
- ☐ You cannot write `account.Balance = -1` from `Main` (try it — compile error).

---

## Task 2 — Inheritance (Vehicle / Car / Motorcycle) — 20 minutes

**Goal:** one base class, two derived classes, overridden `DisplayInfo()`, and reuse of base methods.

### Requirements

1. Base class `Vehicle`: properties `Brand`, `Speed`; methods `Start()`, `Stop()`, `DisplayInfo()`.
2. Derived `Car` and `Motorcycle`, each with one unique field (e.g. `Seats` for Car).
3. Override `DisplayInfo()` and also show the unique field.
4. In `Program.cs`: create both objects, call base methods, demonstrate code reuse.

### Step 1 — Create `VehicleDemo.cs` (or split files)

```csharp
namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        // TODO 1: Brand, Speed
        // TODO 2: Start(), Stop(), DisplayInfo()
    }

    public class Car : Vehicle
    {
        // TODO 3: unique field Seats; override DisplayInfo()
    }

    public class Motorcycle : Vehicle
    {
        // TODO 4: unique field (e.g. HasFairing); override DisplayInfo()
    }
}
```

### Step 2 — Fill in the hierarchy

<details>
<summary>Hint — VehicleDemo.cs</summary>

```csharp
namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        public string Brand = "";
        public double Speed;

        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} has stopped.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Vehicle — Brand: {Brand}, Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        public int Seats;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Car, Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool HasFairing;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Motorcycle, Fairing: {HasFairing}");
        }
    }
}
```

`base.DisplayInfo()` reuses the parent's line before adding the child-specific line. `virtual` on the base method is required before `override` will compile.

</details>

### Step 3 — Use the hierarchy

```csharp
// ---- Task 2 ----
VehicleDemo.Car car = new VehicleDemo.Car();
car.Brand = "Toyota";
car.Speed = 180;
car.Seats = 5;

VehicleDemo.Motorcycle motorcycle = new VehicleDemo.Motorcycle();
motorcycle.Brand = "Yamaha";
motorcycle.Speed = 220;
motorcycle.HasFairing = true;

car.Start();          // inherited from Vehicle
car.DisplayInfo();    // overridden in Car
car.Stop();

motorcycle.Start();
motorcycle.DisplayInfo();
motorcycle.Stop();
Console.WriteLine();
```

### Step 4 — Check your work

```text
Toyota is starting.
Vehicle — Brand: Toyota, Speed: 180 km/h
Type: Car, Seats: 5
Toyota has stopped.

Yamaha is starting.
Vehicle — Brand: Yamaha, Speed: 220 km/h
Type: Motorcycle, Fairing: True
Yamaha has stopped.
```

- ☐ `Car` and `Motorcycle` use `:` to inherit from `Vehicle`.
- ☐ `Start()` and `Stop()` are **not** rewritten in the children.
- ☐ Both children `override DisplayInfo()`.
- ☐ Each child has at least one unique field.

---

## Task 3 — Polymorphism (Printer + Teacher) — 20 minutes

**Goal:** demonstrate method overloading (compile-time) and method overriding (runtime), including a non-overridable method.

### Part A — Printer overloading (10 minutes)

Create `Printer.cs`:

```csharp
namespace OOPPrinciples
{
    public class Printer
    {
        // TODO 1: Print(string message)
        // TODO 2: Print(int number)
        // TODO 3: Print(string message, int count) — print message count times
    }
}
```

<details>
<summary>Hint — Printer.cs</summary>

```csharp
public class Printer
{
    public void Print(string message)
    {
        Console.WriteLine(message);
    }

    public void Print(int number)
    {
        Console.WriteLine(number);
    }

    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}
```

</details>

Call all three from `Main`:

```csharp
// ---- Task 3a ----
Printer printer = new Printer();
printer.Print("Hello from Print(string)");
printer.Print(42);
printer.Print("Repeat me", 3);
Console.WriteLine();
```

### Part B — Teacher overriding (10 minutes)

Create `Teacher.cs`:

```csharp
namespace OOPPrinciples
{
    public class Teacher
    {
        // TODO 1: property Name
        // TODO 2: virtual Teaching() printing "Teacher teaches in English"
        // TODO 3: SalaryInfo() that cannot be overridden by any child
        //         (omit virtual — non-virtual methods cannot be overridden)
    }

    public class NepaliTeacher : Teacher
    {
        // TODO 4: override Teaching()
    }

    public class EnglishTeacher : Teacher
    {
        // TODO 5: do NOT override Teaching() — inherit it
    }
}
```

<details>
<summary>Hint — Teacher.cs</summary>

```csharp
public class Teacher
{
    public string Name = "";

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Not virtual: child classes cannot override this.
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("NepaliTeacher teaches in Nepali");
    }
}

public class EnglishTeacher : Teacher
{
    // Teaching() is not overridden — inherits the base behaviour.
}
```

> **Lecture vs C#:** the slides sometimes say `sealed` to mean "cannot be overridden". In C#, `sealed` only applies to a method that is already an `override`. A method that is never `virtual` simply cannot be overridden — that is the usual way to implement "SalaryInfo cannot be overridden".

</details>

```csharp
// ---- Task 3b ----
NepaliTeacher nepali = new NepaliTeacher();
nepali.Name = "Hari";
nepali.Teaching();
nepali.SalaryInfo();

EnglishTeacher english = new EnglishTeacher();
english.Name = "Emma";
english.Teaching();       // inherited — not overridden
english.SalaryInfo();
Console.WriteLine();
```

### Check your work

```text
Hello from Print(string)
42
Repeat me
Repeat me
Repeat me

NepaliTeacher teaches in Nepali
Hari: salary information cannot be overridden by child classes.
Teacher teaches in English
Emma: salary information cannot be overridden by child classes.
```

- ☐ Three `Print` overloads compile and all are called.
- ☐ `Teaching()` differs between NepaliTeacher and EnglishTeacher.
- ☐ Trying to `override SalaryInfo()` in a child produces a compile error.

---

## Task 4 — Abstraction (abstract Vehicle) — 20 minutes

**Goal:** abstract methods force child implementations; a concrete method is shared as-is.

### Requirements

1. Abstract class `Vehicle` with abstract `StartEngine()` and `StopEngine()`.
2. Concrete method `Display()` printing `"This is a vehicle"`.
3. Derived `Car` and `Bike` implement both engine methods with suitable messages.
4. In `Program.cs`, create both objects and call `Display()`, `StartEngine()`, `StopEngine()`.

### Step 1 — Create `AbstractionVehicle.cs`

```csharp
namespace OOPPrinciples.AbstractionDemo
{
    public abstract class Vehicle
    {
        // TODO 1: abstract void StartEngine();
        // TODO 2: abstract void StopEngine();
        // TODO 3: void Display() => "This is a vehicle"
    }

    public class Car : Vehicle
    {
        // TODO 4: implement both abstract methods
    }

    public class Bike : Vehicle
    {
        // TODO 5: implement both abstract methods
    }
}
```

### Step 2 — Fill in the classes

<details>
<summary>Hint — AbstractionVehicle.cs</summary>

```csharp
namespace OOPPrinciples.AbstractionDemo
{
    public abstract class Vehicle
    {
        public abstract void StartEngine();
        public abstract void StopEngine();

        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started: vroom!");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped.");
        }
    }

    public class Bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started: brum-brum!");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }
}
```

`new Vehicle()` would be a compile error — the class is incomplete on purpose. Both children must override **both** abstract methods or they stay abstract too.

</details>

### Step 3 — Call through the concrete types

```csharp
// ---- Task 4 ----
AbstractionDemo.Car abstractCar = new AbstractionDemo.Car();
AbstractionDemo.Bike abstractBike = new AbstractionDemo.Bike();

abstractCar.Display();
abstractCar.StartEngine();
abstractCar.StopEngine();
Console.WriteLine();

abstractBike.Display();
abstractBike.StartEngine();
abstractBike.StopEngine();
Console.WriteLine();
```

### Step 4 — Check your work

```text
This is a vehicle
Car engine started: vroom!
Car engine stopped.

This is a vehicle
Bike engine started: brum-brum!
Bike engine stopped.
```

- ☐ `Vehicle` is `abstract` and cannot be instantiated.
- ☐ Abstract methods have no body (semicolon only).
- ☐ `Display()` is shared and not overridden.
- ☐ Both children override both engine methods.

---

## Task 5 — OOP combined (ElectronicDevice + ElectronicsStore) — 20 minutes

**Goal:** combine encapsulation, inheritance, abstraction and polymorphism in one small system.

### Part 1 — Abstract `ElectronicDevice`

```csharp
namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        // TODO 1: private fields brand, price (encapsulation)
        // TODO 2: public properties Brand and Price (get; private set or get-only)
        // TODO 3: constructor initializing Brand and Price
        // TODO 4: abstract void ShowInfo();
    }
}
```

### Part 2 — Derived `Laptop` and `Smartphone`

| Class | Extra method | `ShowInfo()` |
| --- | --- | --- |
| `Laptop : ElectronicDevice` | `TurnOnBattery()` | Print laptop details |
| `Smartphone : ElectronicDevice` | `EnableCamera()` | Print smartphone details |

### Part 3 — `ElectronicsStore`

```csharp
public class ElectronicsStore
{
    // TODO: List<ElectronicDevice> devices
    // AddDevice(ElectronicDevice device)
    // RemoveDevice(ElectronicDevice device)
    // ShowAllDeviceDetails() — call ShowInfo() for each;
    //   downcast and call child-specific methods too (Laptop / Smartphone)
}
```

### Part 4 — Main method

1. Create an `ElectronicsStore`.
2. Create `Laptop` and `Smartphone` with brand and price.
3. Add them to the store.
4. Call `ShowAllDeviceDetails()` and show child-specific behaviour.

<details>
<summary>Hint — full ElectronicDevice.cs</summary>

```csharp
namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        private string brand = "";
        private double price;

        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }

        public string Brand
        {
            get { return brand; }
            private set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            private set { price = value; }
        }

        public abstract void ShowInfo();
    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery mode is on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop | Brand: {Brand} | Price: {Price:C}");
        }
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone | Brand: {Brand} | Price: {Price:C}");
        }
    }

    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Added: {device.Brand}");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed: {device.Brand}");
            }
            else
            {
                Console.WriteLine($"Device not found: {device.Brand}");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("--- All devices ---");
            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                // Downcast to call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
            }
        }
    }
}
```

`base(brand, price)` runs the abstract class constructor first. `is Laptop laptop` is pattern matching: if the device is a laptop, give it a typed name and call the child method.

</details>

```csharp
// ---- Task 5 ----
ElectronicsStore store = new ElectronicsStore();

Laptop laptop = new Laptop("Dell", 999.99);
Smartphone phone = new Smartphone("Samsung", 699.50);

store.AddDevice(laptop);
store.AddDevice(phone);
store.ShowAllDeviceDetails();

store.RemoveDevice(phone);
store.ShowAllDeviceDetails();
```

### Check your work

```text
Added: Dell
Added: Samsung
--- All devices ---
Laptop | Brand: Dell | Price: NPR999.99
Dell laptop battery mode is on.
Smartphone | Brand: Samsung | Price: NPR699.50
Samsung smartphone camera enabled.
Removed: Samsung
--- All devices ---
Laptop | Brand: Dell | Price: NPR999.99
Dell laptop battery mode is on.
```

- ☐ `ElectronicDevice` is abstract with encapsulated brand/price.
- ☐ Both children override `ShowInfo()` and add a unique method.
- ☐ Store holds `ElectronicDevice` references (polymorphism).
- ☐ Child-specific methods run only after a downcast / pattern match.

---

## Full solution

The files below are the completed version in `OOPPrinciples/`. Compare them with your own work after you have attempted each task.

### `OOPPrinciples.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>OOPPrinciples</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

### `BankAccount.cs`

```csharp
namespace OOPPrinciples
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;

            if (openingBalance <= 0)
            {
                Console.WriteLine("Opening balance must be positive. Setting balance to 0.");
                balance = 0;
            }
            else
            {
                balance = openingBalance;
            }
        }

        public string AccountNumber
        {
            get { return accountNumber; }
        }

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

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit rejected: amount must be positive.");
                return;
            }

            balance = balance + amount;
            Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal rejected: amount must be positive.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Withdrawal rejected: insufficient funds.");
                return;
            }

            balance = balance - amount;
            Console.WriteLine($"Withdrew {amount:C}. New balance: {balance:C}");
        }
    }
}
```

### `VehicleDemo.cs`

```csharp
namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        public string Brand = "";
        public double Speed;

        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} has stopped.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Vehicle — Brand: {Brand}, Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        public int Seats;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Car, Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool HasFairing;

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Motorcycle, Fairing: {HasFairing}");
        }
    }
}
```

### `Printer.cs`

```csharp
namespace OOPPrinciples
{
    public class Printer
    {
        public void Print(string message)
        {
            Console.WriteLine(message);
        }

        public void Print(int number)
        {
            Console.WriteLine(number);
        }

        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(message);
            }
        }
    }
}
```

### `Teacher.cs`

```csharp
namespace OOPPrinciples
{
    public class Teacher
    {
        public string Name = "";

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Not virtual: child classes cannot override this.
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("NepaliTeacher teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
        // Teaching() is not overridden — inherits the base behaviour.
    }
}
```

### `AbstractionVehicle.cs`

```csharp
namespace OOPPrinciples.AbstractionDemo
{
    public abstract class Vehicle
    {
        public abstract void StartEngine();
        public abstract void StopEngine();

        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started: vroom!");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped.");
        }
    }

    public class Bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started: brum-brum!");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }
}
```

### `ElectronicDevice.cs`

```csharp
namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        private string brand = "";
        private double price;

        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }

        public string Brand
        {
            get { return brand; }
            private set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            private set { price = value; }
        }

        public abstract void ShowInfo();
    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery mode is on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop | Brand: {Brand} | Price: {Price:C}");
        }
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone | Brand: {Brand} | Price: {Price:C}");
        }
    }

    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Added: {device.Brand}");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed: {device.Brand}");
            }
            else
            {
                Console.WriteLine($"Device not found: {device.Brand}");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("--- All devices ---");
            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                // Downcast to call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
            }
        }
    }
}
```

### `Program.cs`

```csharp
namespace OOPPrinciples
{
    using AbstractionDemo;
    using VehicleDemo;

    class Program
    {
        static void Main()
        {
            // ---- Task 1: Encapsulation (BankAccount) ----
            BankAccount account = new BankAccount("ACC-1001", 500);
            Console.WriteLine($"Account: {account.AccountNumber}, Balance: {account.Balance:C}");

            account.Deposit(250);
            account.Withdraw(100);
            account.Withdraw(1000);   // should be rejected
            account.Deposit(-50);     // should be rejected

            Console.WriteLine($"Final balance: {account.Balance:C}");
            Console.WriteLine();

            // ---- Task 2: Inheritance (Vehicle / Car / Motorcycle) ----
            VehicleDemo.Car car = new VehicleDemo.Car();
            car.Brand = "Toyota";
            car.Speed = 180;
            car.Seats = 5;

            VehicleDemo.Motorcycle motorcycle = new VehicleDemo.Motorcycle();
            motorcycle.Brand = "Yamaha";
            motorcycle.Speed = 220;
            motorcycle.HasFairing = true;

            car.Start();
            car.DisplayInfo();
            car.Stop();
            Console.WriteLine();

            motorcycle.Start();
            motorcycle.DisplayInfo();
            motorcycle.Stop();
            Console.WriteLine();

            // ---- Task 3: Polymorphism (Printer overloading) ----
            Printer printer = new Printer();
            printer.Print("Hello from Print(string)");
            printer.Print(42);
            printer.Print("Repeat me", 3);
            Console.WriteLine();

            // ---- Task 3b: Polymorphism (Teacher overriding) ----
            NepaliTeacher nepali = new NepaliTeacher();
            nepali.Name = "Hari";
            nepali.Teaching();
            nepali.SalaryInfo();

            EnglishTeacher english = new EnglishTeacher();
            english.Name = "Emma";
            english.Teaching();       // inherited — not overridden
            english.SalaryInfo();
            Console.WriteLine();

            // ---- Task 4: Abstraction (abstract Vehicle) ----
            AbstractionDemo.Car abstractCar = new AbstractionDemo.Car();
            AbstractionDemo.Bike abstractBike = new AbstractionDemo.Bike();

            abstractCar.Display();
            abstractCar.StartEngine();
            abstractCar.StopEngine();
            Console.WriteLine();

            abstractBike.Display();
            abstractBike.StartEngine();
            abstractBike.StopEngine();
            Console.WriteLine();

            // ---- Task 5: OOP combined (ElectronicDevice / ElectronicsStore) ----
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 999.99);
            Smartphone phone = new Smartphone("Samsung", 699.50);

            store.AddDevice(laptop);
            store.AddDevice(phone);
            store.ShowAllDeviceDetails();

            store.RemoveDevice(phone);
            store.ShowAllDeviceDetails();
        }
    }
}
```
