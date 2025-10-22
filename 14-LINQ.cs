/*
 * LESSON 14: LINQ (Language Integrated Query)
 * 
 * Learn about querying collections with LINQ
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpBasics
{
    class LINQ
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            // QUERY SYNTAX
            Console.WriteLine("=== QUERY SYNTAX ===");
            var evenNumbers = from num in numbers
                             where num % 2 == 0
                             select num;
            
            foreach (var num in evenNumbers)
            {
                Console.Write($"{num} ");
            }
            
            // METHOD SYNTAX
            Console.WriteLine("\n\n=== METHOD SYNTAX ===");
            var oddNumbers = numbers.Where(n => n % 2 != 0);
            
            foreach (var num in oddNumbers)
            {
                Console.Write($"{num} ");
            }
            
            // COMMON LINQ OPERATIONS
            Console.WriteLine("\n\n=== LINQ OPERATIONS ===");
            
            // Select (projection)
            var squared = numbers.Select(n => n * n);
            Console.WriteLine($"Squared: {string.Join(", ", squared)}");
            
            // Where (filter)
            var greaterThan5 = numbers.Where(n => n > 5);
            Console.WriteLine($"Greater than 5: {string.Join(", ", greaterThan5)}");
            
            // OrderBy
            int[] unsorted = { 5, 2, 8, 1, 9 };
            var sorted = unsorted.OrderBy(n => n);
            Console.WriteLine($"Sorted: {string.Join(", ", sorted)}");
            
            // First, Last, Single
            Console.WriteLine($"First: {numbers.First()}");
            Console.WriteLine($"Last: {numbers.Last()}");
            
            // Any, All
            Console.WriteLine($"Any > 5: {numbers.Any(n => n > 5)}");
            Console.WriteLine($"All > 0: {numbers.All(n => n > 0)}");
            
            // Count, Sum, Average, Min, Max
            Console.WriteLine($"Count: {numbers.Count()}");
            Console.WriteLine($"Sum: {numbers.Sum()}");
            Console.WriteLine($"Average: {numbers.Average()}");
            Console.WriteLine($"Min: {numbers.Min()}");
            Console.WriteLine($"Max: {numbers.Max()}");
            
            // WORKING WITH OBJECTS
            Console.WriteLine("\n=== LINQ WITH OBJECTS ===");
            var people = new[]
            {
                new { Name = "Alice", Age = 25 },
                new { Name = "Bob", Age = 30 },
                new { Name = "Charlie", Age = 20 }
            };
            
            var adults = people.Where(p => p.Age >= 25)
                              .OrderBy(p => p.Name);
            
            foreach (var person in adults)
            {
                Console.WriteLine($"{person.Name} - {person.Age}");
            }
            
            Console.ReadKey();
        }
    }
}
