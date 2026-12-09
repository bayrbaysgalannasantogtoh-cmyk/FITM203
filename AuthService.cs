using System;
using System.Data;
using System.Data.SqlClient;

namespace MongolHeritage
{
    public static class AuthService
    {
        private static UserInfo ReadUser(SqlDataReader r)
        {
            return new UserInfo
            {
                UserID = r.GetInt32(0),
                Username = r.GetString(1),
                FullName = r.GetString(2),
                TotalPoints = r.GetInt32(3),
                SolvedCount = r.GetInt32(4),
                IsAdmin = r.GetBoolean(5)
            };
        }

        
        public static UserInfo Register(string username, string fullName, string password)
        {
            const string sql = @"
INSERT INTO Users (Username, PasswordHash, FullName, IsAdmin)
OUTPUT INSERTED.UserID
SELECT @U, @P, @F, CASE WHEN EXISTS (SELECT 1 FROM Users) THEN 0 ELSE 1 END;";

            try
            {
                int id;
                using (SqlConnection conn = Db.Open())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = username;
                    cmd.Parameters.Add("@P", SqlDbType.NVarChar, 256).Value = PasswordHasher.Hash(password);
                    cmd.Parameters.Add("@F", SqlDbType.NVarChar, 100).Value = fullName;
                    id = (int)cmd.ExecuteScalar();
                }
                return GetById(id);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException("Энэ нэвтрэх нэр аль хэдийн бүртгэгдсэн байна.");
            }
        }

        public static UserInfo Login(string username, string password)
        {
            const string sql = @"
SELECT UserID, Username, FullName, TotalPoints, SolvedCount, IsAdmin, PasswordHash
FROM Users WHERE Username = @U;";

            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = username;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    if (!PasswordHasher.Verify(password, r.GetString(6))) return null;
                    return ReadUser(r);
                }
            }
        }

        public static UserInfo GetById(int userId)
        {
            const string sql = @"
SELECT UserID, Username, FullName, TotalPoints, SolvedCount, IsAdmin
FROM Users WHERE UserID = @I;";

            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@I", SqlDbType.Int).Value = userId;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return r.Read() ? ReadUser(r) : null;
                }
            }
        }
    }
}
