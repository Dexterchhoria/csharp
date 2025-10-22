/*
 * LESSON 20: Extension Methods
 * 
 * Learn how to add methods to existing types
 */

using System;

namespace CSharpBasics
{
    // Extension methods must be in a static class
    static class StringExtensions
    {
        // Extension method for string
        public static int WordCount(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return 0;
            
            return str.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }
        
        public static string Reverse(this string str)
        {
            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
    
    static class IntExtensions
    {
        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }
        
        public static int Square(this int number)
        {
            return number * number;
        }
    }
    
    class ExtensionMethods
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EXTENSION METHODS ===");
            
            // Using string extensions
            string text = "Hello World from C#";
            Console.WriteLine($"Text: {text}");
            Console.WriteLine($"Word count: {text.WordCount()}");
            Console.WriteLine($"Reversed: {text.Reverse()}");
            
            // Using int extensions
            int number = 5;
            Console.WriteLine($"\nNumber: {number}");
            Console.WriteLine($"Is even: {number.IsEven()}");
            Console.WriteLine($"Squared: {number.Square()}");
            
            Console.ReadKey();
        }
    }
}
