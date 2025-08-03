using System;

namespace AbstractClassesDemo
{
   
    abstract class Shape
    {
        
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        public double Radius { get; }
        public Circle(double radius) => Radius = radius;

        public override double GetArea() => Math.PI * Radius * Radius;
    }

    class Rectangle : Shape
    {
        public double Width { get; }
        public double Height { get; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea() => Width * Height;
    }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Abstract Classes & Methods ===");

         
            Shape c = new Circle(5);        // radius 5
            Shape r = new Rectangle(4, 7);  // width 4, height 7

            Console.WriteLine($"Circle area (r=5): {c.GetArea():0.###}");
            Console.WriteLine($"Rectangle area (4x7): {r.GetArea():0.###}");

           
            Console.WriteLine("\n-- Polymorphism with Shapes --");
            Shape[] shapes = { new Circle(2.5), new Rectangle(3, 3), new Circle(1) };
            foreach (var s in shapes)
                Console.WriteLine($"{s.GetType().Name} area: {s.GetArea():0.###}");
        }
    }
}
