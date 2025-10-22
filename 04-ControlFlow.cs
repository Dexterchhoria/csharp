/*
 * LESSON 4: Control Flow Statements
 * 
 * Learn about if-else, switch, and conditional logic
 */

using System;

namespace CSharpBasics
{
    class ControlFlow
    {
        static void Main(string[] args)
        {
            // IF STATEMENT
            Console.WriteLine("=== IF STATEMENT ===");
            int age = 18;
            
            if (age >= 18)
            {
                Console.WriteLine("You are an adult.");
            }
            
            // IF-ELSE STATEMENT
            Console.WriteLine("\n=== IF-ELSE ===");
            int score = 75;
            
            if (score >= 60)
            {
                Console.WriteLine("You passed!");
            }
            else
            {
                Console.WriteLine("You failed.");
            }
            
            // IF-ELSE IF-ELSE LADDER
            Console.WriteLine("\n=== IF-ELSE IF-ELSE ===");
            int marks = 85;
            
            if (marks >= 90)
            {
                Console.WriteLine("Grade: A+");
            }
            else if (marks >= 80)
            {
                Console.WriteLine("Grade: A");
            }
            else if (marks >= 70)
            {
                Console.WriteLine("Grade: B");
            }
            else if (marks >= 60)
            {
                Console.WriteLine("Grade: C");
            }
            else
            {
                Console.WriteLine("Grade: F");
            }
            
            // NESTED IF
            Console.WriteLine("\n=== NESTED IF ===");
            bool hasTicket = true;
            int ticketAge = 25;
            
            if (hasTicket)
            {
                if (ticketAge < 18)
                {
                    Console.WriteLine("Child ticket holder");
                }
                else
                {
                    Console.WriteLine("Adult ticket holder");
                }
            }
            else
            {
                Console.WriteLine("No ticket");
            }
            
            // SWITCH STATEMENT
            Console.WriteLine("\n=== SWITCH STATEMENT ===");
            int day = 3;
            
            switch (day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                case 7:
                    Console.WriteLine("Weekend!");
                    break;
                default:
                    Console.WriteLine("Invalid day");
                    break;
            }
            
            // SWITCH WITH STRING
            Console.WriteLine("\n=== SWITCH WITH STRING ===");
            string fruit = "apple";
            
            switch (fruit.ToLower())
            {
                case "apple":
                    Console.WriteLine("Red and crunchy");
                    break;
                case "banana":
                    Console.WriteLine("Yellow and soft");
                    break;
                case "orange":
                    Console.WriteLine("Orange and juicy");
                    break;
                default:
                    Console.WriteLine("Unknown fruit");
                    break;
            }
            
            // SWITCH EXPRESSION (C# 8.0+)
            Console.WriteLine("\n=== SWITCH EXPRESSION ===");
            string season = "summer";
            
            string activity = season switch
            {
                "spring" => "Plant flowers",
                "summer" => "Go swimming",
                "fall" => "Collect leaves",
                "winter" => "Build snowman",
                _ => "Unknown season"
            };
            
            Console.WriteLine($"Activity: {activity}");
            
            // TERNARY OPERATOR (SHORTHAND IF-ELSE)
            Console.WriteLine("\n=== TERNARY OPERATOR ===");
            int number = 15;
            string result = (number % 2 == 0) ? "Even" : "Odd";
            Console.WriteLine($"{number} is {result}");
            
            // MULTIPLE CONDITIONS
            Console.WriteLine("\n=== MULTIPLE CONDITIONS ===");
            int temp = 25;
            bool isSunny = true;
            
            if (temp > 20 && isSunny)
            {
                Console.WriteLine("Perfect weather for a picnic!");
            }
            else if (temp > 20 || isSunny)
            {
                Console.WriteLine("Weather is okay.");
            }
            else
            {
                Console.WriteLine("Stay indoors.");
            }
            
            // NULL CHECKING
            Console.WriteLine("\n=== NULL CHECKING ===");
            string name = null;
            
            if (name == null)
            {
                Console.WriteLine("Name is null");
            }
            
            // Using null coalescing
            string displayName = name ?? "Guest";
            Console.WriteLine($"Welcome, {displayName}");
            
            Console.ReadKey();
        }
    }
}

/*
 * KEY POINTS:
 * 
 * - Use if-else for simple conditions
 * - Use switch for multiple discrete values
 * - Switch expressions are more concise (C# 8.0+)
 * - Always include 'break' in switch cases
 * - Use logical operators (&&, ||) for multiple conditions
 * - Ternary operator is shorthand for simple if-else
 */
