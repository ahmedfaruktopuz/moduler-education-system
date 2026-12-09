using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MODES
{
    public partial class sıfre_unutdum : Form
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string lParam);
        public sıfre_unutdum()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        string dogrulamaKodu;
        private void btn_kod_gonder_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            dogrulamaKodu = rnd.Next(100000, 999999).ToString(); // 6 haneli kod

            MailGonder(txt_kullanıcı_mail.Text, dogrulamaKodu);

        }
        private void MailGonder(string aliciMail, string kod)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient sc = new SmtpClient();
                sc.Credentials = new NetworkCredential("moduleregitimsistemi68@gmail.com", "jdry dxbr usfr jtpo");
                sc.Port = 587;
                sc.Host = "smtp.gmail.com";
                sc.EnableSsl = true;

                mail.To.Add(aliciMail);
                mail.From = new MailAddress("moduleregitimsistemi68@gmail.com", "MODES Güvenlik");
                mail.Subject = "Şifre Öğrenme Kodu";
                mail.Body = $"Sayın Kullanıcı,\n\nŞifre kurtarma işleminiz için doğrulama kodunuz: {kod}\n\nLütfen bu kodu kimseyle paylaşmayın.";

                sc.Send(mail);
                notifyIcon1.BalloonTipTitle = "Kod Gönderildi!";
                notifyIcon1.BalloonTipText = "Mail adresinize şifremi unutdum işlemi kapsamında doğrulama kodu gönderilmiştir.";
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.ShowBalloonTip(30000);
            }
            catch (Exception )
            { 
                MessageBox.Show("Hata: Lütfen mail adresinizi giriniz","Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            }
        }

        private void btn_onayla_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_girilen_kod.Text == dogrulamaKodu)
                {
                    string okunan = File.ReadAllText("ayarlar.txt");
                    string[] parcalar = okunan.Split(';');
                    string sifre = parcalar[1]; // Şifre 1. indexteydi

                    MessageBox.Show($"Doğrulama başarılı! Şifreniz: {sifre}", "Şifre Kurtarıldı");
                }
                else
                {
                    MessageBox.Show("Yanlış kodu girdiniz", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show("Önce kimlik bilgilerinizi uyglamanın içinden kaydetmelisiniz aksi taktirde uygulama her seferinde güvenli kurulum ile başlatılır","Uyarı",MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        private void sıfre_unutdum_Load(object sender, EventArgs e)
        {
            

            // 0x1501: Placeholder mesaj kodudur.
            SendMessage(txt_kullanıcı_mail.Handle, 0x1501, 0, "kullanıcı@gmail.com");
            SendMessage(txt_girilen_kod.Handle, 0x1501, 0, "XXXXXX");

            Efektler.ButonZiplatmaEfekti(btn_onayla, 3, 15);
            Efektler.ButonZiplatmaEfekti(btn_kod_gonder, 3, 15);
        }
    }
}
