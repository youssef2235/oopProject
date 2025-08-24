# مشروع نظام الاشتراكات في المختبر الطبي 🧪

## نظرة عامة على المشروع

هذا المشروع يوضح كيفية بناء نظام إدارة الاشتراكات في مختبر طبي باستخدام **C#** ومفاهيم **Object-Oriented Programming (OOP)** و **Dependency Injection (DI)**.

## ما الذي سيتعلمه المبتدئ من هذا المشروع؟

1. **مفاهيم البرمجة كائنية التوجه (OOP)**
2. **الواجهات (Interfaces) والوراثة (Inheritance)**
3. **حقن التبعيات (Dependency Injection)**
4. **تصميم الأنظمة (System Design)**
5. **إدارة المشاريع في .NET**

## هيكل المشروع 📁

```
learn/
├── Models/           # نماذج البيانات (Classes)
├── Interfaces/       # الواجهات (Interfaces)
├── Services/         # الخدمات (Services)
├── Program.cs        # نقطة البداية
└── learn.csproj     # ملف إعدادات المشروع
```

## شرح كل جزء بالتفصيل 🔍

### 1. ملف المشروع (learn.csproj)

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>           <!-- نوع المخرجات: تطبيق تنفيذي -->
    <TargetFramework>net9.0</TargetFramework>  <!-- إصدار .NET المستخدم -->
    <ImplicitUsings>enable</ImplicitUsings>   <!-- استيراد تلقائي للمكتبات الأساسية -->
    <Nullable>enable</Nullable>               <!-- تفعيل فحص القيم الفارغة -->
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.0.8" />
  </ItemGroup>
</Project>
```

**ما معنى هذا؟**
- `Exe`: يعني أن البرنامج سيعمل كتطبيق مستقل
- `net9.0`: أحدث إصدار من .NET (2024)
- `ImplicitUsings`: يوفر استيراد تلقائي للمكتبات الأساسية مثل `System`
- `Nullable`: يساعد في اكتشاف الأخطاء المتعلقة بالقيم الفارغة

### 2. الواجهات (Interfaces) 🎯

#### ISubscription.cs
```csharp
public interface ISubscription
{
    string Name { get; }        // اسم الاشتراك
    decimal Price { get; }      // السعر
    void ShowDetails();         // عرض التفاصيل
}
```

**ما هي الواجهة؟**
- الواجهة هي "عقد" يحدد ما يجب أن يحتويه الكلاس
- أي كلاس يريد استخدام هذه الواجهة يجب أن يطبق هذه الطرق
- تساعد في فصل التعريف عن التنفيذ

### 3. النماذج (Models) 🏗️

#### Customer.cs
```csharp
public class Customer
{
    public string Name { get; set; }                    // اسم العميل
    public ISubscription Subscription { get; set; }     // نوع الاشتراك
    
    public void ShowCustomerInfo()                      // عرض معلومات العميل
    {
        Console.WriteLine($"\nCustomer: {Name}");
        Subscription.ShowDetails();
    }
}
```

**ما معنى هذا؟**
- `Customer` هو كلاس يمثل العميل
- `Subscription` من نوع `ISubscription` - هذا مثال على **التعدد الشكلي (Polymorphism)**
- يمكن أن يكون الاشتراك أي نوع يطبق الواجهة `ISubscription`

#### SubscriptionPackage.cs (كلاس مجرد)
```csharp
public abstract class SubscriptionPackage : ISubscription
{
    public string Name { get; protected set; }           // محمي - يمكن تعديله من الكلاسات الفرعية فقط
    public decimal Price { get; protected set; }
    public int DurationMonths { get; protected set; }   // مدة الاشتراك بالأشهر
    
    public virtual void ShowDetails()                    // virtual = يمكن تجاوزه في الكلاسات الفرعية
    {
        Console.WriteLine($"{Name} - {DurationMonths} months - Price: {Price} EGP");
    }
}
```

**ما معنى abstract؟**
- لا يمكن إنشاء كائن من هذا الكلاس مباشرة
- يجب أن يكون هناك كلاس فرعي يرث منه
- يوفر تنفيذ مشترك للكلاسات الفرعية

#### الكلاسات الفرعية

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
    public MonthlySubscription()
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
    public string TestName { get; set; }     // اسم الفحص
    public decimal TestPrice { get; set; }   // سعر الفحص
    
    public string Name => $"Single Test: {TestName}";    // خاصية محسوبة
    public decimal Price => TestPrice;
    
    public void ShowDetails()
    {
        Console.WriteLine($"{Name} - Price: {Price} EGP");
    }
}
```

**ملاحظة مهمة:** `SingleTest` يرث من `ISubscription` مباشرة، بينما باقي الكلاسات ترث من `SubscriptionPackage`

