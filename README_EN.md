# Medical Laboratory Subscription Management System 🧪

## Project Overview

This project demonstrates how to build a medical laboratory subscription management system using **C#** and **Object-Oriented Programming (OOP)** concepts along with **Dependency Injection (DI)**.

## What Beginners Will Learn

1. **Object-Oriented Programming (OOP) Concepts**
2. **Interfaces and Inheritance**
3. **Dependency Injection (DI)**
4. **System Design Principles**
5. **Project Management in .NET**

## Project Structure 📁

```
learn/
├── Models/           # Data Models (Classes)
├── Interfaces/       # Interfaces
├── Services/         # Services
├── Program.cs        # Entry Point
└── learn.csproj     # Project Configuration
```

## Detailed Explanation 🔍

### 1. Project File (learn.csproj)

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>           <!-- Output type: Executable -->
    <TargetFramework>net9.0</TargetFramework>  <!-- .NET version used -->
    <ImplicitUsings>enable</ImplicitUsings>   <!-- Auto-import basic libraries -->
    <Nullable>enable</Nullable>               <!-- Enable null value checking -->
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.0.8" />
  </ItemGroup>
</Project>
```

**What this means:**
- `Exe`: The program will run as a standalone application
- `net9.0`: Latest .NET version (2024)
- `ImplicitUsings`: Provides automatic import of basic libraries like `System`
- `Nullable`: Helps detect null-related errors

### 2. Interfaces 🎯

#### ISubscription.cs
```csharp
public interface ISubscription
{
    string Name { get; }        // Subscription name
    decimal Price { get; }      // Price
    void ShowDetails();         // Show details
}
```

**What is an Interface?**
- An interface is a "contract" that defines what a class must contain
- Any class that wants to use this interface must implement these methods
- Helps separate definition from implementation

### 3. Models 🏗️

#### Customer.cs
```csharp
public class Customer
{
    public string Name { get; set; }                    // Customer name
    public ISubscription Subscription { get; set; }     // Subscription type
    
    public void ShowCustomerInfo()                      // Show customer info
    {
        Console.WriteLine($"\nCustomer: {Name}");
        Subscription.ShowDetails();
    }
}
```

**What this means:**
- `Customer` is a class representing a customer
- `Subscription` is of type `ISubscription` - this is an example of **Polymorphism**
- The subscription can be any type that implements the `ISubscription` interface

#### SubscriptionPackage.cs (Abstract Class)
```csharp
public abstract class SubscriptionPackage : ISubscription
{
    public string Name { get; protected set; }           // Protected - can only be modified by derived classes
    public decimal Price { get; protected set; }
    public int DurationMonths { get; protected set; }   // Subscription duration in months
    
    public virtual void ShowDetails()                    // virtual = can be overridden by derived classes
    {
        Console.WriteLine($"{Name} - {DurationMonths} months - Price: {Price} EGP");
    }
}
```

**What does abstract mean?**
- Cannot create an object from this class directly
- Must have a derived class that inherits from it
- Provides common implementation for derived classes

#### Derived Classes

**MonthlySubscription.cs:**
```csharp
public class MonthlySubscription : SubscriptionPackage
{
    public MonthlySubscription()
    {
        Name = "Monthly Subscription";
        DurationMonths = 1;
        Price = 500;
    }
}
```

**QuarterlySubscription.cs:**
```csharp
public class QuarterlySubscription : SubscriptionPackage
{
    public QuarterlySubscription()
    {
        Name = "Quarterly Subscription";
        DurationMonths = 3;
        Price = 1200;
    }
}
```

**YearlySubscription.cs:**
```csharp
public class YearlySubscription : SubscriptionPackage
{
    public YearlySubscription()
    {
        Name = "Yearly Subscription";
        DurationMonths = 12;
        Price = 4000;
    }
}
```

**SingleTest.cs:**
```csharp
public class SingleTest : ISubscription
{
    public string TestName { get; set; }     // Test name
    public decimal TestPrice { get; set; }   // Test price
    
    public string Name => $"Single Test: {TestName}";    // Computed property
    public decimal Price => TestPrice;
    
