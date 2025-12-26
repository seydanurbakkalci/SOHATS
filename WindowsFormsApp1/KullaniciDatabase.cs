using MySql.Data.MySqlClient;
using System;

namespace SOHATS
{
    internal class Kullanici

    {
        public bool GirisKontrol(string username, string sifre)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                string sql = @"SELECT COUNT(*) 
               FROM `kullanici`
               WHERE username = @username
               AND sifre = @sifre";


                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                conn.Open();
                int sonuc = Convert.ToInt32(cmd.ExecuteScalar());
                

                return sonuc > 0;
            }
        }
    }
}
