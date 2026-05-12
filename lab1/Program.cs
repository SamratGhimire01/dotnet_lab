// using System;

// class Program
// {
//     // Renamed to reflect 'Value' passing
//     void DoubleByValue(int value)
//     {
//         value = value * 2;
//     }

//     // Renamed to reflect 'Reference' passing
//     void DoubleByReference(ref int value)
//     {
//         value = value * 2;
//     }

//     // Renamed to show initialization intent
//     void InitializeCoordinates(out int x, out int y)
//     {
//         x = 10;
//         y = 20;
//     }

//     // Renamed to reflect the mathematical operation
//     int SumNumbers(params int[] values)
//     {
//         int sum = 0;
//         foreach (int item in values)
//         {
//             sum += item;
//         }
//         return sum;
//     }

//     // Renamed for clarity on the greeting action
//     void GreetUser(string name = "Guest")
//     {
//         Console.WriteLine(name);
//     }

//     static void Main()
//     {
//         Program program = new Program();
//         int number = 5;
//         int coordX, coordY;

//         program.DoubleByValue(number);
//         Console.WriteLine(number); 

//         program.DoubleByReference(ref number);
//         Console.WriteLine(number); 

//         program.InitializeCoordinates(out coordX, out coordY);
//         Console.WriteLine($"{coordX} {coordY}");

//         int totalSum = program.SumNumbers(10, 20, 30, 40);
//         Console.WriteLine(totalSum);

//         program.GreetUser();
//         program.GreetUser("Samrat");
//     }
// }

//  -------------------Another Day Lab practice conditional statement----------

using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

// class Program
// {
//     static void Main()
//     {

//         Program myProgram = new Program();


//         myProgram.CheckSign();
//         myProgram.FindLargest();
//         myProgram.GradeProgram();
//         myProgram.Calculator();
//         myProgram.CheckLeapYear();
//         myProgram.nested_if();
//     }


//     void CheckSign()
//     {
//         int n = -10;
//         if (n < 0) Console.WriteLine("Negative");
//         else Console.WriteLine("Positive");
//     }

//     void FindLargest()
//     {
//         int a = 10;
//         int b = 70;
//         if (a > b) Console.WriteLine("A is Largest.");
//         else Console.WriteLine("B is Largest");
//     }

//     void GradeProgram()
//     {
//         int b = 70;
//         if (b >= 90) Console.WriteLine("A+");
//         else if (b >= 80 & b < 90) Console.WriteLine("A");
//         else if (b >= 70 & b < 80) Console.WriteLine("B+");
//         else if (b >= 60 & b < 70) Console.WriteLine("B");
//         else if (b >= 50 & b < 60) Console.WriteLine("C+");
//         else if (b >= 40 & b < 50) Console.WriteLine("C");
//         else Console.WriteLine("Fail.");
//     }

//     void Calculator()
//     {
//         int a = 10;
//         int b = 70;
//         string cal = "+";
//         switch (cal)
//         {
//             case "+": Console.WriteLine("Addition selected and Result : " + (a + b)); break;
//             case "-": Console.WriteLine("Subtraction selected and Result : " + (a - b)); break;
//             case "*": Console.WriteLine("Multiplication selected and Result : " + (a * b)); break;
//             case "/": Console.WriteLine("Division selected and Result : " + (a / b)); break;
//             default: Console.WriteLine("Invalid operation"); break;
//         }
//     }

//     void CheckLeapYear()
//     {
//         int leap = 2004;
//         if (leap % 4 == 0 && leap % 100 != 0 || leap % 400 == 0)
//             Console.WriteLine("Leap Year");
//         else
//             Console.WriteLine("Not Leap");
//     }

//     void nested_if()
//     {
//         int age = 10;
//         bool license = true;
//         if (age >= 18)
//         {
//             if (license)
//             {
//                 Console.WriteLine("Can Drive.");
//             }
//             else
//             {
//                 Console.WriteLine("Cannot Drive.");
//             }
//         }
//         else
//         {
//             Console.WriteLine("Age need to be greater than 18.");
//         }
//     }
// }




