using System.Reflection;
using _33Demo_TableAttribute;

namespace _34Demo_MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\DOT NET\Day_2\06Demo_OOP\32Demo_EmployeeLib\bin\Debug\net10.0\32Demo_EmployeeLib.dll";
            Assembly asmRef = Assembly.LoadFrom(path);
            Type[] allTypes = asmRef.GetTypes();
            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];

                string query = "CREATE TABLE ";
                Attribute[] allTypeAttr = type.GetCustomAttributes().ToArray();

                for (int j = 0; j < allTypeAttr.Length; j++)
                {


                    Attribute currentAttr = allTypeAttr[j];

                    if (currentAttr is TableAttribute)
                    {
                        TableAttribute t = currentAttr as TableAttribute;

                        query = query + t.TableName + "(";
                    }
                }


                PropertyInfo[] allProperties = type.GetProperties();
                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];
                    Attribute[] propAttr = prop.GetCustomAttributes().ToArray();
                    for (int k = 0; k < propAttr.Length; k++)
                    {
                        Attribute pAttr = propAttr[k];

                        if (pAttr is ColumnAttribute)
                        {
                            ColumnAttribute c = pAttr as ColumnAttribute;

                            query = query + c.ColumnName + " " + c.ColumnType + ",";
                        }
                    }
                    //Console.WriteLine(prop.Name);
                }

                query = query.TrimEnd(',')+ ")";
                Console.WriteLine(query);


                string filePath = @"D:\DOT NET\Day_2\06Demo_OOP\34Demo_MyORM\SQL_Queries\sqlquery.sql";
                File.WriteAllText(filePath, query);

                Console.WriteLine("done");

                //Console.WriteLine(type.FullName);
            }



        }
    }
}
