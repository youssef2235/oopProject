// استيراد المكتبات المطلوبة
using LabSubscriptions.Interfaces;  // لاستخدام واجهة ISubscription
using System;                       // لاستخدام Console.WriteLine

// تعريف مساحة الأسماء للنماذج
namespace LabSubscriptions.Models
{
    // كلاس Customer: يمثل العميل في النظام
    // public: يمكن استخدامه من أي مكان
    // class: كلمة مفتاحية تعني أن هذا كلاس
    public class Customer
    {
        // ===== الخصائص (Properties) =====
        
        // خاصية Name: اسم العميل
        // string: نوع بيانات للنص
        // { get; set; }: يمكن قراءتها وتعديلها (auto-property)
        public string Name { get; set; }
        
        // خاصية Subscription: نوع الاشتراك
        // ISubscription: نوع الواجهة - يمكن أن يكون أي كلاس يطبق هذه الواجهة
        // هذا مثال على التعدد الشكلي (Polymorphism)
        // يمكن أن يكون: SingleTest, MonthlySubscription, YearlySubscription, إلخ
        public ISubscription Subscription { get; set; }
        
        // ===== الطرق (Methods) =====
        
        // طريقة ShowCustomerInfo: عرض معلومات العميل
        // public: يمكن استدعاؤها من أي مكان
        // void: لا تعيد قيمة
        public void ShowCustomerInfo()
        {
            // طباعة اسم العميل
            // \n: سطر جديد (new line)
            // $: string interpolation - تسمح بإدخال متغيرات في النص
            Console.WriteLine($"\nCustomer: {Name}");
            
            // استدعاء طريقة ShowDetails من الاشتراك
            // Subscription?: فحص null - إذا كان الاشتراك فارغاً لا يتم استدعاء الطريقة
            // هذا يمنع حدوث خطأ إذا لم يكن للعميل اشتراك
            Subscription?.ShowDetails();
        }
    }
}
