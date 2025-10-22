/*
 * LESSON 17: Attributes and Reflection
 * 
 * Learn about metadata and runtime type inspection
 */

using System;
using System.Reflection;

namespace CSharpBasics
{
    // Custom attribute
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    class DeveloperAttribute : Attribute
    {
        public string Name { get; set; }
        public string Date { get; set; }
        
        public DeveloperAttribute(string name)
        {
            Name = name;
            Date = DateTime.Now.ToString("yyyy-MM-dd");
        }
    }
    
    // Using attributes
    [Developer("Alice")]
    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        
        [Developer("Bob")]
        public void Display()
        {
            Console.WriteLine($"{Name}: ${Price}");
        }
    }
    
    class AttributesReflection
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== REFLECTION ===");
            
            // Get type information
            Type type = typeof(Product);
            Console.WriteLine($"Type: {type.Name}");
            Console.WriteLine($"Namespace: {type.Namespace}");
            
            // Get properties
            Console.WriteLine("\nProperties:");
            foreach (PropertyInfo prop in type.GetProperties())
            {
                Console.WriteLine($"- {prop.Name} ({prop.PropertyType.Name})");
            }
            
            // Get methods
            Console.WriteLine("\nMethods:");
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Console.WriteLine($"- {method.Name}");
            }
            
            // Get custom attributes
            Console.WriteLine("\n=== ATTRIBUTES ===");
            var classAttr = type.GetCustomAttribute<DeveloperAttribute>();
            if (classAttr != null)
            {
                Console.WriteLine($"Class developed by: {classAttr.Name} on {classAttr.Date}");
            }
            
            // Create instance using reflection
            Console.WriteLine("\n=== CREATE INSTANCE ===");
            object obj = Activator.CreateInstance(type);
            PropertyInfo nameProp = type.GetProperty("Name");
            PropertyInfo priceProp = type.GetProperty("Price");
            
            nameProp.SetValue(obj, "Laptop");
            priceProp.SetValue(obj, 999.99);
            
            MethodInfo displayMethod = type.GetMethod("Display");
            displayMethod.Invoke(obj, null);
            
            Console.ReadKey();
        }
    }
}
