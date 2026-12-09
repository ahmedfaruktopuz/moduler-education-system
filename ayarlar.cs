using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static MODES.Program;

namespace MODES
{
    public partial class ayarlar : Form
    {
        public ayarlar()
        {
            InitializeComponent();
        }

        private void ayarlar_Load(object sender, EventArgs e)
        {
            Efektler.ButonZiplatmaEfekti(button1, 3, 15);
            Efektler.ButonZiplatmaEfekti(button2, 3, 15);
            Efektler.ButonZiplatmaEfekti(button3, 3, 15);

            txt_kul_ad.Text = GirisBilgileri.KullaniciAd;
            txt_pass.Text = GirisBilgileri.Sifre;

            // Şifre kutusunun yıldızlı (*) görünmesini sağlıyoruz
            txt_pass.PasswordChar = '*';
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (txt_pass.PasswordChar == '*')
            {
                txt_pass.PasswordChar = '\0'; // Şifreyi görünür yap (boş karakter)
            }
            // Eğer şifre şu an görünürse
            else
            {
                txt_pass.PasswordChar = '*'; // Şifreyi tekrar yıldızla
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSecici = new OpenFileDialog();

            // 2. Sadece resim formatlarını filtrele (PNG, JPG vb.)
            dosyaSecici.Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            dosyaSecici.Title = "Profil Resmi Seçin";

            // 3. Kullanıcı "Tamam" butonuna basarsa
            if (dosyaSecici.ShowDialog() == DialogResult.OK)
            {
                // Seçilen dosyanın yolunu al ve PictureBox'a yükle
                pictureBox2.Image = Image.FromFile(dosyaSecici.FileName);

                // Görselin kutuya düzgün sığması için ayar
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

                // (İsteğe bağlı) Dosya yolunu daha sonra kullanmak üzere kaydet
                Properties.Settings.Default.ProfilResmiYolu = dosyaSecici.FileName;
                Properties.Settings.Default.Save();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Tüm TextBox'ların kilidini aç
            txt_kul_ad.ReadOnly = false;
            txt_pass.ReadOnly = false;

            // 2. Görsel bildirim: Arka planı beyaz yap (isteğe bağlı)

            // 3. Buton durumlarını ayarla
            button3.Enabled = true;   // Kaydet butonu artık basılabilir
            button2.Enabled = false; // Düzenle butonu pasif olsun
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    string sorgu = "UPDATE kullanici_ayarlar SET kullanici_ad=@ad, sifre=@sifre, okul_ad=@okul, brans=@brans WHERE id=1";
                    MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@ad", txt_kul_ad.Text);
                    cmd.Parameters.AddWithValue("@sifre", txt_pass.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sistem bilgileri başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }

            // 1. Tüm TextBox'ları tekrar sadece okunur yap
            txt_kul_ad.ReadOnly = true;
            txt_pass.ReadOnly = true;

            // 2. Görsel bildirim: Arka planı hafif gri yap (kilidi belli eder)

            // 3. Buton durumlarını eski haline getir
            button3.Enabled = false;
            button2.Enabled = true;
        }

        private void ayarlar_KeyDown(object sender, KeyEventArgs e)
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
