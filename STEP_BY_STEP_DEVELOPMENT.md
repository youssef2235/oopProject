# تطوير المشروع خطوة بخطوة 🚀

## المرحلة الأولى: فهم المتطلبات 📋

### ما الذي نريد بناءه؟
نظام إدارة الاشتراكات في مختبر طبي يتيح:
- إضافة عملاء جدد
- اختيار نوع الاشتراك (شهري، ربع سنوي، سنوي، فحص واحد)
- عرض معلومات العملاء واشتراكاتهم

## المرحلة الثانية: تصميم النظام 🎨

### 1. تحديد الكيانات (Entities)
```
Customer (العميل)
├── Name (الاسم)
└── Subscription (الاشتراك)

Subscription (الاشتراك)
├── Name (الاسم)
├── Price (السعر)
└── ShowDetails() (عرض التفاصيل)
```

### 2. تحديد العلاقات
- كل عميل له اشتراك واحد
- أنواع مختلفة من الاشتراكات
- كل نوع اشتراك له خصائص مختلفة

## المرحلة الثالثة: البدء بالكود 💻

### الخطوة 1: إنشاء المشروع
```bash
dotnet new console -n LabSubscriptions
cd LabSubscriptions
```

### الخطوة 2: إنشاء الكلاس الأساسي للعميل
```csharp
// Models/Customer.cs
public class Customer
{
    public string Name { get; set; }
    public string Subscription { get; set; }  // سنطور هذا لاحقاً
    
    public void ShowCustomerInfo()
    {
        Console.WriteLine($"العميل: {Name}");
        Console.WriteLine($"الاشتراك: {Subscription}");
    }
}
```

### الخطوة 3: إنشاء كلاس بسيط للاشتراك
```csharp
// Models/Subscription.cs
public class Subscription
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    
    public void ShowDetails()
    {
        Console.WriteLine($"{Name} - السعر: {Price} جنيه");
    }
}
```

### الخطوة 4: تحديث كلاس العميل
```csharp
// Models/Customer.cs
public class Customer
{
    public string Name { get; set; }
    public Subscription Subscription { get; set; }  // الآن من نوع Subscription
    
    public void ShowCustomerInfo()
    {
        Console.WriteLine($"\nالعميل: {Name}");
        Subscription.ShowDetails();
    }
}
```

### الخطوة 5: إنشاء الخدمة الأساسية
```csharp
// Services/LabService.cs
public class LabService
{
    private List<Customer> customers = new List<Customer>();
    
    public void AddCustomer(Customer customer)
    {
        customers.Add(customer);
    }
    
    public void ShowAllCustomers()
    {
        foreach (var customer in customers)
        {
            customer.ShowCustomerInfo();
        }
    }
}
```

### الخطوة 6: البرنامج الرئيسي البسيط
```csharp
// Program.cs
class Program
{
    static void Main(string[] args)
    {
        var labService = new LabService();
        
        // إضافة عميل
        var customer = new Customer
        {
            Name = "علي",
            Subscription = new Subscription
            {
                Name = "اشتراك شهري",
                Price = 500
            }
        };
        
        labService.AddCustomer(customer);
        labService.ShowAllCustomers();
    }
}
```

## المرحلة الرابعة: تطوير النظام 🔧

### الخطوة 7: إدخال الواجهات (Interfaces)
```csharp
// Interfaces/ISubscription.cs
public interface ISubscription
{
    string Name { get; }
    decimal Price { get; }
    void ShowDetails();
}
```

**لماذا الواجهات؟**
- تسمح بتعدد أنواع الاشتراكات
- تجعل النظام مرناً وقابلاً للتوسع
- تسهل الاختبار والصيانة

### الخطوة 8: تحديث كلاس Subscription
```csharp
// Models/Subscription.cs
public class Subscription : ISubscription
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    
    public virtual void ShowDetails()
    {
        Console.WriteLine($"{Name} - السعر: {Price} جنيه");
    }
}
```

### الخطوة 9: إنشاء أنواع مختلفة من الاشتراكات
```csharp
// Models/MonthlySubscription.cs
public class MonthlySubscription : Subscription
{
    public MonthlySubscription()
    {
        Name = "اشتراك شهري";
        Price = 500;
    }
}

// Models/YearlySubscription.cs
public class YearlySubscription : Subscription
{
    public YearlySubscription()
    {
        Name = "اشتراك سنوي";
        Price = 4000;
    }
    
    public override void ShowDetails()
    {
        Console.WriteLine($"{Name} - السعر: {Price} جنيه (توفير 2000 جنيه!)");
    }
}
```

