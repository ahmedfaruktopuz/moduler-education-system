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
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using static MODES.Program;

namespace MODES
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void btn_gırıs_Click(object sender, EventArgs e)
        {
            GirisBilgileri.OkulAd = cmb_okul.Text;
            GirisBilgileri.KullaniciAd = txt_ad.Text;
            GirisBilgileri.Sifre = txt_pass.Text;
            GirisBilgileri.Brans = cmb_yetkı.Text;

            if (string.IsNullOrWhiteSpace(txt_ad.Text) ||
        string.IsNullOrWhiteSpace(txt_pass.Text) ||
        cmb_okul.SelectedIndex == -1 ||
        cmb_yetkı.SelectedIndex == -1)
            {
                // Eğer herhangi biri boşsa bu mesajı ver
                MessageBox.Show("Lütfen Ad, Soyad, Okul ve Branş bilgilerinin tamamını doldurunuz!",
                                "Eksik Bilgi Sistemi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                // return komutu sayesinde kodun devamı çalışmaz, yani yeni form açılmaz
                return;
            }
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT kullanici_ad, sifre, okul_ad, brans FROM kullanici_ayarlar WHERE id=1";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string dbAd = dr["kullanici_ad"].ToString();
                    string dbSifre = dr["sifre"].ToString();

                    if (txt_ad.Text == dbAd && txt_pass.Text == dbSifre)
                    {
                        // GirisBilgileri'ni doldur (ayarlar formu bunlardan okuyordu)
                        GirisBilgileri.OkulAd = dr["okul_ad"].ToString();
                        GirisBilgileri.Brans = dr["brans"].ToString();
                        GirisBilgileri.KullaniciAd = dbAd;
                        GirisBilgileri.Sifre = dbSifre;

                        ana_sayfa ana = new ana_sayfa();
                        ana.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmb_okul.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmb_okul.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void txt_ad_KeyDown(object sender, KeyEventArgs e)
        {
            

            if (e.KeyCode == Keys.Enter)
            {
                txt_pass.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void btn_sıfre_Click(object sender, EventArgs e)
        {
            sıfre_unutdum sf = new sıfre_unutdum();
            sf.Show();
        }

        private void txt_ad_TextChanged(object sender, EventArgs e)
        {
            if (txt_ad.Text.Length > 0)
            {
                // İmleç konumunu kaydet (yazarken başa dönmemesi için)
                int imlecKonumu = txt_ad.SelectionStart;

                // Metni "Title Case" formatına çevir (Her kelimenin ilk harfi büyük)
                txt_ad.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt_ad.Text.ToLower());

                // İmleci kaldığı yere geri koy
                txt_ad.SelectionStart = imlecKonumu;
            }
        }
    }
}
