using System.Data.SqlClient;
using Person_Crud_app;
using Person_Crud_app.Person_Crud_app;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace Person_Crud_app
{
    public class SqlPersonRepo : IPerson
    {
        private readonly DbConnection _db;

        public SqlPersonRepo()
        {
            _db = new DbConnection();
        }

        public void Add(Person person)
        {
            using (var connection = new SqlConnection(_db.ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "INSERT INTO Persons (FullName, Address, Email, Phone) VALUES (@FullName, @Address, @Email, @Phone)";
                cmd.Parameters.AddWithValue("@FullName", person.FullName);
                cmd.Parameters.AddWithValue("@Address", person.Address);
                cmd.Parameters.AddWithValue("@Email", person.Email);
                cmd.Parameters.AddWithValue("@Phone", person.Phone);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Person person)
        {
            using (var connection = new SqlConnection(_db.ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "UPDATE Persons SET FullName=@FullName, Address=@Address, Email=@Email, Phone=@Phone WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", person.Id);
                cmd.Parameters.AddWithValue("@FullName", person.FullName);
                cmd.Parameters.AddWithValue("@Address", person.Address);
                cmd.Parameters.AddWithValue("@Email", person.Email);
                cmd.Parameters.AddWithValue("@Phone", person.Phone);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_db.ConnectionString))

            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "DELETE FROM Persons WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Person> GetAll()
        {
            var persons = new List<Person>();

            using (var connection = new SqlConnection(_db.ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT Id, FullName, Address, Email, Phone FROM Persons";
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    persons.Add(new Person
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Address = reader.GetString(2),
                        Email = reader.GetString(3),
                        Phone = reader.GetString(4)
                    });
                }
            }

            return persons;
        }
    }
}