### الخطوة 10: تحديث كلاس العميل
```csharp
// Models/Customer.cs
public class Customer
{
    public string Name { get; set; }
    public ISubscription Subscription { get; set; }  // الآن من نوع الواجهة
    
    public void ShowCustomerInfo()
    {
        Console.WriteLine($"\nالعميل: {Name}");
        Subscription.ShowDetails();
    }
}
```

## المرحلة الخامسة: إدخال حقن التبعيات 💉

### الخطوة 11: إنشاء واجهة للخدمة
```csharp
// Services/ILabService.cs
public interface ILabService
{
    void AddCustomer(Customer customer);
    void ShowAllCustomers();
}
```

### الخطوة 12: تحديث الخدمة
```csharp
// Services/LabService.cs
public class LabService : ILabService
{
    private readonly List<Customer> _customers;
    
    public LabService()
    {
        _customers = new List<Customer>();
    }
    
    public void AddCustomer(Customer customer)
    {
        _customers.Add(customer);
    }
    
    public void ShowAllCustomers()
    {
        foreach (var customer in _customers)
        {
            customer.ShowCustomerInfo();
        }
    }
}
```

### الخطوة 13: إعداد DI Container
```csharp
// Program.cs
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static void Main(string[] args)
    {
        // إعداد DI Container
        var serviceProvider = new ServiceCollection()
            .AddScoped<ILabService, LabService>()
            .BuildServiceProvider();
        
        var labService = serviceProvider.GetService<ILabService>();
        
        // باقي الكود...
    }
}
```

## المرحلة السادسة: إضافة ميزات متقدمة 🚀

### الخطوة 14: إضافة كلاس مجرد
```csharp
// Models/SubscriptionPackage.cs
public abstract class SubscriptionPackage : ISubscription
{
    public string Name { get; protected set; }
    public decimal Price { get; protected set; }
    public int DurationMonths { get; protected set; }
    
    public virtual void ShowDetails()
    {
        Console.WriteLine($"{Name} - {DurationMonths} شهر - السعر: {Price} جنيه");
    }
}
```

### الخطوة 15: تحديث أنواع الاشتراكات
```csharp
// Models/MonthlySubscription.cs
public class MonthlySubscription : SubscriptionPackage
{
    public MonthlySubscription()
    {
        Name = "اشتراك شهري";
        DurationMonths = 1;
        Price = 500;
    }
}

// Models/QuarterlySubscription.cs
public class QuarterlySubscription : SubscriptionPackage
{
    public QuarterlySubscription()
    {
        Name = "اشتراك ربع سنوي";
        DurationMonths = 3;
        Price = 1200;
    }
}

// Models/YearlySubscription.cs
public class YearlySubscription : SubscriptionPackage
{
    public YearlySubscription()
    {
        Name = "اشتراك سنوي";
        DurationMonths = 12;
        Price = 4000;
    }
}
```

### الخطوة 16: إضافة نوع خاص (SingleTest)
```csharp
// Models/SingleTest.cs
public class SingleTest : ISubscription
{
    public string TestName { get; set; }
    public decimal TestPrice { get; set; }
    
    public string Name => $"فحص واحد: {TestName}";
    public decimal Price => TestPrice;
    
    public void ShowDetails()
    {
        Console.WriteLine($"{Name} - السعر: {Price} جنيه");
    }
}
```

## المرحلة السابعة: اختبار النظام 🧪

### الخطوة 17: إضافة عملاء مختلفين
```csharp
// Program.cs
// إضافة عملاء مختلفين
labService.AddCustomer(new Customer
{
    Name = "علي",
    Subscription = new SingleTest { TestName = "فحص دم", TestPrice = 150 }
});

labService.AddCustomer(new Customer
{
    Name = "سارة",
    Subscription = new MonthlySubscription()
});

labService.AddCustomer(new Customer
{
    Name = "عمر",
    Subscription = new QuarterlySubscription()
});

labService.AddCustomer(new Customer
{
    Name = "منى",
    Subscription = new YearlySubscription()
});

// عرض النتيجة
labService.ShowAllCustomers();
```

## المرحلة الثامنة: تحسينات إضافية ✨

