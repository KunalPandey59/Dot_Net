using _02Demo.Logics;

namespace _02Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Emp emp = new Emp();
            emp.Greet();

            MyClass cls = new MyClass();
            cls.Show();

        }
    }

    public class MyClass
    {
        public void Show()
        {
            Console.WriteLine("Enter String Input");
            string input = Console.ReadLine();
            Console.WriteLine(input);

            Type checkType = input.GetType();
            Console.WriteLine(checkType);

            Console.WriteLine("ENter interger input");
            int num =   Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(num);

            Type checkTypeint = num.GetType();
            Console.WriteLine(checkTypeint);

            int a = 10;
            string name = "kunal";

            Console.WriteLine($"numer {a} name kya hai {name}");

        }
    }
}
