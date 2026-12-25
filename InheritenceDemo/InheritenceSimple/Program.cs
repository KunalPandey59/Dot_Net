namespace InheritenceSimple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Animal a = new Animal();
            a.Eat();
            Dog d=  new Dog();
            d.Bark();
            d.Eat();

            Console.ReadLine();
        }
    }

    class Animal
    {
        public virtual void Eat()
        {
            Console.WriteLine("Animal Is eating");
        }
    }
    class Dog:Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is Barking");
        }
    }

}
