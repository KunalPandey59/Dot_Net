using System;
using System.Collections.Generic;
using System.Text;

namespace MyLibrary
{
    public class Student
    {
        public void Display()
        {
            Console.WriteLine("Hello Student");
        }

        public int Add(int a, int b)
        {
            return a + b;
        }

        public string GetName(string name)
        {
            return name;
        }
    }
    
}
