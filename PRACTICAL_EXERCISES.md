# تمارين عملية للمبتدئين 💪

## التمرين الأول: إضافة نوع اشتراك جديد 🆕

### المطلوب
أضف نوع اشتراك جديد يسمى `WeeklySubscription` (اشتراك أسبوعي).

### الخطوات
1. أنشئ ملف جديد `Models/WeeklySubscription.cs`
2. اجعل الكلاس يرث من `SubscriptionPackage`
3. اضبط السعر ليكون 150 جنيه
4. اضبط المدة لتكون 1 أسبوع (0.25 شهر)

### الحل المقترح
```csharp
// Models/WeeklySubscription.cs
namespace LabSubscriptions.Models
{
    public class WeeklySubscription : SubscriptionPackage
    {
        public WeeklySubscription()
        {
            Name = "اشتراك أسبوعي";
            DurationMonths = 1; // 1 شهر
            Price = 150;
        }
        
        public override void ShowDetails()
        {
            Console.WriteLine($"{Name} - {DurationMonths} شهر - السعر: {Price} جنيه (أسبوع واحد)");
        }
    }
}
```

### اختبار التمرين
```csharp
// في Program.cs، أضف:
labService.AddCustomer(new Customer
{
    Name = "أحمد",
    Subscription = new WeeklySubscription()
});
```

## التمرين الثاني: إضافة خصم للاشتراكات السنوية 💰

### المطلوب
أضف خصم 15% للاشتراكات السنوية.

### الخطوات
1. عدل كلاس `YearlySubscription`
2. أضف حساب الخصم
3. اعرض السعر قبل وبعد الخصم

### الحل المقترح
```csharp
// Models/YearlySubscription.cs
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
        decimal discount = Price * 0.15m; // خصم 15%
        decimal finalPrice = Price - discount;
        
        Console.WriteLine($"{Name} - {DurationMonths} شهر");
        Console.WriteLine($"السعر الأصلي: {Price} جنيه");
        Console.WriteLine($"الخصم: {discount} جنيه");
        Console.WriteLine($"السعر بعد الخصم: {finalPrice} جنيه");
    }
}
```

## التمرين الثالث: إضافة تاريخ انتهاء للاشتراكات 📅

### المطلوب
أضف تاريخ بداية وانتهاء للاشتراكات.

### الخطوات
1. عدل كلاس `SubscriptionPackage`
2. أضف خاصية `StartDate`
3. أضف خاصية محسوبة `EndDate`
4. عدل طريقة `ShowDetails`

### الحل المقترح
```csharp
// Models/SubscriptionPackage.cs
public abstract class SubscriptionPackage : ISubscription
{
    public string Name { get; protected set; }
    public decimal Price { get; protected set; }
    public int DurationMonths { get; protected set; }
    public DateTime StartDate { get; set; }
    
    // خاصية محسوبة
    public DateTime EndDate => StartDate.AddMonths(DurationMonths);
    
    public virtual void ShowDetails()
    {
        Console.WriteLine($"{Name} - {DurationMonths} شهر - السعر: {Price} جنيه");
        Console.WriteLine($"تاريخ البداية: {StartDate:dd/MM/yyyy}");
        Console.WriteLine($"تاريخ الانتهاء: {EndDate:dd/MM/yyyy}");
        
        // حساب الأيام المتبقية
        int daysLeft = (EndDate - DateTime.Now).Days;
        if (daysLeft > 0)
            Console.WriteLine($"الأيام المتبقية: {daysLeft} يوم");
        else
            Console.WriteLine("الاشتراك منتهي الصلاحية");
    }
}
```

### تحديث الكلاسات الفرعية
```csharp
// في كل كلاس فرعي، أضف:
public MonthlySubscription()
{
    Name = "اشتراك شهري";
    DurationMonths = 1;
    Price = 500;
    StartDate = DateTime.Now; // تاريخ البداية هو اليوم
}
```

## التمرين الرابع: إضافة إمكانية تجديد الاشتراك 🔄

### المطلوب
أضف إمكانية تجديد الاشتراكات.

### الخطوات
1. عدل واجهة `ISubscription`
2. أضف طرق للتجديد
3. نفذ التجديد في الكلاسات

