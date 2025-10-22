/*
 * LESSON 5: Loops
 * 
 * Learn about for, while, do-while, and foreach loops
 */

using System;

namespace CSharpBasics
{
    class Loops
    {
        static void Main(string[] args)
        {
            // FOR LOOP
            Console.WriteLine("=== FOR LOOP ===");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Iteration {i}");
            }
            
            // FOR LOOP - COUNTING DOWN
            Console.WriteLine("\n=== COUNTING DOWN ===");
            for (int i = 5; i >= 1; i--)
            {
                Console.WriteLine($"Countdown: {i}");
            }
            Console.WriteLine("Blast off!");
            
            // FOR LOOP - STEP BY 2
            Console.WriteLine("\n=== EVEN NUMBERS ===");
            for (int i = 0; i <= 10; i += 2)
            {
                Console.WriteLine(i);
            }
            
            // WHILE LOOP
            Console.WriteLine("\n=== WHILE LOOP ===");
            int count = 1;
            while (count <= 5)
            {
                Console.WriteLine($"Count: {count}");
                count++;
            }
            
            // DO-WHILE LOOP (executes at least once)
            Console.WriteLine("\n=== DO-WHILE LOOP ===");
            int num = 1;
            do
            {
                Console.WriteLine($"Number: {num}");
                num++;
            } while (num <= 5);
            
            // DO-WHILE - EXECUTES EVEN IF CONDITION IS FALSE
            Console.WriteLine("\n=== DO-WHILE (FALSE CONDITION) ===");
            int x = 10;
            do
            {
                Console.WriteLine("This runs once even though x > 5");
            } while (x < 5);
            
            // FOREACH LOOP (for arrays/collections)
            Console.WriteLine("\n=== FOREACH LOOP ===");
            string[] fruits = { "Apple", "Banana", "Orange", "Mango" };
            
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }
            
            // NESTED LOOPS
            Console.WriteLine("\n=== NESTED LOOPS (MULTIPLICATION TABLE) ===");
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    Console.Write($"{i * j}\t");
                }
                Console.WriteLine();
            }
            
            // BREAK STATEMENT
            Console.WriteLine("\n=== BREAK STATEMENT ===");
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    Console.WriteLine("Breaking at 5");
                    break;  // Exit the loop
                }
                Console.WriteLine(i);
            }
            
            // CONTINUE STATEMENT
            Console.WriteLine("\n=== CONTINUE STATEMENT ===");
            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                {
                    Console.WriteLine("Skipping 3");
                    continue;  // Skip this iteration
                }
                Console.WriteLine(i);
            }
            
            // INFINITE LOOP (commented out to prevent hanging)
            Console.WriteLine("\n=== INFINITE LOOP (EXAMPLE) ===");
            Console.WriteLine("// while (true) { ... }");
            Console.WriteLine("// Use break to exit infinite loops");
            
            // PRACTICAL EXAMPLE: SUM OF NUMBERS
            Console.WriteLine("\n=== SUM OF NUMBERS 1-10 ===");
            int sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Sum: {sum}");
            
            // PRACTICAL EXAMPLE: FACTORIAL
            Console.WriteLine("\n=== FACTORIAL OF 5 ===");
            int factorial = 1;
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
            }
            Console.WriteLine($"{n}! = {factorial}");
            
            // PRACTICAL EXAMPLE: FIND FIRST EVEN NUMBER
            Console.WriteLine("\n=== FIND FIRST EVEN NUMBER ===");
            int[] numbers = { 1, 3, 5, 8, 9, 10 };
            
            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine($"First even number: {number}");
                    break;
                }
            }
            
            // PATTERN PRINTING
            Console.WriteLine("\n=== PATTERN PRINTING ===");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            
            Console.ReadKey();
        }
    }
}

/*
 * LOOP COMPARISON:
 * 
 * FOR: Use when you know the number of iterations
 * WHILE: Use when condition-based, unknown iterations
 * DO-WHILE: Use when you need at least one execution
 * FOREACH: Use for iterating through collections/arrays
 * 
 * CONTROL STATEMENTS:
 * BREAK: Exit the loop completely
 * CONTINUE: Skip current iteration, continue with next
 */
