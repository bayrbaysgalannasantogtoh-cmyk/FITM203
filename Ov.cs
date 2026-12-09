using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MongolHeritage
{
    public static class HeritageService
    {
        private static object Nz(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
        }

        private static string Cut(string s, int max)
        {
            s = s ?? string.Empty;
            return s.Length <= max ? s : s.Substring(0, max);
        }
        public static HeritageItem GetNextRiddle(int userId, int excludeItemId)
        {
            const string sql = @"
SELECT TOP 1 ItemID, ContentText, HintText, PointValue
FROM HeritageItems
WHERE ItemType = N'Riddle' AND IsActive = 1 AND ItemID <> @Ex
  AND ItemID NOT IN (SELECT ItemID FROM UserAttempts WHERE UserID = @U AND IsCorrect = 1)
ORDER BY NEWID();";

            using (SqlConnection conn = Db.Open())
            {
                for (int pass = 0; pass < 2; pass++)
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@Ex", SqlDbType.Int).Value = pass == 0 ? excludeItemId : 0;
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                return new HeritageItem
                                {
                                    ItemID = r.GetInt32(0),
                                    ItemType = "Riddle",
                                    ContentText = r.GetString(1),
                                    HintText = r.IsDBNull(2) ? null : r.GetString(2),
                                    PointValue = r.GetInt32(3)
                                };
                            }
                        }
                    }
                    if (excludeItemId == 0) break;
                }
            }
            return null;
        }

        public static (int total, int solved) GetRiddleStats(int userId)
        {
            const string sql = @"
SELECT
  (SELECT COUNT(*) FROM HeritageItems WHERE ItemType = N'Riddle' AND IsActive = 1),
  (SELECT COUNT(DISTINCT a.ItemID) FROM UserAttempts a
     JOIN HeritageItems h ON h.ItemID = a.ItemID
    WHERE a.UserID = @U AND a.IsCorrect = 1 AND h.ItemType = N'Riddle' AND h.IsActive = 1);";

            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    r.Read();
                    return (r.GetInt32(0), r.GetInt32(1));
                }
            }
        }

        public static AnswerResult SubmitAnswer(int userId, int itemId, string userAnswer)
        {
            using (SqlConnection conn = Db.Open())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                string expected;
                int points;

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT AnswerText, PointValue FROM HeritageItems WHERE ItemID = @I AND ItemType = N'Riddle' AND IsActive = 1;", conn, tx))
                {
                    cmd.Parameters.Add("@I", SqlDbType.Int).Value = itemId;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new InvalidOperationException("Энэ оньсого олдсонгүй.");
                        expected = r.IsDBNull(0) ? string.Empty : r.GetString(0);
                        points = r.GetInt32(1);
                    }
                }

                bool correct = TextUtil.Matches(userAnswer, expected);
                AnswerResult result = new AnswerResult { Correct = correct, CorrectAnswer = expected };

                if (correct)
                {
                    int already;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(1) FROM UserAttempts WITH (UPDLOCK, HOLDLOCK) WHERE UserID = @U AND ItemID = @I AND IsCorrect = 1;", conn, tx))
                    {
                        cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@I", SqlDbType.Int).Value = itemId;
                        already = (int)cmd.ExecuteScalar();
                    }

                    if (already > 0)
                    {
                        result.AlreadySolved = true;  
                        return result;                
                    }

                    result.PointsAwarded = points;
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET TotalPoints = TotalPoints + @P, SolvedCount = SolvedCount + 1 WHERE UserID = @U;", conn, tx))
                    {
                        cmd.Parameters.Add("@P", SqlDbType.Int).Value = points;
                        cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                        cmd.ExecuteNonQuery();
                    }
                }

                using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO UserAttempts (UserID, ItemID, UserAnswer, IsCorrect, PointsEarned)