### الحل المقترح
```csharp
// Interfaces/ISubscription.cs
public interface ISubscription
{
    string Name { get; }
    decimal Price { get; }
    void ShowDetails();
    bool CanRenew { get; }
    decimal RenewalPrice { get; }
    void Renew();
}
```

```csharp
// Models/SubscriptionPackage.cs
public abstract class SubscriptionPackage : ISubscription
{
    // ... الكود السابق ...
    
    public virtual bool CanRenew => DateTime.Now < EndDate;
    public virtual decimal RenewalPrice => Price * 0.8m; // خصم 20% للتجديد
    
    public virtual void Renew()
    {
        if (!CanRenew)
        {
            Console.WriteLine("لا يمكن تجديد الاشتراك - انتهت صلاحيته");
            return;
        }
        
        StartDate = DateTime.Now;
        Console.WriteLine($"تم تجديد الاشتراك! تاريخ الانتهاء الجديد: {EndDate:dd/MM/yyyy}");
    }
}
```

## التمرين الخامس: إضافة نظام نقاط 🎯

### المطلوب
أضف نظام نقاط للعملاء.

### الخطوات
1. عدل كلاس `Customer`
2. أضف خاصية `Points`
3. أضف طرق لكسب واستخدام النقاط

### الحل المقترح
```csharp
// Models/Customer.cs
public class Customer
{
    public string Name { get; set; }
    public ISubscription Subscription { get; set; }
    public int Points { get; private set; } = 0;
    
    public void ShowCustomerInfo()
    {
        Console.WriteLine($"\nالعميل: {Name}");
        Console.WriteLine($"النقاط: {Points}");
        Subscription?.ShowDetails();
    }
    
    public void EarnPoints(int amount)
    {
        Points += amount;
        Console.WriteLine($"تم إضافة {amount} نقطة! إجمالي النقاط: {Points}");
    }
    
    public bool UsePoints(int amount)
    {
        if (Points >= amount)
        {
            Points -= amount;
            Console.WriteLine($"تم استخدام {amount} نقطة. النقاط المتبقية: {Points}");
            return true;
        }
        
        Console.WriteLine("نقاط غير كافية!");
        return false;
    }
    
    public void AddPointsFromSubscription()
    {
        if (Subscription != null)
        {
            int points = (int)(Subscription.Price / 100); // نقطة واحدة لكل 100 جنيه
            EarnPoints(points);
        }
    }
}
```

## التمرين السادس: إضافة أنواع فحوصات متعددة 🧪

### المطلوب
أضف أنواع مختلفة من الفحوصات.

### الخطوات
1. أنشئ كلاس أساسي `MedicalTest`
2. أنشئ كلاسات فرعية لأنواع الفحوصات
3. عدل `SingleTest` ليستخدم النظام الجديد

### الحل المقترح
```csharp
// Models/MedicalTest.cs
public abstract class MedicalTest
{
    public string TestName { get; set; }
    public decimal BasePrice { get; set; }
    public string Category { get; set; }
    public int DurationMinutes { get; set; }
    
    public abstract decimal CalculatePrice();
    
    public virtual void ShowTestInfo()
    {
        Console.WriteLine($"فحص: {TestName}");
        Console.WriteLine($"الفئة: {Category}");
        Console.WriteLine($"المدة: {DurationMinutes} دقيقة");
        Console.WriteLine($"السعر: {CalculatePrice()} جنيه");
    }
}

// Models/BloodTest.cs
public class BloodTest : MedicalTest
{
    public BloodTest()
    {
        TestName = "فحص دم شامل";
        BasePrice = 150;
        Category = "فحوصات الدم";
        DurationMinutes = 30;
    }
    
    public override decimal CalculatePrice()
    {
        return BasePrice;
    }
}

// Models/UrineTest.cs
public class UrineTest : MedicalTest
{
    public UrineTest()
    {
        TestName = "فحص بول";
        BasePrice = 80;
        Category = "فحوصات البول";
        DurationMinutes = 15;
    }
    
    public override decimal CalculatePrice()
    {
        return BasePrice;
    }
}

// تحديث SingleTest
public class SingleTest : ISubscription
{
    public MedicalTest Test { get; set; }
    
    public string Name => $"فحص واحد: {Test?.TestName}";
    public decimal Price => Test?.CalculatePrice() ?? 0;
    
    public void ShowDetails()
    {
        Test?.ShowTestInfo();
    }
}
```

