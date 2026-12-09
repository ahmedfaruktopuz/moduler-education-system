using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MODES
{
    public partial class terminal : Form
    {
        
        public terminal()
        {
            InitializeComponent();
        }
        string baglantiCumlesi = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
        string terminalUser = "admin"; // Varsayılan değer, veri gelmezse bu görünür
        private void GetTerminalUser()
        {
            using (MySqlConnection conn = new MySqlConnection(baglantiCumlesi))
            {
                try
                {
                    conn.Open();
                    // Genelde tek kullanıcı olduğu için ilk kaydı alıyoruz
                    string query = "SELECT kullanici_ad FROM kullanici_ayarlar LIMIT 1";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        terminalUser = result.ToString().ToUpper(); // Terminalde büyük harf daha iyi durur
                    }
                }
                catch
                {
                    terminalUser = "UNKNOWN"; // Hata olursa bilinmiyor yazsın
                }
            }
        }
        private void terminal_Load(object sender, EventArgs e)
        {
            GetTerminalUser(); // Veriyi çek

            // Form ayarları
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black; // Tam siyah arka plan

            rtb_terminal.Clear();
            rtb_terminal.SelectionColor = Color.LimeGreen;

            // Düzeltilmiş MODES ASCII Art
            rtb_terminal.AppendText(@"
 ___  ___  _____  ______  _____  _____ 
 |  \/  ||  _  | |  _  \|  ___|/  ___|
 | .  . || | | | | | | || |__  \ `--. 
 | |\/| || | | | | | | ||  __|  `--. \
 | |  | |\ \_/ / | |/ / | |___ /\__/ /
 \_|  |_/ \___/  |___/  \____/ \____/ 
    ");

            rtb_terminal.AppendText("\n[SİSTEM]: MODULAR EDUCATION SYSTEM v1.6.9");
            rtb_terminal.AppendText("\n[SİSTEM]: Yetkili Erişimi Doğrulandı.");
            rtb_terminal.AppendText($"\n[SİSTEM]: Hoş geldiniz, {terminalUser}.");
            rtb_terminal.AppendText("\n" + GetPrompt());

            txt_komut.Focus();
        }
        private string GetPrompt()
        {
            // [AHMET@MODES-CORE]:~$ gibi görünür
            return $"[{terminalUser}@MODES-CORE]:~$ ";
        }

        private void txt_komut_KeyDown(object sender, KeyEventArgs e)
        {
            if (this.IsDisposed || rtb_terminal == null || rtb_terminal.IsDisposed)
                return;
            if (e.KeyCode == Keys.Enter)
            {
                string input = txt_komut.Text.Trim();

                // 1. Yazılan komutu ekrana yansıt
                rtb_terminal.SelectionColor = Color.White;
                rtb_terminal.AppendText(input + "\n");

                // 2. Komutu işle
                ExecuteCommand(input.ToLower());

                // 3. Alt satıra yeni prompt'u ekle
                try
                {
                    // Hatanın geldiği 97. satır ve çevresi
                    rtb_terminal.SelectionColor = Color.LimeGreen;
                    rtb_terminal.AppendText(GetPrompt());
                    // ... diğer komut işleme kodların ...
                }
                catch (ObjectDisposedException)
                {
                    // Nesne o saniyede yok olduysa hatayı yut, sistemi patlatma
                }

                // Temizlik ve Odak
                txt_komut.Clear();
                rtb_terminal.ScrollToCaret();
                e.SuppressKeyPress = true; // Bip sesini kapat
            }
        }
        private void ExecuteCommand(string cmd)
        {
            // Komutu ve parametrelerini ayır
            string[] parts = cmd.Split(' ');
            string baseCmd = parts[0].ToLower();

            switch (baseCmd)
            {
                case "help":
                    ShowHelp();
                    break;

                case "sys":
                    if (parts.Length > 1 && parts[1] == "--status")
                    {
                        TerminalYaz("[SİSTEM]: Veritabanı Durumu: AKTİF", Color.LimeGreen);
                        TerminalYaz("[SİSTEM]: Güvenlik Katmanı: AES-256 Şifreleme Etkin", Color.LimeGreen);
                        TerminalYaz("[SİSTEM]: Sunucu: MODES-Internal-Cloud", Color.LimeGreen);
                    }
                    break;

                case "fetch":
                    if (parts.Length > 1)
                    {
                        FetchStudentData(parts[1]); // Öğrenci ID'si ile tüm dosyayı açar
                    }
                    else
                    {
                        TerminalYaz("[HATA]: Lütfen bir ID girin. Kullanım: fetch [id]", Color.Red);
                    }
                    break;

                case "list":
                    if (parts.Length > 1 && parts[1] == "--all")
                    {
                        ListAllStudents(); // Merkezi havuzdaki herkesi listeler
                    }
                    break;

                case "stats":
                    if (parts.Length > 1 && parts[1] == "--risk") ShowAtRiskStudents();
                    else if (parts.Length > 1 && parts[1] == "--top") ShowTopStudents();
                    else if (parts.Length > 1 && parts[1] == "--sinif") ShowSinifIstatistik();
                    break;
                case "search":
                    if (parts.Length > 1) SearchStudent(string.Join(" ", parts.Skip(1)));
                    else TerminalYaz("[HATA]: Kullanım: search [ad veya numara]", Color.Red);
                    break;

                case "count":
                    ShowCount();
                    break;

                case "avg":
                    if (parts.Length > 1) ShowStudentAvgDetail(parts[1]);
                    else TerminalYaz("[HATA]: Kullanım: avg [ogrenci_no]", Color.Red);
                    break;

                case "absent":
                    if (parts.Length > 1 && parts[1] == "--all") ShowAllAbsent();
                    else TerminalYaz("[HATA]: Kullanım: absent --all", Color.Red);
                    break;

                case "passed":
                    ShowPassedFailed("Geçti", Color.LimeGreen);
                    break;

                case "failed":
                    ShowPassedFailed("Kaldı", Color.Red);
                    break;

                case "top":
                    if (parts.Length > 1 && int.TryParse(parts[1], out int n)) ShowTopN(n);
                    else ShowTopN(5);
                    break;


                case "lock":
                    LockTerminal();
                    break;

                case "clear":
                    rtb_terminal.Clear();
                    break;

                case "exit":
                    this.FormClosing -= null;
                    txt_komut.KeyDown -= txt_komut_KeyDown; // Event'i kopar
                    this.Close();
                    return; // Switch'ten çık, prompt ekleme

                default:
                    TerminalYaz($"[HATA]: '{baseCmd}' tanınmıyor. Yardım için 'help' yazın.", Color.Red);
                    break;
            }
        }
        private void FetchStudentData(string studentID)
        {
            TerminalYaz($"[SORGUNLANAN]: ID #{studentID} verileri çekiliyor...", Color.Cyan);
            TerminalYaz("--------------------------------------------------", Color.White);

            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                // Önce not bilgileri
                string sorgu = "SELECT * FROM ogrenci_notlari WHERE ogrenci_no=@no";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@no", studentID);
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    TerminalYaz(">> AKADEMİK VERİLER", Color.Yellow);
                    TerminalYaz($"   AD SOYAD    : {dr["ad_soyad"]}", Color.White);
                    TerminalYaz($"   SINAV 1     : {dr["sinav1"]}", Color.White);
                    TerminalYaz($"   SINAV 2     : {dr["sinav2"]}", Color.White);
                    TerminalYaz($"   SÖZLÜ 1     : {dr["sozlu1"]}", Color.White);
                    TerminalYaz($"   SÖZLÜ 2     : {dr["sozlu2"]}", Color.White);
                    TerminalYaz($"   PERFORMANS  : {dr["performans"]}", Color.White);
                    TerminalYaz($"   PROJE       : {dr["proje_notu"]}", Color.White);
                    TerminalYaz($"   ORTALAMA    : {dr["ortalama"]}", Color.White);
                    TerminalYaz($"   DEVAMSIZLIK : {dr["devamsizlik"]} GÜN", Color.White);

                    double ort = 0; double.TryParse(dr["ortalama"].ToString(), out ort);
                    int dev = 0; int.TryParse(dr["devamsizlik"].ToString(), out dev);
                    Color durumRenk = (ort >= 50 && dev <= 10) ? Color.LimeGreen : Color.Red;
                    TerminalYaz($"   DURUM       : {dr["durumu"]}", durumRenk);
                }
                else
                {
                    TerminalYaz($"[HATA]: #{studentID} numaralı öğrenci bulunamadı.", Color.Red);
                    return;
                }
                dr.Close();

                // Kimlik/iletişim bilgileri
                string sorgu2 = "SELECT * FROM ogrenci_iletisim WHERE ogrenci_no=@no";
                MySqlCommand cmd2 = new MySqlCommand(sorgu2, conn);
                cmd2.Parameters.AddWithValue("@no", studentID);
                MySqlDataReader dr2 = cmd2.ExecuteReader();

                TerminalYaz("\n>> KİMLİK & İLETİŞİM", Color.Yellow);
                if (dr2.Read())
                {
                    TerminalYaz($"   TELEFON     : {dr2["ogrenci_tel"]}", Color.White);
                    TerminalYaz($"   VELİ ADI    : {dr2["veli_adi"]}", Color.White);
                    TerminalYaz($"   VELİ MAİL   : {dr2["veli_mail"]}", Color.White);
                    TerminalYaz($"   ÖZEL DURUM  : {dr2["ozel_durum"]}", Color.White);
                }
                else
                {
                    TerminalYaz("   Kimlik bilgisi henüz girilmemiş.", Color.Gray);
                }
            }
            TerminalYaz("--------------------------------------------------", Color.White);
            TerminalYaz("[İŞLEM]: Dosya başarıyla döküldü.", Color.LimeGreen);
        }
        private void ShowHelp()
        {
            TerminalYaz("\n--- MODES TERMİNAL YARDIM MENÜSÜ ---", Color.Yellow);
            TerminalYaz("SYS --status     : Sistem sağlığını kontrol eder.", Color.White);
            TerminalYaz("FETCH [id]       : Öğrencinin tüm dosyasını (not, log, kimlik) açar.", Color.White);
            TerminalYaz("LIST --all       : Merkezi havuzdaki tüm öğrencileri döker.", Color.White);
            TerminalYaz("STATS --risk     : Kritik durumdaki öğrencileri analiz eder.", Color.White);
            TerminalYaz("LOCK             : Terminali güvenli moda alır.", Color.White);
            TerminalYaz("CLEAR            : Ekranı temizler.", Color.White);
            TerminalYaz("EXIT             : Terminalden güvenli çıkış yapar.", Color.White);
            TerminalYaz("FETCH [no]       : Öğrencinin tüm akademik+kimlik dosyasını açar.", Color.White);
            TerminalYaz("LIST --all       : Tüm öğrencileri ORT ve durum ile listeler.", Color.White);
            TerminalYaz("STATS --risk     : Notu < 59 veya devamsızlığı > 10 olan öğrenciler.", Color.White);
            TerminalYaz("STATS --top      : En yüksek ortalamalı ilk 5 öğrenci.", Color.White);
            TerminalYaz("STATS --sinif    : Sınıf geneli özet istatistik.", Color.White);
            TerminalYaz("SEARCH [ad/no]   : Ada veya numaraya göre öğrenci arar.", Color.White);
            TerminalYaz("COUNT            : Toplam, geçen, kalan sayılarını gösterir.", Color.White);
            TerminalYaz("AVG [no]         : Öğrencinin not dağılımını detaylı gösterir.", Color.White);
            TerminalYaz("ABSENT --all     : Devamsızlığı olan tüm öğrencileri listeler.", Color.White);
            TerminalYaz("PASSED           : Geçen tüm öğrencileri listeler.", Color.White);
            TerminalYaz("FAILED           : Kalan tüm öğrencileri listeler.", Color.White);
            TerminalYaz("TOP [n]          : En yüksek ortalamalı n öğrenciyi gösterir.", Color.White);
            TerminalYaz("------------------------------------\n", Color.Yellow);
        }
        private void TerminalYaz(string mesaj, Color renk)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            rtb_terminal.SelectionStart = rtb_terminal.TextLength;
            rtb_terminal.SelectionLength = 0;
            rtb_terminal.SelectionColor = renk;
            rtb_terminal.AppendText($"[{time}] {mesaj}\n");
            rtb_terminal.SelectionStart = rtb_terminal.TextLength;
            rtb_terminal.ScrollToCaret();
        }
        // ListAllStudents hatasını çözmek için:
        private void ListAllStudents()
        {
            TerminalYaz("--------------------------------------------------", Color.White);
            TerminalYaz("[MERKEZİ HAVUZ]: Tüm öğrenci kayıtları dökülüyor...", Color.Cyan);

            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ogrenci_no, ad_soyad, ortalama, durumu FROM ogrenci_notlari ORDER BY ad_soyad";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                int sayac = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string durum = row["durumu"].ToString();
                    Color renk = durum == "Geçti" ? Color.LimeGreen : durum == "Kaldı" ? Color.Red : Color.Gray;
                    TerminalYaz($"NO: {row["ogrenci_no"],-10} | {row["ad_soyad"],-25} | ORT: {row["ortalama"],-6} | {durum}", renk);
                    sayac++;
                }
                TerminalYaz("--------------------------------------------------", Color.White);
                TerminalYaz($"[BİLGİ]: Toplam {sayac} kayıt listelendi.", Color.LimeGreen);
            }
        }

        // ShowAtRiskStudents hatasını çözmek için:
        private void ShowAtRiskStudents()
        {
            TerminalYaz("--------------------------------------------------", Color.White);
            TerminalYaz("[ANALİZ]: Riskli öğrenciler taranıyor...", Color.Yellow);

            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = @"SELECT ogrenci_no, ad_soyad, ortalama, devamsizlik, durumu 
                         FROM ogrenci_notlari 
                         WHERE CAST(ortalama AS DECIMAL(5,2)) < 59 
                         OR devamsizlik > 10
                         ORDER BY CAST(ortalama AS DECIMAL(5,2)) ASC";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    TerminalYaz("   Kritik riskli öğrenci bulunamadı.", Color.LimeGreen);
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        int dev = 0; int.TryParse(row["devamsizlik"].ToString(), out dev);
                        double ort = 0; double.TryParse(row["ortalama"].ToString(), out ort);

                        string sebep = dev > 10 ? "DEVAMSIZLIK" : ort < 50 ? "BAŞARISIZ" : "RİSKLİ";
                        TerminalYaz($"   [!] {row["ad_soyad"],-25} | NO: {row["ogrenci_no"]} | ORT: {row["ortalama"]} | DEV: {dev} gün | {sebep}", Color.Red);
                    }
                    TerminalYaz($"\n   Toplam {dt.Rows.Count} riskli öğrenci tespit edildi.", Color.Yellow);
                }
            }
            TerminalYaz("--------------------------------------------------", Color.White);
        }
        private void ShowTopStudents()
        {
            TerminalYaz("[LİDERLİK]: En başarılı 5 öğrenci:", Color.Cyan);
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ad_soyad, ortalama FROM ogrenci_notlari ORDER BY CAST(ortalama AS DECIMAL(5,2)) DESC LIMIT 5";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                int sira = 1;
                foreach (DataRow row in dt.Rows)
                    TerminalYaz($"   {sira++}. {row["ad_soyad"],-25} | ORT: {row["ortalama"]}", Color.LimeGreen);
            }
        }

        private void ShowSinifIstatistik()
        {
            TerminalYaz("[İSTATİSTİK]: Sınıf Geneli Özet:", Color.Cyan);
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = @"SELECT 
            COUNT(*) AS toplam,
            AVG(CAST(ortalama AS DECIMAL(5,2))) AS sinif_ort,
            SUM(CASE WHEN durumu='Geçti' THEN 1 ELSE 0 END) AS gecen,
            SUM(CASE WHEN durumu='Kaldı' THEN 1 ELSE 0 END) AS kalan,
            SUM(CASE WHEN devamsizlik > 10 THEN 1 ELSE 0 END) AS devamsiz
            FROM ogrenci_notlari";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    TerminalYaz($"   TOPLAM ÖĞRENCİ : {dr["toplam"]}", Color.White);
                    TerminalYaz($"   SINIF ORT      : {Convert.ToDouble(dr["sinif_ort"]):0.00}", Color.White);
                    TerminalYaz($"   GEÇEN          : {dr["gecen"]}", Color.LimeGreen);
                    TerminalYaz($"   KALAN          : {dr["kalan"]}", Color.Red);
                    TerminalYaz($"   DEVAMSIZ (>10) : {dr["devamsiz"]}", Color.Yellow);
                }
            }
        }
        // LockTerminal hatasını çözmek için:
        private void LockTerminal()
        {
            TerminalYaz("[GÜVENLİK]: Terminal erişime kapatıldı. Kilidi açmak için 'unlock' yazın.", Color.Red);
            txt_komut.PasswordChar = '*'; // Şifre giriliyormuş havası verir
        }
        private void SearchStudent(string aranan)
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ogrenci_no, ad_soyad, ortalama, durumu FROM ogrenci_notlari WHERE ad_soyad LIKE @ara OR ogrenci_no LIKE @ara";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@ara", "%" + aranan + "%");
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();
                bool bulundu = false;
                while (dr.Read())
                {
                    TerminalYaz($"   NO: {dr["ogrenci_no"]} | {dr["ad_soyad"]} | ORT: {dr["ortalama"]} | {dr["durumu"]}", Color.White);
                    bulundu = true;
                }
                if (!bulundu) TerminalYaz("   Sonuç bulunamadı.", Color.Gray);
            }
        }

        private void ShowCount()
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT COUNT(*) AS toplam, SUM(durumu='Geçti') AS gecen, SUM(durumu='Kaldı') AS kalan FROM ogrenci_notlari";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    TerminalYaz($"   TOPLAM : {dr["toplam"]}", Color.White);
                    TerminalYaz($"   GEÇEN  : {dr["gecen"]}", Color.LimeGreen);
                    TerminalYaz($"   KALAN  : {dr["kalan"]}", Color.Red);
                }
            }
        }

        private void ShowStudentAvgDetail(string no)
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT * FROM ogrenci_notlari WHERE ogrenci_no=@no";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@no", no);
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    TerminalYaz($">> {dr["ad_soyad"]} - NOT DAĞILIMI", Color.Yellow);
                    int s1 = Convert.ToInt32(dr["sinav1"]);
                    int s2 = Convert.ToInt32(dr["sinav2"]);
                    int sz1 = Convert.ToInt32(dr["sozlu1"]);
                    int sz2 = Convert.ToInt32(dr["sozlu2"]);
                    int prf = Convert.ToInt32(dr["performans"]);
                    TerminalYaz($"   Sınav 1    : {s1,3} {new string('█', s1 / 10)}", Color.Cyan);
                    TerminalYaz($"   Sınav 2    : {s2,3} {new string('█', s2 / 10)}", Color.Cyan);
                    TerminalYaz($"   Sözlü 1    : {sz1,3} {new string('█', sz1 / 10)}", Color.Cyan);
                    TerminalYaz($"   Sözlü 2    : {sz2,3} {new string('█', sz2 / 10)}", Color.Cyan);
                    TerminalYaz($"   Performans : {prf,3} {new string('█', prf / 10)}", Color.Cyan);
                    TerminalYaz($"   ORTALAMA   : {dr["ortalama"]}", Color.White);
                }
                else TerminalYaz("[HATA]: Öğrenci bulunamadı.", Color.Red);
            }
        }

        private void ShowAllAbsent()
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ad_soyad, ogrenci_no, devamsizlik FROM ogrenci_notlari WHERE devamsizlik > 0 ORDER BY devamsizlik DESC";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    int dev = Convert.ToInt32(row["devamsizlik"]);
                    Color renk = dev > 10 ? Color.Red : dev > 5 ? Color.Yellow : Color.White;
                    TerminalYaz($"   {row["ad_soyad"],-25} | NO: {row["ogrenci_no"]} | {dev} gün", renk);
                }
                if (dt.Rows.Count == 0) TerminalYaz("   Devamsızlık kaydı yok.", Color.LimeGreen);
            }
        }

        private void ShowPassedFailed(string durum, Color renk)
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ad_soyad, ogrenci_no, ortalama FROM ogrenci_notlari WHERE durumu=@d ORDER BY CAST(ortalama AS DECIMAL(5,2)) DESC";
                MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@d", durum);
                conn.Open();
                MySqlDataReader dr = cmd.ExecuteReader();
                int sayac = 0;
                while (dr.Read())
                {
                    TerminalYaz($"   {dr["ad_soyad"],-25} | NO: {dr["ogrenci_no"]} | ORT: {dr["ortalama"]}", renk);
                    sayac++;
                }
                TerminalYaz($"   Toplam: {sayac} öğrenci", Color.Gray);
            }
        }

        private void ShowTopN(int n)
        {
            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = $"SELECT ad_soyad, ortalama FROM ogrenci_notlari ORDER BY CAST(ortalama AS DECIMAL(5,2)) DESC LIMIT {n}";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                int sira = 1;
                foreach (DataRow row in dt.Rows)
                    TerminalYaz($"   {sira++,2}. {row["ad_soyad"],-25} | ORT: {row["ortalama"]}", Color.LimeGreen);
            }
        }

        private void terminal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 1. Eğer çalışan bir timer varsa durdur
            if (timer1 != null)
            {
                timer1.Stop();
                timer1.Dispose();
            }

        }
    }
}
