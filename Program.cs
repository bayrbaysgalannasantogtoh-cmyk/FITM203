using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MongolHeritage
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using (SqlConnection c = Db.Open()) { }
            }
            catch (Exception ex)
            {
                string msg = (ex.InnerException ?? ex).Message;
                MessageBox.Show(
                    "Өгөгдлийн сантай холбогдож чадсангүй.\n\n" +
                    "1) SSMS дээр Database\\MongolHeritageDB.sql скриптийг ажиллуулсан эсэх\n" +
                    "2) Data\\Db.cs доторх Conn (Server=...) зөв эсэх\n\n" + msg,
                    "Холболтын алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                Session.User = null;
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }
                using (MainForm main = new MainForm())
                {
                    
                    if (main.ShowDialog() != DialogResult.Retry) return;
                }
            }
        }
    }
}
