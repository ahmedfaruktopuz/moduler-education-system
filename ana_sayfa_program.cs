using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MODES
{
   

    public partial class ana_sayfa_program : Form        
    {
        private bool logPaneliAcik = false;
        private System.Windows.Forms.Timer logAnimTimer = new System.Windows.Forms.Timer();
        private int logHedef = 993;
        private int logBaslangic = 1630;
        public static void RiskliOgrenciSayisiniGuncelle(string riskliSayaci)
        {
            // Açık olan ana formu buluyoruz
            ana_sayfa_program frm = (ana_sayfa_program)Application.OpenForms["ana_sayfa_program"];

            if (frm != null)
            {
                // labelRisk: Senin risk sayısını gösteren label ismin neyse onu yaz
                frm.lbl_RiskSayisi.Text = riskliSayaci.ToString();
            }
        }


        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidthEllipse, int nHeightEllipse);
        
        // PANEL YUMUŞATMA METODU
        private void PanelKosesiYumusat(Panel pnl, int radius)
        {
            pnl.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, pnl.Width, pnl.Height, radius, radius));
        }

     

        

        public static ana_sayfa_program instance;
        public void HepsiniHesapla()
        {
            int toplamOgrenci = 0;
            double toplamNot = 0;
            int takdir = 0, tesekkur = 0, basarili = 0;
            var liste = new List<dynamic>();

            try
            {
                // --- VERİ KAYNAĞINI BELİRLEME (TABLO MU TXT Mİ?) ---

                // Eğer Öğretmen formu açıksa ve merkeze tabloyu verdiyse tabloyu kullan
                if (VeriMerkezi.OgrenciTablosu != null)
                {
                    foreach (DataGridViewRow satir in VeriMerkezi.OgrenciTablosu.Rows)
                    {
                        if (satir.IsNewRow || satir.Cells[1].Value == null || satir.Cells[8].Value == null) continue;

                        string ad = satir.Cells[1].Value.ToString();
                        double ort = Convert.ToDouble(satir.Cells[8].Value);

                        toplamOgrenci++;
                        toplamNot += ort;
                        if (ort >= 85) takdir++; else if (ort >= 75) tesekkur++;
                        if (ort >= 70) basarili++; // Başarı kriterin kaçsa ona göre güncelle

                        liste.Add(new { Isim = ad, Not = ort });
                    }
                }
                // Eğer tablo henüz null ise (ilk açılış), dosyadan (txt) oku
                else
                {
                    string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                    using (MySqlConnection conn = new MySqlConnection(baglanti))
                    {
                        string sorgu = "SELECT ad_soyad, ortalama FROM ogrenci_notlari";
                        MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["ortalama"] == DBNull.Value) continue;
                            string ad = row["ad_soyad"].ToString();
                            double ort = 0;
                            double.TryParse(row["ortalama"].ToString(), out ort);
                            toplamOgrenci++;
                            toplamNot += ort;
                            if (ort >= 85) takdir++; else if (ort >= 75) tesekkur++;
                            if (ort >= 70) basarili++;
                            liste.Add(new { Isim = ad, Not = ort });
                        }
                    }
                }

                // --- HESAPLANAN VERİLERİ EKRANA YAZDIRMA ---

                // 1. Temel Bilgiler
                lbl_mevcut.Text = toplamOgrenci.ToString();
                lbl_sinif_ort_sayi.Text = toplamOgrenci > 0 ? (toplamNot / toplamOgrenci).ToString("0.00") : "0.00";
                lbl_basari_orani_sayi.Text = toplamOgrenci > 0 ? "%" + ((basarili * 100) / toplamOgrenci) : "%0";
                lbl_takdir_belgesi_sayi.Text = takdir.ToString();       
                lbl_tesekkur_belgesi_sayi.Text = tesekkur.ToString();

                // 2. Liderlik Tablosu (Sıralama)
                var sirali = liste.OrderByDescending(x => x.Not).ToList();

                // Podyum (İlk 3)
                lbl_birinci_isim.Text = sirali.Count > 0 ? $"{sirali[0].Isim} ({sirali[0].Not:0.00})" : "-";
                lbl_ikinci_isim.Text = sirali.Count > 1 ? $"{sirali[1].Isim} ({sirali[1].Not:0.00})" : "-";
                lbl_ucuncu_isim.Text = sirali.Count > 2 ? $"{sirali[2].Isim} ({sirali[2].Not:0.00})" : "-";

                // 3. ListBox (4. ve sonrası)
                listBox1.Items.Clear();
                for (int i = 3; i < sirali.Count; i++)
                {
                    listBox1.Items.Add((i + 1) + ". " + sirali[i].Isim + " (" + sirali[i].Not.ToString("0.00") + ")");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hesaplama Hatası: " + ex.Message);
            }
        
        }
              
        public void MevcutSayisiniGuncelle(int sayi)
        {
            // Senin belirttiğin Label ismi: lbl_mevcut_sayi
            lbl_mevcut.Text = sayi.ToString();
        }

        public void VerileriSenkronizeEt(DataGridView kaynakTablo)
        {
            try
            {
                // 1. ADIM: Data temizliği
                listBox1.Items.Clear();
                lbl_birinci_isim.Text = "-";
                lbl_ikinci_isim.Text = "-";
                lbl_ucuncu_isim.Text = "-";

                // 2. ADIM: Güvenli Veri Okuma
                var ogrenciler = new List<dynamic>();
                foreach (DataGridViewRow satir in kaynakTablo.Rows)
                {
                    // KRİTİK: Boş satırı asla okuma!
                    if (satir.IsNewRow) continue;

                    // Hücre boş mu kontrol et (8: Ortalama sütunu)
                    if (satir.Cells[1].Value != null && satir.Cells[8].Value != null)
                    {
                        string ad = satir.Cells[1].Value.ToString();
                        double ort = Convert.ToDouble(satir.Cells[8].Value);
                        ogrenciler.Add(new { Ad = ad, Ortalama = ort });
                    }
                }

                // 3. ADIM: Sıralama ve Yazdırma
                var sirali = ogrenciler.OrderByDescending(x => x.Ortalama).ToList();

                if (sirali.Count >= 1) lbl_birinci_isim.Text = sirali[0].Ad;
                if (sirali.Count >= 2) lbl_ikinci_isim.Text = sirali[1].Ad;
                if (sirali.Count >= 3) lbl_ucuncu_isim.Text = sirali[2].Ad;

                for (int i = 3; i < sirali.Count; i++)
                {
                    listBox1.Items.Add((i + 1) + ". " + sirali[i].Ad + " (" + sirali[i].Ortalama + ")");
                }
            }
            catch (Exception ex)
            {
                // EĞER KOD BURAYA DÜŞERSE SORUNU BULDUN DEMEKTİR!
                MessageBox.Show("GÜNCELLEME HATASI: " + ex.Message);
            }
        }
        public class OgrenciSkor { public string AdSoyad { get; set; } public double Ortalama { get; set; } }
        
        public ana_sayfa_program()
        {
            InitializeComponent();
            instance = this;
            VeriMerkezi.DashboardFormu = this;
        }
        

        private void ana_sayfa_program_Load(object sender, EventArgs e)
        {
            

            PanelKosesiYumusat(panel2, 40);
            PanelKosesiYumusat(panel3, 40);
            PanelKosesiYumusat(panel4, 40);
            PanelKosesiYumusat(panel8, 40);
            PanelKosesiYumusat(panel5, 40);
            PanelKosesiYumusat(panel6, 40);
            PanelKosesiYumusat(panel7, 40);
            PanelKosesiYumusat(pnl_log, 40);
            PanelKosesiYumusat(pnl_RiskKarti, 40);
            Efektler.PanelBuyutmeEfekti(panel2, 12, 10);
            Efektler.PanelBuyutmeEfekti(panel3, 12, 15);
            Efektler.PanelBuyutmeEfekti(panel4, 12, 10);
            Efektler.PanelBuyutmeEfekti(panel8, 12, 10);
            Efektler.PanelBuyutmeEfekti(pnl_RiskKarti, 12, 10);
            // Örnek: ogrenciKartPaneli'ni 15 piksel büyütsün, hızı 10ms olsun.
            Efektler.PanelGelismişZoomEfekti(panel5, 8, 10);
            Efektler.PanelGelismişZoomEfekti(panel6, 8, 10);
            Efektler.PanelGelismişZoomEfekti(panel7, 8, 10);
            VerileriOtomatikCek();
            HepsiniHesapla();
            string dosyaYolu = Application.StartupPath + "\\notlar.txt";
            if (System.IO.File.Exists(dosyaYolu))
            {
                string icerik = System.IO.File.ReadAllText(dosyaYolu);

                // Eğer dosya varsa ama içi boşsa veya sadece boşluk varsa - koy
                if (string.IsNullOrWhiteSpace(icerik))
                {
                    richTextBox1.Text = "- ";
                }
                else
                {
                    richTextBox1.Text = icerik;
                }
            }
            else
            {
                // Dosya hiç yoksa başlangıç için - koy
                richTextBox1.Text = "- ";
            }
            label2.Text = DateTime.Now.ToString("dd.MM.yyyy - HH.mm");

            // İmleci en sona götür ki kullanıcı hemen yazmaya başlasın
            richTextBox1.SelectionStart = richTextBox1.Text.Length;
            VeriMerkezi.IslemKaydet("Sistem Başlatıldı");

            // 1. Önce verilerin olduğu ana formu bulmaya çalışıyoruz
            var veriFormu = Application.OpenForms["ana_sayfa_ogretmen"] as ana_sayfa_ogretmen;

            lbl_RiskSayisi.Text = VeriAktarici.RiskliOgrenciSayisi.ToString();
            // Log paneli başlangıç konumu
            pnl_log.Left = logBaslangic;

            // Animasyon timer ayarı
            logAnimTimer.Interval = 8;
            logAnimTimer.Tick += LogAnimTimer_Tick;

            // Logları yükle
            LoglariYukle();

        }
        private void LogAnimTimer_Tick(object sender, EventArgs e)
        {
            if (logPaneliAcik)
            {
                // Açılış: sağdan sola kayma
                if (pnl_log.Left > logHedef)
                {
                    int adim = Math.Max(1, (pnl_log.Left - logHedef) / 6);
                    pnl_log.Left -= adim;
                    if (pnl_log.Left <= logHedef)
                    {
                        pnl_log.Left = logHedef;
                        logAnimTimer.Stop();
                    }
                }
            }
            else
            {
                // Kapanış: sola sağa kayma
                if (pnl_log.Left < logBaslangic)
                {
                    int adim = Math.Max(1, (logBaslangic - pnl_log.Left) / 6);
                    pnl_log.Left += adim;
                    if (pnl_log.Left >= logBaslangic)
                    {
                        pnl_log.Left = logBaslangic;
                        logAnimTimer.Stop();
                        pnl_log.Visible = false;
                    }
                }
            }
        }

        public void LogYaz(string islemTipi, string detay)
        {
            // 1. MySQL'e kaydet
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    string sorgu = "INSERT INTO sistem_loglari (islem_tipi, detay) VALUES (@tip, @detay)";
                    MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@tip", islemTipi);
                    cmd.Parameters.AddWithValue("@detay", detay);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }

            // 2. RichTextBox'a renkli yaz
            if (rtb_log != null && !rtb_log.IsDisposed)
                RtbLogSatirEkle(islemTipi, detay, DateTime.Now);
        }

        private void RtbLogSatirEkle(string islemTipi, string detay, DateTime zaman)
        {
            // Zaman damgası — gri
            rtb_log.SelectionStart = rtb_log.TextLength;
            rtb_log.SelectionColor = Color.FromArgb(150, 150, 150);
            rtb_log.AppendText($"[{zaman:dd.MM.yyyy HH:mm:ss}] ");

            // İşlem tipi rengi
            Color tipRenk;
            switch (islemTipi.ToUpper())
            {
                case "ÖĞRENCİ KAYIT": tipRenk = Color.FromArgb(80, 200, 120); break; // Yeşil
                case "ÖĞRENCİ SİLME": tipRenk = Color.FromArgb(220, 80, 80); break; // Kırmızı
                case "NOT GÜNCELLEME": tipRenk = Color.FromArgb(100, 180, 255); break; // Mavi
                case "MAİL GÖNDERİM": tipRenk = Color.FromArgb(255, 200, 50); break; // Sarı
                case "EXCEL AKTARIM": tipRenk = Color.FromArgb(180, 130, 255); break; // Mor
                case "SİSTEM": tipRenk = Color.FromArgb(255, 140, 0); break; // Turuncu
                default: tipRenk = Color.FromArgb(200, 200, 200); break; // Beyaz-gri
            }

            rtb_log.SelectionColor = tipRenk;
            rtb_log.AppendText($"[{islemTipi.ToUpper()}] ");

            // Detay — açık beyaz
            rtb_log.SelectionColor = Color.WhiteSmoke;
            rtb_log.AppendText(detay + "\n");

            // En alta kaydır
            rtb_log.SelectionStart = rtb_log.TextLength;
            rtb_log.ScrollToCaret();
        }

        private void LoglariYukle()
        {
            rtb_log.Clear();
            rtb_log.BackColor = Color.FromArgb(18, 18, 18);

            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    string sorgu = "SELECT tarih, islem_tipi, detay FROM sistem_loglari ORDER BY tarih ASC";
                    MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime zaman = Convert.ToDateTime(row["tarih"]);
                        string tip = row["islem_tipi"].ToString();
                        string detay = row["detay"].ToString();
                        RtbLogSatirEkle(tip, detay, zaman);
                    }
                }
            }
            catch { }
        }
        public void VerileriOtomatikCek()
        {
            // Verilerin olduğu öğretmen formunu bul
            ana_sayfa_ogretmen frmOgretmen = (ana_sayfa_ogretmen)Application.OpenForms["ana_sayfa_ogretmen"];

            if (frmOgretmen != null && frmOgretmen.dataGridView1 != null)
            {
                // Kendi metodunu çağır ve öğretmen formundaki tabloyu gönder
                this.VerileriSenkronizeEt(frmOgretmen.dataGridView1);
            }
        }


        private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Enter'ın varsayılan boş satır atmasını engelle
                richTextBox1.AppendText(Environment.NewLine + "- "); // Yeni satıra geç ve - koy
            }
        }
        
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(richTextBox1.Text))
            {
                richTextBox1.Text = "- ";
                richTextBox1.SelectionStart = richTextBox1.Text.Length; // İmleci sona al
            }

            // Kaydetme Kodun (StreamWriter olan güvenli kod kalsın)
            try
            {
                string dosyaYolu = Application.StartupPath + "\\notlar.txt";
                using (System.IO.FileStream fs = new System.IO.FileStream(dosyaYolu, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.ReadWrite))
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(fs))
                    {
                        sw.Write(richTextBox1.Text);
                    }
                }
            }
            catch { /* Hata yönetimi */ }
            VeriMerkezi.IslemKaydet("Notlar otomatik kaydedildi");
        }

        private void ana_sayfa_program_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                HepsiniHesapla();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = DateTime.Now.ToString("dd.MM.yyyy - HH.mm");
        }

        private void panel2_MouseEnter(object sender, EventArgs e)
        {
          
        }

        private void panel2_MouseLeave(object sender, EventArgs e)
        {
          
        }

        private void label3_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {

        }

        private void lbl_mevcut_MouseEnter(object sender, EventArgs e)
        {

        }

        private void lbl_mevcut_MouseLeave(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ana_sayfa_program_Paint(object sender, PaintEventArgs e)
        { 
    
        }

        private void log_panel_Paint(object sender, PaintEventArgs e)
        {
            
        }

        
        
                

        private void ana_sayfa_program_KeyDown(object sender, KeyEventArgs e)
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

        private void btn_log_ac_Click(object sender, EventArgs e)
        {
            logPaneliAcik = true;
            pnl_log.Visible = true;
            pnl_log.BringToFront();
            LoglariYukle(); // Her açılışta güncel logları çek
            logAnimTimer.Start();
        }

        private void btn_log_kapat_Click(object sender, EventArgs e)
        {
            logPaneliAcik = false;
            logAnimTimer.Start();
        }

        private void btn_log_temizle_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Tüm log geçmişi kalıcı olarak silinecektir. Onaylıyor musunuz?",
        "Log Temizleme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM sistem_loglari", conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                rtb_log.Clear();
                LogYaz("SİSTEM", "Log geçmişi temizlendi.");
            }
        }
    }
}
