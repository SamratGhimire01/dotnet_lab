// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// int num = 5;
// Console.WriteLine(num);
// dynamic number = "Samrat";
// Console.WriteLine(number);

// // Boxing 
// int num1 = 10;
// object obj = num1;
// Console.WriteLine(obj);

// Console.WriteLine(num1);   

// // Unboxing
// int num2 = (int)obj;
// Console.WriteLine(num2);

// // Console.Write("Enter Your Name:");
// // string name = Console.ReadLine();
// // Console.WriteLine("Hello " + name);



// Console.Write("Enter first number:");
// int a = Convert.ToInt32(Console.ReadLine());

// Console.Write("Enter Second number:");
// int b = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine("Sum: "+(a+b));

// Type safety Compiler
// numbe = 20;
// Console.WriteLine(numbe);

// int a=10;
// int b=20;
// //Arithmetic Operators
// Console.WriteLine("Addition: "+(a+b));
// Console.WriteLine("Subtraction: "+(a-b));
// Console.WriteLine("Multiplication: "+(a*b));
// Console.WriteLine("Division: "+(a/b));
// Console.WriteLine("Modulus: "+(a%b));
// Console.WriteLine("Pre Increment: "+(++a));
// Console.WriteLine("Post Decrement: "+(b--));
// Console.WriteLine("Post Increment: "+(a++));
// Console.WriteLine("Pre Decrement: "+(--b));
// Console.WriteLine("\n-----------------------------------\n");
// // Relational Operators
// Console.WriteLine("Equal To: "+(a==b));
// Console.WriteLine("Not Equal To: "+(a!=b));
// Console.WriteLine("Greater Than: "+(a>b));
// Console.WriteLine("Less Than: "+(a<b));
// Console.WriteLine("Greater Than or Equal To: "+(a>=b));
// Console.WriteLine("Less Than or Equal To: "+(a<=b));    
// Console.WriteLine("\n-----------------------------------\n");
// // Logical Operators
// int age = 25;

// Console.WriteLine("Logical AND: "+(age>18 && age<30));
// Console.WriteLine("Logical OR: "+(age<18 || age>30));
// Console.WriteLine("Logical NOT: "+!(age>18));


// Console.WriteLine("Enter the number for finding Odd or Even: ");
// int num = Console.Read();

// if (num % 2 == 0)
// {
//     Console.WriteLine("Even");

// }
// else
// {
//     Console.WriteLine("Odd");
// }

//Sum of Number
int[] numbers = {1,2,3,4,5,6};
int sum = 0;
for(int i = 0 ;i < numbers.Length;i++)
{
    sum+=numbers[i];

}
Console.WriteLine(sum);
//  ------Or  -----

Console.WriteLine(numbers.Sum());

//Maximun number
int[] num = {1,2,3,4,5,6};
int data = num[0];
for(int i = 1 ;i < numbers.Length;i++)
{
    if (num[i] > data){
        data = num[i];
    }

}
Console.WriteLine(data);
//  ------Or  -----

Console.WriteLine(num.Max());

//Minimun number
int[] num1 = {1,2,3,4,5,6};
int data1 = num1[0];
for(int i = 1 ;i < num1.Length;i++)
{
    if (num1[i] < data1){
        data1 = num1[i];
    }

}
Console.WriteLine("Minimun: "+data1);
//  ------Or  -----

Console.WriteLine(num.Min());


//reverse array
int[] n = {1,2,3,4,5,6};

int  a = 0;
int l = 1;
int temp = 0;
while (a<n.Length/2)
{
    
        temp = n[a];
        n[a] = n[n.Length - l];
        n[n.Length - l] =temp;
        
a+=1;
l+=1;
}
Console.WriteLine("----------Complex Reverse Code------------");
foreach(int j in n)
{
    Console.WriteLine(j + " ");

}


//simple reverse

// Array.Reverse(n);
// foreach(int j in n)
// {
//     Console.WriteLine(j + " ");

// }


//simple sort
Console.WriteLine("-----------Sorting----------");
int[] z = {8,4,6,9,2,1};
Array.Sort(z);
foreach (int item in z)
{
    Console.WriteLine(item + " ");
}

//Bound checking
// Console.WriteLine(num[10]);

Console.WriteLine("-----------Jagged Array----------");

//Jagged Array

int[][] jagged = new int[3][];
 jagged[0] = new int[] {10,20};
 jagged[1] = new int[] {30,40,50};
 jagged[2] = new int[] {60};
 for(int i=0;i<jagged.Length;i++)
 {
 for(int j=0;j<jagged[i].Length;j++)
 {
 Console.Write(jagged[i][j] + " ");
 }
 Console.WriteLine();
 }




 //Multidimensional Array
    Console.WriteLine("-----------Multidimensional Array----------");

    int[,] numbers1 =
 {
 {1,2,3},
 {4,5,6}
 };
 for(int i=0;i<2;i++)
 {
 for(int j=0;j<3;j++)
 {
 Console.Write(numbers1[i,j] + " ");
 }
 Console.WriteLine();
 }