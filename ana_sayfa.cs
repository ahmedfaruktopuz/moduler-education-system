using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using MySql.Data.MySqlClient; 
using System.Diagnostics;     
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MODES
{
    public partial class ana_sayfa : Form
    {
        public Image IkonuBoyala(Image orijinalResim, Color hedefRenk)
        {
            Bitmap bmp = new Bitmap(orijinalResim.Width, orijinalResim.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Renk dönüştürme matrisi
                float r = hedefRenk.R / 255f;
                float g_renk = hedefRenk.G / 255f;
                float b = hedefRenk.B / 255f;

                System.Drawing.Imaging.ColorMatrix matrix = new System.Drawing.Imaging.ColorMatrix(new float[][]
                {
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 1, 0}, // Alpha korunur
                new float[] {r, g_renk, b, 0, 1} // Siyah kısımları bu renge boyar
                });

                using (System.Drawing.Imaging.ImageAttributes attributes = new System.Drawing.Imaging.ImageAttributes())
                {
                    attributes.SetColorMatrix(matrix);
                    g.DrawImage(orijinalResim, new Rectangle(0, 0, bmp.Width, bmp.Height),
                        0, 0, orijinalResim.Width, orijinalResim.Height, GraphicsUnit.Pixel, attributes);
                }
            }
            return bmp;
        }

        Button aktifButon = null;
        System.Windows.Forms.Timer animasyonTimer = new System.Windows.Forms.Timer();

        private void ButonKaydir(Button btn, bool sagaMi)
        {
            int hedefX = sagaMi ? 25 : 10; // Sağa gidince 25px, yerindeyken 10px solda dursun

            Timer t = new Timer();
            t.Interval = 10; // Hız ayarı
            t.Tick += (s, ev) => {
                if (sagaMi && btn.Left < hedefX) btn.Left += 2;
                else if (!sagaMi && btn.Left > hedefX) btn.Left -= 2;
                else { t.Stop(); t.Dispose(); }
            };
            t.Start();
        }

 
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse, // Genişlik (Radius burası)
            int nHeightEllipse // Yükseklik (Radius burası)
        );
        public static ana_sayfa santral;
        public void DashboardAc()
        {
            ana_panel.Controls.Clear();

            // 2. Yeni formu oluştur
            ana_sayfa_program ana = new ana_sayfa_program();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            ana.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            ana.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            ana.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar
            
            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            ana.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(ana);
            

            ana.Show();
            // 5. GÖSTER VE ÖNE ÇIKAR
            ana.Show();                     // Formu görünür yap
            ana.BringToFront();
        }

       
        public ana_sayfa()
        {
            InitializeComponent();
            santral = this;
            this.DoubleBuffered = true;
        }
        public void DashboarduGuncelle()
        {
            // ana_sayfa üzerindeki panelin i   deki formları kontrol et
            foreach (Control item in this.ana_panel.Controls) // 'panel_ana' senin panelinin adı neyse o olmalı
            {
                if (item is ana_sayfa_program dashboard)
                {
                    dashboard.HepsiniHesapla(); // Dashboard'daki ana motoru çalıştır
                    break;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ana_panel.Controls.Clear();
                
            // 2. Yeni formu oluştur
            ana_sayfa_ogretmen frm = new ana_sayfa_ogretmen();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            frm.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            frm.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            frm.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            frm.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(frm);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            frm.Show();                     // Formu görünür yap
            frm.BringToFront();
        }

        private void ana_sayfa_Load(object sender, EventArgs e)
        {
            Color modMavisi = Color.FromArgb(43, 176, 255);
            timer1.Start();
            button1.Image = IkonuBoyala(button1.Image, modMavisi);
            button2.Image = IkonuBoyala(button2.Image, modMavisi);
            button3.Image = IkonuBoyala(button3.Image, modMavisi);
            button4.Image = IkonuBoyala(button4.Image, modMavisi);
            button5.Image = IkonuBoyala(button5.Image, modMavisi);
            button6.Image = IkonuBoyala(button6.Image, modMavisi);
            button7.Image = IkonuBoyala(button7.Image, modMavisi);
            button8.Image = IkonuBoyala(button8.Image, modMavisi);
            button1.ForeColor = modMavisi;
            button2.ForeColor = modMavisi;
            button3.ForeColor = modMavisi;
            button4.ForeColor = modMavisi;
            button5.ForeColor = modMavisi;
            button6.ForeColor = modMavisi;
            button7.ForeColor = modMavisi;
            button8.ForeColor = modMavisi;
            DashboardAc();
            Button[] butonlar = { button1, button2, button3, button7,button4,button5, button6, button8 };

            foreach (Button btn in butonlar)
            {
                // Radius değeri: 30
                btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 30, 30));

                // Daha temiz görünüm için kenarlıkları sıfırlayalım
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ana_panel.Controls.Clear();

            // 2. Yeni formu oluştur
            ana_sayfa_program ana = new ana_sayfa_program();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            ana.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            ana.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            ana.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            ana.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(ana);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            ana.Show();                     // Formu görünür yap
            ana.BringToFront();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
  
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            // Eğer buton "seçili" değilse eski şeffaf haline döner
            if (btn.Tag == null || btn.Tag.ToString() != "Active")
                btn.BackColor = Color.Transparent;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
  
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            // Eğer buton "seçili" değilse eski şeffaf haline döner
            if (btn.Tag == null || btn.Tag.ToString() != "Active")
                btn.BackColor = Color.Transparent;
        }

       
        private void button7_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ayarlar ayr = new ayarlar();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            ayr.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            ayr.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            ayr.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            ayr.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(ayr);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            ayr.Show();                     // Formu görünür yap
            ayr.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show(
        "DİKKAT! Bu işlem TÜM veritabanını (Öğrenciler, Notlar, İletişim ve Hesaplar) temizleyecektir. Geri dönüşü yoktur. Emin misiniz?",
        "SİSTEM SIFIRLAMA PROTOKOLÜ",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    try
                    {
                        conn.Open();
                        // 1. Tüm tabloların içini boşaltıyoruz (TRUNCATE veriyi siler, ID'yi 1'den başlatır)
                        MySqlCommand cmd1 = new MySqlCommand("TRUNCATE TABLE ogrenci_notlari", conn);
                        cmd1.ExecuteNonQuery();

                        MySqlCommand cmd2 = new MySqlCommand("TRUNCATE TABLE ogrenci_iletisim", conn);
                        cmd2.ExecuteNonQuery();

                        MySqlCommand cmd3 = new MySqlCommand("TRUNCATE TABLE kullanici_ayarlar", conn);
                        cmd3.ExecuteNonQuery();

                        // 2. Varsayılan Admin hesabını tekrar oluşturuyoruz
                        MySqlCommand cmd4 = new MySqlCommand(
                            "INSERT INTO kullanici_ayarlar (kullanici_ad, sifre, okul_ad, brans) VALUES ('Admin', '1234', '', '')", conn);
                        cmd4.ExecuteNonQuery();

                        MessageBox.Show("Sistem başarıyla fabrika ayarlarına döndürüldü. Uygulama kapatılıyor.", "Sıfırlama Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Application.Exit();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanı sıfırlanırken hata oluştu: " + ex.Message);
                    }
                }
            }
        }

        private void button6_MouseEnter(object sender, EventArgs e)
        {
     
        }

        private void button7_MouseEnter(object sender, EventArgs e)
        {

        }

        private void button3_MouseEnter(object sender, EventArgs e)
        {
      
        }

        private void ana_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ana_panel.Controls.Clear();
            
            // 2. Yeni formu oluştur
            veli_bil mail = new veli_bil();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            mail.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            mail.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            mail.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            mail.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(mail);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            mail.Show();                     // Formu görünür yap
            mail.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ana_panel.Controls.Clear();

            // 2. Yeni formu oluştur
            hakkında hk = new hakkında();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            hk.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            hk.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            hk.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            hk.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(hk);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            hk.Show();                     // Formu görünür yap
            hk.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ana_panel.Controls.Clear();

            // 2. Yeni formu oluştur
            kımlık_bılgılerı kb = new kımlık_bılgılerı();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            kb.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            kb.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            kb.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            kb.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(kb);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            kb.Show();                     // Formu görünür yap
            kb.BringToFront();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button basilanButon = (Button)sender;
            if (aktifButon == basilanButon) return; // Zaten aktifse tekrar çalışma

            // 1. ESKİ BUTONU SIFIRLA
            if (aktifButon != null)
            {
                aktifButon.BackColor = Color.Transparent;
                ButonKaydir(aktifButon, false);
            }

            // 2. YENİ BUTONU AYARLA
            aktifButon = basilanButon;
            this.ActiveControl = null; // Odaklanmayı kır (Beyaz kalma sorunu çözümü)

            // Yavaş yavaş renk değişimi yerine direkt hedef rengi ver
            aktifButon.BackColor = Color.FromArgb(100, 255, 255, 255);
            ButonKaydir(aktifButon, true);

            Cursor = Cursors.Default;

            ana_panel.Controls.Clear();

            // 2. Yeni formu oluştur
            ogr_analiz analiz = new ogr_analiz();

            // 3. KRİTİK AYARLAR (Sıralama Önemlidir)
            analiz.TopLevel = false;            // Formu bağımsız pencere olmaktan çıkarır
            analiz.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı siler
            analiz.Dock = DockStyle.Fill;       // Formun paneli tamamen kaplamasını sağlar

            // StartPosition'ı kodla sıfırlayalım (Garanti olsun)
            analiz.StartPosition = FormStartPosition.Manual;

            // 4. PANELE EKLEME
            ana_panel.Controls.Add(analiz);    // Formu panelin kontrol listesine dahil et

            // 5. GÖSTER VE ÖNE ÇIKAR
            analiz.Show();                     // Formu görünür yap
            analiz.BringToFront();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 1. Önce RAM'i al (Bu asla hata vermez)
            double ram = (Process.GetCurrentProcess().WorkingSet64 / 1024.0) / 1024.0;

            // 2. Geçici olarak metni güncelle (Yazının değiştiğini kanıtlayalım)
            lbl_saglik.Text = $"RAM: {ram:F1} MB | Bağlanıyor...";

            try
            {
                // MySQL bağlantısını test et
                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    Stopwatch sw = Stopwatch.StartNew();
                    conn.Open(); // Burası uzun sürüyorsa ping yüksek çıkar
                    sw.Stop();

                    lbl_saglik.Text = $"Ping: {sw.ElapsedMilliseconds}ms | RAM: {ram:F1} MB";
                    lbl_saglik.ForeColor = Color.LimeGreen;
                }
            }
            catch
            {
                // Veritabanı yoksa bile RAM'i yaz ki "Hazırlanıyor"da kalmasın
                lbl_saglik.Text = $"DB: Kapalı | RAM: {ram:F1} MB";
                lbl_saglik.ForeColor = Color.Red;
            }
        }

        private void ana_sayfa_KeyDown(object sender, KeyEventArgs e)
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

        private void lbl_saglik_Click(object sender, EventArgs e)
        {

        }
    }           
}