// class Program
// {
//     static void Main()
//     {
        
//         Program myProgram = new Program();
//         myProgram.loops();
//         myProgram.sum_n();
//         myProgram.factorial();
//         myProgram.multiable();
//         myProgram.reverse();
//         myProgram.itr_array();
//         myProgram.star();
//         myProgram.triangle_star();
//     }

//     void loops()
//     {
//         for(int i=1; i<+10 ; i++)
//         {
//             Console.WriteLine(i);
//         }
//     }
//     void sum_n()
//     {
//         int sum = 0;
//         for (int i = 1 ; i<=10 ; i++)
//         {
//             sum +=i;
//         }
//         Console.WriteLine("Sum: "+sum);
//     }

//     void factorial()
//     {
//         int num = 5;
//         int fact = 1;
//         for (int i =1; i <= num; i++)
//         {
//             fact*=i;
//         }
//         Console.WriteLine("Factorial :" + fact);
//     }
//     void multiable()
//     {
//         int n =5;
//         for(int i =1 ; i<=10 ; i++)
//         {
//             Console.WriteLine($"{n} * {i} = {n*i}" );
//         }
//     }
//     void reverse()
//     {
//         int num = 123;
//         int rev = 0;

//         while (num > 0)
//         {
//             int digit = num%10;
//             rev =(rev*10) + digit ;
//             num = num /10; 
//         } 
//         Console.WriteLine("Reverse: " +rev);
//     }

//     void itr_array()
//     {
//         int [] data = {1,2,3,4,5};
//         Console.Write("Iterate array:\n");
//         foreach (var item in data)
//         {
//             Console.WriteLine(item);
//         }
//     }

//     void star()
//     {
//         for(int i = 1; i <= 3; i++)
//         {
//             for(int j =1; j<=3 ; j++)
//             {
//                 Console.Write("*");
//             }
//             Console.WriteLine();
//         }
//     }
//     void triangle_star()
//     {
//         for(int i = 1; i <= 3; i++)
//         {
//             for(int j =1; j<=i ; j++)
//             {
//                 Console.Write("*");
//             }
//             Console.WriteLine();
//         }
//     }

    
    
// }

//Jump statement practice

class Program
{
    static void Main()
    {
        
        Program myProgram = new Program();
        myProgram.Breaks();
        myProgram.Continues();
        int result = myProgram.Returns();
        Console.WriteLine("Returns result: " + result);
        myProgram.Gotos();
        // myProgram.Throws();
        myProgram.try_catch();
        College.Student.Info info = new College.Student.Info();
        info.Display();
        
    }

    void Breaks()
    {
        
        for (int i = 0 ; i<=5 ; i++)
        {
            if (i == 3)
            {
                break;
            }

            Console.WriteLine(i);
        }
        Console.WriteLine("Program finished");
    }

    void Continues()
    {
        int n = 6;
        for (int i = 0 ; i<=n ; i++)
        {
            if (i % 2 == 0)
            {
                continue;
            }
            Console.WriteLine(i);
        }
        Console.WriteLine("Program finished");
    }
    int Returns()
    {
        int n = 6;
        for (int i = 0 ; i<=n ; i++)
        {
            if (i ==3 )
            {
                return i;
            }
            
        }
        return 0;
    }

    void Gotos()
    {
        int i =1;

        start:
        Console.WriteLine(i);
        i++;
        if(i<3)
        goto start;

    }


    void Throws()
    {
        int age =-5;
        if (age < 0)
        {
            throw new Exception("Invalid Age");
        }
    }

    void try_catch()
    {
        
        try
        {
           throw new Exception("Error Occured");
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}

namespace College
{
    namespace Student
    {
        class Info
        {
            public void Display()
            {
                Console.WriteLine("Student Information");
            }
        }
    }
}