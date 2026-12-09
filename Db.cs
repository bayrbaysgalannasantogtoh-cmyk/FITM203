using System.Data.SqlClient;

namespace MongolHeritage
{
    internal static class Db
    {
        
        public const string Conn = @"Data Source=DELL\SQLEXPRESS01;Initial Catalog=MongolHeritageDB;Integrated Security=True";

        public static SqlConnection Open()
        {
            SqlConnection conn = new SqlConnection(Conn);
            conn.Open();
            return conn;
        }
    }
}
