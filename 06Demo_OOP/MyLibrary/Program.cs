using System.Reflection;

namespace MyLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string path = @"D:\DOT NET\Day_2\06Demo_OOP\MyLibrary\bin\Debug\net10.0\MyLibrary.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] allTypes = asmRef.GetTypes();

            foreach (Type type in allTypes)
            {
                Console.WriteLine(type.FullName);
            }
        }
    }
}
