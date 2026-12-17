using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        public List<Author> GetAll()
        {
            var list = new List<Author>();
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("SELECT AuthorId, FirstName, LastName, Country FROM Authors ORDER BY AuthorId DESC", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Author
                {
                    AuthorId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Country = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                });
            }
            return list;
        }

        public Author GetById(int id)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("SELECT AuthorId, FirstName, LastName, Country FROM Authors WHERE AuthorId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Author
                {
                    AuthorId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Country = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                };
            }
            return null;
        }

        public void Add(Author entity)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("INSERT INTO Authors (FirstName, LastName, Country) VALUES (@FirstName, @LastName, @Country)", conn);
            cmd.Parameters.AddWithValue("@FirstName", entity.FirstName);
            cmd.Parameters.AddWithValue("@LastName", entity.LastName);
            cmd.Parameters.AddWithValue("@Country", string.IsNullOrWhiteSpace(entity.Country) ? (object)DBNull.Value : entity.Country);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Author entity)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("UPDATE Authors SET FirstName = @FirstName, LastName = @LastName, Country = @Country WHERE AuthorId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", entity.AuthorId);
            cmd.Parameters.AddWithValue("@FirstName", entity.FirstName);
            cmd.Parameters.AddWithValue("@LastName", entity.LastName);
            cmd.Parameters.AddWithValue("@Country", string.IsNullOrWhiteSpace(entity.Country) ? (object)DBNull.Value : entity.Country);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Authors WHERE AuthorId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
