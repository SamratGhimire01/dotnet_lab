using System;

// static class Mathhelper
// {
//     public static int Add(int a, int b)
//     {
//         return a + b;
//     }
// }

// abstract class Animal
// {
//     public abstract void Sound();
// }
// class Dog : Animal
// {
//     public override void Sound()
//     {
//         Console.WriteLine("Barf");
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         int result=Mathhelper.Add(2, 3);
//         Console.WriteLine(result);
//         Dog d = new Dog();
//         d.Sound();
//     }
// }


// CreateCar();


// GC.Collect();
// GC.WaitForPendingFinalizers();



// static void CreateCar()
// {
//     {
//         Car c = new Car("Toyota");
//     }
//     _ = new Car1();
//     Car3 c1 = new Car3();
//     Car3 c2 = new Car3("Toyota");
    
// }

// class Car
// {
//     public Car(string name)
//     {
//         Console.WriteLine($"{name} is the Famous Car.");
//     }

//     ~Car()
//     {
//         Console.WriteLine("Car Description CLosed.");
//     }
//     }

// class Car1
// {
//     static int Price=900000;
//     static Car1()
//     {
//         Console.WriteLine($"Toyota is the Famous Car and it's Price Start's from {Price} to crores.");
//     }
// }

// class Car3
// {
//     public Car3()
//     {
//         Console.WriteLine(
//             "Car Started."
//         );
//     }
//     public Car3(string name)
//     {
//         Console.WriteLine($"{name} is the Famous Car.");
//     }
// }













// Student s = new Student("Ashok",30);
// s.setName("SAMRAT");
// s.display();
// Calculator ca = new Calculator();
// ca.Result();
// Test t = new Test();
// t.Display();
// class Student
// {


//     string title;
//     int age;


//     public Student()
//     {
//         this.title = "Default";
//         this.age =10;
//         Console.WriteLine($"Title: {title}  Age: {age}");
//     }
//     public Student(string title,int age):this()
//     {
//         this.title = title;
//         this.age =age;

//         Console.WriteLine($"Title: {title}  Age: {age}");
//     }







//     string name="Guest";
//     public void setName(string name)
//     {
//         this.name = name;

//     }
//     public void greet()
//     {
//         Console.WriteLine($"Hello, {name}");
//     }
//     public void display()
//     {
//         Console.WriteLine(name);
//         this.greet();
//     }
// }




// class Calculator
// {
//     public int Add(int a, int b)
//     {
//         return a+b;

//     }
//     public void Result()
//     {
//         int result = this.Add(4,7);
//         Console.WriteLine("Addition: "+result);
//     }
// }

// class Test
// {
//     public void Show(Test t)
//     {
//         Console.WriteLine("Method Called");
//     }
//     public void Display()
//     {
//         this.Show(this);
//     }
//     public Test GetObject()
//     {
//         return this;
//     }
// }






// class Number
// {
//     static void Main()
//     {
//         Number n1 = new Number(4);
//         Number n2 = new Number(5);

//         Number result = n1+n2;
//         Console.WriteLine(result.value);
//     }

//     public int value;
//     public Number(int v)
//     {
//         value = v;
//     }

//     public static Number operator +(Number n1 , Number n2)
//     {
//         return new Number(n1.value+n2.value);
//     }
// }
// class Number1
// {
//     static void Main()
//     {
//         Number1 n1 = new Number1(4);
//         Number1 n2 = new Number1(5);

//         Number1 result = n1-n2;
//         Console.WriteLine(result.value);
//     }

//     public int value;
//     public Number1(int v)
//     {
//         value = v;
//     }

//     public static Number1 operator -(Number1 n1 , Number1 n2)
//     {
//         return new Number1(n1.value-n2.value);
//     }
// }



// class Number1
// {
//     static void Main()
//     {
//         Number1 n1 = new Number1(3);
//         Number1 n2 = new Number1(5);

//         bool areEqual = n1 == n2;
//         bool notEqual = n1 != n2;
//     Console.WriteLine("Are n1 and n2 equal? " + areEqual);
//     Console.WriteLine("Are n1 and n2 not equal? " + notEqual);
//     }

//     public int value;
//     public Number1(int v)
//     {
//         value = v;
//     }

//     public static bool operator ==(Number1 n1 , Number1 n2)
//     {
//         return n1.value == n2.value;
//     }
//     public static bool operator !=(Number1 n1 , Number1 n2)
//     {
//         return n1.value != n2.value;
//     }
// }






// //Inheritance and its types
// B a= new B();
// a.Show();

// Cat c = new Cat();
// c.eat();

// Dog1 d = new Dog1();
// d.sound();

// X x= new X();
// x.see();


// // single level inheritance

// class A
// {
//     public void Show()
//     {
//         Console.WriteLine("Class A");
//     }
// }
// class B : A
// {
//     public void Display()
//     {
//         Console.WriteLine("Class B");

//     }
// }

// // Multilevel Inheritance

// class Animal
// {
//     public void eat()
//     {
//         Console.WriteLine("They can eat.");
//     }
// }

// class Dog : Animal
// {
//     public void sound()
//     {
//         Console.WriteLine("Barking");
//     }
// }
 
// class  Cat : Dog
// {
//     public void jump()
//     {
//         Console.WriteLine("High Jump");
//     }
// }

// //Hierarchial

