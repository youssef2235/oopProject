# المفاهيم الأساسية في البرمجة كائنية التوجه 🎯

## 1. ما هو الكلاس (Class)؟ 🏗️

**الكائن (Object)** هو مثل "قالب" لإنشاء أشياء في البرنامج.

**مثال من الحياة الواقعية:**
- إذا كان لديك قالب لصنع الكعك، فهذا القالب هو **الكلاس**
- الكعكة التي تصنعها من القالب هي **الكائن (Object)**

**مثال في الكود:**
```csharp
// هذا هو الكلاس (القالب)
public class Customer
{
    public string Name { get; set; }        // خاصية: اسم العميل
    public int Age { get; set; }            // خاصية: عمر العميل
    
    public void SayHello()                  // طريقة: يقول مرحباً
    {
        Console.WriteLine($"مرحباً، أنا {Name}");
    }
}

// هذا هو الكائن (مصنوع من القالب)
Customer ali = new Customer();
ali.Name = "علي";
ali.Age = 25;
ali.SayHello();  // النتيجة: مرحباً، أنا علي
```

## 2. ما هي الخصائص (Properties)؟ 📝

**الخصائص** هي معلومات عن الكائن.

**أنواع الخصائص:**
```csharp
public class Example
{
    // خاصية عادية - يمكن قراءتها وتعديلها
    public string NormalProperty { get; set; }
    
    // خاصية للقراءة فقط
    public string ReadOnlyProperty { get; }
    
    // خاصية للكتابة فقط
    public string WriteOnlyProperty { set; }
    
    // خاصية محسوبة
    public string ComputedProperty => $"Hello {NormalProperty}";
    
    // خاصية محمية - يمكن تعديلها من الكلاسات الفرعية فقط
    public string ProtectedProperty { get; protected set; }
}
```

## 3. ما هي الطرق (Methods)؟ ⚙️

**الطرق** هي أفعال يقوم بها الكائن.

```csharp
public class Calculator
{
    // طريقة بسيطة
    public void SayHello()
    {
        Console.WriteLine("مرحباً!");
    }
    
    // طريقة تأخذ معاملات
    public int Add(int a, int b)
    {
        return a + b;
    }
    
    // طريقة تعيد قيمة
    public string GetInfo()
    {
        return "آلة حاسبة";
    }
}

// استخدام الطرق
Calculator calc = new Calculator();
calc.SayHello();           // طباعة: مرحباً!
int result = calc.Add(5, 3);  // النتيجة: 8
string info = calc.GetInfo();  // النتيجة: آلة حاسبة
```

## 4. ما هو المُنشئ (Constructor)؟ 🔨

**المُنشئ** هو طريقة خاصة تُستدعى عند إنشاء كائن جديد.

```csharp
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    // مُنشئ افتراضي
    public Person()
    {
        Name = "غير محدد";
        Age = 0;
    }
    
    // مُنشئ يأخذ معاملات
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

// استخدام المُنشئ
Person person1 = new Person();           // يستخدم المُنشئ الافتراضي
Person person2 = new Person("أحمد", 30); // يستخدم المُنشئ مع المعاملات
```

## 5. ما هي الواجهة (Interface)؟ 🎭

**الواجهة** هي "عقد" يحدد ما يجب أن يحتويه الكلاس.

```csharp
// تعريف الواجهة
public interface IAnimal
{
    string Name { get; set; }
    void MakeSound();
    void Move();
}

// كلاس يطبق الواجهة
public class Dog : IAnimal
{
    public string Name { get; set; }
    
    public void MakeSound()
    {
        Console.WriteLine("نباح!");
    }
    
    public void Move()
    {
        Console.WriteLine("يجري");
    }
}

// كلاس آخر يطبق نفس الواجهة
public class Cat : IAnimal
{
    public string Name { get; set; }
    
    public void MakeSound()
    {
        Console.WriteLine("مواء!");
    }
    
    public void Move()
    {
        Console.WriteLine("يمشي بهدوء");
    }
}
```

## 6. ما هي الوراثة (Inheritance)؟ 👨‍👩‍👧‍👦

**الوراثة** تعني أن كلاس يمكن أن "يرث" من كلاس آخر.

```csharp
// الكلاس الأساسي (الأب)
public class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    public virtual void MakeSound()
    {
        Console.WriteLine("صوت حيوان");
    }
}

// كلاس فرعي (الابن) يرث من Animal
public class Dog : Animal
{
    public string Breed { get; set; }  // خاصية جديدة للكلب فقط
    
    public override void MakeSound()   // تجاوز الطريقة من الكلاس الأساسي
    {
        Console.WriteLine("نباح!");
    }
}

// استخدام الوراثة
Dog myDog = new Dog();
myDog.Name = "ريكس";      // من الكلاس الأساسي Animal
myDog.Age = 5;            // من الكلاس الأساسي Animal
myDog.Breed = "جيرمن شيبرد"; // من الكلاس الفرعي Dog
myDog.MakeSound();        // النتيجة: نباح!
```

