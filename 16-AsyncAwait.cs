/*
 * LESSON 16: Async/Await - Asynchronous Programming
 * 
 * Learn about async, await, and Task-based programming
 */

using System;
using System.Threading.Tasks;
using System.Net.Http;

namespace CSharpBasics
{
    class AsyncAwait
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== ASYNC/AWAIT ===");
            
            // Simple async method
            Console.WriteLine("Starting async operation...");
            await DoSomethingAsync();
            Console.WriteLine("Async operation completed");
            
            // Multiple async operations
            Console.WriteLine("\n=== PARALLEL TASKS ===");
            Task task1 = Task1();
            Task task2 = Task2();
            
            await Task.WhenAll(task1, task2);
            Console.WriteLine("All tasks completed");
            
            // Async with return value
            Console.WriteLine("\n=== ASYNC WITH RETURN ===");
            int result = await CalculateAsync(5, 3);
            Console.WriteLine($"Result: {result}");
            
            // Exception handling
            Console.WriteLine("\n=== EXCEPTION HANDLING ===");
            try
            {
                await FailingTaskAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught: {ex.Message}");
            }
            
            Console.ReadKey();
        }
        
        static async Task DoSomethingAsync()
        {
            await Task.Delay(1000); // Simulate work
            Console.WriteLine("Work completed");
        }
        
        static async Task Task1()
        {
            await Task.Delay(1000);
            Console.WriteLine("Task 1 completed");
        }
        
        static async Task Task2()
        {
            await Task.Delay(500);
            Console.WriteLine("Task 2 completed");
        }
        
        static async Task<int> CalculateAsync(int a, int b)
        {
            await Task.Delay(500);
            return a + b;
        }
        
        static async Task FailingTaskAsync()
        {
            await Task.Delay(100);
            throw new InvalidOperationException("Something went wrong");
        }
    }
}

/*
 * KEY CONCEPTS:
 * - async marks a method as asynchronous
 * - await pauses execution until task completes
 * - Task represents an async operation
 * - Task<T> returns a value
 * - Use Task.WhenAll for parallel execution
 */