## التمرين السابع: إضافة تقارير 📊

### المطلوب
أضف تقارير للخدمة.

### الخطوات
1. عدل واجهة `ILabService`
2. أضف طرق لتوليد التقارير
3. نفذ التقارير في `LabService`

### الحل المقترح
```csharp
// Services/ILabService.cs
public interface ILabService
{
    void AddCustomer(Customer customer);
    void ShowAllCustomers();
    void GenerateRevenueReport();
    void GenerateSubscriptionReport();
    void GenerateCustomerReport();
}
```

```csharp
// Services/LabService.cs
public class LabService : ILabService
{
    // ... الكود السابق ...
    
    public void GenerateRevenueReport()
    {
        decimal totalRevenue = _customers.Sum(c => c.Subscription.Price);
        Console.WriteLine("\n=== تقرير الإيرادات ===");
        Console.WriteLine($"إجمالي الإيرادات: {totalRevenue} جنيه");
        Console.WriteLine($"عدد العملاء: {_customers.Count}");
        Console.WriteLine($"متوسط الإيرادات لكل عميل: {totalRevenue / _customers.Count:F2} جنيه");
    }
    
    public void GenerateSubscriptionReport()
    {
        Console.WriteLine("\n=== تقرير الاشتراكات ===");
        
        var subscriptionTypes = _customers
            .GroupBy(c => c.Subscription.GetType().Name)
            .Select(g => new { Type = g.Key, Count = g.Count() });
            
        foreach (var type in subscriptionTypes)
        {
            Console.WriteLine($"{type.Type}: {type.Count} عميل");
        }
    }
    
    public void GenerateCustomerReport()
    {
        Console.WriteLine("\n=== تقرير العملاء ===");
        
        var topCustomers = _customers
            .OrderByDescending(c => c.Subscription.Price)
            .Take(3);
            
        Console.WriteLine("أفضل 3 عملاء:");
        foreach (var customer in topCustomers)
        {
            Console.WriteLine($"{customer.Name}: {customer.Subscription.Price} جنيه");
        }
    }
}
```

## التمرين الثامن: إضافة نظام تنبيهات 🔔

### المطلوب
أضف نظام تنبيهات للاشتراكات.

### الخطوات
1. أنشئ كلاس `NotificationService`
2. أضف طرق لإرسال تنبيهات
3. ربط النظام بالخدمة

### الحل المقترح
```csharp
// Services/INotificationService.cs
public interface INotificationService
{
    void SendExpiryWarning(Customer customer, int daysLeft);
    void SendRenewalReminder(Customer customer);
    void SendWelcomeMessage(Customer customer);
}

// Services/NotificationService.cs
public class NotificationService : INotificationService
{
    public void SendExpiryWarning(Customer customer, int daysLeft)
    {
        Console.WriteLine($"⚠️ تنبيه: {customer.Name}، اشتراكك سينتهي خلال {daysLeft} يوم");
    }
    
    public void SendRenewalReminder(Customer customer)
    {
        Console.WriteLine($"🔄 تذكير: {customer.Name}، يمكنك تجديد اشتراكك الآن!");
    }
    
    public void SendWelcomeMessage(Customer customer)
    {
        Console.WriteLine($"🎉 مرحباً {customer.Name}! شكراً لاشتراكك معنا");
    }
}
```

## التمرين التاسع: إضافة قاعدة بيانات بسيطة 💾

### المطلوب
أضف حفظ واسترجاع البيانات.

### الخطوات
1. أنشئ كلاس `FileStorageService`
2. أضف طرق لحفظ واسترجاع البيانات
3. ربط النظام بالخدمة

### الحل المقترح
```csharp
// Services/IFileStorageService.cs
public interface IFileStorageService
{
    void SaveCustomers(List<Customer> customers);
    List<Customer> LoadCustomers();
}

// Services/FileStorageService.cs
public class FileStorageService : IFileStorageService
{
    private const string FilePath = "customers.json";
    
    public void SaveCustomers(List<Customer> customers)
    {
        try
        {
            var json = JsonSerializer.Serialize(customers, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            File.WriteAllText(FilePath, json);
            Console.WriteLine("تم حفظ البيانات بنجاح");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"خطأ في حفظ البيانات: {ex.Message}");
        }
    }
    
    public List<Customer> LoadCustomers()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                var customers = JsonSerializer.Deserialize<List<Customer>>(json);
                Console.WriteLine("تم تحميل البيانات بنجاح");
                return customers ?? new List<Customer>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"خطأ في تحميل البيانات: {ex.Message}");
        }
        
        return new List<Customer>();
    }
}
```

