using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Login_and_Register_System
{
    internal class Dbconnect
    {
        private MySqlConnection connection = new MySqlConnection(
               "server=localhost;user=root;database=hotel_system;port=3306;password=;"
           );

        public MySqlConnection Connection => connection;

        public void Open()
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();
        }

        public void Close()
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }
    }
}
    

    
