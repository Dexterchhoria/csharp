/*
 * LESSON 10: Interfaces and Abstract Classes
 * 
 * Learn about interfaces and abstraction
 */

using System;

namespace CSharpBasics
{
    // Interface - contract that classes must implement
    interface IVehicle
    {
        void Start();
        void Stop();
        int GetSpeed();
    }
    
    // Abstract class - cannot be instantiated
    abstract class Vehicle
    {
        public string Brand { get; set; }
        
        // Abstract method - must be implemented by derived classes
        public abstract void Honk();
        
        // Regular method
        public void DisplayBrand()
        {
            Console.WriteLine($"Brand: {Brand}");
        }
    }
    
    // Class implementing interface and inheriting abstract class
    class Car : Vehicle, IVehicle
    {
        private int speed;
        
        public Car(string brand)
        {
            Brand = brand;
            speed = 0;
        }
        
        public void Start()
        {
            Console.WriteLine($"{Brand} car is starting...");
            speed = 10;
        }
        
        public void Stop()
        {
            Console.WriteLine($"{Brand} car is stopping...");
            speed = 0;
        }
        
        public int GetSpeed()
        {
            return speed;
        }
        
        public override void Honk()
        {
            Console.WriteLine("Beep beep!");
        }
    }
    
    class OOPInterfaces
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INTERFACES ===");
            
            Car car = new Car("Toyota");
            car.DisplayBrand();
            car.Start();
            Console.WriteLine($"Speed: {car.GetSpeed()}");
            car.Honk();
            car.Stop();
            
            Console.ReadKey();
        }
    }
}
