using System;

namespace LaptopConfigurator
{
    // 1. The Product
    // The complex object we are trying to build.
    public class Laptop
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string Storage { get; set; }
        public bool HasTouchscreen { get; set; }
        public bool HasRGB { get; set; }
        
        // Default constructor
        public Laptop() { }
    }

    // 2. The Builder
    // This handles the step-by-step construction logic.
    public class LaptopBuilder
    {
        private Laptop _laptop = new Laptop();

        public LaptopBuilder SetProcessor(string cpu) 
        {
            _laptop.CPU = cpu;
            return this;
        }

        public LaptopBuilder SetMemory(int gb) 
        {
            _laptop.RAM = gb;
            return this;
        }

        public LaptopBuilder SetStorage(string storage)
        {
            _laptop.Storage = storage;
            return this;
        }

        public LaptopBuilder AddTouchscreen() 
        {
            _laptop.HasTouchscreen = true;
            return this;
        }

        public LaptopBuilder AddRGB()
        {
            _laptop.HasRGB = true;
            return this;
        }

        // The final step that returns the configured object
        public Laptop Build() => _laptop;
    }

    // 3. The Client
    class Program
    {
        static void Main(string[] args)
        {
            // Using method chaining to configure the laptop
            var laptop = new LaptopBuilder()
                .SetProcessor("Intel i7")
                .SetMemory(16)
                .SetStorage("1TB NVMe SSD")
                .AddTouchscreen()
                .Build();


            // Output the results
            Console.WriteLine("--- Customized Laptop Order ---");
            Console.WriteLine($"CPU: {laptop.CPU}");
            Console.WriteLine($"RAM: {laptop.RAM}GB");
            Console.WriteLine($"Storage: {laptop.Storage}");
            Console.WriteLine($"Touchscreen: {laptop.HasTouchscreen}");
            Console.WriteLine($"RGB: {laptop.HasRGB}");
            Console.WriteLine("--------------------------------");

         
        }
    }
}