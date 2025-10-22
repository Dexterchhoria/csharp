/*
 * LESSON 13: Generics
 * 
 * Learn about generic types and methods
 */

using System;
using System.Collections.Generic;

namespace CSharpBasics
{
    // Generic class
    class Box<T>
    {
        private T content;
        
        public void Pack(T item)
        {
            content = item;
            Console.WriteLine($"Packed: {item}");
        }
        
        public T Unpack()
        {
            return content;
        }
    }
    
    // Generic method
    class Utility
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        
        public static T GetMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
    }
    
    class Generics
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GENERIC CLASS ===");
            
            Box<int> intBox = new Box<int>();
            intBox.Pack(123);
            Console.WriteLine($"Unpacked: {intBox.Unpack()}");
            
            Box<string> stringBox = new Box<string>();
            stringBox.Pack("Hello");
            Console.WriteLine($"Unpacked: {stringBox.Unpack()}");
            
            Console.WriteLine("\n=== GENERIC METHODS ===");
            
            int x = 5, y = 10;
            Console.WriteLine($"Before swap: x={x}, y={y}");
            Utility.Swap(ref x, ref y);
            Console.WriteLine($"After swap: x={x}, y={y}");
            
            Console.WriteLine($"Max of 5 and 10: {Utility.GetMax(5, 10)}");
            Console.WriteLine($"Max of 'a' and 'z': {Utility.GetMax('a', 'z')}");
            
            // Generic collections
            Console.WriteLine("\n=== GENERIC COLLECTIONS ===");
            List<string> names = new List<string> { "Alice", "Bob", "Charlie" };
            Dictionary<int, string> students = new Dictionary<int, string>
            {
                { 1, "John" },
                { 2, "Jane" }
            };
            
            Console.WriteLine($"Names: {string.Join(", ", names)}");
            
            Console.ReadKey();
        }
    }
}