### 4. الخدمات (Services) ⚙️

#### ILabService.cs
```csharp
public interface ILabService
{
    void AddCustomer(Customer customer);     // إضافة عميل
    void ShowAllCustomers();                // عرض جميع العملاء
}
```

#### LabService.cs
```csharp
public class LabService : ILabService
{
    private readonly List<Customer> _customers;    // قائمة خاصة بالعملاء
    
    public LabService()
    {
        _customers = new List<Customer>();         // إنشاء قائمة فارغة
    }
    
    public void AddCustomer(Customer customer)
    {
        _customers.Add(customer);                  // إضافة عميل للقائمة
    }
    
    public void ShowAllCustomers()
    {
        foreach (var c in _customers)              // عرض كل عميل
        {
            c.ShowCustomerInfo();
        }
    }
}
```

### 5. البرنامج الرئيسي (Program.cs) 🚀

```csharp
class Program
{
    static void Main(string[] args)
    {
        // إعداد DI Container
        var serviceProvider = new ServiceCollection()
            .AddScoped<ILabService, LabService>()    // ربط الواجهة بالتنفيذ
            .BuildServiceProvider();
        
        var labService = serviceProvider.GetService<ILabService>();
        
        // إضافة عملاء مختلفين
        labService.AddCustomer(new Customer
        {
            Name = "Ali",
            Subscription = new SingleTest { TestName = "Blood Test", TestPrice = 150 }
        });
        
        // ... باقي العملاء
        
        labService.ShowAllCustomers();               // عرض النتيجة
    }
}
```

## مفاهيم مهمة يجب فهمها 🎓

### 1. الوراثة (Inheritance)
- `SubscriptionPackage` هو الكلاس الأساسي
- `MonthlySubscription`, `QuarterlySubscription`, `YearlySubscription` ترث منه
- الكلاسات الفرعية تحصل على كل الخصائص والطرق من الكلاس الأساسي

### 2. التعدد الشكلي (Polymorphism)
- `Customer.Subscription` يمكن أن يكون أي نوع يطبق `ISubscription`
- عند استدعاء `ShowDetails()`، سيتم تنفيذ الطريقة المناسبة حسب نوع الاشتراك

### 3. حقن التبعيات (Dependency Injection)
- `Program` لا يعرف `LabService` مباشرة
- يعرف فقط `ILabService`
- `ServiceCollection` تقوم بإنشاء الكائنات وربطها

### 4. التجريد (Abstraction)
- `ISubscription` تخفي تفاصيل التنفيذ
- `Program` يعمل مع الواجهة وليس التنفيذ

## كيف تبدأ في التعلم؟ 📚

### المستوى الأول: فهم الأساسيات
1. اقرأ عن **Classes و Objects** في C#
2. فهم **Properties و Methods**
3. تعلم **Constructors**

### المستوى الثاني: مفاهيم متقدمة
1. **Inheritance** (الوراثة)
2. **Interfaces** (الواجهات)
3. **Polymorphism** (التعدد الشكلي)

### المستوى الثالث: أنماط التصميم
1. **Dependency Injection**
2. **Service Pattern**
3. **Repository Pattern**

## تمارين مقترحة 💪

1. **أضف نوع اشتراك جديد** مثل `WeeklySubscription`
2. **أضف خصم** للاشتراكات السنوية
3. **أضف تاريخ انتهاء** للاشتراكات
4. **أضف إمكانية تجديد** الاشتراكات

## كيفية تشغيل المشروع 🖥️

```bash
# في مجلد المشروع
dotnet run

# أو لبناء المشروع
dotnet build

# أو لبناء وتشغيل
dotnet run --configuration Release
```

## النتيجة المتوقعة 📊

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

## نصائح للمبتدئين 💡

1. **ابدأ بقراءة الكود** من `Program.cs` ثم انتقل للملفات الأخرى
2. **جرب تغيير القيم** مثل الأسعار والأسماء
3. **أضف `Console.WriteLine`** في أماكن مختلفة لفهم تدفق البرنامج
4. **استخدم Debugger** في Visual Studio Code لرؤية القيم أثناء التنفيذ
5. **اكتب تعليقات** باللغة العربية لشرح ما تفهمه

## موارد إضافية للتعلم 🌐

- [Microsoft Learn - C#](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [C# Tutorial for Beginners](https://www.youtube.com/watch?v=gfkTfcpWqAY)
- [Object-Oriented Programming Concepts](https://www.geeksforgeeks.org/object-oriented-programming-oops-concepts-in-java/)

---

**تذكر:** التعلم يأتي بالممارسة! جرب تعديل الكود وإضافة ميزات جديدة. 🚀
