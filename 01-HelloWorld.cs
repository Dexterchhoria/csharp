/*
 * LESSON 1: Hello World - Your First C# Program
 * 
 * This is the simplest C# program. It demonstrates:
 * - Basic program structure
 * - Using namespaces
 * - The Main method (entry point)
 * - Console output
 */

using System;

namespace CSharpBasics
{
    class HelloWorld
    {
        // Main is the entry point of every C# application
        static void Main(string[] args)
        {
            // Print to console
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Welcome to C# programming!");
            
            // Write without newline
            Console.Write("This is ");
            Console.Write("on the same line.\n");
            
            // Wait for user input before closing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

/*
 * KEY CONCEPTS:
 * - using System: Imports the System namespace
 * - namespace: Organizes code into logical groups
 * - class: Blueprint for objects (everything in C# is in a class)
 * - static void Main: The starting point of execution
 * - Console.WriteLine(): Outputs text with a newline
 * - Console.Write(): Outputs text without a newline
 */
