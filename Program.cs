
// "Task 1"

// using System;
// class Program
// {
//     static void PrintNumbers(int n)
// //     {
// //         if (n==0) return;
// //         PrintNumbers(n-1);
// //         Console.WriteLine(n + " ");
// //     }

// //     static void Main()
// //     {
// //         int n = int.Parse(Console.ReadLine());
// //         PrintNumbers(n);
// //     }
// // }

// "Task 2"

// using System;
// class Program
// {
//     static void PrintFromNtol(int n)
//     {
//         if (n == 0) return;
//         Console.Write(n + " ");
//         PrintFromNtol(n - 1);
//     }

//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         PrintFromNtol(n);
//     }

// }


// "Task 3"

// using System;

// class Program
// {
//     static int Sum(int n)

//     {
//         if(n==0) return 0;
//         return n + Sum(n - 1);
//     }

// static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         Console.WriteLine(Sum(n));
//     }

// }


// Task - 4

// using System;

// class Program

// {
//     static void PrintDigits(int n)
//     {
//         if (n == 0) return;
//         PrintDigits(n / 10);
//         Console.Write(n % 10 + " ");
//     }

//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         PrintDigits(n);
//     }

// }

// Task 5

// using System;

// class Program
// {
//     static int CountDigits(int n)
//     {
        
//         if (n < 10) return 1;
//         return 1 + CountDigits(n / 10);
//     }

//     static void Main()
//     {
//      int n = int.Parse(Console.ReadLine());
//      Console.WriteLine(CountDigits(n));        
//     }

// }

// task 6

using System;

class Program
{
    static void Even(int a, int b)
    {
        if (a > b) return;
        if (a % 2 == 0) Console.Write(a + " ");
        Even(a + 1, b);
    }

    static void Odd(int a, int b)
    {
        if (a > b) return;
        if (a % 2 != 0) Console.Write(a + " ");
        Odd(a + 1, b);
    }

    static void Main()
    {
        int a, b;
        var s = Console.ReadLine().Split();
        a = int.Parse(s[0]);
        b = int.Parse(s[1]);

        Console.WriteLine("All even numbers from " + a + " to " + b + " are :");
        Even(a, b);

        Console.WriteLine("\nAll odd numbers from " + a + " to " + b + " are :");
        Odd(a, b);
    }
}