## 7. ما هو التعدد الشكلي (Polymorphism)؟ 🎭

**التعدد الشكلي** يعني أن نفس الطريقة يمكن أن تعمل بطرق مختلفة حسب نوع الكائن.

```csharp
public interface IShape
{
    double CalculateArea();
}

public class Circle : IShape
{
    public double Radius { get; set; }
    
    public double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : IShape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public double CalculateArea()
    {
        return Width * Height;
    }
}

// استخدام التعدد الشكلي
List<IShape> shapes = new List<IShape>
{
    new Circle { Radius = 5 },
    new Rectangle { Width = 4, Height = 6 }
};

foreach (var shape in shapes)
{
    // نفس الطريقة تعمل بطرق مختلفة
    double area = shape.CalculateArea();
    Console.WriteLine($"المساحة: {area}");
}
```

## 8. ما هو حقن التبعيات (Dependency Injection)؟ 💉

**حقن التبعيات** يعني أن الكلاس لا ينشئ الكائنات التي يحتاجها بنفسه، بل يحصل عليها من الخارج.

```csharp
// بدون حقن التبعيات (طريقة سيئة)
public class BadExample
{
    private DatabaseService _database;
    
    public BadExample()
    {
        _database = new DatabaseService();  // إنشاء مباشر - صعب للاختبار
    }
}

// مع حقن التبعيات (طريقة جيدة)
public interface IDatabaseService
{
    void SaveData(string data);
}

public class GoodExample
{
    private readonly IDatabaseService _database;
    
    // الكلاس يحصل على الخدمة من الخارج
    public GoodExample(IDatabaseService database)
    {
        _database = database;
    }
    
    public void DoSomething(string data)
    {
        _database.SaveData(data);
    }
}

// في البرنامج الرئيسي
var databaseService = new DatabaseService();
var example = new GoodExample(databaseService);  // حقن الخدمة
```

## 9. ما هو الكلاس المجرد (Abstract Class)؟ 🚫

**الكلاس المجرد** هو كلاس لا يمكن إنشاء كائن منه مباشرة، يجب أن يكون هناك كلاس فرعي يرث منه.

```csharp
public abstract class Vehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    
    // طريقة مجردة - يجب أن يطبقها الكلاس الفرعي
    public abstract void StartEngine();
    
    // طريقة عادية - يمكن استخدامها كما هي
    public virtual void StopEngine()
    {
        Console.WriteLine("إيقاف المحرك");
    }
}

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("تشغيل محرك السيارة");
    }
}

// هذا لا يعمل:
// Vehicle vehicle = new Vehicle();  // خطأ!

// هذا يعمل:
Car car = new Car();
car.StartEngine();  // تشغيل محرك السيارة
car.StopEngine();   // إيقاف المحرك
```

## 10. نصائح مهمة للمبتدئين 💡

### 1. ابدأ بالأساسيات
- تعلم **Classes و Objects** أولاً
- ثم **Properties و Methods**
- ثم **Constructors**

### 2. تدرب على أمثلة بسيطة
```csharp
// مثال بسيط: كلاس يمثل كتاب
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Pages { get; set; }
    
    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"الكتاب: {Title}");
        Console.WriteLine($"الكاتب: {Author}");
        Console.WriteLine($"عدد الصفحات: {Pages}");
    }
}

// استخدام الكلاس
Book myBook = new Book("ألف ليلة وليلة", "مجهول", 1000);
myBook.DisplayInfo();
```

### 3. استخدم التعليقات
```csharp
// هذا كلاس يمثل طالب
public class Student
{
    // خصائص الطالب
    public string Name { get; set; }        // اسم الطالب
    public int Grade { get; set; }          // درجته
    
    // طريقة لحساب النتيجة
    public string GetResult()
    {
        if (Grade >= 90)
            return "ممتاز";
        else if (Grade >= 80)
            return "جيد جداً";
        else if (Grade >= 70)
            return "جيد";
        else
            return "مقبول";
    }
}
```

### 4. جرب وأخطئ
- لا تخف من ارتكاب الأخطاء
- كل خطأ يعلمك شيئاً جديداً
- استخدم Debugger لرؤية ما يحدث

---

**تذكر:** البرمجة كائنية التوجه هي طريقة تفكير، وليس مجرد كتابة كود! 🧠
