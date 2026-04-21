using System;
using System.Collections.Generic;

namespace LaptopShop
{
    // 1. The Product Class
    public class Laptop
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string Storage { get; set; }
        public bool HasTouchscreen { get; set; }
        public bool HasRGB { get; set; }

        // The "Telescoping Constructor"
        // This is hard to maintain. If we add a 'GPU' property, 
        // we have to break every line of code that calls this constructor.
        public Laptop(string cpu, int ram, string storage, bool hasTouchscreen, bool hasRGB)
        {
            CPU = cpu;
            RAM = ram;
            Storage = storage;
            HasTouchscreen = hasTouchscreen;
            HasRGB = hasRGB;
        }

        public void DisplaySpecs()
        {
            Console.WriteLine("--- Laptop Configuration (Manual) ---");
            Console.WriteLine($"CPU: {CPU}");
            Console.WriteLine($"RAM: {RAM}GB");
            Console.WriteLine($"Storage: {Storage}");
            Console.WriteLine($"Touchscreen: {HasTouchscreen}");
            Console.WriteLine($"RGB Lighting: {HasRGB}");
            Console.WriteLine("------------------------------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // PROBLEM 1: The "Boolean Trap"
            // Looking at the line below, it's impossible to tell which 'true' 
            // refers to the Touchscreen and which refers to the RGB without 
            // checking the Laptop class definition.
            var highEndLaptop = new Laptop("Intel i7", 16, "512GB SSD", true, false);

            // PROBLEM 2: Difficulty with optional parameters
            // If we want a basic laptop, we are still forced to provide values 
            // for every single parameter in the exact order the constructor expects.
            var basicLaptop = new Laptop("Intel i3", 4, "128GB SSD", false, false);

            // Displaying results
            highEndLaptop.DisplaySpecs();
            basicLaptop.DisplaySpecs();
        }
    }
}