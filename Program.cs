using System;

namespace OOPConceptsDemo
{
    // 1. Abstraction
    abstract class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

        public abstract void Speak(); 
    }

    // 2. Inheritance
    class Dog : Animal
    {
        public Dog(string name) : base(name) { }

        public override void Speak()
        {
            Console.WriteLine($"{Name} says: Woof!");
        }
    }

    // 3. Polymorphism
    class Cat : Animal
    {
        public Cat(string name) : base(name) { }

        public override void Speak()
        {
            Console.WriteLine($"{Name} says: Meow!");
        }
    }

    // 4. Encapsulation
    class Person
    {
        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0)
                    age = value;
                else
                    Console.WriteLine("Age cannot be negative.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Animal myDog = new Dog("Buddy");
            Animal myCat = new Cat("Whiskers");

            myDog.Speak(); 
            myCat.Speak(); 

            
            Person person = new Person();
            person.Age = 25;
            Console.WriteLine($"Person's age: {person.Age}");

            person.Age = -5; 
        }
    }
}