/*
 * LESSON 8: Object-Oriented Programming - Classes
 * 
 * Learn about classes, objects, properties, and constructors
 */

using System;

namespace CSharpBasics
{
    // Define a class
    class Person
    {
        // Fields (private by default)
        private string name;
        private int age;
        
        // Properties (public access to fields)
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        
        public int Age
        {
            get { return age; }
            set 
            { 
                if (value >= 0)
                    age = value;
            }
        }
        
        // Auto-implemented property
        public string Email { get; set; }
        
        // Constructor
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        
        // Default constructor
        public Person()
        {
            name = "Unknown";
            age = 0;
        }
        
        // Method
        public void Introduce()
        {
            Console.WriteLine($"Hi, I'm {name} and I'm {age} years old.");
        }
    }
    
    // Class with static members
    class Calculator
    {
        public static double Pi = 3.14159;
        
        public static int Add(int a, int b)
        {
            return a + b;
        }
    }
    
    class OOPClasses
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CLASSES AND OBJECTS ===");
            
            // Create objects
            Person person1 = new Person("Alice", 25);
            person1.Email = "alice@email.com";
            person1.Introduce();
            
            Person person2 = new Person();
            person2.Name = "Bob";
            person2.Age = 30;
            person2.Introduce();
            
            // Access properties
            Console.WriteLine($"Email: {person1.Email}");
            
            // Static members (no object needed)
            Console.WriteLine($"\nPi: {Calculator.Pi}");
            Console.WriteLine($"5 + 3 = {Calculator.Add(5, 3)}");
            
            Console.ReadKey();
        }
    }
}
