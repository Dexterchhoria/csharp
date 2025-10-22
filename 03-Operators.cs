/*
 * LESSON 3: Operators
 * 
 * Learn about arithmetic, comparison, logical, and other operators
 */

using System;

namespace CSharpBasics
{
    class Operators
    {
        static void Main(string[] args)
        {
            // ARITHMETIC OPERATORS
            int a = 10, b = 3;
            
            Console.WriteLine("=== ARITHMETIC OPERATORS ===");
            Console.WriteLine($"Addition: {a} + {b} = {a + b}");
            Console.WriteLine($"Subtraction: {a} - {b} = {a - b}");
            Console.WriteLine($"Multiplication: {a} * {b} = {a * b}");
            Console.WriteLine($"Division: {a} / {b} = {a / b}");
            Console.WriteLine($"Modulus: {a} % {b} = {a % b}");
            
            // INCREMENT AND DECREMENT
            int x = 5;
            Console.WriteLine($"\nOriginal x: {x}");
            Console.WriteLine($"x++: {x++}");  // Post-increment (use then increment)
            Console.WriteLine($"After x++: {x}");
            Console.WriteLine($"++x: {++x}");  // Pre-increment (increment then use)
            
            // COMPARISON OPERATORS
            Console.WriteLine("\n=== COMPARISON OPERATORS ===");
            Console.WriteLine($"{a} == {b}: {a == b}");  // Equal to
            Console.WriteLine($"{a} != {b}: {a != b}");  // Not equal to
            Console.WriteLine($"{a} > {b}: {a > b}");    // Greater than
            Console.WriteLine($"{a} < {b}: {a < b}");    // Less than
            Console.WriteLine($"{a} >= {b}: {a >= b}");  // Greater or equal
            Console.WriteLine($"{a} <= {b}: {a <= b}");  // Less or equal
            
            // LOGICAL OPERATORS
            bool isAdult = true;
            bool hasID = false;
            
            Console.WriteLine("\n=== LOGICAL OPERATORS ===");
            Console.WriteLine($"AND (&&): {isAdult} && {hasID} = {isAdult && hasID}");
            Console.WriteLine($"OR (||): {isAdult} || {hasID} = {isAdult || hasID}");
            Console.WriteLine($"NOT (!): !{hasID} = {!hasID}");
            
            // ASSIGNMENT OPERATORS
            Console.WriteLine("\n=== ASSIGNMENT OPERATORS ===");
            int num = 10;
            Console.WriteLine($"Initial: {num}");
            
            num += 5;  // num = num + 5
            Console.WriteLine($"After += 5: {num}");
            
            num -= 3;  // num = num - 3
            Console.WriteLine($"After -= 3: {num}");
            
            num *= 2;  // num = num * 2
            Console.WriteLine($"After *= 2: {num}");
            
            num /= 4;  // num = num / 4
            Console.WriteLine($"After /= 4: {num}");
            
            // TERNARY OPERATOR
            Console.WriteLine("\n=== TERNARY OPERATOR ===");
            int age = 20;
            string status = (age >= 18) ? "Adult" : "Minor";
            Console.WriteLine($"Age {age} is: {status}");
            
            // NULL COALESCING OPERATOR
            Console.WriteLine("\n=== NULL COALESCING ===");
            string name = null;
            string displayName = name ?? "Guest";  // Use "Guest" if name is null
            Console.WriteLine($"Display Name: {displayName}");
            
            // BITWISE OPERATORS
            Console.WriteLine("\n=== BITWISE OPERATORS ===");
            int p = 5;   // 0101 in binary
            int q = 3;   // 0011 in binary
            
            Console.WriteLine($"AND (&): {p} & {q} = {p & q}");    // 0001 = 1
            Console.WriteLine($"OR (|): {p} | {q} = {p | q}");     // 0111 = 7
            Console.WriteLine($"XOR (^): {p} ^ {q} = {p ^ q}");    // 0110 = 6
            Console.WriteLine($"NOT (~): ~{p} = {~p}");            // Inverts bits
            Console.WriteLine($"Left Shift (<<): {p} << 1 = {p << 1}");   // 1010 = 10
            Console.WriteLine($"Right Shift (>>): {p} >> 1 = {p >> 1}");  // 0010 = 2
            
            Console.ReadKey();
        }
    }
}

/*
 * OPERATOR PRECEDENCE (High to Low):
 * 1. Parentheses ()
 * 2. Unary (++, --, !)
 * 3. Multiplicative (*, /, %)
 * 4. Additive (+, -)
 * 5. Relational (<, >, <=, >=)
 * 6. Equality (==, !=)
 * 7. Logical AND (&&)
 * 8. Logical OR (||)
 * 9. Ternary (?:)
 * 10. Assignment (=, +=, -=, etc.)
 */