### الخطوة 18: إضافة التحقق من صحة البيانات
```csharp
// Models/Customer.cs
public class Customer
{
    private string _name;
    public string Name 
    { 
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("الاسم لا يمكن أن يكون فارغاً");
            _name = value;
        }
    }
    
    public ISubscription Subscription { get; set; }
    
    public void ShowCustomerInfo()
    {
        Console.WriteLine($"\nالعميل: {Name}");
        Subscription?.ShowDetails();  // فحص null
    }
}
```

### الخطوة 19: إضافة إدارة الأخطاء
```csharp
// Services/LabService.cs
public class LabService : ILabService
{
    private readonly List<Customer> _customers;
    
    public LabService()
    {
        _customers = new List<Customer>();
    }
    
    public void AddCustomer(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));
            
        if (_customers.Any(c => c.Name == customer.Name))
            throw new InvalidOperationException($"العميل {customer.Name} موجود بالفعل");
            
        _customers.Add(customer);
    }
    
    public void ShowAllCustomers()
    {
        if (!_customers.Any())
        {
            Console.WriteLine("لا يوجد عملاء حالياً");
            return;
        }
        
        foreach (var customer in _customers)
        {
            customer.ShowCustomerInfo();
        }
    }
}
```

## المرحلة التاسعة: اختبار نهائي 🎯

### الخطوة 20: تشغيل المشروع
```bash
dotnet run
```

**النتيجة المتوقعة:**
```
العميل: علي
فحص واحد: فحص دم - السعر: 150 جنيه

العميل: سارة
اشتراك شهري - 1 شهر - السعر: 500 جنيه

العميل: عمر
اشتراك ربع سنوي - 3 شهر - السعر: 1200 جنيه

العميل: منى
اشتراك سنوي - 12 شهر - السعر: 4000 جنيه
```

## تمارين للتطوير 💪

### التمرين 1: إضافة خصم للاشتراكات السنوية
```csharp
public class YearlySubscription : SubscriptionPackage
{
    public YearlySubscription()
    {
        Name = "اشتراك سنوي";
        DurationMonths = 12;
        Price = 4000;
    }
    
    public override void ShowDetails()
    {
        decimal discount = Price * 0.1m; // خصم 10%
        decimal finalPrice = Price - discount;
        Console.WriteLine($"{Name} - {DurationMonths} شهر - السعر: {finalPrice} جنيه (خصم: {discount} جنيه)");
    }
}
```

### التمرين 2: إضافة تاريخ انتهاء للاشتراكات
```csharp
public abstract class SubscriptionPackage : ISubscription
{
    public string Name { get; protected set; }
    public decimal Price { get; protected set; }
    public int DurationMonths { get; protected set; }
    public DateTime StartDate { get; set; }
    
    public DateTime EndDate => StartDate.AddMonths(DurationMonths);
    
    public virtual void ShowDetails()
    {
        Console.WriteLine($"{Name} - {DurationMonths} شهر - السعر: {Price} جنيه");
        Console.WriteLine($"تاريخ البداية: {StartDate:dd/MM/yyyy}");
        Console.WriteLine($"تاريخ الانتهاء: {EndDate:dd/MM/yyyy}");
    }
}
```

### التمرين 3: إضافة إمكانية تجديد الاشتراك
```csharp
public interface ISubscription
{
    string Name { get; }
    decimal Price { get; }
    void ShowDetails();
    bool CanRenew { get; }
    decimal RenewalPrice { get; }
}
```

## نصائح للتطوير 🎯

### 1. ابدأ بسيطاً
- لا تحاول بناء كل شيء مرة واحدة
- ابدأ بنموذج بسيط يعمل
- ثم أضف الميزات تدريجياً

### 2. استخدم التعليقات
- اكتب تعليقات باللغة العربية
- اشرح لماذا فعلت شيئاً معيناً
- لا تشرح ما يفعله الكود (هذا واضح)

### 3. اختبر كل خطوة
- بعد كل تعديل، تأكد أن البرنامج يعمل
- استخدم `Console.WriteLine` لرؤية ما يحدث
- لا تنتقل للخطوة التالية حتى تعمل الحالية

### 4. استخدم Git
```bash
git init
git add .
git commit -m "المرحلة الأولى: إنشاء كلاس العميل الأساسي"
```

### 5. اقرأ الكود
- اقرأ الكود بصوت عالٍ
- اشرح لنفسك ما يفعله كل جزء
- إذا لم تستطع شرحه، فهذا يعني أنك لا تفهمه

---

**تذكر:** التطوير عملية تدريجية. كل خطوة تبني على السابقة! 🏗️
