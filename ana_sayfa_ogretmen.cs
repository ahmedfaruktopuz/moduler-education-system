using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing.Drawing2D;
using MySql.Data.MySqlClient;
using System.IO;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;

namespace MODES
{

 
    public partial class ana_sayfa_ogretmen : Form
    {

        public static Action ListeYenileHaberci;

        private void RiskHesapla()
        {
            int sayac = 0;

            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                // Ortalama sütununun 8. indexte olduğunu varsayıyoruz (senin önceki koduna göre)
                if (satir.Cells[8].Value != null)
                {
                    double ortalama = Convert.ToDouble(satir.Cells[8].Value);

                    // 50 ile 58 arası kontrolü
                    if (ortalama >= 50 && ortalama <= 58)
                    {
                        sayac++;
                    }
                }
            }

            // Bulunan sonucu merkeze kaydet
            VeriAktarici.RiskliOgrenciSayisi = sayac;
        }
        public delegate void VeriDegistiHandler(); // Elçi tanımı
        public event VeriDegistiHandler VeriDegisti;

        bool duzenlemeModu = false;
        
        public void veriGonder()
        {
            this.dataGridView1.EndEdit(); // Hücredeki değişikliği kaydet
            VeriMerkezi.Guncelle();
        }
        private void IslemiBitir()
        {

            txt_devam.Clear();
            dataGridView1.ClearSelection(); // Seçimi tamamen sıfırlar
            txt_ogr_ad.Clear();
            txt_ogr_no.Clear();
            txtSinav1.Clear();
            txtSinav2.Clear();
            txtSozlu1.Clear();
            txtSozlu2.Clear();
            txtPerformans.Clear();
            txtProjeNotu.Clear();
            chkProjeVar.Checked = false;

            // Modu sıfırla
            duzenlemeModu = false;

            // Seçimi temizle
     
        }
        public void VeriyiDepola(string no, string ad, string s1, string s2, string sz1, string sz2, string perf, string devam, string proje)
        {
            // ortalama ve durum hesabı burada yapılıyor
            double.TryParse(s1, out double d1); double.TryParse(s2, out double d2);
            double.TryParse(sz1, out double d3); double.TryParse(sz2, out double d4);
            double.TryParse(perf, out double d5); double.TryParse(proje, out double dp);
            bool projeVar = dp > 0;
            double toplam = d1 + d2 + d3 + d4 + d5 + (projeVar ? dp : 0);
            double ort = toplam / (projeVar ? 6 : 5);
            string ortStr = ort.ToString("0.00");
            int.TryParse(devam, out int dev);
            string durum = dev > 10 ? "Kaldı" : (ort >= 50 ? "Geçti" : "Kaldı");

            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = @"INSERT INTO ogrenci_notlari 
            (ogrenci_no, ad_soyad, sinav1, sinav2, sozlu1, sozlu2, performans, proje_notu, ortalama, devamsizlik, durumu) 
            VALUES (@no,@ad,@s1,@s2,@sz1,@sz2,@perf,@proje,@ort,@devam,@durum)
            ON DUPLICATE KEY UPDATE 
            ad_soyad=@ad,sinav1=@s1,sinav2=@s2,sozlu1=@sz1,sozlu2=@sz2,
            performans=@perf,proje_notu=@proje,ortalama=@ort,devamsizlik=@devam,durumu=@durum";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@no", no);
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@s1", s1); cmd.Parameters.AddWithValue("@s2", s2);
                cmd.Parameters.AddWithValue("@sz1", sz1); cmd.Parameters.AddWithValue("@sz2", sz2);
                cmd.Parameters.AddWithValue("@perf", perf); cmd.Parameters.AddWithValue("@proje", proje);
                cmd.Parameters.AddWithValue("@ort", ortStr); cmd.Parameters.AddWithValue("@devam", dev);
                cmd.Parameters.AddWithValue("@durum", durum);
                conn.Open(); cmd.ExecuteNonQuery();
            }
        }
        public void VerileriGeriGetir()
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ogrenci_no, ad_soyad, sinav1, sinav2, sozlu1, sozlu2, performans, proje_notu, ortalama, devamsizlik, durumu FROM ogrenci_notlari";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    int n = dataGridView1.Rows.Add(row.ItemArray);

                    // RENKLENDİRME BURADA YAPILIYOR:
                    string durum = row["durumu"].ToString();
                    double ortDeger = 0;
                    double.TryParse(row["ortalama"].ToString(), out ortDeger);
                    int devDeger = 0;
                    int.TryParse(row["devamsizlik"].ToString(), out devDeger);

                    if (devDeger > 10)
                        dataGridView1.Rows[n].DefaultCellStyle.BackColor = Color.MistyRose;
                    else if (ortDeger >= 59)
                        dataGridView1.Rows[n].DefaultCellStyle.BackColor = Color.LightGreen;
                    else if (ortDeger >= 50 && ortDeger <= 58)
                        dataGridView1.Rows[n].DefaultCellStyle.BackColor = Color.Khaki;
                    else if (ortDeger == 0)
                        dataGridView1.Rows[n].DefaultCellStyle.BackColor = Color.White;
                    else
                        dataGridView1.Rows[n].DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
        }

        int ogrenciSayisi = 0;
        
        



        public ana_sayfa_ogretmen()
        {
            InitializeComponent();
            
        }

        private void ana_sayfa_ogretmen_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btn_notlar_kaydet_Click(object sender, EventArgs e)
        {
                
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen işlem yapmak için listeden bir öğrenci seçiniz!", "Uyarı",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            System.Windows.Forms.TextBox[] notKutulari = { txtSinav1, txtSinav2, txtSozlu1, txtSozlu2, txtPerformans, txtProjeNotu };
            var kontroller = new Dictionary<System.Windows.Forms.TextBox, string>
            {
                { txtSinav1, "1. Sınav" },
                { txtSinav2, "2. Sınav" },
                { txtSozlu1, "1. Sözlü" },
                { txtSozlu2, "2. Sözlü" },
                { txtPerformans, "Performans" },
                { txtProjeNotu, "Proje Notu" }
            };

            foreach (var kontrol in kontroller)
            {
                System.Windows.Forms.TextBox kutu = kontrol.Key;
                string alanAdi = kontrol.Value;

                if (!string.IsNullOrEmpty(kutu.Text))
                {
                    if (int.TryParse(kutu.Text, out int notDegeri))
                    {
                        if (notDegeri < 0 || notDegeri > 100)
                        {
                            // Mesajda hangi kutuda hangi değerin hatalı olduğunu yazıyoruz
                            MessageBox.Show($"{alanAdi} alanına girdiğiniz '{notDegeri}' değeri geçersizdir! \nNotlar 0 ile 100 arasında olmalıdır.", "Hatalı Not Girişi");
                            kutu.Focus();
                            kutu.SelectAll(); // Hatalı yeri seç ki hemen düzeltebilsin
                            return;
                        }
                    }
                }
            }


            foreach (var kutu in notKutulari)
            {
                if (!string.IsNullOrEmpty(kutu.Text))
                {
                    int notDegeri;
                    if (int.TryParse(kutu.Text, out notDegeri))
                    {
                        if (notDegeri < 0 || notDegeri > 100)
                        {
                            MessageBox.Show("Notlar 0 ile 100 arasında olmalıdır!", "Hatalı Not", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            kutu.Focus(); // Hatalı kutuya odaklan
                            return; // İşlemi durdur, aşağıya geçme
                        }
                    }
                }
            }
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var satir = dataGridView1.SelectedRows[0];
                string isim = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                if (duzenlemeModu)
                {
                    // EĞER DÜZENLEME MODUNDAYSAK: Ad ve No'yu güncelle
                    if (!string.IsNullOrWhiteSpace(txt_ogr_no.Text)) satir.Cells[0].Value = txt_ogr_no.Text;
                    if (!string.IsNullOrWhiteSpace(txt_ogr_ad.Text)) satir.Cells[1].Value = txt_ogr_ad.Text;
                }
                // EĞER MOD FALSE İSE (Normal Kayıt): Yukarıdaki if'e hiç girmez, isimler silinmez.

                // Notları Yazdır (Kutu boşsa mevcut değer kalsın veya 0 olsun mantığı)
                satir.Cells[2].Value = string.IsNullOrWhiteSpace(txtSinav1.Text) ? "0" : txtSinav1.Text;
                satir.Cells[3].Value = string.IsNullOrWhiteSpace(txtSinav2.Text) ? "0" : txtSinav2.Text;
                satir.Cells[4].Value = string.IsNullOrWhiteSpace(txtSozlu1.Text) ? "0" : txtSozlu1.Text;
                satir.Cells[5].Value = string.IsNullOrWhiteSpace(txtSozlu2.Text) ? "0" : txtSozlu2.Text;
                satir.Cells[6].Value = string.IsNullOrWhiteSpace(txtPerformans.Text) ? "0" : txtPerformans.Text;
                satir.Cells[9].Value = string.IsNullOrWhiteSpace(txt_devam.Text) ? "0" : txt_devam.Text;
                double projeNotu = 0;
                if (chkProjeVar.Checked)
                    satir.Cells[7].Value = string.IsNullOrWhiteSpace(txtProjeNotu.Text) ? "0" : txtProjeNotu.Text;
                else
                    satir.Cells[7].Value = "0";
                double toplam = 0; // Burada tanımladık ki her yerden erişilsin
                double bolen = 5.0;
                // 4. HESAPLAMA (Senin formülün: /5)
                try
                {
                    double s1 = Convert.ToDouble(satir.Cells[2].Value);
                    double s2 = Convert.ToDouble(satir.Cells[3].Value);
                    double sz1 = Convert.ToDouble(satir.Cells[4].Value);
                    double sz2 = Convert.ToDouble(satir.Cells[5].Value);
                    double prf = Convert.ToDouble(satir.Cells[6].Value);

                    toplam = s1 + s2 + sz1 + sz2 + prf;
                    bolen = 5;

                    // Eğer proje varsa toplama ekle ve böleni 6 yap
                    if (chkProjeVar.Checked && projeNotu > 0)
                    {
                        toplam += projeNotu;
                        bolen = 6;
                    }

                    double ortalama = toplam / bolen;
                    satir.Cells[8].Value = ortalama.ToString("0.00");
                    satir.Cells[9].Value = string.IsNullOrWhiteSpace(txt_devam.Text) ? "0" : txt_devam.Text;
                    double sonOrtalama = toplam / bolen; // Yukarıda hesapladığın ortalama değişkeni
                    int devamsizlikSayisi = Convert.ToInt32(satir.Cells[9].Value);
                    if (devamsizlikSayisi > 10)
                    {
                        satir.Cells[10].Value = "Kaldı"; // 10. sütun Durum
                    }
                    else
                    {
                        satir.Cells[10].Value = sonOrtalama >= 50 ? "Geçti" : "Kaldı";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hesaplama sırasında hata oluştu: " + ex.Message);
                }
                // Eğer düzenleme modundaysak ve numara değiştiyse eski kaydı sil
                if (duzenlemeModu)
                {
                    string eskiNo = dataGridView1.SelectedRows[0].Cells[0].Value?.ToString();
                    string yeniNo = txt_ogr_no.Text.Trim();
                    if (eskiNo != yeniNo && !string.IsNullOrEmpty(eskiNo))
                    {
                        string bag = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                        using (MySqlConnection conn = new MySqlConnection(bag))
                        {
                            MySqlCommand cmd = new MySqlCommand("DELETE FROM ogrenci_notlari WHERE ogrenci_no=@no", conn);
                            cmd.Parameters.AddWithValue("@no", eskiNo);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                }


                // 5. BİTİRİŞ
                HesaplaVeGuncelle(); // Renkleri ve Sınıf Ortalamasını tazeler
                VeriyiDepola(
    satir.Cells[0].Value?.ToString(),
    satir.Cells[1].Value?.ToString(),
    satir.Cells[2].Value?.ToString(),
    satir.Cells[3].Value?.ToString(),
    satir.Cells[4].Value?.ToString(),
    satir.Cells[5].Value?.ToString(),
    satir.Cells[6].Value?.ToString(),
    satir.Cells[9].Value?.ToString(),
    satir.Cells[7].Value?.ToString()
);
                IslemiBitir();       // Modu kapatır, kutuları siler

                txtSinav1.Clear();
                txtSinav2.Clear();
                txtSozlu1.Clear();
                txtSozlu2.Clear();  
                txtPerformans.Clear();
                txtProjeNotu.Clear();
                chkProjeVar.Checked = false;
                ana_sayfa_program.instance?.LogYaz("NOT GÜNCELLEME", satir.Cells[1].Value?.ToString() + " öğrencisinin notları güncellendi.");

                HesaplaVeGuncelle();
                dataGridView1.ClearSelection();
                IslemiBitir();


                             
            }
            veriGonder();
            RiskHesapla();

        }
        

        private void btn_ogr_kaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ogr_ad.Text) || string.IsNullOrWhiteSpace(txt_ogr_no.Text))
            {
                MessageBox.Show("Öğrenci adı ve numarası boş bırakılamaz!");
                return;
            }

            // 1. Yeni satırı güvenli şekilde ekle (Sütun sırasına dikkat!)
            // No, Ad, S1, S2, Söz1, Söz2, Perf, Proje, Ort, Devam, Durum
            dataGridView1.Rows.Add(txt_ogr_no.Text, txt_ogr_ad.Text, "0", "0", "0", "0", "0", "0", "0.00", "0", "Ders Bekleniyor");

            Logger.LogYaz("ÖĞRENCİ KAYIT", txt_ogr_no.Text + " numaralı öğrenci sisteme eklendi.");
            ana_sayfa_program dashboard = (ana_sayfa_program)Application.OpenForms["ana_sayfa_program"];

            if (dashboard != null)
            {
                // 2. DataGridView'daki toplam satır sayısını Dashboard'daki metoda gönderiyoruz
                // Not: Eğer tablonun altında boş bir satır (yeni kayıt satırı) görünüyorsa 
                // ve o sayılmasın istiyorsan: dataGridView1.Rows.Count - 1 yazabilirsin.
                int toplamOgrenci = dataGridView1.Rows.Count;

                dashboard.MevcutSayisiniGuncelle(toplamOgrenci);
            }
            VeriMerkezi.Guncelle();



            // Haberi gönder (Eğer ogr_veri formu bu haberi bekliyorsa)
            ana_sayfa_ogretmen.ListeYenileHaberci?.Invoke();
            // 3. Mevcudu ve hesaplamaları anında tazele
            HesaplaVeGuncelle();
            VeriyiDepola(txt_ogr_no.Text, txt_ogr_ad.Text, "0", "0", "0", "0", "0", "0", "0");
            IslemiBitir();
            txt_ogr_ad.Clear();
            txt_ogr_no.Clear();
            veriGonder();
            ana_sayfa_program.instance?.LogYaz("ÖĞRENCİ KAYIT", txt_ogr_no.Text + " - " + txt_ogr_ad.Text + " sisteme eklendi.");



        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            

        }

        

        private void ana_sayfa_ogretmen_Load(object sender, EventArgs e)
        {
            
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false; // Fazladan satırı yok et         
            // Proje kutusunu başlangıçta kapat (Mantık hatasını önler)
            txtProjeNotu.Enabled = false;
            txtProjeNotu.BackColor = Color.LightGray;

            // Mevcut sayısını tablodaki satırlardan al
            ogrenciSayisi = dataGridView1.Rows.Count;
            lbl_sınıf_mevcud.Text = ogrenciSayisi.ToString();
            VeriMerkezi.OgrenciTablosu = this.dataGridView1;

            Efektler.ButonZiplatmaEfekti(btn_ogr_kaydet, 3, 15);
            Efektler.ButonZiplatmaEfekti(btn_notlar_kaydet, 3, 15);
            Efektler.ButonZiplatmaEfekti(btn_sil, 3, 15);
            Efektler.ButonZiplatmaEfekti(btn_duzenle, 3, 15);
            Efektler.ButonZiplatmaEfekti(button1, 3, 15);
            Efektler.ButonZiplatmaEfekti(button2, 3, 15);

            // Renkleri ve ortalamayı hemen hesaplat
            HesaplaVeGuncelle();
            VerileriGeriGetir();
        }

      

        private void chkProjeVar_CheckedChanged(object sender, EventArgs e)
        {
            txtProjeNotu.Enabled = chkProjeVar.Checked;
            txtProjeNotu.BackColor = chkProjeVar.Checked ? Color.White : Color.LightGray;

            if (!chkProjeVar.Checked) txtProjeNotu.Clear();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Öğrenci Adı Ara...")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Öğrenci Adı veya No Ara...";
                textBox1.ForeColor = Color.Gray; 
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            string aranan = textBox1.Text.ToLower().Trim();

            // KRİTİK NOKTA: Eğer kutu boşsa veya varsayılan yazı varsa filtreleme yapma, HER ŞEYİ GÖSTER
            if (string.IsNullOrEmpty(aranan) || aranan == "öğrenci ara..." || aranan == "öğrenci adı veya no ara...")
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secim = comboBox1.Text.Trim();

            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (satir.IsNewRow) continue;
                string proje = satir.Cells[7].Value?.ToString() ?? "";
      
                string durum = satir.Cells[10].Value?.ToString().Trim() ?? "";

                if (secim == "Tüm Liste")
                    satir.Visible = true;
                else if (secim == "Sadece Geçenler")
                    satir.Visible = (durum == "Geçti");
                else if (secim == "Sadece Kalanlar")
                    satir.Visible = (durum == "Kaldı");
                else if (secim == "Proje Ödevi Alanlar")
                {
                    // 7. sütundaki proje notuna bakıyoruz
                    string projeDegeri = satir.Cells[7].Value?.ToString() ?? "0";

                    // Eğer proje notu 0'dan büyükse proje almış demektir
                    double pNot = 0;
                    double.TryParse(projeDegeri, out pNot);
                        
                    satir.Visible = (pNot > 0);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
                string silinenAd = dataGridView1.CurrentRow.Cells["ogr_ad_soyad"].Value.ToString();
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden bir öğrenci seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
           
            // Seçili satırdaki Ad Soyad bilgisini (1. sütun) alıyoruz
            string adSoyad = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
             
            // Mesaj kutusunda bu ismi kullanıyoruz
            DialogResult onay = MessageBox.Show(adSoyad + " isimli öğrenciyi silmek istediğinize emin misiniz?",
                                                "Silme Onayı",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                string silinecekNo = dataGridView1.SelectedRows[0].Cells[0].Value?.ToString();
                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM ogrenci_notlari WHERE ogrenci_no=@no", conn);
                    cmd.Parameters.AddWithValue("@no", silinecekNo);
                    conn.Open(); cmd.ExecuteNonQuery();
                }
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                HesaplaVeGuncelle(); // İstatistikleri/Renkleri tazele

                // Butonları tekrar kilitle ve temizle
                
                   
            }
            Logger.LogYaz("ÖĞRENCİ SİLME", silinenAd + " isimli öğrenci kalıcı olarak silindi.");
            IslemiBitir();
            ana_sayfa_program dashboard = (ana_sayfa_program)Application.OpenForms["ana_sayfa_program"];

            if (dashboard != null)
            {
                List<double> ortalamaListesi = new List<double>();

                foreach (DataGridViewRow satir in dataGridView1.Rows)
                {
                    // 1. Yeni kayıt satırı (boş satır) değilse işleme al
                    if (!satir.IsNewRow)
                    {
                        // 2. Ortalama sütununun indeksini (sırasını) buraya yazmalısın. 
                        // Eğer ortalama 9. sütunsa [8] yazıyoruz (0'dan başladığı için).
                        if (satir.Cells[8].Value != null)
                        {
                            ortalamaListesi.Add(Convert.ToDouble(satir.Cells[8].Value));
                        }
                    }
                }

                // Hazırladığımız listeyi Dashboard'daki metoda gönderiyoruz
            }
            RiskHesapla();
           
            VeriMerkezi.Guncelle();
            veriGonder();
            ana_sayfa_program.instance?.LogYaz("ÖĞRENCİ SİLME", adSoyad + " isimli öğrenci silindi.");


        }
        
        public void HesaplaVeGuncelle()
        {
            int toplamMevcut = 0;
            double sinifToplamOrtalama = 0;
            int notuGirilmisOgrenci = 0;
            int riskliSayaci = 0;

            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                // Boş satırları veya yeni satırı es geç (Hataları önler)
                if (satir.IsNewRow || satir.Cells[0].Value == null) continue;

                toplamMevcut++;

                // Ortalama (8) ve Durum (9) sütunlarını kontrol et
                if (satir.Cells[8].Value != null && double.TryParse(satir.Cells[8].Value.ToString(), out double ort))
                {
                    sinifToplamOrtalama += ort;
                    notuGirilmisOgrenci++;

                    // Renklendirme Döngüsü
                    if (ort > 0)
                    {
                        // 1. ÖNCE DEVAMSIZLIK KONTROLÜ (En öncelikli olan budur)
                        int devamsizlikDegeri = 0;
                        var cellValue = satir.Cells[9].Value;
                        if (cellValue != null && cellValue != DBNull.Value)
                        {
                            int.TryParse(cellValue.ToString(), out devamsizlikDegeri);
                        }

                        if (devamsizlikDegeri > 10)
                        {
                            // Devamsızlıktan kalan her zaman Kırmızı (MistyRose)
                            satir.DefaultCellStyle.BackColor = Color.MistyRose;
                            satir.DefaultCellStyle.ForeColor = Color.Black;
                            riskliSayaci++; // Devamsızlıktan kalan da bir risktir/sorundur
                        }
                        // 2. DEVAMSIZLIK SINIRI AŞILMAMIŞSA ORTALAMAYA BAK
                        else if (ort >= 59)
                        {
                            // GEÇENLER
                            satir.DefaultCellStyle.BackColor = Color.LightGreen;
                            satir.DefaultCellStyle.ForeColor = Color.Black;
                        }
                        else if (ort >= 50 && ort <= 58)
                        {
                            // RİSKLİLER (Sarı)
                            satir.DefaultCellStyle.BackColor = Color.Khaki;
                            satir.DefaultCellStyle.ForeColor = Color.Black;
                            riskliSayaci++;
                        }
                        else
                        {
                            if (ort == 0)
                            {
                                satir.DefaultCellStyle.BackColor = Color.White;
                                satir.Cells[10].Value = "Ders Bekleniyor";
                            }
                            else
                            {
                                satir.DefaultCellStyle.BackColor = Color.MistyRose;
                                satir.DefaultCellStyle.ForeColor = Color.Black;
                            }
                        }
                    }
                    else
                    {
                        // EĞER NOT 0 İSE
                        satir.DefaultCellStyle.BackColor = Color.White;
                        satir.DefaultCellStyle.ForeColor = Color.Black;
                    }


                }
            }

            // Etiketleri Güncelle (Silme sonrası burası hayat kurtarır)
            lbl_sınıf_mevcud.Text = toplamMevcut.ToString();
            if (notuGirilmisOgrenci > 0)
                lbl_sınıf_ort.Text = (sinifToplamOrtalama / notuGirilmisOgrenci).ToString("0.00");
            else
                lbl_sınıf_ort.Text = "0.00";
            ana_sayfa_program.RiskliOgrenciSayisiniGuncelle(riskliSayaci.ToString());
        }

        private void txt_ogr_ad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_ogr_no.Focus();
                e.SuppressKeyPress = true; 
            }
        }

        private void txtSinav1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSinav2.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtSinav2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSozlu1.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtSozlu1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSozlu2.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtSozlu2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPerformans.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtPerformans_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_devam.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            string guncellenenAd = txt_ogr_ad.Text; 
            string eskiNo = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            if (dataGridView1.SelectedRows.Count > 0)
            {
                duzenlemeModu = true; // Sadece burada True olur!
                var satir = dataGridView1.SelectedRows[0];

                // Verileri kutulara doldur
                txt_ogr_no.Text = satir.Cells[0].Value?.ToString();
                txt_ogr_ad.Text = satir.Cells[1].Value?.ToString();
                txtSinav1.Text = satir.Cells[2].Value?.ToString();
                txtSinav2.Text = satir.Cells[3].Value?.ToString();
                txtSozlu1.Text = satir.Cells[4].Value?.ToString();
                txtSozlu2.Text = satir.Cells[5].Value?.ToString();
                txtPerformans.Text = satir.Cells[6].Value?.ToString();
                txtProjeNotu.Text = satir.Cells[7].Value?.ToString();
                txt_devam.Text = satir.Cells[9].Value?.ToString();

                // Proje Checkbox
                string proje = satir.Cells[7].Value?.ToString();
                chkProjeVar.Checked = (!string.IsNullOrEmpty(proje) && proje != "0" && proje != "");

                ListeYenileHaberci?.Invoke();
                Logger.LogYaz("NOT GÜNCELLEME", txt_ogr_no.Text + " nolu öğrencinin sınav notları güncellendi.");
            }
            else
            {
                MessageBox.Show("Lütfen önce listeden bir öğrenci seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ana_sayfa_program dashboard = (ana_sayfa_program)Application.OpenForms["ana_sayfa_program"];

            if (dashboard != null)
            {
                List<double> ortalamaListesi = new List<double>();

                foreach (DataGridViewRow satir in dataGridView1.Rows)
                {
                    // 1. Yeni kayıt satırı (boş satır) değilse işleme al
                    if (!satir.IsNewRow)
                    {
                        // 2. Ortalama sütununun indeksini (sırasını) buraya yazmalısın. 
                        // Eğer ortalama 9. sütunsa [8] yazıyoruz (0'dan başladığı için).
                        if (satir.Cells[8].Value != null)
                        {
                            ortalamaListesi.Add(Convert.ToDouble(satir.Cells[8].Value));
                        }
                    }
                }

                // Hazırladığımız listeyi Dashboard'daki metoda gönderiyoruz

            }
            

            // OPSİYONEL: Eğer numara değiştiyse eski .txt dosyasının adını da değiştirmek istersen:
            string eskiYol = Path.Combine(Application.StartupPath, "OgrenciData", eskiNo + ".txt");
            string yeniYol = Path.Combine(Application.StartupPath, "OgrenciData", txt_ogr_no.Text + ".txt");
            if (File.Exists(eskiYol)) File.Move(eskiYol, yeniYol);
            
            veriGonder();
        }

        private void txt_ogr_no_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_ogr_no_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_ogr_kaydet.Focus();
                e.SuppressKeyPress = true;  
            }
        }

        private void txt_ogr_ad_TextChanged(object sender, EventArgs e)
        {
            if (txt_ogr_ad.Text.Length > 0)
            {
                // İmleç konumunu kaydet (yazarken başa dönmemesi için)
                int imlecKonumu = txt_ogr_ad.SelectionStart;

                // Metni "Title Case" formatına çevir (Her kelimenin ilk harfi büyük)
                txt_ogr_ad.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt_ogr_ad.Text.ToLower());

                // İmleci kaldığı yere geri koy
                txt_ogr_ad.SelectionStart = imlecKonumu;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // 1. Yeni dosya oluşturmak için kaydetme penceresini aç
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
            sfd.FileName = "Ogrenci_Not_Listesi_ -" + DateTime.Now.ToString("dd_MM_yyyy"); // Otomatik isim önerisi
            sfd.Title = "Yeni Excel Dosyası Oluştur ve Kaydet";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // 2. Başlık Satırını Oluştur (Görselindeki sütun isimlerine göre)
                    // Excel'in sütunları tanıması için aralara ';' koyuyoruz
                    sb.AppendLine("No;Ad Soyad;1. Sınav;2. Sınav;1. Sözlü;2. Sözlü;Performans;Proje Notu;Ortalama;Devamsızlık;Durumu");

                    // 3. Verileri Index (Sütun Numarası) ile Çek ve Ekle
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow) // Alt taraftaki boş satırı dahil etme
                        {
                            // Hücrelerdeki verileri index sırasına göre alıyoruz (0'dan başlar)
                            string no = row.Cells[0].Value?.ToString() ?? "";
                            string adSoyad = row.Cells[1].Value?.ToString() ?? "";
                            string sinav1 = row.Cells[2].Value?.ToString() ?? "";
                            string sinav2 = row.Cells[3].Value?.ToString() ?? "";
                            string sozlu1 = row.Cells[4].Value?.ToString() ?? "";
                            string sozlu2 = row.Cells[5].Value?.ToString() ?? "";
                            string performans = row.Cells[6].Value?.ToString() ?? "";
                            string proje = row.Cells[7].Value?.ToString() ?? "";
                            string ortalama = row.Cells[8].Value?.ToString() ?? "";
                            string devamsizlik = row.Cells[9].Value?.ToString() ?? "0";
                            string durumu = row.Cells[10].Value?.ToString() ?? "";

                            // Satırı birleştir ve StringBuilder'a ekle
                            sb.AppendLine($"{no};{adSoyad};{sinav1};{sinav2};{sozlu1};{sozlu2};{performans};{proje};{ortalama};{devamsizlik};{durumu}");
                        }
                    }

                    // 4. Dosyayı Yaz ve Kaydet (Türkçe karakterler için Encoding.UTF8 çok önemli)
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    try
                    {
                        // Encoding.UTF8 yerine bunu yazarak Excel'e dosya formatı hakkında ipucu veriyoruz
                        File.WriteAllText(sfd.FileName, sb.ToString(), new System.Text.UTF8Encoding(true));

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya yazılırken hata oluştu: " + ex.Message);
                    }
                    notifyIcon1.BalloonTipTitle = "Excel Dosyası Oluşturuldu";
                    notifyIcon1.BalloonTipText = "Dışarıya aktarmka istediğiniz liste .csv uzantısı ile başarıyla aktarılmıştır.";
                    notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                    notifyIcon1.ShowBalloonTip(30000);
                    notifyIcon1.Visible = false;
                    notifyIcon1.Dispose();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                ana_sayfa_program.instance?.LogYaz("EXCEL AKTARIM", "Not listesi Excel dosyasına aktarıldı: " + sfd.FileName);
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void txt_devam_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Eğer basılan tuş RAKAM DEĞİLSE VE SİLME TUŞU DEĞİLSE
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Yazılmasına engel ol
            }
        }

        private void txt_devam_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_devam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_notlar_kaydet.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            odev_gonder og = new odev_gonder();
            og.Show();
        }

        private void ana_sayfa_ogretmen_KeyDown(object sender, KeyEventArgs e)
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
    public class Ogrenci
    {
        public string ogr_no {  get; set; }
        public string ogr_ad_soyad {  get; set; }
       public double nesne_1 {  get; set; }
        public double nesne_2 { get; set; }
        public double nesne_söz {  get; set; }
        public double nesne_söz_2 { get; set; }
        public double nesne_per {  get; set; }
        public double ogr_proje {  get; set; }

        public double ogr_ort => (nesne_1 + nesne_2 + nesne_söz + nesne_söz_2 + nesne_per) / 5;
        public string ogr_durum => ogr_ort >= 70 ? "Geçti" : "Kaldı";
    }
}
