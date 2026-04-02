using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lecture_10._2
{
    public static class Connection
    {
        public static string _connectionString = "Data Source=HIEUTM\\SQLEXPRESS;Initial Catalog=TheAwesomeStoreDB;Integrated Security=True;Trust Server Certificate=True";
        public static SqlConnection GetConnection()
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(_connectionString);
            }
            catch (SqlException ex)
            {
                
                    MessageBox.Show(
                        "Error while connecting to the database",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                
            }
            return connection;
        } 
    } 
}

