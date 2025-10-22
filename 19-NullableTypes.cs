/*
 * LESSON 19: Nullable Types and Null Safety
 * 
 * Learn about nullable value types and null handling
 */

using System;

namespace CSharpBasics
{
    class NullableTypes
    {
        static void Main(string[] args)
        {
            // NULLABLE VALUE TYPES
            Console.WriteLine("=== NULLABLE TYPES ===");
            
            int? nullableInt = null;  // Can be null
            int? anotherInt = 10;
            
            Console.WriteLine($"nullableInt: {nullableInt}");
            Console.WriteLine($"anotherInt: {anotherInt}");
            
            // HasValue and Value properties
            if (anotherInt.HasValue)
            {
                Console.WriteLine($"Value: {anotherInt.Value}");
            }
            
            // NULL COALESCING OPERATOR
            Console.WriteLine("\n=== NULL COALESCING ===");
            int? number = null;
            int result = number ?? 0;  // Use 0 if null
            Console.WriteLine($"Result: {result}");
            
            // NULL CONDITIONAL OPERATOR
            Console.WriteLine("\n=== NULL CONDITIONAL ===");
            string text = null;
            int? length = text?.Length;  // Returns null if text is null
            Console.WriteLine($"Length: {length}");
            
            string name = "Alice";
            int? nameLength = name?.Length;
            Console.WriteLine($"Name length: {nameLength}");
            
            // NULL COALESCING ASSIGNMENT (C# 8.0+)
            Console.WriteLine("\n=== NULL COALESCING ASSIGNMENT ===");
            string message = null;
            message ??= "Default message";  // Assign if null
            Console.WriteLine($"Message: {message}");
            
            Console.ReadKey();
        }
    }
}
