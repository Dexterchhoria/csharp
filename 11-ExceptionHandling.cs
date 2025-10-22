/*
 * LESSON 11: Exception Handling
 * 
 * Learn about try-catch-finally and error handling
 */

using System;

namespace CSharpBasics
{
    class ExceptionHandling
    {
        static void Main(string[] args)
        {
            // BASIC TRY-CATCH
            Console.WriteLine("=== BASIC TRY-CATCH ===");
            try
            {
                int[] numbers = { 1, 2, 3 };
                Console.WriteLine(numbers[5]); // Index out of range
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            
            // SPECIFIC EXCEPTION TYPES
            Console.WriteLine("\n=== SPECIFIC EXCEPTIONS ===");
            try
            {
                int result = 10 / 0;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Cannot divide by zero!");
            }
            
            // MULTIPLE CATCH BLOCKS
            Console.WriteLine("\n=== MULTIPLE CATCH ===");
            try
            {
                string text = null;
                Console.WriteLine(text.Length);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Null reference error");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
            }
            
            // TRY-CATCH-FINALLY
            Console.WriteLine("\n=== TRY-CATCH-FINALLY ===");
            try
            {
                Console.WriteLine("Trying...");
                int x = int.Parse("abc");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid format");
            }
            finally
            {
                Console.WriteLine("Finally block always executes");
            }
            
            // THROWING EXCEPTIONS
            Console.WriteLine("\n=== THROWING EXCEPTIONS ===");
            try
            {
                CheckAge(-5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Caught: {ex.Message}");
            }
            
            Console.ReadKey();
        }
        
        static void CheckAge(int age)
        {
            if (age < 0)
            {
                throw new ArgumentException("Age cannot be negative");
            }
            Console.WriteLine($"Age is valid: {age}");
        }
    }
}

/*
 * EXCEPTION HIERARCHY:
 * - Exception (base class)
 *   - SystemException
 *     - NullReferenceException
 *     - IndexOutOfRangeException
 *     - DivideByZeroException
 *     - FormatException
 *   - ApplicationException
 *     - Custom exceptions
 */
