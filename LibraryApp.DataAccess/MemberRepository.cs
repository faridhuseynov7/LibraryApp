using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        public List<Member> GetAll()
        {
            var list = new List<Member>();
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("SELECT MemberId, FullName, Email, Phone, RegisterDate FROM Members ORDER BY MemberId DESC", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Member
                {
                    MemberId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    RegisterDate = reader.GetDateTime(4)
                });
            }
            return list;
        }

        public Member GetById(int id)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("SELECT MemberId, FullName, Email, Phone, RegisterDate FROM Members WHERE MemberId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Member
                {
                    MemberId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    RegisterDate = reader.GetDateTime(4)
                };
            }
            return null;
        }

        public void Add(Member entity)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("INSERT INTO Members (FullName, Email, Phone, RegisterDate) VALUES (@FullName, @Email, @Phone, @RegisterDate)", conn);
            cmd.Parameters.AddWithValue("@FullName", entity.FullName);
            cmd.Parameters.AddWithValue("@Email", entity.Email);
            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(entity.Phone) ? (object)DBNull.Value : entity.Phone);
            cmd.Parameters.AddWithValue("@RegisterDate", entity.RegisterDate);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Member entity)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("UPDATE Members SET FullName = @FullName, Email = @Email, Phone = @Phone WHERE MemberId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", entity.MemberId);
            cmd.Parameters.AddWithValue("@FullName", entity.FullName);
            cmd.Parameters.AddWithValue("@Email", entity.Email);
            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(entity.Phone) ? (object)DBNull.Value : entity.Phone);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbConnectionFactory.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Members WHERE MemberId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
