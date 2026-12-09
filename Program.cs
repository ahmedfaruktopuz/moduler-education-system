using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MODES
{
    internal static class Program
    {
        public static class GirisBilgileri
        {
            public static string OkulAd;
            public static string KullaniciAd;
            public static string Sifre;
            public static string Brans;
        }
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Önce Açılış Formunu (Splash) oluştur ve çalıştır
            // Bu satır, acilis formu kapanana kadar bekler
            acilis splash = new acilis();
            Application.Run(splash);

            // 2. Açılış formu kapandıktan sonra Form1'i (Giriş) başlat
            Application.Run(new Form1());
        }
    }
}
