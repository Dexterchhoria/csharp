/*
 * LESSON 9: Inheritance and Polymorphism
 * 
 * Learn about inheritance, base classes, and polymorphism
 */

using System;

namespace CSharpBasics
{
    // Base class
    class Animal
    {
        public string Name { get; set; }
        
        public Animal(string name)
        {
            Name = name;
        }
        
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic animal sound");
        }
        
        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping...");
        }
    }
    
    // Derived class
    class Dog : Animal
    {
        public string Breed { get; set; }
        
        public Dog(string name, string breed) : base(name)
        {
            Breed = breed;
        }
        
        // Override base method
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Woof! Woof!");
        }
        
        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball!");
        }
    }
    
    class Cat : Animal
    {
        public Cat(string name) : base(name) { }
        
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Meow!");
        }
    }
    
    class OOPInheritance
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INHERITANCE ===");
            
            Dog dog = new Dog("Buddy", "Golden Retriever");
            dog.MakeSound();
            dog.Fetch();
            dog.Sleep();
            
            Cat cat = new Cat("Whiskers");
            cat.MakeSound();
            cat.Sleep();
            
            // Polymorphism
            Console.WriteLine("\n=== POLYMORPHISM ===");
            Animal[] animals = { dog, cat };
            
            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }
            
            Console.ReadKey();
        }
    }
}
