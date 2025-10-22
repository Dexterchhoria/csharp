/*
 * LESSON 18: Design Patterns
 * 
 * Learn about common design patterns in C#
 */

using System;
using System.Collections.Generic;

namespace CSharpBasics
{
    // SINGLETON PATTERN
    class Singleton
    {
        private static Singleton instance;
        private static readonly object lockObj = new object();
        
        private Singleton() { }
        
        public static Singleton Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObj)
                    {
                        if (instance == null)
                        {
                            instance = new Singleton();
                        }
                    }
                }
                return instance;
            }
        }
        
        public void DoSomething()
        {
            Console.WriteLine("Singleton instance method");
        }
    }
    
    // FACTORY PATTERN
    interface IShape
    {
        void Draw();
    }
    
    class Circle : IShape
    {
        public void Draw() => Console.WriteLine("Drawing Circle");
    }
    
    class Square : IShape
    {
        public void Draw() => Console.WriteLine("Drawing Square");
    }
    
    class ShapeFactory
    {
        public static IShape CreateShape(string type)
        {
            return type.ToLower() switch
            {
                "circle" => new Circle(),
                "square" => new Square(),
                _ => throw new ArgumentException("Invalid shape")
            };
        }
    }
    
    // OBSERVER PATTERN
    interface IObserver
    {
        void Update(string message);
    }
    
    class ConcreteObserver : IObserver
    {
        private string name;
        
        public ConcreteObserver(string name)
        {
            this.name = name;
        }
        
        public void Update(string message)
        {
            Console.WriteLine($"{name} received: {message}");
        }
    }
    
    class Subject
    {
        private List<IObserver> observers = new List<IObserver>();
        
        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }
        
        public void Notify(string message)
        {
            foreach (var observer in observers)
            {
                observer.Update(message);
            }
        }
    }
    
    class DesignPatterns
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SINGLETON PATTERN ===");
            Singleton s1 = Singleton.Instance;
            Singleton s2 = Singleton.Instance;
            Console.WriteLine($"Same instance: {s1 == s2}");
            s1.DoSomething();
            
            Console.WriteLine("\n=== FACTORY PATTERN ===");
            IShape circle = ShapeFactory.CreateShape("circle");
            IShape square = ShapeFactory.CreateShape("square");
            circle.Draw();
            square.Draw();
            
            Console.WriteLine("\n=== OBSERVER PATTERN ===");
            Subject subject = new Subject();
            subject.Attach(new ConcreteObserver("Observer1"));
            subject.Attach(new ConcreteObserver("Observer2"));
            subject.Notify("Hello Observers!");
            
            Console.ReadKey();
        }
    }
}
