using System;
using System.Collections.Generic;
using System.Text;

namespace ADV_Cs01
{
    public class Animal
    {
        public string Name { get; set; }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating");
        }
    }
    public class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is barking");
        }
    }

    public class Cat : Animal
    {
        public void Meow()
        {
            Console.WriteLine("Cat is meowing");
        }
    }
    public class AnimalManager<T> where T : Animal
    {
        public void Feed(T animal)
        {
            animal.Eat();
        }
    }
}
