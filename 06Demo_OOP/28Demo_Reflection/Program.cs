using System.Reflection;

namespace _28Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\DOT NET\Day_2\06Demo_OOP\28Demo_Reflection\bin\Debug\net10.0\28Demo_Reflection.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] allTypes= asmRef.GetTypes();
            

            for (int i=0;i < allTypes.Length; i++)
            {
                Type type = allTypes[i];

                Console.WriteLine(type.FullName);

                MethodInfo[] allMethods=type.GetMethods();



                for (int j=0; j < allMethods.Length; j++)
                {
                    string methodSignature = "";

                    MethodInfo method = allMethods[j];


                    methodSignature = methodSignature+ method.ReturnType.ToString()+" "+method.Name + "(";

                    ParameterInfo[] allParameters = method.GetParameters();
                    for (int k = 0; k < allParameters.Length; k++)
                    {
                       
                        
                            ParameterInfo currentParameter = allParameters[k];

                            methodSignature = methodSignature + currentParameter.ParameterType.ToString() + " " + currentParameter.Name+ ",";
                        
                    }


                    methodSignature= methodSignature.TrimEnd(',');
                    methodSignature= methodSignature + ")";
                    Console.WriteLine(methodSignature);
                }
          

            }

        }
    }
}
