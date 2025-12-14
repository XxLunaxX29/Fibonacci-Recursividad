using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the position: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Result: " + Fibonacci(n));
        Console.ReadKey();
    }

    static int Fibonacci(int n)
    {
        if (n == 0) return 0;     
        if (n == 1) return 1;     

        return Fibonacci(n - 1) + Fibonacci(n - 2); 
    }
}
