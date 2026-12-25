using _01Demo_CSharp_Net.Logics;

namespace _01Demo_CSharp_Net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            Console.ReadLine();

            Emp obj = new Emp();
            obj.Greet();
            Emp obj2 = new Emp();
            obj2.Greet();
        }
    }
}
