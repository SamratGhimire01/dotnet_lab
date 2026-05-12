//  Types of arrays
//enum,generic,constructor,destructor,abstract class, interface
using System;

//constructor and destructor and class

// class Vehicle
// {
//     public string name;
//     public int year;

//     public Vehicle(string name, int year)
//     {
//         this.name = name;
//         this.year = year;
//         Console.WriteLine("Vehicle Initialized");
//     }
//     public void Display()
//     {
//         Console.WriteLine("Name: " + name);
//         Console.WriteLine("Year: " + year);
//     }
//     ~Vehicle()
//     {
//         Console.WriteLine("Vehicle Destroyed");
//     }
// }

// class Array
// {
//     public static void Arrays()
//     {
        
//         // single array
//         int[] arr1 = {1,2,3,4,5};

//         // multi-dimensional array
//         int[,] arr2 = {{1,2,3},{4,5,6}};

//         // jagged array 
//         int[][] arr3 = new int[3][];
//         arr3[0] = new int[] {1,2,3};
//         arr3[1] = new int[] {4,5};
//         arr3[2] = new int[] {4,5};

//         for (int i = 0; i < arr1.Length; i++)
//         {
//             Console.WriteLine(arr1[i]);
//         }

//         Console.WriteLine("----------------------------");

//         for (int i=0; i< arr2.GetLength(0); i++)
//         {
//             for (int j=0; j<arr2.GetLength(1); j++)
//             {
//                 Console.Write(arr2[i,j]);
//             }
//             Console.WriteLine();
//         }

//         Console.WriteLine("----------------------------");
//         for (int i=0; i<arr3.Length; i++)
//         {
//             for (int j=0; j<arr3[i].Length; j++)
//             {
//                 Console.Write(arr3[i][j]);
//             }
//             Console.WriteLine();
//         }
//     }
// }

// class Program
// {
//     static void Main()
//     {

//         Vehicle v = new Vehicle("Car", 2020);
//         v.Display();
//         Console.WriteLine("----------------------------");
//         Array.Arrays(); 
//         // for destructor to work we need to set the object to null and call garbage collector
//         Console.WriteLine("----------------------------");
//         v = null;
//         GC.Collect();
//         GC.WaitForPendingFinalizers();
//     }
// }


// OOP Concepts: Encapsulation, Inheritance, Polymorphism, Abstraction

class Program
{
    //Encapsulation
    class Bank
    {
        private double balance;
        public void Deposit(Double amount)
        {
            balance += amount;
        }
        public void Withdraw(Double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }
        public void DisplayBalance()
        {
            Console.WriteLine("Balance: "+ balance);
        }
    }


    //inheritance
    class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Eating...");
        }
    }
    class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Barking...");
        }
    }

    //Polymorphism
    class Shape
    {
        public virtual void Draw()
        {
            Console.WriteLine("Drawing Shape...");
        }
    }
    class Circle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing Circle...");
        }
    }
    class Rectangle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing Rectangle...");
        }
    }

    //abstraction
    abstract class Vechicle
    {
        public abstract void Start();
        public abstract void Stop();
    }
    class Car : Vechicle
    {
        public override void Start()
        {
            Console.WriteLine("Car Started");
        }
        public override void Stop()
        {
            Console.WriteLine("Car Stopped");
        }
    }
    static void Main()
    {
        //Encapsulation
        Bank bank = new Bank();
        bank.Deposit(1000);
        bank.Withdraw(500);
        bank.DisplayBalance();

        Console.WriteLine("----------------------------");

        //Inheritance
        Dog dog = new Dog();
        dog.Eat();
        dog.Bark();

        Console.WriteLine("----------------------------");

        //Polymorphism
        Shape shape1 = new Circle();
        shape1.Draw();

        Shape shape2 = new Rectangle();
        shape2.Draw();

        Console.WriteLine("----------------------------");

        //Abstraction
        Car car = new Car();
        car.Start();
        car.Stop();
    }
}