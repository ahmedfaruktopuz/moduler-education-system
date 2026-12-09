using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MODES
{
    public partial class kımlık_bılgılerı : Form
    {
       

        public kımlık_bılgılerı()
        {
            InitializeComponent();
        }

        private void Temizle()
        {
            txt_ogr_ad.Clear();
            txt_ogr_no.Clear();
            txt_tel.Clear();
            txt_veli_ad.Clear();
            txt_veli_mail.Clear();
            cmb_saglık.SelectedIndex = -1;
        }

        private void EksikBilgiKontroluVeBoyama()
        {
            int eksikBilgiliSayisi = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue; // Boş yeni satırı atla

                // Kontrol edilecek hücrelerin boş olup olmadığına bakıyoruz
                // Tel, Veli, Mail veya Sağlık sütunlarından herhangi biri boşsa eksik kabul edilir
                bool telBos = string.IsNullOrWhiteSpace(row.Cells["ogr_tel"].Value?.ToString());
                bool veliBos = string.IsNullOrWhiteSpace(row.Cells["ogr_veli"].Value?.ToString());
                bool mailBos = string.IsNullOrWhiteSpace(row.Cells["ogr_mail_veli"].Value?.ToString());
                bool saglikBos = string.IsNullOrWhiteSpace(row.Cells["ogr_saglık"].Value?.ToString());

                if (telBos || veliBos || mailBos || saglikBos)
                {
                    // Eksik varsa satırı kırmızı (veya açık kırmızı/turuncu) yap
                    row.DefaultCellStyle.BackColor = Color.LavenderBlush; // Açık kırmızı
                    row.DefaultCellStyle.ForeColor = Color.Black; // Yazı rengi siyah kalsın
                    eksikBilgiliSayisi++;
                }
                else
                {
                    // Bilgiler tamsa satırı beyaz (varsayılan) yap
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }

            // Sonucu Label'a yazdır
            label7.Text = $"Eksik Bilgili Öğrenci Sayısı: {eksikBilgiliSayisi}";
        }

        private void kımlık_bılgılerı_Load(object sender, EventArgs e)
        {
            

            dataGridView1.AllowUserToAddRows = false;

            EksikBilgiKontroluVeBoyama();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            Efektler.ButonZiplatmaEfekti(button1, 3, 15);
            Efektler.ButonZiplatmaEfekti(button2, 3, 15);
            Efektler.ButonZiplatmaEfekti(btn_mail_gonder, 3, 15);
            Efektler.ButonZiplatmaEfekti(btn_temizle, 3, 15);

            // DataGridView Tasarımı: Boşluğu doldurmasını sağlar
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Rows.Clear();

            dataGridView1.Rows.Clear();
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                // ogrenci_notlari'ndan no ve adı al, iletisim tablosundan varsa bilgileri birleştir
                string sorgu = @"
        SELECT n.ogrenci_no, n.ad_soyad,
               IFNULL(i.ogrenci_tel,'') AS ogrenci_tel,
               IFNULL(i.veli_adi,'') AS veli_adi,
               IFNULL(i.veli_mail,'') AS veli_mail,
               IFNULL(i.ozel_durum,'') AS ozel_durum
        FROM ogrenci_notlari n
        LEFT JOIN ogrenci_iletisim i ON n.ogrenci_no = i.ogrenci_no";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    dataGridView1.Rows.Add(
                        row["ogrenci_no"].ToString(),
                        row["ad_soyad"].ToString(),
                        row["ogrenci_tel"].ToString(),
                        row["veli_adi"].ToString(),
                        row["veli_mail"].ToString(),
                        row["ozel_durum"].ToString()
                    );
                }
            }
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.CurrentRow.Cells["ogr_tel"].Value = txt_tel.Text;
                dataGridView1.CurrentRow.Cells["ogr_veli"].Value = txt_veli_ad.Text;
                dataGridView1.CurrentRow.Cells["ogr_mail_veli"].Value = txt_veli_mail.Text;
                dataGridView1.CurrentRow.Cells["ogr_saglık"].Value = cmb_saglık.Text;
            }

            try
            {
                string no = dataGridView1.CurrentRow.Cells["ogr_no"].Value?.ToString();
                string ad = dataGridView1.CurrentRow.Cells["ogr_ad"].Value?.ToString();
                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    string sorgu = @"INSERT INTO ogrenci_iletisim 
        (ogrenci_no, ad_soyad, ogrenci_tel, veli_adi, veli_mail, ozel_durum)
        VALUES (@no, @ad, @tel, @veli, @mail, @durum)
        ON DUPLICATE KEY UPDATE
        ad_soyad=@ad, ogrenci_tel=@tel, veli_adi=@veli, veli_mail=@mail, ozel_durum=@durum";
                    MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@no", no);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@tel", txt_tel.Text);
                    cmd.Parameters.AddWithValue("@veli", txt_veli_ad.Text);
                    cmd.Parameters.AddWithValue("@mail", txt_veli_mail.Text);
                    cmd.Parameters.AddWithValue("@durum", cmb_saglık.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            
                Temizle(); // Kutuları boşaltan metodun
                EksikBilgiKontroluVeBoyama();
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txt_ogr_no.Text = row.Cells["ogr_no"].Value?.ToString();
                txt_ogr_ad.Text = row.Cells["ogr_ad"].Value?.ToString();
                txt_tel.Text = row.Cells["ogr_tel"].Value?.ToString();
                txt_veli_ad.Text = row.Cells["ogr_veli"].Value?.ToString();
                txt_veli_mail.Text = row.Cells["ogr_mail_veli"].Value?.ToString();
                cmb_saglık.Text = row.Cells["ogr_saglık"].Value?.ToString();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cmb_saglık_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txt_veli_mail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_veli_ad_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.FileName = "Öğrenci Kimlik Bilgileri -" + DateTime.Now.ToString("dd_MM_yyyy"); // Otomatik isim önerisi
            save.Title = "Yeni Excel Dosyası Oluştur ve Kaydet";
            save.Filter = "CSV Dosyası (*.csv)|*.csv";
            if (save.ShowDialog() == DialogResult.OK)
            {
                string dosyaUzantisi = System.IO.Path.GetExtension(save.FileName).ToLower();                
            }

            if (save.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(save.FileName, false, Encoding.UTF8);

                // Başlıkları yaz
                sw.WriteLine("Numara;Ad Soyad;Telefon Numarası;Veli Adı;Veli Mail Adresi;Saglık Durumu");

                // Verileri yaz
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string satir = $"{row.Cells[0].Value};{row.Cells[1].Value};{row.Cells[2].Value};{row.Cells[3].Value};{row.Cells[4].Value};{row.Cells[5].Value}";
                        sw.WriteLine(satir);
                    }
                }
                sw.Close();
            }
            notifyIcon1.BalloonTipTitle = "Excel Dosyasına Kaydedildi!";
            notifyIcon1.BalloonTipText = "Sisteme kayıtlı olan öğrencilerin kimlik bilgileri bilgisayarınıza aktarılmıştır.";
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.ShowBalloonTip(30000);
            notifyIcon1.Visible = false;
            notifyIcon1.Dispose();
        }

       

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string aranan = textBox1.Text.ToLower().Trim();

            // KRİTİK NOKTA: Eğer kutu boşsa veya varsayılan yazı varsa filtreleme yapma, HER ŞEYİ GÖSTER
            if (string.IsNullOrEmpty(aranan))
            {
                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    if (!r.IsNewRow) r.Visible = true;
                }
                return; // Kodun devamına (filtrelemeye) gitme, burada dur.
            }

            // Ajan Modu: Hata vermemesi için bağlamı dondur
            CurrencyManager cm = (CurrencyManager)BindingContext[dataGridView1.Rows];
            cm.SuspendBinding();

            try
            {
                foreach (DataGridViewRow satir in dataGridView1.Rows)
                {
                    if (satir.IsNewRow) continue;

                    // Öğrenci Adı (1. sütun) hücresini kontrol et
                    string ad = satir.Cells[1].Value?.ToString().ToLower() ?? "";
                    satir.Visible = ad.Contains(aranan);
                }
            }
            catch { /* Hata oluşursa programı kapatma */ }

            cm.ResumeBinding();
        }

        private void btn_mail_gonder_Click(object sender, EventArgs e)
        {
            // 1. DataGrid'de bir satır seçili mi kontrol et
            if (dataGridView1.CurrentRow != null)
            {
                // 2. Seçili satırdaki mail adresini al (Sütun adının "ogr_mail_mail" olduğunu varsayıyorum)
                // Eğer senin sütun adın farklıysa tırnak içini ona göre düzelt.
                string seciliMail = dataGridView1.CurrentRow.Cells["ogr_mail_veli"].Value?.ToString();

                if (!string.IsNullOrWhiteSpace(seciliMail))
                {
                    ana_sayfa ana = (ana_sayfa)this.ParentForm;

                    // 2. Şimdi Ana Sayfa üzerindeki ana_panel'e ulaştık. 
                    // Önce içini temizleyelim.
                    ana.ana_panel.Controls.Clear();

                    // 3. Açılacak olan veli_bil formunu hazırla
                    // Not: Daha önce yaptığımız mail parametresini buraya eklemeyi unutma
                    string mail = txt_veli_mail.Text;
                    veli_bil frmVeli = new veli_bil(mail);

                    // 4. Formu kontrol haline getir ve panel içine yerleştir
                    frmVeli.TopLevel = false;
                    frmVeli.FormBorderStyle = FormBorderStyle.None;
                    frmVeli.Dock = DockStyle.Fill;

                    // 5. Ana sayfa üzerindeki panele ekle
                    ana.ana_panel.Controls.Add(frmVeli);
                    frmVeli.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Seçili öğrencinin kayıtlı bir veli mail adresi bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Lütfen önce listeden bir öğrenci seçiniz.");
            }
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            // 1. Bir satır seçili mi kontrol et
            if (dataGridView1.CurrentRow != null)
            {
                // Kullanıcıya onay soralım (Yanlışlıkla silmemesi için)
                DialogResult onay = MessageBox.Show("Seçili öğrencinin kayıtlı kimlik bilgileri silinecektir!", "Temizleme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    // 2. DataGridView üzerindeki hücreleri temizle (No ve Ad Soyad'a dokunmuyoruz)
                    // Sütun isimlerinin senin projenle aynı olduğundan emin ol (ogr_tel, ogr_veli vb.)
                    dataGridView1.CurrentRow.Cells["ogr_tel"].Value = "";
                    dataGridView1.CurrentRow.Cells["ogr_veli"].Value = "";
                    dataGridView1.CurrentRow.Cells["ogr_mail_veli"].Value = "";
                    dataGridView1.CurrentRow.Cells["ogr_saglık"].Value = "";

                    // 3. TextBox ve ComboBox'ları da temizle (Eğer o an içleri doluysa)
                    Temizle();

                    // 4. Güncel halini metin belgesine (kisisel_bilgiler.txt) kaydet
                    try
                    {
                        string no = dataGridView1.CurrentRow.Cells["ogr_no"].Value?.ToString();
                        string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                        using (MySqlConnection conn = new MySqlConnection(baglanti))
                        {
                            string sorgu = @"UPDATE ogrenci_iletisim 
        SET ogrenci_tel='', veli_adi='', veli_mail='', ozel_durum=''
        WHERE ogrenci_no=@no";
                            MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                            cmd.Parameters.AddWithValue("@no", no);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }

                        // Eksik bilgi kontrolü metodun varsa onu da tetikle (kırmızı boyama için)
                        EksikBilgiKontroluVeBoyama();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya güncellenirken hata oluştu: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen temizlemek istediğiniz öğrenciyi listeden seçin.");
            }
        }

        private void kımlık_bılgılerı_Shown(object sender, EventArgs e)
        {
            EksikBilgiKontroluVeBoyama();
        }

        private void txt_tel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_tel_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                txt_veli_ad.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txt_veli_ad_KeyDown(object sender, KeyEventArgs e)
        {
            if (txt_veli_ad.Text.Length > 0)
            {
                // İmleç konumunu kaydet (yazarken başa dönmemesi için)
                int imlecKonumu = txt_veli_ad.SelectionStart;

                // Metni "Title Case" formatına çevir (Her kelimenin ilk harfi büyük)
                txt_veli_ad.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt_veli_ad.Text.ToLower());

                // İmleci kaldığı yere geri koy
                txt_veli_ad.SelectionStart = imlecKonumu;
            }

            if (e.KeyCode == Keys.Enter)
            {
                txt_veli_mail.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void kımlık_bılgılerı_KeyDown(object sender, KeyEventArgs e)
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
