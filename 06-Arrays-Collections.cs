/*
 * LESSON 6: Arrays and Collections
 * 
 * Learn about arrays, Lists, Dictionaries, and other collections
 */

using System;
using System.Collections.Generic;

namespace CSharpBasics
{
    class ArraysAndCollections
    {
        static void Main(string[] args)
        {
            // ARRAYS - Fixed size
            Console.WriteLine("=== ARRAYS ===");
            int[] numbers = { 1, 2, 3, 4, 5 };
            string[] fruits = new string[3] { "Apple", "Banana", "Orange" };
            
            Console.WriteLine($"First number: {numbers[0]}");
            Console.WriteLine($"Array length: {numbers.Length}");
            
            // Iterate through array
            foreach (int num in numbers)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            
            // MULTI-DIMENSIONAL ARRAYS
            Console.WriteLine("\n=== 2D ARRAY ===");
            int[,] matrix = { { 1, 2 }, { 3, 4 }, { 5, 6 } };
            Console.WriteLine($"Element [1,1]: {matrix[1, 1]}");
            
            // JAGGED ARRAYS
            Console.WriteLine("\n=== JAGGED ARRAY ===");
            int[][] jagged = new int[2][];
            jagged[0] = new int[] { 1, 2, 3 };
            jagged[1] = new int[] { 4, 5 };
            
            // LIST - Dynamic size
            Console.WriteLine("\n=== LIST ===");
            List<string> cities = new List<string>();
            cities.Add("New York");
            cities.Add("London");
            cities.Add("Tokyo");
            
            Console.WriteLine($"Cities count: {cities.Count}");
            cities.Remove("London");
            
            foreach (string city in cities)
            {
                Console.WriteLine(city);
            }
            
            // DICTIONARY - Key-Value pairs
            Console.WriteLine("\n=== DICTIONARY ===");
            Dictionary<string, int> ages = new Dictionary<string, int>();
            ages["Alice"] = 25;
            ages["Bob"] = 30;
            ages.Add("Charlie", 35);
            
            Console.WriteLine($"Alice's age: {ages["Alice"]}");
            
            foreach (var pair in ages)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
            
            Console.ReadKey();
        }
    }
}
