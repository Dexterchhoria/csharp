/*
 * LESSON 7: Methods (Functions)
 * 
 * Learn how to create and use methods
 */

using System;

namespace CSharpBasics
{
    class Methods
    {
        // Method with no parameters and no return value
        static void Greet()
        {
            Console.WriteLine("Hello from a method!");
        }
        
        // Method with parameters
        static void GreetPerson(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
        
        // Method with return value
        static int Add(int a, int b)
        {
            return a + b;
        }
        
        // Method with multiple parameters and return
        static double CalculateArea(double length, double width)
        {
            return length * width;
        }
        
        // Method with default parameters
        static void PrintMessage(string message = "Default message")
        {
            Console.WriteLine(message);
        }
        
        // Method overloading (same name, different parameters)
        static int Multiply(int a, int b)
        {
            return a * b;
        }
        
        static double Multiply(double a, double b)
        {
            return a * b;
        }
        
        // Method with out parameter
        static void GetValues(out int x, out int y)
        {
            x = 10;
            y = 20;
        }
        
        // Method with ref parameter
        static void DoubleValue(ref int number)
        {
            number *= 2;
        }
        
        // Recursive method
        static int Factorial(int n)
        {
            if (n <= 1)
                return 1;
            return n * Factorial(n - 1);
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("=== METHODS ===");
            
            Greet();
            GreetPerson("Alice");
            
            int sum = Add(5, 3);
            Console.WriteLine($"Sum: {sum}");
            
            double area = CalculateArea(5.5, 3.2);
            Console.WriteLine($"Area: {area}");
            
            PrintMessage();
            PrintMessage("Custom message");
            
            Console.WriteLine($"Multiply int: {Multiply(4, 5)}");
            Console.WriteLine($"Multiply double: {Multiply(4.5, 2.0)}");
            
            GetValues(out int a, out int b);
            Console.WriteLine($"Out values: {a}, {b}");
            
            int num = 5;
            DoubleValue(ref num);
            Console.WriteLine($"Doubled: {num}");
            
            Console.WriteLine($"Factorial of 5: {Factorial(5)}");
            
            Console.ReadKey();
        }
    }
}
