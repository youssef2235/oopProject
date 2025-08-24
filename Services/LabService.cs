// استيراد المكتبات المطلوبة
using LabSubscriptions.Models;        // لاستخدام كلاس Customer
using System.Collections.Generic;     // لاستخدام List<T>

// تعريف مساحة الأسماء للخدمات
namespace LabSubscriptions.Services
{
    // ===== كلاس LabService: تنفيذ خدمة المختبر =====
    //
    // هذا الكلاس يطبق واجهة ILabService:
    // - يجب أن يحتوي على كل الطرق المطلوبة من الواجهة
    // - يمكن أن يحتوي على طرق إضافية خاصة
    // - يمكن أن يحتوي على خصائص خاصة
    //
    // : ILabService: يعني أن هذا الكلاس يطبق واجهة ILabService
    // هذا يضمن أن الكلاس يحتوي على كل الطرق المطلوبة
    public class LabService : ILabService
    {
        // ===== الخصائص الخاصة (Private Fields) =====
        
        // _customers: قائمة خاصة بالعملاء
        // private readonly: خاصة ولا يمكن تعديلها بعد الإنشاء
        // List<Customer>: قائمة من نوع Customer
        // _: underscore في البداية يعني أن هذا حقل خاص
        private readonly List<Customer> _customers;
        
        // ===== المُنشئ (Constructor) =====
        //
        // المُنشئ: دالة خاصة تُستدعى عند إنشاء كائن جديد
        // نفس اسم الكلاس: LabService
        // public: يمكن استدعاؤها من أي مكان
        // (): لا تأخذ معاملات
        public LabService()
        {
            // إنشاء قائمة فارغة للعملاء
            // new List<Customer>(): إنشاء كائن جديد من نوع List
            // <Customer>: نوع العناصر في القائمة
            _customers = new List<Customer>();
            
            // ملاحظة: القائمة فارغة في البداية
            // سيتم إضافة العملاء لاحقاً باستخدام طريقة AddCustomer
        }
        
        // ===== الطرق المطلوبة من الواجهة (Interface Implementation) =====
        
        // طريقة AddCustomer: إضافة عميل جديد للنظام
        // public: يمكن استدعاؤها من أي مكان
        // void: لا تعيد قيمة
        // Customer customer: معامل من نوع Customer
        public void AddCustomer(Customer customer)
        {
            // إضافة العميل للقائمة
            // Add: طريقة مدمجة في List لإضافة عنصر جديد
            // customer: العميل المراد إضافته
            _customers.Add(customer);
            
            // ملاحظة: لا يوجد فحص للقيم الفارغة حالياً
            // يمكن إضافة فحوصات لاحقاً مثل:
            // - التأكد من أن العميل ليس فارغاً
            // - التأكد من عدم وجود عميل بنفس الاسم
            // - التحقق من صحة بيانات العميل
        }
        
        // طريقة ShowAllCustomers: عرض جميع العملاء في النظام
        // public: يمكن استدعاؤها من أي مكان
        // void: لا تعيد قيمة
        // لا تأخذ معاملات
        public void ShowAllCustomers()
        {
            // استخدام حلقة foreach لمراجعة كل العميل
            // foreach: حلقة خاصة بالمجموعات
            // var c: متغير مؤقت يمثل كل عميل في القائمة
            // _customers: القائمة المراد مراجعتها
            foreach (var c in _customers)
            {
                // استدعاء طريقة ShowCustomerInfo لكل عميل
                // c: العميل الحالي في الحلقة
                // ShowCustomerInfo: طريقة في كلاس Customer لعرض المعلومات
                c.ShowCustomerInfo();
            }
            
            // ===== ملاحظات مهمة =====
            //
            // 1. هذه الطريقة تعتمد على طريقة ShowCustomerInfo في كلاس Customer
            // 2. إذا لم يكن هناك عملاء، لن تطبع شيئاً
            // 3. يمكن تحسينها لاحقاً بإضافة:
            //    - رسالة إذا لم يكن هناك عملاء
            //    - ترقيم العملاء
            //    - إحصائيات بسيطة
            //    - تنسيق أفضل للمخرجات
        }
        
        // ===== طرق إضافية يمكن إضافتها لاحقاً =====
        //
        // public Customer FindCustomer(string name) { ... }
        // public bool RemoveCustomer(string name) { ... }
        // public void UpdateCustomer(string name, Customer newData) { ... }
        // public int GetCustomerCount() { ... }
        // public decimal GetTotalRevenue() { ... }
        // public List<Customer> GetCustomersBySubscriptionType(Type type) { ... }
    }
}
