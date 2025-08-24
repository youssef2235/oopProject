// استيراد المكتبات المطلوبة
using LabSubscriptions.Models;        // استيراد نماذج البيانات (Customer, Subscription, إلخ)
using LabSubscriptions.Services;      // استيراد الخدمات (LabService)
using Microsoft.Extensions.DependencyInjection;  // مكتبة حقن التبعيات
using System;                         // مكتبة النظام الأساسية

// تعريف مساحة الأسماء (Namespace) - تجمع الكلاسات المتعلقة بنفس المشروع
namespace LabSubscriptions
{
    // الكلاس الرئيسي للبرنامج
    class Program
    {
        // نقطة البداية للبرنامج - أول دالة يتم تنفيذها
        // static: تعني أن الدالة تنتمي للكلاس وليس لكائن معين
        // void: تعني أن الدالة لا تعيد قيمة
        // Main: اسم الدالة الرئيسية
        // string[] args: معاملات يتم تمريرها للبرنامج من سطر الأوامر
        static void Main(string[] args)
        {
            // ===== إعداد نظام حقن التبعيات (Dependency Injection) =====
            
            // ServiceCollection: حاوية لإدارة الخدمات
            var serviceProvider = new ServiceCollection()
                // AddScoped: إضافة خدمة - يتم إنشاء كائن جديد لكل طلب
                // ILabService: الواجهة (Interface) - ما نريده
                // LabService: التنفيذ (Implementation) - ما نحصل عليه
                .AddScoped<ILabService, LabService>()
                // BuildServiceProvider: بناء الحاوية النهائية
                .BuildServiceProvider();

            // الحصول على خدمة من الحاوية
            // GetService: يحاول الحصول على الخدمة، يمكن أن يعيد null
            // GetRequiredService: يحصل على الخدمة أو يخطئ إذا لم يجدها
            var labService = serviceProvider.GetService<ILabService>();

            // ===== إضافة عملاء مختلفين لأنواع مختلفة من الاشتراكات =====

            // العميل الأول: علي - اشتراك فحص واحد
            labService.AddCustomer(new Customer
            {
                Name = "Ali",  // اسم العميل
                // إنشاء فحص دم جديد
                // TestName: اسم الفحص
                // TestPrice: سعر الفحص
                Subscription = new SingleTest { TestName = "Blood Test", TestPrice = 150 }
            });

            // العميل الثاني: سارة - اشتراك شهري
            labService.AddCustomer(new Customer
            {
                Name = "Sara",
                // إنشاء اشتراك شهري جديد
                // لا نحتاج لتمرير معاملات لأن المُنشئ يضبط القيم تلقائياً
                Subscription = new MonthlySubscription()
            });

            // العميل الثالث: عمر - اشتراك ربع سنوي
            labService.AddCustomer(new Customer
            {
                Name = "Omar",
                // إنشاء اشتراك ربع سنوي جديد
                Subscription = new QuarterlySubscription()
            });

            // العميل الرابع: منى - اشتراك سنوي
            labService.AddCustomer(new Customer
            {
                Name = "Mona",
                // إنشاء اشتراك سنوي جديد
                Subscription = new YearlySubscription()
            });

            // ===== عرض النتائج =====
            
            // عرض معلومات جميع العملاء واشتراكاتهم
            // هذه الدالة ستطبع كل عميل مع تفاصيل اشتراكه
            labService.ShowAllCustomers();
        }
    }
}
