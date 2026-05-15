using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;



namespace Parameterized_Constructor_Real_World_Program
{
    class DataBaseConnection
    {
        string connectionString;
        SqlConnection connection;

      
        public DataBaseConnection(string connectionString)
        {
            this.connectionString = connectionString;
            connection = new SqlConnection(this.connectionString);
        }

      
        public void OpenConnection()
        {
            try
            {
                connection.Open();
                Console.WriteLine("Database Connection Open Successfully");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

     
        public void CloseConnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                Console.WriteLine("Database Connection is Closed");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string connString ="Data Source=DESKTOP-7AU5IQU;Initial Catalog=RegistrationDB;Integrated Security=True";

            DataBaseConnection db = new DataBaseConnection(connString);

            db.OpenConnection();
            db.CloseConnection();

            Console.ReadLine();
        }
    }
}