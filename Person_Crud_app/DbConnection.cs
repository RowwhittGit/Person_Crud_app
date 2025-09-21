using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;




namespace Person_Crud_app
{
    public class DbConnection
    {
        private readonly string masterConnectionString =
    "Server=ROHIT\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";


        private readonly string databaseName = "PersonDB";
        private readonly string personTableName = "Persons";

        public string ConnectionString =>
    $"Server=ROHIT\\SQLEXPRESS;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;";


        public DbConnection()
        {
            EnsureDatabase();
            EnsureTable();
        }

        private void EnsureDatabase()
        {
            using (var connection = new SqlConnection(masterConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = $@"
                    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{databaseName}')
                    BEGIN
                        CREATE DATABASE [{databaseName}];
                    END";
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = $@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='{personTableName}' AND xtype='U')
                    BEGIN
                        CREATE TABLE {personTableName} (
                            Id INT PRIMARY KEY IDENTITY(1,1),
                            FullName NVARCHAR(100) NOT NULL,
                            Address NVARCHAR(200),
                            Email NVARCHAR(100),
                            Phone NVARCHAR(20)
                        );
                    END";
                cmd.ExecuteNonQuery();
            }
        }
    }
}

