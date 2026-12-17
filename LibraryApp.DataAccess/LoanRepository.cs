using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            const string sql = @"
                SELECT l.LoanId, l.BookId, b.Title AS BookTitle, l.MemberId, m.FullName AS MemberName,
                       l.LoanDate, l.DueDate, l.ReturnDate
                FROM Loans l
                INNER JOIN Books b ON l.BookId = b.BookId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                ORDER BY l.LoanId DESC";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Loan
                {
                    LoanId = reader.GetInt32(0),
                    BookId = reader.GetInt32(1),
                    BookTitle = reader.GetString(2),
                    MemberId = reader.GetInt32(3),
                    MemberName = reader.GetString(4),
                    LoanDate = reader.GetDateTime(5),
                    DueDate = reader.GetDateTime(6),
                    ReturnDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7)
                });
            }
            return list;
        }

        public Loan GetById(int id)
        {
            const string sql = @"
                SELECT l.LoanId, l.BookId, b.Title AS BookTitle, l.MemberId, m.FullName AS MemberName,
                       l.LoanDate, l.DueDate, l.ReturnDate
                FROM Loans l
                INNER JOIN Books b ON l.BookId = b.BookId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                WHERE l.LoanId = @Id";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Loan
                {
                    LoanId = reader.GetInt32(0),
                    BookId = reader.GetInt32(1),
                    BookTitle = reader.GetString(2),
                    MemberId = reader.GetInt32(3),
                    MemberName = reader.GetString(4),
                    LoanDate = reader.GetDateTime(5),
                    DueDate = reader.GetDateTime(6),
                    ReturnDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7)
                };
            }
            return null;
        }

        public void Add(Loan entity)
        {
            const string sql = @"
                INSERT INTO Loans (BookId, MemberId, LoanDate, DueDate, ReturnDate)
                VALUES (@BookId, @MemberId, @LoanDate, @DueDate, @ReturnDate)";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BookId", entity.BookId);
            cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
            cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
            cmd.Parameters.AddWithValue("@DueDate", entity.DueDate);
            cmd.Parameters.AddWithValue("@ReturnDate", entity.ReturnDate.HasValue ? (object)entity.ReturnDate.Value : DBNull.Value);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Loan entity)
        {
            const string sql = @"
                UPDATE Loans
                SET BookId = @BookId, MemberId = @MemberId, LoanDate = @LoanDate, DueDate = @DueDate, ReturnDate = @ReturnDate
                WHERE LoanId = @Id";

            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", entity.LoanId);
            cmd.Parameters.AddWithValue("@BookId", entity.BookId);
            cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
            cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
            cmd.Parameters.AddWithValue("@DueDate", entity.DueDate);
            cmd.Parameters.AddWithValue("@ReturnDate", entity.ReturnDate.HasValue ? (object)entity.ReturnDate.Value : DBNull.Value);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Loans WHERE LoanId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
