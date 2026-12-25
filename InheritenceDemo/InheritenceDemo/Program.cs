namespace InheritenceDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Person p = new Child();
            p.Show();
        }
        
    }
    public class Person
    {
        public virtual void Show()
        {
            Console.WriteLine("Hi I Am Person");
        }
    }
    public class Child : Person {

        public override void Show()
        {
            Console.WriteLine("Hi I'm Child");
        }
    }


}