    public void ShowDetails()
    {
        Console.WriteLine($"{Name} - Price: {Price} EGP");
    }
}
```

**Important Note:** `SingleTest` inherits directly from `ISubscription`, while other classes inherit from `SubscriptionPackage`

### 4. Services ⚙️

#### ILabService.cs
```csharp
public interface ILabService
{
    void AddCustomer(Customer customer);     // Add customer
    void ShowAllCustomers();                // Show all customers
}
```

#### LabService.cs
```csharp
public class LabService : ILabService
{
    private readonly List<Customer> _customers;    // Private customer list
    
    public LabService()
    {
        _customers = new List<Customer>();         // Create empty list
    }
    
    public void AddCustomer(Customer customer)
    {
        _customers.Add(customer);                  // Add customer to list
    }
    
    public void ShowAllCustomers()
    {
        foreach (var c in _customers)              // Show each customer
        {
            c.ShowCustomerInfo();
        }
    }
}
```

### 5. Main Program (Program.cs) 🚀

```csharp
class Program
{
    static void Main(string[] args)
    {
        // Setup DI Container
        var serviceProvider = new ServiceCollection()
            .AddScoped<ILabService, LabService>()    // Bind interface to implementation
            .BuildServiceProvider();
        
        var labService = serviceProvider.GetService<ILabService>();
        
        // Add different customers
        labService.AddCustomer(new Customer
        {
            Name = "Ali",
            Subscription = new SingleTest { TestName = "Blood Test", TestPrice = 150 }
        });
        
        // ... other customers
        
        labService.ShowAllCustomers();               // Show results
    }
}
```

## Key Concepts to Understand 🎓

### 1. Inheritance
- `SubscriptionPackage` is the base class
- `MonthlySubscription`, `QuarterlySubscription`, `YearlySubscription` inherit from it
- Derived classes get all properties and methods from the base class

### 2. Polymorphism
- `Customer.Subscription` can be any type implementing `ISubscription`
- When calling `ShowDetails()`, the appropriate method is executed based on subscription type

### 3. Dependency Injection
- `Program` doesn't know `LabService` directly
- Only knows `ILabService`
- `ServiceCollection` creates objects and binds them

### 4. Abstraction
- `ISubscription` hides implementation details
- `Program` works with the interface, not the implementation

## How to Start Learning? 📚

### Level 1: Basic Concepts
1. Learn about **Classes and Objects** in C#
2. Understand **Properties and Methods**
3. Learn about **Constructors**

### Level 2: Advanced Concepts
1. **Inheritance**
2. **Interfaces**
3. **Polymorphism**

### Level 3: Design Patterns
1. **Dependency Injection**
2. **Service Pattern**
3. **Repository Pattern**

## Suggested Exercises 💪

1. **Add a new subscription type** like `WeeklySubscription`
2. **Add discounts** for yearly subscriptions
3. **Add expiration dates** for subscriptions
4. **Add renewal capabilities** for subscriptions

## How to Run the Project 🖥️

```bash
# In project directory
dotnet run

# Or to build the project
dotnet build

# Or to build and run
dotnet run --configuration Release
```

## Expected Output 📊

```
Customer: Ali
Single Test: Blood Test - Price: 150 EGP

Customer: Sara
Monthly Subscription - 1 months - Price: 500 EGP

Customer: Omar
Quarterly Subscription - 3 months - Price: 1200 EGP

Customer: Mona
Yearly Subscription - 12 months - Price: 4000 EGP
```

## Tips for Beginners 💡

1. **Start reading code** from `Program.cs` then move to other files
2. **Try changing values** like prices and names
3. **Add `Console.WriteLine`** in different places to understand program flow
4. **Use Debugger** in Visual Studio Code to see values during execution
5. **Write comments** in your language to explain what you understand

## Additional Learning Resources 🌐

- [Microsoft Learn - C#](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [C# Tutorial for Beginners](https://www.youtube.com/watch?v=gfkTfcpWqAY)
- [Object-Oriented Programming Concepts](https://www.geeksforgeeks.org/object-oriented-programming-oops-concepts-in-java/)

---

**Remember:** Learning comes through practice! Try modifying the code and adding new features. 🚀
