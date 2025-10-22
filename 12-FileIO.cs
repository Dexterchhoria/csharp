/*
 * LESSON 12: File Input/Output
 * 
 * Learn how to read and write files
 */

using System;
using System.IO;

namespace CSharpBasics
{
    class FileIO
    {
        static void Main(string[] args)
        {
            string filePath = "sample.txt";
            
            // WRITE TO FILE
            Console.WriteLine("=== WRITING TO FILE ===");
            try
            {
                File.WriteAllText(filePath, "Hello from C#!\n");
                Console.WriteLine("File written successfully");
                
                // Append to file
                File.AppendAllText(filePath, "This is a new line.\n");
                
                // Write multiple lines
                string[] lines = { "Line 1", "Line 2", "Line 3" };
                File.WriteAllLines("lines.txt", lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing: {ex.Message}");
            }
            
            // READ FROM FILE
            Console.WriteLine("\n=== READING FROM FILE ===");
            try
            {
                if (File.Exists(filePath))
                {
                    string content = File.ReadAllText(filePath);
                    Console.WriteLine(content);
                    
                    // Read all lines
                    string[] fileLines = File.ReadAllLines(filePath);
                    foreach (string line in fileLines)
                    {
                        Console.WriteLine($"Line: {line}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading: {ex.Message}");
            }
            
            // USING STREAMWRITER
            Console.WriteLine("\n=== STREAMWRITER ===");
            using (StreamWriter writer = new StreamWriter("stream.txt"))
            {
                writer.WriteLine("Writing with StreamWriter");
                writer.WriteLine("Second line");
            }
            
            // USING STREAMREADER
            Console.WriteLine("\n=== STREAMREADER ===");
            using (StreamReader reader = new StreamReader("stream.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
            
            // FILE INFO
            Console.WriteLine("\n=== FILE INFO ===");
            if (File.Exists(filePath))
            {
                FileInfo info = new FileInfo(filePath);
                Console.WriteLine($"Size: {info.Length} bytes");
                Console.WriteLine($"Created: {info.CreationTime}");
            }
            
            Console.ReadKey();
        }
    }
}