## التمرين العاشر: إنشاء واجهة مستخدم تفاعلية 🖥️

### المطلوب
أضف قائمة تفاعلية للمستخدم.

### الخطوات
1. أنشئ كلاس `UserInterface`
2. أضف قائمة خيارات
3. ربط النظام بالبرنامج الرئيسي

### الحل المقترح
```csharp
// Services/UserInterface.cs
public class UserInterface
{
    private readonly ILabService _labService;
    
    public UserInterface(ILabService labService)
    {
        _labService = labService;
    }
    
    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== نظام إدارة الاشتراكات ===");
            Console.WriteLine("1. إضافة عميل جديد");
            Console.WriteLine("2. عرض جميع العملاء");
            Console.WriteLine("3. تقرير الإيرادات");
            Console.WriteLine("4. تقرير الاشتراكات");
            Console.WriteLine("5. خروج");
            Console.Write("اختر رقم العملية: ");
            
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    AddNewCustomer();
                    break;
                case "2":
                    _labService.ShowAllCustomers();
                    break;
                case "3":
                    _labService.GenerateRevenueReport();
                    break;
                case "4":
                    _labService.GenerateSubscriptionReport();
                    break;
                case "5":
                    Console.WriteLine("شكراً لاستخدام النظام!");
                    return;
                default:
                    Console.WriteLine("اختيار غير صحيح!");
                    break;
            }
        }
    }
    
    private void AddNewCustomer()
    {
        Console.Write("اسم العميل: ");
        var name = Console.ReadLine();
        
        Console.WriteLine("نوع الاشتراك:");
        Console.WriteLine("1. فحص واحد");
        Console.WriteLine("2. اشتراك شهري");
        Console.WriteLine("3. اشتراك ربع سنوي");
        Console.WriteLine("4. اشتراك سنوي");
        
        Console.Write("اختر نوع الاشتراك: ");
        var subscriptionChoice = Console.ReadLine();
        
        ISubscription subscription = subscriptionChoice switch
        {
            "1" => new SingleTest { TestName = "فحص دم", TestPrice = 150 },
            "2" => new MonthlySubscription(),
            "3" => new QuarterlySubscription(),
            "4" => new YearlySubscription(),
            _ => new MonthlySubscription()
        };
        
        var customer = new Customer
        {
            Name = name,
            Subscription = subscription
        };
        
        _labService.AddCustomer(customer);
        Console.WriteLine("تم إضافة العميل بنجاح!");
    }
}
```

## كيفية اختبار التمارين 🧪

### 1. ابدأ بتمرين واحد
- لا تحاول حل كل التمارين مرة واحدة
- ابدأ بالتمرين الأول
- تأكد أنه يعمل قبل الانتقال للتمرين التالي

### 2. اختبر كل خطوة
```bash
dotnet build  # تأكد من عدم وجود أخطاء
dotnet run    # جرب البرنامج
```

### 3. استخدم Debugger
- ضع breakpoints في النقاط المهمة
- راقب القيم أثناء التنفيذ
- تأكد من صحة المنطق

### 4. اكتب تعليقات
```csharp
// هذا الكود يحسب الخصم
decimal discount = Price * 0.15m;
// ثم يحسب السعر النهائي
decimal finalPrice = Price - discount;
```

## نصائح لحل التمارين 💡

### 1. اقرأ المطلوب بعناية
- فهم المتطلبات أولاً
- اكتب خطة بسيطة
- ابدأ بالتنفيذ

### 2. استخدم Google
- ابحث عن أمثلة مشابهة
- اقرأ الوثائق الرسمية
- لا تخف من طلب المساعدة

### 3. جرب وأخطئ
- كل خطأ يعلمك شيئاً جديداً
- لا تستسلم عند أول مشكلة
- استخدم `Console.WriteLine` للتصحيح

### 4. احتفظ بنسخة احتياطية
```bash
git add .
git commit -m "قبل التمرين الجديد"
```

---

**تذكر:** الممارسة هي أفضل طريقة للتعلم! 🚀
