using System;

namespace InterfacesDemo
{
   
    interface IMovable
    {
        void Move();
    }

    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Interfaces Demo ===");

            IMovable car = new Car();
            IMovable bike = new Bicycle();

            car.Move();   // Car is moving
            bike.Move();  // Bicycle is moving

           
            Console.WriteLine("\n-- Working via IMovable --");
            IMovable[] movables = { new Car(), new Bicycle() };
            foreach (var m in movables)
                m.Move();
        }
    }
}
