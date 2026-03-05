using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SkillsInternational
{
    static class Program
    {
        public static string ConnectionString = "";

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Attempt to create the database if it doesn't exist by finding a local SQL Engine
            try
            {
                InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not initialize the database automatically. You may need to create it manually in SQL Server or start your SQL Server Engine.\nError: " + ex.Message, "Database Setup Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Fallback to a default if all attempts fail
                ConnectionString = @"Data Source=DESKTOP-KU0GSTR;Initial Catalog=Student;Integrated Security=True;TrustServerCertificate=True;Encrypt=False";
            }

            Application.Run(new Form1());
        }

        static void InitializeDatabase()
        {
            string[] instanceNames = new string[] 
            { 
                @"DESKTOP-KU0GSTR",
                @".\SQLEXPRESS", 
                @"(localdb)\MSSQLLocalDB", 
                Environment.MachineName,
                @"localhost",
                @"."
            };

            bool connected = false;

            foreach (string instance in instanceNames)
            {
                string masterConnString = $"Data Source={instance};Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;Encrypt=False";
                
                try
                {
                    using (SqlConnection con = new SqlConnection(masterConnString))
                    {
                        con.Open();
                        connected = true;

                        // 1. Check if the "Student" database exists
                        bool dbExists = false;
                        string checkDbQuery = "SELECT TOP 1 name FROM sys.databases WHERE name = 'Student'";
                        using (SqlCommand cmd = new SqlCommand(checkDbQuery, con))
                        {
                            object result = cmd.ExecuteScalar();
                            if (result != null) dbExists = true;
                        }

                        // 2. If it doesn't exist, create it
                        if (!dbExists)
                        {
                            string createDbQuery = "CREATE DATABASE Student";
                            using (SqlCommand cmd = new SqlCommand(createDbQuery, con))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    } // Master connection closed

                    // Save the correct working connection string
                    ConnectionString = $"Data Source={instance};Initial Catalog=Student;Integrated Security=True;TrustServerCertificate=True;Encrypt=False";

                    // 3. Re-connect to the new "Student" database to create the tables
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();

                        // Check and Create Registration Table
                        string checkRegTableQuery = "SELECT TOP 1 TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Registration'";
                        bool regTableExists = false;
                        using (SqlCommand cmd = new SqlCommand(checkRegTableQuery, con))
                        {
                            object result = cmd.ExecuteScalar();
                            if (result != null) regTableExists = true;
                        }

                        if (!regTableExists)
                        {
                            string createRegTable = @"
                                CREATE TABLE Registration (
                                    regNo INT PRIMARY KEY,
                                    firstName VARCHAR(50),
                                    lastName VARCHAR(50),
                                    dateOfBirth DATETIME,
                                    gender VARCHAR(50),
                                    address VARCHAR(50),
                                    email VARCHAR(50),
                                    mobilePhone INT,
                                    homePhone INT,
                                    parentName VARCHAR(50),
                                    nic VARCHAR(50),
                                    contactNo INT
                                )";
                            using (SqlCommand cmd = new SqlCommand(createRegTable, con))
                                cmd.ExecuteNonQuery();
                        }
                        
                        // Check and Create Logins Table
                        string checkLoginsTableQuery = "SELECT TOP 1 TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Logins'";
                        bool loginsTableExists = false;
                        using (SqlCommand cmd = new SqlCommand(checkLoginsTableQuery, con))
                        {
                            object result = cmd.ExecuteScalar();
                            if (result != null) loginsTableExists = true;
                        }

                        if (!loginsTableExists)
                        {
                            string createLoginsTable = @"
                                CREATE TABLE Logins (
                                    username VARCHAR(50) PRIMARY KEY,
                                    password VARCHAR(50) NOT NULL
                                );
                                INSERT INTO Logins (username, password) VALUES ('Admin', 'Skills@123');
                            ";
                            using (SqlCommand cmd = new SqlCommand(createLoginsTable, con))
                                cmd.ExecuteNonQuery();
                        }
                    }

                    // Done successfully with this instance, stop trying others
                    break;
                }
                catch (Exception ex)
                {
                    // If this is the last instance in our list and we still failed, throw the exception to trigger the global warning
                    if (instance == instanceNames[instanceNames.Length - 1] && !connected)
                    {
                        throw new Exception($"Could not connect to SQL Server. Tried multiple instances including {Environment.MachineName}.\nLast Error: {ex.Message}");
                    }
                }
            }
        }
    }
}