// class Animal1
// {
//     public void eat()
//     {
//         Console.WriteLine("They can eat.");
//     }
// }

// class Dog1 : Animal1
// {
//     public void sound()
//     {
//         Console.WriteLine("Barking");
//     }
// }
 
// class  Cat1 : Animal1
// {
//     public void jump()
//     {
//         Console.WriteLine("High Jump");
//     }
// }



// //Multiple 

// interface Z
// {
//     public void see();
    
// }
// interface Y
// {
//     public void watch();
// }

// class X: Z, Y
// {

//     public void see()
//     {
//         Console.WriteLine("First");
//     }

//     public void watch()
//     {
//         Console.WriteLine("Second");
//     }
//     public void display()
//     {
//         Console.WriteLine("Third");
//     }
// }




// // Structures 



// struct Student
// {
//     public int length;
//     public int width;

//     public int Area()
//     {
//         return length * width;

//     }

// }
// class Program
// {
//     static void Main()
//     {
//         Student s1;
//         s1.length = 5;
//         s1.width = 3;
//         Console.WriteLine("Area: "+s1.Area());
//     }
// }

//Struct with constructor

// struct Point
// {
//     public int x,y;

//     public Point(int a, int b)
//     {
//         x=a;
//         y=b;
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         Point p1 = new Point(2,3);
//         Console.WriteLine(p1.x);
//         Console.WriteLine(p1.y);
//     }
// }








// interface 


// interface A{
//     void deposite(double amount);
// }
// interface B
// {
//     void Widthdraw(double amount);
// }
// interface C
// {
//     void Display();
// }

// class Bank: A, B, C
// {
//     private double balance;

//     public void deposite(double amount)
//     {
//         if (amount > 0)
//         {
//             balance += amount;
//             Console.WriteLine($"Deposited: {amount}, New Balance: {balance}");
//         }
//         else
//         {
//             Console.WriteLine("Invalid deposit Amount.");
//         }
//     }

//     public void Widthdraw(double amount)
//     {
//         if (amount > 0 && amount <= balance)
//         {
//             balance -= amount;
//             Console.WriteLine($"Widthdrawn: {amount}, New Balance: {balance}");
//         }
//         else
//         {
//             Console.WriteLine("Invalid widthdraw Amount or Insufficient Balance.");
//         }
//     }
//     public void Display()
//     {
//         Console.WriteLine($"Current Balance: {balance}");
//     }
// }



// //multiple interface implementation

// interface I1
// {
//     void Method1();
// }   
// interface I2
// {
//     void Method2();
// }

// class MyClass : I1, I2
// {
//     public void Method1()
//     {
//         Console.WriteLine("Method1 from I1");
//     }
//     public void Method2()
//     {
//         Console.WriteLine("Method2 from I2");
//     }
// }


// class Program
// {
//     static void Main()
//     {
//         Bank bankAccount = new Bank();
//         bankAccount.deposite(1000);
//         bankAccount.Widthdraw(500);
//         bankAccount.Display();

//         // Multiple interface implementation
//         MyClass myObject = new MyClass();
//         myObject.Method1();
//         myObject.Method2();
        
//     }
// }



using System;
using System.Collections.Generic;

class Program
{
    // Enumerations
    enum Days
    {
        Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday
    }

    enum months
    {
        January = 1, February = 2, March = 3, April = 4, May = 5,
        June = 6, July = 7, August = 8, September = 9, October = 10,
        November = 11, December = 12
    }

    static void Main()
    {
        Program demo = new Program();
        
        demo.ShowEnums();
        demo.ShowStack();
        demo.ShowDictionary();
        demo.ShowList();
        demo.ShowQueue();
    }

    public void ShowEnums()
    {
        Days today = Days.Tuesday;
        Console.WriteLine("Today is : " + today);

        months thisMonth = months.February;
        Console.WriteLine("This month is : " + thisMonth);
    }

    public void ShowStack()
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        int a = stack.Peek();
        Console.WriteLine("Top element: " + a);
        stack.Pop();
        stack.Peek();
    }

    public void ShowDictionary()
    {
        Dictionary<string, int> dict = new Dictionary<string, int>();
        dict.Add("One", 1);
        dict.Add("Two", 2);
        dict.Add("Three", 3);
        bool hasKey = dict.ContainsKey("Two");
        Console.WriteLine("Contains key 'Two': " + hasKey);
        dict.Remove("Two");
        hasKey = dict.ContainsKey("Two");
        Console.WriteLine("After removal Of 'Two:' " + hasKey);
    }

    public void ShowList()
    {
        List<string> list = new List<string>();
        list.Add("Apple");
        list.Add("Banana");
        list.Add("Cherry");
        bool has_value = list.Contains("Banana");
        Console.WriteLine("Contains 'Banana': " + has_value);

        Console.WriteLine("List of Fruits:");
        foreach (string fruit in list)
        {
            Console.WriteLine(fruit);
        }
    }

    public void ShowQueue()
    {
        Queue<string> queue = new Queue<string>();
        queue.Enqueue("First");
        queue.Enqueue("Second");
        queue.Enqueue("Third");
        string front = queue.Peek();
        Console.WriteLine("Front element: " + front);
        queue.Dequeue();
        front = queue.Peek();
        Console.WriteLine("After Dequeue, Front element: " + front);
    }
}
