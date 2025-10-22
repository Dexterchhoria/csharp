/*
 * LESSON 15: Delegates and Events
 * 
 * Learn about delegates, events, and callbacks
 */

using System;

namespace CSharpBasics
{
    // Delegate declaration
    delegate void Notify(string message);
    
    // Event example
    class Button
    {
        public event EventHandler Clicked;
        
        public void Click()
        {
            Console.WriteLine("Button clicked!");
            OnClicked(EventArgs.Empty);
        }
        
        protected virtual void OnClicked(EventArgs e)
        {
            Clicked?.Invoke(this, e);
        }
    }
    
    class DelegatesAndEvents
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DELEGATES ===");
            
            // Create delegate instance
            Notify notifier = ShowMessage;
            notifier("Hello from delegate!");
            
            // Multicast delegate
            notifier += ShowWarning;
            notifier("Multiple handlers");
            
            // Anonymous method
            Notify anonymous = delegate(string msg)
            {
                Console.WriteLine($"Anonymous: {msg}");
            };
            anonymous("Test");
            
            // Lambda expression
            Notify lambda = (msg) => Console.WriteLine($"Lambda: {msg}");
            lambda("Test lambda");
            
            Console.WriteLine("\n=== EVENTS ===");
            Button btn = new Button();
            btn.Clicked += Button_Clicked;
            btn.Click();
            
            Console.ReadKey();
        }
        
        static void ShowMessage(string message)
        {
            Console.WriteLine($"Message: {message}");
        }
        
        static void ShowWarning(string message)
        {
            Console.WriteLine($"Warning: {message}");
        }
        
        static void Button_Clicked(object sender, EventArgs e)
        {
            Console.WriteLine("Event handler executed!");
        }
    }
}

/*
 * KEY CONCEPTS:
 * - Delegates are type-safe function pointers
 * - Events are based on delegates
 * - Lambda expressions provide concise syntax
 * - Use events for publisher-subscriber pattern
 */
