using Microsoft.Data.SqlClient;

namespace _39Demo_AdoNET_ConnectedArchitecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region SELECT QUERY

            string _ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=IETDb;Integrated Security=True;";

            SqlConnection con = new SqlConnection(_ConnectionString);
            //SqlCommand cmd = new SqlCommand();

            //cmd.Connection = con;
            //cmd.CommandText = "SELECT * from Emp";
            //cmd.CommandType = System.Data.CommandType.Text;


            //con.Open();

            //SqlDataReader reader = cmd.ExecuteReader();

            //while (reader.Read())
            //{
            //    //int id =Convert.ToInt32(reader["0"]);
            //    int id = Convert.ToInt32(reader["Id"]);
            //    string name = reader["Name"].ToString();
            //    string address = reader["Address"].ToString();

            //    Console.WriteLine($"Id: {id}, Name: {name}, Address: {address}");

            //}
            //con.Close();

            #endregion


            #region INSERT QUERY
            //SqlConnection con = new SqlConnection(_ConnectionString);



            //SqlCommand cmd = new SqlCommand("INSERT INTO Emp values(4,'Ramesh','Pune')", con);
            ////cmd.Connection = con;
            ////cmd.CommandType = System.Data.CommandType.Text;
            ////cmd.CommandText = "INSERT INTO Emp values (4,'Ramesh','Pune')";
            ////cmd.CommandType = System.Data.CommandType.Text;

            //con.Open();
            //int noRowsAffected = cmd.ExecuteNonQuery();
            //con.Close();

            //if (noRowsAffected > 0)
            //{
            //    Console.WriteLine("Record Inserted Successfully");
            //}
            //else
            //{
            //    Console.WriteLine("Record Insertion Failed");
            //}

            #endregion

            #region UPDATE QUERY
            //SqlConnection con = new SqlConnection(_ConnectionString);
            ////con.Database = "IETDb";
            //int id = 4;
            //string nm = "Suresh";
            //string add = "UK";

            //SqlCommand cmd = new SqlCommand($"UPDATE Emp SET Name = '{nm}', Address='{add}' WHERE Id = {id}", con);

            //con.Open();

            //int noRowsAfftected = cmd.ExecuteNonQuery();

            //con.Close();

            //if (noRowsAfftected > 0)
            //{
            //    Console.WriteLine("Updated records successfully!!");
            //}

            #endregion


            #region DELETE QUERY
            int id = 4;

            SqlCommand cmd = new SqlCommand($"DELETE FROM Emp WHERE Id = {id}", con);

            con.Open();

            int noRowsAfftected = cmd.ExecuteNonQuery();

            con.Close();

            if (noRowsAfftected > 0)
            {
                Console.WriteLine("Deleted records successfully!!");
            }

            #endregion

            Console.ReadKey();





        }
    }
}
