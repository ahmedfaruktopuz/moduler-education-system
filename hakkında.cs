using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MODES
{
    public partial class hakkında : Form
    {
        public hakkında()
        {
            InitializeComponent();
        }

        private void hakkında_Load(object sender, EventArgs e)
        {
            // Önce tüm metni seçiyoruz
            richTextBox1.SelectAll();

            // Seçili metni ortalıyoruz
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;

            // Seçimi kaldırıyoruz (mavi şerit görünmesin diye)
            richTextBox1.DeselectAll();
            richTextBox1.Text =
        "PROJE HAKKINDA\n" +
        "--------------------------------------------\n" +
        "Bu yazılım, öğretmenlerin akademik takibini kolaylaştırmak amacıyla geliştirilmiştir.\n\n" +
        "🚀 TEMEL ÖZELLİKLER\n" +
        "• Akıllı Risk Analiz Algoritması (50-58 Puan Aralığı)\n" +
        "• SMTP Tabanlı Otomatik Veli Bilgilendirme\n" +
        "• Dinamik Veri Filtreleme ve Arama Çubuğu\n" +
        "• Renkli İşlem Kayıt (Log) Sistemi\n\n" +
        "🛠 TEKNİK ALTYAPI\n" +
        "Platform: .NET Framework / C# WinForms\n" +
        "Protokoller: Gmail SMTP Auth\n\n" +
        "👨‍💻 GELİŞTİRİCİ\n" +
        "Ad Soyad: Ahmed Faruk Topuz\n" +
        "Versiyon: v1.6.9\n" +
        "Tarih: 14.01.2026\n\n" +
        "© Tüm hakları saklıdır.";
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = "https://sites.google.com/view/moduleregitimsistemi/ana-sayfa";

            try
            {
                // Varsayılan tarayıcıda linki açar
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // Bu satır Windows'un tarayıcıyı bulmasını sağlar
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Web sayfası açılamadı: " + ex.Message);
            }
        }

        private void hakkında_KeyDown(object sender, KeyEventArgs e)
        {
            // F12 tuşuna basıldığında terminali tam ekran açar
            if (e.KeyCode == Keys.F12)
            {
                // Terminal formundan bir örnek (instance) oluşturuyoruz
                // Form adın neyse onu yaz (Örn: FrmTerminal veya terminal)
                terminal terminalFormu = new terminal();

                // .ShowDialog() dersen arkadaki formu kilitler, tam bir "Sistem Modu" olur.
                // .Show() dersen arkadaki formla da etkileşime devam edebilirsin.
                terminalFormu.Show();

                // Bip sesini engellemek için:
                e.SuppressKeyPress = true;
            }
        }
    }
}
