using _02Demo_CoreDotNet_Template.Logics;

namespace _02Demo_CoreDotNet_Template
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Emp emp1 = new Emp();
            emp1.Show();

            MyClass obj = new MyClass();
        }

        public class MyClass
        {
        }
    }
}