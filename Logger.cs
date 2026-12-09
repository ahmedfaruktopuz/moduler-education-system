using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODES
{
    internal class Logger
    {
        private static string baglantiYolu = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";

        public static void LogYaz(string islemTipi, string aciklama)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(baglantiYolu))
                {
                    string sorgu = "INSERT INTO sistem_loglari (islem_tipi, detay) VALUES (@tip, @detay)";
                    MySqlCommand cmd = new MySqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue("@tip", islemTipi);
                    cmd.Parameters.AddWithValue("@detay", aciklama);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                // Veritabanı hatası olsa bile ana programın çalışmasını engellemez
            }
        }
    }
}
