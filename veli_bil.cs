using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Messaging;
using System.IO;

namespace MODES
{
    

    public partial class veli_bil : Form
    {
        public string gelenMail = "";
        public veli_bil(string mailAdresi = "")
        {
            InitializeComponent();
            gelenMail = mailAdresi;
        }

        private void veli_bil_Load(object sender, EventArgs e)
        {
            Efektler.ButonZiplatmaEfekti(btn_gonder, 3, 15);
            Efektler.ButonZiplatmaEfekti(button1, 3, 15);

            cmb_sablonlar.Text = "İsteğe bağlı...";
            cmb_sablonlar.ForeColor = Color.Gray;

            if (!string.IsNullOrEmpty(gelenMail))
            {
                txt_kime.Text = gelenMail;
            }

            if (File.Exists("mail_gecmisi.rtf"))
            {
                try
                {
                    rtb_gecmis.LoadFile("mail_gecmisi.rtf", RichTextBoxStreamType.RichText);

                    // İmleci en sona getir ki yeni mesajlar alta eklenmeye devam etsin
                    rtb_gecmis.SelectionStart = rtb_gecmis.TextLength;
                    rtb_gecmis.ScrollToCaret();
                }
                catch
                {
                    // Dosya bozuksa veya boşsa hata almamak için
                }
            }

        }
        private void RenkliGecmisEkle(string aliciIsmi, string konu, string saat)
        {
            // 1. Yazının ekleneceği son noktaya git
            rtb_gecmis.SelectionStart = rtb_gecmis.TextLength;
            rtb_gecmis.SelectionLength = 0;

            // 2. Sadece Alıcı İsmini YEŞİL yazdır
            rtb_gecmis.SelectionColor = Color.Green;
            rtb_gecmis.AppendText(aliciIsmi);

            // 3. Rengi SİYAH'a geri çek ve geri kalan metni yazdır
            rtb_gecmis.SelectionColor = Color.Black;
            rtb_gecmis.AppendText($" adlı kişiye [{konu}] gönderildi - {saat}" + Environment.NewLine);

            // 4. Otomatik olarak en aşağı kaydır
            rtb_gecmis.ScrollToCaret();

            // --- YENİ: RTF OLARAK DOSYAYA KAYDET ---
            try
            {
                // Tüm içeriği (renk kodlarıyla birlikte) kaydeder
                rtb_gecmis.SaveFile("mail_gecmisi.rtf", RichTextBoxStreamType.RichText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş kaydedilirken hata oluştu: " + ex.Message);
            }
        }


        private void btn_gonder_Click(object sender, EventArgs e)
        {
            try
            {
                
                string smtpServer = "smtp.gmail.com";
                int smtpPort = 587;
                string smtpUser = "moduleregitimsistemi68@gmail.com";
                string smtpPass = "jdry dxbr usfr jtpo";
                MailMessage mail = new MailMessage();
                SmtpClient smtpClient = new SmtpClient(smtpServer);

                mail.From = new MailAddress(smtpUser);
                mail.To.Add(txt_kime.Text);
                mail.Subject = txt_konu.Text;
                mail.Body = txt_icerik.Text;

                smtpClient.Port = smtpPort;
                smtpClient.Credentials = new NetworkCredential(smtpUser, smtpPass);
                smtpClient.EnableSsl = true; 
                smtpClient.Send(mail);  

                try
                {

                    string aliciAdi = txt_kime.Text.Split('@')[0];
                    string saat = DateTime.Now.ToString("HH:mm:ss");
                    string konu = txt_konu.Text;

               

                    // İsteğe bağlı: En son eklenen satırı görmesi için aşağı kaydır
                    rtb_gecmis.ScrollToCaret();
                    RenkliGecmisEkle(aliciAdi, konu, saat);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
                ana_sayfa_program.instance?.LogYaz("MAİL GÖNDERİM", txt_kime.Text + " adresine veli bildirimi gönderildi.");
                txt_konu.Clear();
                txt_icerik.Clear();
                txt_kime.Clear();
                notifyIcon1.BalloonTipTitle = "Mail Gönderildi!";
                notifyIcon1.BalloonTipText = "Göndermek istediğiniz mail veli bilgilendirme kapsamında ilgili kişiye gönderilmiştir.";
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.ShowBalloonTip(30000);
                notifyIcon1.Visible = false;
                notifyIcon1.Dispose();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Hata :" + ex);
                //MessageBox.Show("Lütfen alıcıyı, konuyu ve içeriği boş bırakmayınız! | Kime kısmını doldururken -alıcı@gmail.com- şeklinde doldurmalısınız!");
            }
        }

       
       
        private void veli_bil_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txt_konu_TextChanged(object sender, EventArgs e)
        {
            // Kullanıcının imleç yerini kaybetmemesi için pozisyonu tutuyoruz
            int cursorPosition = txt_konu.SelectionStart;

            // Metni alıp her kelimenin baş harfini büyütüyoruz
            txt_konu.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt_konu.Text.ToLower());//ToLower() kullanmamın sebebi kullanıcı tüm harfleri büyük yazsada sadece baş harfleri büyük yazar

            // İmleci kaldığı yere geri koyuyoruz
            txt_konu.SelectionStart = cursorPosition;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt_kime_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmb_sablonlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilen = cmb_sablonlar.SelectedItem.ToString();

       
            switch (secilen)
            {
                case "Başarı ve Tebrik":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI]'in dönem boyunca gösterdiği üstün başarı bizleri çok mutlu etti. Tebrik ederim.";
                    break;

                case "Kritik Risk":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI]'in akademik ortalaması kritik sınırda seyretmektedir. Acilen bir çalışma planı yapılması önerilir.";
                    break;

                case "Devamsızlık ve Katılım":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI]'in son haftalarda derslere katılımında ve odaklanmasında bir düşüş gözlemlenmiştir.";
                    break;