VALUES (@U, @I, @A, @C, @P);", conn, tx))
                {
                    cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@I", SqlDbType.Int).Value = itemId;
                    cmd.Parameters.Add("@A", SqlDbType.NVarChar, 150).Value = Cut(userAnswer, 150);
                    cmd.Parameters.Add("@C", SqlDbType.Bit).Value = correct;
                    cmd.Parameters.Add("@P", SqlDbType.Int).Value = result.PointsAwarded;
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return result;
            }
        }

      

        public static DataTable SearchProverbs(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            string like = "%" + keyword.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

            const string sql = @"
SELECT ItemID, ContentText, HintText
FROM HeritageItems
WHERE ItemType = N'Proverb' AND IsActive = 1
  AND (@K = N'' OR ContentText LIKE @L OR HintText LIKE @L)
ORDER BY ItemID;";

            DataTable dt = new DataTable();
            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@K", SqlDbType.NVarChar, 200).Value = keyword;
                cmd.Parameters.Add("@L", SqlDbType.NVarChar, 210).Value = like;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static HeritageItem GetRandomProverb()
        {
            const string sql = @"
SELECT TOP 1 ItemID, ContentText, HintText
FROM HeritageItems
WHERE ItemType = N'Proverb' AND IsActive = 1
ORDER BY NEWID();";

            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                if (!r.Read()) return null;
                return new HeritageItem
                {
                    ItemID = r.GetInt32(0),
                    ItemType = "Proverb",
                    ContentText = r.GetString(1),
                    HintText = r.IsDBNull(2) ? null : r.GetString(2)
                };
            }
        }

        

        public static List<LeaderRow> GetTop3()
        {
            const string sql = @"
SELECT RankNo, UserID, Username, FullName, TotalPoints, SolvedCount
FROM vw_Top3Users ORDER BY RankNo;";

            List<LeaderRow> list = new List<LeaderRow>();
            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new LeaderRow
                    {
                        RankNo = Convert.ToInt32(r.GetValue(0)),
                        UserID = r.GetInt32(1),
                        Username = r.GetString(2),
                        FullName = r.GetString(3),
                        TotalPoints = r.GetInt32(4),
                        SolvedCount = r.GetInt32(5)
                    });
                }
            }
            return list;
        }

        public static int GetRank(int userId)
        {
            const string sql = @"
SELECT COUNT(*) + 1 FROM Users
WHERE TotalPoints > (SELECT TotalPoints FROM Users WHERE UserID = @U);";

            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@U", SqlDbType.Int).Value = userId;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        

        public static void AddItem(string itemType, string content, string answer, string hint, int points)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidOperationException("Агуулгаа бичнэ үү.");
            if (itemType == "Riddle" && string.IsNullOrWhiteSpace(answer))
                throw new InvalidOperationException("Оньсогын хариултыг заавал бичнэ үү.");

            const string sql = @"
INSERT INTO HeritageItems (ItemType, ContentText, AnswerText, HintText, PointValue)
VALUES (@T, @C, @A, @H, @P);";

            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@T", SqlDbType.NVarChar, 20).Value = itemType;
                cmd.Parameters.Add("@C", SqlDbType.NVarChar, -1).Value = content.Trim();
                cmd.Parameters.Add("@A", SqlDbType.NVarChar, 300).Value = Nz(answer);
                cmd.Parameters.Add("@H", SqlDbType.NVarChar, 250).Value = Nz(hint);
                cmd.Parameters.Add("@P", SqlDbType.Int).Value = points;
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetAllItems()
        {
            const string sql = @"
SELECT ItemID,
       CASE ItemType WHEN N'Riddle' THEN N'Оньсого' ELSE N'Зүйр үг' END AS TypeName,
       ContentText, AnswerText, PointValue
FROM HeritageItems WHERE IsActive = 1 ORDER BY ItemID DESC;";

            DataTable dt = new DataTable();
            using (SqlConnection conn = Db.Open())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public static void DeactivateItem(int itemId)
        {
            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand("UPDATE HeritageItems SET IsActive = 0 WHERE ItemID = @I;", conn))
            {
                cmd.Parameters.Add("@I", SqlDbType.Int).Value = itemId;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
