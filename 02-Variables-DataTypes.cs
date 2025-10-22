/*
 * LESSON 2: Variables and Data Types
 * 
 * Learn about different data types and how to declare variables
 */

using System;

namespace CSharpBasics
{
    class VariablesAndDataTypes
    {
        static void Main(string[] args)
        {
            // INTEGER TYPES
            int age = 25;                    // 32-bit integer
            long population = 7800000000L;   // 64-bit integer
            short temperature = -10;         // 16-bit integer
            byte level = 255;                // 8-bit unsigned integer
            
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Population: {population}");
            
            // FLOATING POINT TYPES
            float price = 19.99f;            // 32-bit floating point
            double pi = 3.14159265359;       // 64-bit floating point
            decimal money = 1000.50m;        // 128-bit precise decimal
            
            Console.WriteLine($"Price: ${price}");
            Console.WriteLine($"Pi: {pi}");
            Console.WriteLine($"Money: ${money}");
            
            // CHARACTER AND STRING
            char grade = 'A';                // Single character
            string name = "John Doe";        // Text string
            
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Name: {name}");
            
            // BOOLEAN
            bool isStudent = true;
            bool hasLicense = false;
            
            Console.WriteLine($"Is Student: {isStudent}");
            Console.WriteLine($"Has License: {hasLicense}");
            
            // VAR KEYWORD (implicit typing)
            var city = "New York";           // Compiler infers string
            var count = 100;                 // Compiler infers int
            
            Console.WriteLine($"City: {city}");
            Console.WriteLine($"Count: {count}");
            
            // CONSTANTS
            const double GRAVITY = 9.81;
            const string APP_NAME = "MyApp";
            
            Console.WriteLine($"Gravity: {GRAVITY} m/s²");
            Console.WriteLine($"App: {APP_NAME}");
            
            // TYPE CONVERSION
            int num1 = 10;
            double num2 = num1;              // Implicit conversion
            
            double num3 = 9.8;
            int num4 = (int)num3;            // Explicit conversion (casting)
            
            Console.WriteLine($"Converted: {num2}, {num4}");
            
            // STRING TO NUMBER
            string strNum = "123";
            int parsedNum = int.Parse(strNum);
            int.TryParse("456", out int result);
            
            Console.WriteLine($"Parsed: {parsedNum}, {result}");
            
            Console.ReadKey();
        }
    }
}

/*
 * DATA TYPE SUMMARY:
 * 
 * Integers: byte, short, int, long
 * Floating: float, double, decimal
 * Character: char
 * Text: string
 * Boolean: bool
 * 
 * Use 'var' for implicit typing (compiler determines type)
 * Use 'const' for values that never change
 */
