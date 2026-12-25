namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating object of Child class
            Dog d = new Dog();

            // Calling Parent class method
            d.Eat();

            // Calling Child class method
            d.Bark();

            Console.ReadLine();
        }
    }

    class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating");
        }
    }

    // Child Class
    class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is barking");
        }
    }

}
