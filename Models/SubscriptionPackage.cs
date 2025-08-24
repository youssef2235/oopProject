// استيراد المكتبات المطلوبة
using LabSubscriptions.Interfaces;  // لاستخدام واجهة ISubscription
using System;                       // لاستخدام Console.WriteLine

// تعريف مساحة الأسماء للنماذج
namespace LabSubscriptions.Models
{
    // ===== كلاس SubscriptionPackage المجرد (Abstract Class) =====
    //
    // ما هو الكلاس المجرد؟
    // - كلاس لا يمكن إنشاء كائن منه مباشرة
    // - يجب أن يكون هناك كلاس فرعي يرث منه
    // - يوفر تنفيذ مشترك للكلاسات الفرعية
    //
    // لماذا نستخدم الكلاسات المجردة؟
    // 1. تجنب تكرار الكود - الكلاسات الفرعية ترث التنفيذ المشترك
    // 2. إجبار الكلاسات الفرعية على تطبيق طرق معينة
    // 3. تنظيم الكود بشكل منطقي
    //
    // abstract: كلمة مفتاحية تعني أن هذا كلاس مجرد
    // : ISubscription: يعني أن هذا الكلاس يطبق واجهة ISubscription
    public abstract class SubscriptionPackage : ISubscription
    {
        // ===== الخصائص (Properties) =====
        
        // خاصية Name: اسم الاشتراك
        // protected set: يمكن تعديلها من الكلاسات الفرعية فقط
        // هذا يضمن أن الكلاسات الفرعية يمكنها ضبط الاسم
        public string Name { get; protected set; }
        
        // خاصية Price: سعر الاشتراك
        // protected set: يمكن تعديلها من الكلاسات الفرعية فقط
        public decimal Price { get; protected set; }
        
        // خاصية DurationMonths: مدة الاشتراك بالأشهر
        // int: نوع بيانات للأرقام الصحيحة
        public int DurationMonths { get; protected set; }
        
        // ===== الطرق (Methods) =====
        
        // طريقة ShowDetails: عرض تفاصيل الاشتراك
        // virtual: يمكن تجاوزها (override) في الكلاسات الفرعية
        // هذا يسمح للكلاسات الفرعية بتخصيص طريقة العرض
        public virtual void ShowDetails()
        {
            // طباعة تفاصيل الاشتراك
            // {0}: placeholder للقيمة الأولى (Name)
            // {1}: placeholder للقيمة الثانية (DurationMonths)
            // {2}: placeholder للقيمة الثالثة (Price)
            // F0: تنسيق السعر بدون أرقام عشرية
            Console.WriteLine($"{Name} - {DurationMonths} months - Price: {Price} EGP");
        }
    }
}