                case "Ödev ve Sorumluluk":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI] verilen proje ve ödev görevlerini zamanında teslim etmemiştir. Bilgilerinize.";
                    break;

                case "Sosyal Gelişim ve Davranış":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI]'in arkadaşlık ilişkileri ve sınıf içi uyumu oldukça gelişmiştir.";
                    break;

                case "Randevu ve Görüşme Talebi":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI]'in durumunu değerlendirmek üzere sizi en kısa sürede okula bekliyorum.";
                    break;

                case "Sınav Kaygısı ve Motivasyon":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimiz [ÖĞRENCİ ADI] ders hazırlığı iyi olmasına rağmen sınav anında yoğun kaygı yaşamaktadır.";
                    break;

                case "Teknolojik Cihaz Kullanımı Uyarısı":
                    txt_icerik.Text = $"Sayın Velimiz, öğrencimizin derslerdeki yorgun hali, teknolojik cihaz kullanım süresinin arttığını düşündürmektedir.";
                    break;

                case "İyileşme ve Teşekkür":
                    txt_icerik.Text = $"Sayın Velimiz, son görüşmemizden sonra öğrencimiz [ÖĞRENCİ ADI] 'in notlarında belirgin bir düzelme kaydedilmiştir. Teşekkürler.";
                    break;
            }
        }

        private void cmb_sablonlar_Enter(object sender, EventArgs e)
        {
            if (cmb_sablonlar.Text == "İsteğe bağlı...")
            {
                cmb_sablonlar.Text = ""; // İçini boşalt
                cmb_sablonlar.ForeColor = Color.Black; // Yazı rengini netleştir
            }
        }

        private void cmb_sablonlar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmb_sablonlar.Text) || cmb_sablonlar.SelectedIndex == -1)
            {
                cmb_sablonlar.Text = "İsteğe bağlı...";
                cmb_sablonlar.ForeColor = Color.Gray;
            }
        }

        private void txt_kime_Leave(object sender, EventArgs e)
        {
           
        }

        private void lst_ogrenciler_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_kime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_konu.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 2. Uygulama üzerindeki RichTextBox'ı temizle
                rtb_gecmis.Clear();

                // 3. Metin belgesini (RTF dosyası) temizle veya sil
                if (File.Exists("mail_gecmisi.rtf"))
                {
                    // Dosyayı tamamen silmek en temiz yöntemdir
                    File.Delete("mail_gecmisi.rtf");
                }

                MessageBox.Show("Mail geçmişi başarıyla temizlendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş silinirken bir hata oluştu: " + ex.Message);
            }
        }

        private void veli_bil_KeyDown(object sender, KeyEventArgs e)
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
