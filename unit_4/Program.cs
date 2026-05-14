using System;
using System.Globalization;
using Microsoft.VisualBasic;

// class delegate_demo
// {
//     // Custom delegates
//     public delegate void MyDelegate(string message);
//     public delegate void MyMulticastDelegate(string message);

//     // Generic delegate (Internal)
//     public delegate T Operation<T>(T a, T b);

//     // Func: returns a value
//     public void func_del()
//     {
//         Func<int, int, int> add = (a, b) => a + b;
//         Console.WriteLine("Func: " + add(4, 5));
//     }

//     // Action: returns void
//     public void action_dele()
//     {
//         Action<string> greet = name => Console.WriteLine("Action: Hello " + name);
//         greet("User");
//     }

//     // Predicate: returns boolean
//     public void prediacte_dele(int a)
//     {
//         Predicate<int> isEven = num => num % 2 == 0;
//         Console.WriteLine("Predicate (isEven): " + isEven(a));
//     }

//     // Generic: handles different types
//     public void generic_dele()
//     {
//         Operation<int> op = Add;
//         Console.WriteLine("Generic: " + op(5, 3));
//     }

//     public int Add(int a, int b) => a + b;
// }

// class Program
// {
//     // Methods for basic delegates
//     public static void ShowMessage(string msg) => Console.WriteLine(msg);
//     public static void ShowMessage1(string msg) => Console.WriteLine("Multi 1: " + msg);
//     public static void ShowMessage2(string msg) => Console.WriteLine("Multi 2: " + msg);
//     public static void ShowMessage3(string msg) => Console.WriteLine("Multi 3: " + msg);

//     static void Main()
//     {
//         // Singlecast
//         delegate_demo.MyDelegate del = ShowMessage;
//         del("Hello, Students");

//         // Multicast
//         delegate_demo.MyMulticastDelegate multiDel = ShowMessage1;
//         multiDel += ShowMessage2;
//         multiDel += ShowMessage3;
//         multiDel("Multicast Call");

//         // Built-in and Generic logic
//         delegate_demo de = new delegate_demo();
//         de.prediacte_dele(3);
//         de.action_dele();
//         de.func_del();
//         de.generic_dele();
//     }
// }



// Event Handling 
// public delegate void Notify(string message);
// class Process
// {
//     public event Notify ProcessCompleted;
//     public void StartProcess()
//     {
//         Console.WriteLine("Process Started...");
//         // Simulate some work
//         OnProcessCompleted("Process Completed Successfully!");
//     }

//     protected void OnProcessCompleted(string message)
//     {
//         ProcessCompleted?.Invoke(message);
//     }
// }

// class Program
// {
//     public static void Message(string message)
//     {
//         Console.WriteLine(message);
//     }

//     static void Main()
//     {
//         Process p = new Process();
//         p.ProcessCompleted += Message;
//         p.StartProcess();
//     }
// }



//LINO
using System.Linq;
class lino_l
{
    public void linoo()
    {
        int[] nums = {1,2,3,4,5,6};
        var events = nums.Where(n=> n%2 == 0);

        foreach (var item in events)
        {
            Console.WriteLine(item);
        }
        var even = nums.OrderByDescending(n=> n>0);
        Console.WriteLine("--------------------Order BY--------------------------");
        foreach (var item in even)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("---------------------Group By-------------------------");
        var grouped = nums.GroupBy(n=> n%2 ==0);

        foreach (var g in grouped)
        {
            Console.WriteLine(g.Key? "Even":"Odd");
            foreach (var n in g)
            {
                Console.WriteLine(n);
            }
        }


    }
}

class Program
{
    static void Main()
    {
        lino_l l = new lino_l();
        l.linoo();
    }
}