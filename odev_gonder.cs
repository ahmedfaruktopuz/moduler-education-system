using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace MODES
{
    public partial class odev_gonder : Form
    {
        public odev_gonder()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Metin ve Dosya Kontrolü
            string odevMetni = rtbOdevMesaji.Text.Trim();
            if (string.IsNullOrWhiteSpace(odevMetni))
            {
                MessageBox.Show("Lütfen öğrencilere gönderilecek ödev metnini yazın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
           
            button1.Enabled = false; // Çift tıklamayı engelle

            string dosyaYolu = Application.StartupPath + "\\kisisel_bilgiler.txt";
            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show("kisisel_bilgiler.txt dosyası bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Hazırlık ve Görsel Ayarlar
            string[] tumSatirlar = File.ReadAllLines(dosyaYolu);
            int basariliSayisi = 0;
            int basarisizSayisi = 0;



            // Sonuç etiketlerini gizle
            lblBasarili.Visible = false;
            lblBasarisiz.Visible = false;

            // 3. Mail Gönderim Döngüsü
            foreach (string satir in tumSatirlar)
            {
                Application.DoEvents();

                if (string.IsNullOrWhiteSpace(satir)) continue;

                string[] parcalar = satir.Split(';');

                // Mail adresi 3. indexte (0, 1, 2, 3...)
                if (parcalar.Length > 3)
                {
                    string aliciMail = parcalar[3].Trim();

                    if (!string.IsNullOrEmpty(aliciMail) && aliciMail.Contains("@"))
                    {
                        // Mail Motorunu Çağırıyoruz
                        if (MailSistemi(aliciMail, odevMetni))
                            basariliSayisi++;
                        else
                            basarisizSayisi++;
                    }
                    else { basarisizSayisi++; }
                }
                else { basarisizSayisi++; }
                
                // Çok hızlı geçiyorsa (veya test ediyorsan) barı görmek için 50ms beklenebilir
                // System.Threading.Thread.Sleep(50);
            }

            // 4. Bitiş ve Sonuçlar

   

            lblBasarili.Text = "Başarılı Gönderim: " + basariliSayisi;
            lblBasarisiz.Text = "Hatalı/Eksik: " + basarisizSayisi;

            lblBasarili.Visible = true;
            lblBasarisiz.Visible = true;
            button1.Enabled = true;
            // 5. Bildirim Ayarları (Tutukluk yapmaması için Dispose'u burada yapmıyoruz)
            notifyIcon1.Visible = true;
            notifyIcon1.BalloonTipTitle = "Ödev Bildirimleri Gönderildi";
            notifyIcon1.BalloonTipText = $"İşlem tamamlandı! {basariliSayisi} başarılı, {basarisizSayisi} başarısız.";
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.ShowBalloonTip(3000); // 30 saniye çok uzun, 3 saniye idealdir
        }
        
        private bool MailSistemi(string aliciMail, string mesaj)
        {
            try
            {
                SmtpClient sc = new SmtpClient("smtp.gmail.com", 587);
                sc.EnableSsl = true;
                sc.Credentials = new NetworkCredential("moduleregitimsistemi68@gmail.com", "jdry dxbr usfr jtpo");

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("modulereditimsistemi68@gmail.com", "MODES Bildirim Sistemi");
                mail.To.Add(aliciMail);
                mail.Subject = "Yeni Ödev Bildirimi!";
                mail.IsBodyHtml = true;

                // Gemini'den aldığımız kodlar ile gösel olarak düzenli bir hazır şablon hazırladım.
                string sablon = $@"
            <div style='font-family: Arial; border: 1px solid #3498db; padding: 20px; border-radius: 8px;'>
                <h3 style='color: #2980b9;'>Sevgili Öğrencimiz,</h3>
                <p style='font-size: 14px; color: #333;'>Öğretmenin sisteme yeni bir ödev ekledi. Detaylar şu şekildedir:</p>
                <div style='background-color: #ecf0f1; padding: 15px; border-left: 5px solid #3498db; margin: 15px 0;'>
                    {mesaj.Replace("\n", "<br>")}
                </div>
                <p style='color: #7f8c8d; font-size: 12px;'>Lütfen ödevini zamanında tamamlamaya özen göster. Başarılar dileriz.</p>
            </div>";

                mail.Body = sablon;
                sc.Send(mail);
                return true;

            }
            catch
            {
                return false;
            }
        }

        private void odev_gonder_Load(object sender, EventArgs e)
        {

        }

     

       
    }
}
