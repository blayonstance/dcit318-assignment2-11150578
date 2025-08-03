using System;

namespace InheritanceDemo
{
    
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

  
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Inheritance & Method Overriding ===");

            Animal generic = new Animal();
            Animal dog = new Dog();
            Animal cat = new Cat();

            generic.MakeSound(); 
            dog.MakeSound();    
            cat.MakeSound();   

            
            Console.WriteLine("\n-- Polymorphism Demo --");
            Animal[] animals = { new Dog(), new Cat(), new Animal() };
            foreach (var a in animals)
                a.MakeSound();
        }
    }
}
