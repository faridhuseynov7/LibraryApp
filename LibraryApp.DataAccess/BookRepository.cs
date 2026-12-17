using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            const string sql = @"
                SELECT b.BookId, b.Title, b.AuthorId, (a.FirstName + ' ' + a.LastName) AS AuthorName,
                       b.PublishYear, b.ISBN, b.Stock
                FROM Books b
                INNER JOIN Authors a ON b.AuthorId = a.AuthorId
                ORDER BY b.BookId DESC";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Book
                {
                    BookId = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    AuthorId = reader.GetInt32(2),
                    AuthorName = reader.GetString(3),
                    PublishYear = reader.GetInt32(4),
                    ISBN = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Stock = reader.GetInt32(6)
                });
            }
            return list;
        }

        public Book GetById(int id)
        {
            const string sql = @"
                SELECT b.BookId, b.Title, b.AuthorId, (a.FirstName + ' ' + a.LastName) AS AuthorName,
                       b.PublishYear, b.ISBN, b.Stock
                FROM Books b
                INNER JOIN Authors a ON b.AuthorId = a.AuthorId
                WHERE b.BookId = @Id";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Book
                {
                    BookId = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    AuthorId = reader.GetInt32(2),
                    AuthorName = reader.GetString(3),
                    PublishYear = reader.GetInt32(4),
                    ISBN = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Stock = reader.GetInt32(6)
                };
            }
            return null;
        }

        public void Add(Book entity)
        {
            const string sql = @"
                INSERT INTO Books (Title, AuthorId, PublishYear, ISBN, Stock)
                VALUES (@Title, @AuthorId, @PublishYear, @ISBN, @Stock)";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", entity.Title);
            cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
            cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
            cmd.Parameters.AddWithValue("@ISBN", string.IsNullOrWhiteSpace(entity.ISBN) ? (object)DBNull.Value : entity.ISBN);
            cmd.Parameters.AddWithValue("@Stock", entity.Stock);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Book entity)
        {
            const string sql = @"
                UPDATE Books
                SET Title = @Title, AuthorId = @AuthorId, PublishYear = @PublishYear, ISBN = @ISBN, Stock = @Stock
                WHERE BookId = @Id";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", entity.BookId);
            cmd.Parameters.AddWithValue("@Title", entity.Title);
            cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
            cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
            cmd.Parameters.AddWithValue("@ISBN", string.IsNullOrWhiteSpace(entity.ISBN) ? (object)DBNull.Value : entity.ISBN);
            cmd.Parameters.AddWithValue("@Stock", entity.Stock);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Books WHERE BookId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
