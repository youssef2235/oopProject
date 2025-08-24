// تعريف مساحة الأسماء للنماذج
namespace LabSubscriptions.Models
{
    // ===== كلاس MonthlySubscription: يمثل الاشتراك الشهري =====
    //
    // هذا الكلاس يرث من SubscriptionPackage:
    // - يحصل على كل الخصائص والطرق من الكلاس الأساسي
    // - يمكنه تعديل الخصائص المحمية (protected)
    // - يمكنه تجاوز الطرق الافتراضية (virtual)
    //
    // : SubscriptionPackage: يعني أن هذا الكلاس يرث من SubscriptionPackage
    // هذا مثال على الوراثة (Inheritance)
    public class MonthlySubscription : SubscriptionPackage
    {
        // ===== المُنشئ (Constructor) =====
        //
        // المُنشئ: دالة خاصة تُستدعى عند إنشاء كائن جديد
        // نفس اسم الكلاس: MonthlySubscription
        // public: يمكن استدعاؤها من أي مكان
        // (): لا تأخذ معاملات
        public MonthlySubscription()
        {
            // ===== ضبط قيم الخصائص الموروثة =====
            
            // Name: اسم الاشتراك (موروث من SubscriptionPackage)
            // يمكن تعديله لأن set محمي (protected)
            Name = "Monthly Subscription";
            
            // DurationMonths: مدة الاشتراك بالأشهر (موروث من SubscriptionPackage)
            // 1: شهر واحد
            DurationMonths = 1;
            
            // Price: سعر الاشتراك (موروث من SubscriptionPackage)
            // 500: خمسمائة جنيه مصري
            Price = 500;
            
            // ملاحظة: لا نحتاج لضبط الخصائص الأخرى لأنها ستستخدم القيم الافتراضية
            // أو يمكن ضبطها لاحقاً حسب الحاجة
        }
        
        // ===== ملاحظات مهمة =====
        //
        // 1. هذا الكلاس يرث طريقة ShowDetails من SubscriptionPackage
        // 2. يمكن تجاوزها (override) إذا أردنا تخصيص طريقة العرض
        // 3. يمكن إضافة خصائص وطرق جديدة خاصة بهذا النوع من الاشتراك
        // 4. يمكن إضافة منطق خاص مثل حساب الخصم أو المكافآت
    }
}
