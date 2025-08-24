// استيراد المكتبات المطلوبة
using LabSubscriptions.Interfaces;  // لاستخدام واجهة ISubscription
using System;                       // لاستخدام Console.WriteLine

// تعريف مساحة الأسماء للنماذج
namespace LabSubscriptions.Models
{
    // ===== كلاس SingleTest: يمثل فحص طبي واحد =====
    //
    // هذا الكلاس مختلف عن باقي أنواع الاشتراكات:
    // 1. لا يرث من SubscriptionPackage
    // 2. يطبق واجهة ISubscription مباشرة
    // 3. له خصائص خاصة (TestName, TestPrice)
    // 4. يستخدم خصائص محسوبة (Computed Properties)
    //
    // : ISubscription: يعني أن هذا الكلاس يطبق واجهة ISubscription
    public class SingleTest : ISubscription
    {
        // ===== الخصائص الخاصة (Specific Properties) =====
        
        // خاصية TestName: اسم الفحص الطبي
        // string: نوع بيانات للنص
        // { get; set; }: يمكن قراءتها وتعديلها
        public string TestName { get; set; }
        
        // خاصية TestPrice: سعر الفحص الطبي
        // decimal: نوع بيانات للعملة (أدق من float)
        public decimal TestPrice { get; set; }
        
        // ===== الخصائص المطلوبة من الواجهة (Interface Properties) =====
        
        // خاصية Name: اسم الاشتراك (مطلوبة من ISubscription)
        // =>: expression-bodied property - خاصية محسوبة
        // $"Single Test: {TestName}": نص ديناميكي يجمع "Single Test:" مع اسم الفحص
        // مثال: إذا كان TestName = "Blood Test"، ستكون النتيجة "Single Test: Blood Test"
        public string Name => $"Single Test: {TestName}";
        
        // خاصية Price: سعر الاشتراك (مطلوبة من ISubscription)
        // =>: خاصية محسوبة تعيد قيمة TestPrice مباشرة
        // هذا يعني أن سعر الفحص هو نفسه سعر الاشتراك
        public decimal Price => TestPrice;
        
        // ===== الطرق المطلوبة من الواجهة (Interface Methods) =====
        
        // طريقة ShowDetails: عرض تفاصيل الفحص (مطلوبة من ISubscription)
        // void: لا تعيد قيمة
        // public: يمكن استدعاؤها من أي مكان
        public void ShowDetails()
        {
            // طباعة تفاصيل الفحص
            // {Name}: اسم الفحص (مثل "Single Test: Blood Test")
            // {Price}: سعر الفحص (مثل 150)
            // EGP: العملة (جنيه مصري)
            Console.WriteLine($"{Name} - Price: {Price} EGP");
        }
    }
}
