
using Microsoft.Data.SqlClient;
using System.Data;

namespace _40Demo_DisConnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conStr = "Data Source=(localdb)\\ProjectModels;Initial Catalog=IETDb;Integrated Security=True;";

            #region Select

            SqlConnection con = new SqlConnection(conStr);

            SqlDataAdapter da = new SqlDataAdapter("Select * from Emp", con);

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            // To fetch primary key schema from database
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            DataTable dt = new DataTable();

            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            }

            #endregion


            #region Select Query

            DataTable dt2 = new DataTable();

            DataColumn col1 = new DataColumn("Id", typeof(int));
            DataColumn col2 = new DataColumn("Name", typeof(string));
            DataColumn col3 = new DataColumn("Address", typeof(string));

            dt2.Columns.Add(col1);
            dt2.Columns.Add(col2);
            dt2.Columns.Add(col3);

            dt2.PrimaryKey = new DataColumn[] { col1 };

            SqlConnection con2 = new SqlConnection(conStr);

            SqlCommand cmd2 = new SqlCommand("Select * from Emp", con2);

            con2.Open();

            SqlDataReader reader2 = cmd2.ExecuteReader();

            while (reader2.Read())
            {
                DataRow row = dt2.NewRow();

                row["Id"] = Convert.ToInt32(reader2["Id"]);
                row["Name"] = reader2["Name"].ToString();
                row["Address"] = reader2["Address"].ToString();

                dt2.Rows.Add(row);
            }

            reader2.Close();
            con2.Close();

            foreach (DataRow row in dt2.Rows)
            {
                Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            }

            DataSet ds = new DataSet();

            dt2.TableName = "Emps";

            ds.Tables.Add(dt2);

            ds.WriteXml("EmpData.xml");

            foreach (DataRow row in ds.Tables["Emps"].Rows)
            {
                Console.WriteLine(row["Name"]);
            }

            #endregion

            #region Insert Query
            Console.WriteLine("Enter Id: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Name: ");
            string nm = Console.ReadLine();
            Console.WriteLine("Enter Address: ");
            string add = Console.ReadLine();

            DataRow newRow = dt.NewRow();

            newRow["Id"] = id;
            newRow["Name"] = nm;
            newRow["Address"] = add;

            // by observing this dotnet datatable ka rows ka collection- we need to generate - insert query at back end
            dt.Rows.Add(newRow);

            // because of this  --> dt.Rows.Add(newRow); --> It observes the dt collection, generates insert query, opens the connection , fires the query and last closes the connection 
            da.Update(dt);

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            }

            #endregion


            #region Update Query

            Console.WriteLine("Enter id of emp to be updated : ");
            int idToBeSearched = Convert.ToInt32(Console.ReadLine());

            // This is just a reference pointer to the already exisited Rows Collection
            DataRow rowToBeEdited = dt.Rows.Find(idToBeSearched);

            Console.WriteLine("Enter new Name: ");
            rowToBeEdited["Name"] = Console.ReadLine();

            Console.WriteLine("Enter new Address: ");
            rowToBeEdited["Address"] = Console.ReadLine();

            // gegerate update query by observing the collection ka changed values.
            da.Update(dt); // update query

            #endregion

            #region Delete Query

            //Console.WriteLine("Enter id of emp to be deleted : ");
            //int idToBeDeleted = Convert.ToInt32(Console.ReadLine());

            //// This is just a reference pointer to the already exisited Rows Collection
            //DataRow rowToBeDeleted = dt.Rows.Find(idToBeDeleted);

            //rowToBeDeleted.Delete();

            //// gegerate delete query by observing the collection ka changed values.
            //da.Update(dt); // delete query

            #endregion


            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
