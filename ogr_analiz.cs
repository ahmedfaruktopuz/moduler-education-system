using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;

namespace MODES
{
    public partial class ogr_analiz : Form
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string lParam);
        public ogr_analiz()
        {
            InitializeComponent();
        }

        private void ogr_analiz_Load(object sender, EventArgs e)
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            SendMessage(txt_ara.Handle, 0x1501, 0, "Öğrenci Adı Ara...");

            // 2. Tabloyu Temizle
            dataGridView1.Rows.Clear();

            string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
            using (MySqlConnection conn = new MySqlConnection(baglanti))
            {
                string sorgu = "SELECT ogrenci_no, ad_soyad FROM ogrenci_notlari";
                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                    dataGridView1.Rows.Add(row["ogrenci_no"].ToString(), row["ad_soyad"].ToString());
            }
            // İlk seçim hatasını önlemek için seçimi temizle
            dataGridView1.ClearSelection();
        }

        private void txt_ara_TextChanged(object sender, EventArgs e)
        {
            string aranan = txt_ara.Text.ToLower().Trim();

            // KRİTİK NOKTA: Eğer kutu boşsa veya varsayılan yazı varsa filtreleme yapma, HER ŞEYİ GÖSTER
            if (string.IsNullOrEmpty(aranan) || aranan == "Öğrenci Adı Ara..." || aranan == "Öğrenci Adı Ara...")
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklanmadıysa ve bir satır seçiliyse
            if (e.RowIndex >= 0)
            {
                // 1. Adım: Seçili satırdaki öğrenci numarasını al (0. index)
                string seciliNo = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

                string baglanti = "Server=localhost;Database=modes_db;Uid=root;Pwd=admin123;";
                using (MySqlConnection conn = new MySqlConnection(baglanti))
                {
                    string sorgu = "SELECT ad_soyad, ortalama, devamsizlik FROM ogrenci_notlari WHERE ogrenci_no=@no";
                    MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@no", seciliNo);
                    conn.Open();
                    MySqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        lbl_ad.Text = dr["ad_soyad"].ToString();
                        lbl_ort.Text = dr["ortalama"].ToString();
                        lbl_devam.Text = dr["devamsizlik"].ToString() + " Gün";
                    }
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            // 1. Arayüzü Hazırla
            richTextBox1.Text = "📊 Veriler çapraz sorgulanıyor...\n📝 Uzman görüşü oluşturuluyor...";
            richTextBox1.ForeColor = Color.Gray;
            button1.Enabled = false; // Çift tıklamayı engelle

            // 2. Yapay Bekleme (Animasyon Hissi)
            // 1200 milisaniye (1.2 saniye) bekleme süresi
            await Task.Delay(1200);

            // Seçili satırdan verileri çek (Senin sistemine göre indexlerden alıyoruz)
            string ad = lbl_ad.Text;
            double ort = Convert.ToDouble(lbl_ort.Text);
            int devam = Convert.ToInt32(lbl_devam.Text.Replace(" Gün", ""));
            string rapor = "";
            // Not grupları (0-100 arası daha ince dilimler)
            int nGrup;
            if (ort >= 90) nGrup = 6;
            else if (ort >= 80) nGrup = 5;
            else if (ort >= 70) nGrup = 4;
            else if (ort >= 60) nGrup = 3;
            else if (ort >= 50) nGrup = 2;
            else if (ort >= 40) nGrup = 1;
            else nGrup = 0;

            // Devamsızlık grupları
            int dGrup;
            if (devam == 0) dGrup = 0;
            else if (devam <= 3) dGrup = 1;
            else if (devam <= 6) dGrup = 2;
            else if (devam <= 10) dGrup = 3;
            else if (devam <= 14) dGrup = 4;
            else dGrup = 5;

            // Trend tespiti
            string trend = "";
            if (ort >= 85 && devam <= 3) trend = "ZİRVE";
            else if (ort >= 70 && devam <= 6) trend = "İSTİKRARLI";
            else if (ort >= 50 && devam <= 10) trend = "GELİŞMEYE AÇIK";
            else if (ort >= 50 && devam > 10) trend = "DEVAMSIZLIK RİSKİ";
            else if (ort < 50 && devam <= 6) trend = "AKADEMİK RİSK";
            else trend = "KRİTİK";

            // 42 senaryo matrisi
            string[,] matris = new string[7, 6];

            matris[6, 0] = $"{ad}, {ort:0.00} ortalama ile sınıfın tartışmasız en parlak öğrencisi konumundadır. Hiç devamsızlık yapmamış olması, bu başarının tesadüf değil, kararlı bir çalışma disiplinin ürünü olduğunu kanıtlamaktadır. Mevcut performans, ulusal sınavlarda üst sıralarda yer alma potansiyeline işaret etmektedir.";
            matris[6, 1] = $"{ad}, {ort:0.00} ortalama ile üstün bir akademik seviyededir. {devam} günlük devamsızlık henüz tehlike sınırında değil; ancak bu düzeyde bir öğrenci için her kaçırılan ders, fark yaratabilecek detayların gözden kaçması anlamına gelir. Süreklilik mükemmeliyeti pekiştirir.";
            matris[6, 2] = $"{ad} akademik olarak {ort:0.00} ile çok güçlü bir konumdadır. Bununla birlikte {devam} günlük devamsızlık, öğrencinin bazı kritik konuları kendi kendine telafi etmek zorunda kaldığını düşündürmektedir. Öz çalışma kapasitesi yüksek olsa da sınıf ortamının sağladığı etkileşim göz ardı edilmemelidir.";
            matris[6, 3] = $"{ad}, etkileyici {ort:0.00} ortalamasına rağmen {devam} gün devamsızlık yapmıştır. Bu durum bir çelişki yaratmaktadır: ya öğrenci olağanüstü bir öz öğrenme becerisine sahiptir ya da bazı sınavlarda şans faktörü devreye girmiştir. Devamsızlığın azaltılması bu başarıyı kalıcı kılacaktır.";
            matris[6, 4] = $"DİKKAT: {ad}, {ort:0.00} gibi yüksek bir ortalamayı {devam} günlük devamsızlıkla sürdürmektedir. Bu tablo uzun vadede sürdürülebilir değildir. Kaçırılan dersler birikmekte, bilgi boşlukları ilerleyen konularda kendini gösterebilmektedir. Acil devam düzenlemesi önerilir.";
            matris[6, 5] = $"KRİTİK ÇELIŞKI: {ad}, {ort:0.00} ortalama ile akademik kapasitesini kanıtlamış olsa da {devam} günlük devamsızlık eğitim hakkını ciddi ölçüde zedelemektedir. Devamsızlık sınırı aşılmak üzeredir. Veli ile acil görüşme yapılması ve bir eylem planı oluşturulması zorunludur.";

            matris[5, 0] = $"{ad}, {ort:0.00} ortalama ile sınıfın en başarılı öğrencileri arasında yer almaktadır. Tam devamlılığı, öğrenmeye verdiği değerin somut göstergesidir. Bu ivmeyi korursa dönem sonu pekiyi belgesi kesinleşmiş sayılabilir.";
            matris[5, 1] = $"{ad}, {ort:0.00} ortalama ile güçlü bir akademik profil çizmektedir. {devam} günlük devamsızlık şu an için sorun yaratmıyor; ancak bu başarı grafiğini yukarı taşıyacak olan şey tam katılımdır. Küçük bir düzeltmeyle mükemmel bir tabloya ulaşılabilir.";
            matris[5, 2] = $"{ad} için tablo genel itibarıyla olumludur: {ort:0.00} ortalama sağlam bir zemin oluşturmaktadır. {devam} günlük devamsızlık orta düzeyde bir risk taşımaktadır. Öğrencinin güçlü olduğu konuları koruyup zayıf hissettiği alanlara odaklanması önerilir.";
            matris[5, 3] = $"{ad}, {ort:0.00} ortalamasıyla başarılı sayılabilecek bir çizgidedir ancak {devam} günlük devamsızlık bu başarının önündeki en büyük engeldir. Kaçırılan dersler sonraki konuların anlaşılmasını güçleştirmekte, bu da zincir halinde not düşüşlerine zemin hazırlayabilmektedir.";
            matris[5, 4] = $"UYARI: {ad}, {ort:0.00} ortalama ile iyi bir seviyede olmasına karşın {devam} günlük devamsızlık ciddi bir sorun oluşturmaktadır. Devamsızlık not ortalamasından daha hızlı büyümektedir. Bu dengesizlik devam ederse dönem sonu tablosunun beklentilerin altında kalma riski artacaktır.";
            matris[5, 5] = $"ACİL: {ad} için akademik potansiyel ({ort:0.00} ort.) ile fiziksel katılım ({devam} gün devamsızlık) arasındaki uçurum tehlikeli bir boyuta ulaşmıştır. Öğrencinin sisteme yeniden entegrasyonu için rehber öğretmen, veli ve yönetim iş birliğiyle bir kriz yönetim planı devreye alınmalıdır.";

            matris[4, 0] = $"{ad}, {ort:0.00} ortalama ve sıfır devamsızlık ile son derece dengeli bir öğrenci profili sergilemektedir. Çalışma sistemi işe yaramaktadır. Zorlandığı konulara odaklı çalışma yapması ve ders dışı kaynaklara başvurması daha üst gruba geçişi hızlandıracaktır.";
            matris[4, 1] = $"{ad}, {ort:0.00} ortalama ile iyi bir konumdadır ve {devam} günlük devamsızlık henüz kritik değildir. Performansını bir üst seviyeye taşımak için eksik kaldığı konuları tespit edip sistematik bir tekrar programı uygulaması önerilir.";
            matris[4, 2] = $"{ad}, {ort:0.00} ortalamayla ortalamanın üzerinde seyretmektedir. {devam} günlük devamsızlık, öğrenme sürecinde kısmı boşluklar yaratmış olabilir. Bu boşlukların kapatılması için ders notlarının eksiksiz takip edilmesi ve düzenli tekrar yapılması kritik önem taşımaktadır.";
            matris[4, 3] = $"{ad}, {ort:0.00} ortalama ile yeterli bir seviyede olsa da {devam} günlük devamsızlık öğrenme kalitesini düşürmektedir. Şu an için notlar koruma altında görünse de ilerleyen konularda kaçırılan temel bilgilerin eksikliği hissedilmeye başlayabilir.";
            matris[4, 4] = $"UYARI: {ad} için {ort:0.00} ortalama ve {devam} gün devamsızlık kombinasyonu sürdürülebilir değildir. Mevcut not tablosu görece iyi olsa da devamsızlık sınırına yaklaşılmaktadır. Bir sonraki dönemde not düşüşü riski yüksektir. Acil veli bilgilendirmesi yapılmalıdır.";
            matris[4, 5] = $"KRİTİK: {ad}, {ort:0.00} ortalamayla akademik olarak ayakta dursa da {devam} günlük aşırı devamsızlık tabloyu karartmaktadır. Devamsızlık sınırı aşılmıştır. Notların korunması için telafi programına dahil edilmesi ve yüz yüze veli görüşmesi yapılması zorunludur.";

            matris[3, 0] = $"{ad}, {ort:0.00} ortalama ile geçer not sınırının üzerinde seyretmektedir ve hiç devamsızlık yapmamıştır. Bu disiplin takdire şayandır. Ancak not ortalamasını yükseltmek için sadece derslere girmek yetmemekte; aktif katılım, soru sormak ve ev çalışmalarına önem vermek gerekmektedir.";
            matris[3, 1] = $"{ad}, {ort:0.00} ortalama ile kabul edilebilir bir çizgidedir. {devam} günlük devamsızlık şimdilik kontrol altındadır. Öğrencinin potansiyelini açığa çıkarmak için motivasyon kaynaklarının araştırılması ve hedef odaklı çalışma planı yapılması önerilmektedir.";
            matris[3, 2] = $"{ad}, {ort:0.00} ortalama ile yeterlilik sınırında seyrederken {devam} günlük devamsızlık dikkate alındığında tablo özenle izlenmesi gereken bir görünüm arz etmektedir. Düzenli ders takibi ve konuları günü gününe çalışma alışkanlığı kazandırılmalıdır.";
            matris[3, 3] = $"DİKKAT: {ad}, {ort:0.00} ortalama ve {devam} gün devamsızlık ile hem akademik hem de devam açısından iki cephede birden baskı altındadır. Herhangi bir konudaki ek not düşüşü geçer not sınırının altına düşmeye neden olabilir. Anlık müdahale gerekmektedir.";
            matris[3, 4] = $"ALARM: {ad} için {ort:0.00} ortalama ve {devam} gün devamsızlık oldukça kaygı verici bir tabloyu ortaya koymaktadır. Öğrenci hem devamsızlık hem de akademik başarı açısından kritik eşiklere dayanmaktadır. Rehberlik servisi devreye girmeli, aile sürece dahil edilmelidir.";
            matris[3, 5] = $"ACİL MÜDAHALE: {ad}, {ort:0.00} ortalama ve {devam} günlük devamsızlıkla çift taraflı bir kriz içindedir. Devamsızlık kuralları çerçevesinde dönem kaybı riski doğmuştur. Yönetim, rehber öğretmen ve veli ortak bir acil toplantı yapmalı; öğrenci için bireysel destek programı başlatılmalıdır.";

            matris[2, 0] = $"{ad}, {ort:0.00} ortalama ile geçer not sınırında tutunmaktadır. Derslere tam katılımı bu çizginin korunmasında belirleyici rol oynamaktadır. Öğrencinin hangi konularda zorlandığı tespit edilerek birebir destek sağlanması ve çalışma yönteminin gözden geçirilmesi önerilir.";
            matris[2, 1] = $"{ad}, {ort:0.00} ortalama ile geçer sınırındadır ve {devam} günlük devamsızlık bu dengeyi tehdit etmektedir. Kaçırılan her ders öğrencinin zaten kırılgan olan not dengesini bozma riski taşımaktadır. Düzenli takip ve destek şarttır.";
            matris[2, 2] = $"DİKKAT: {ad}, {ort:0.00} ortalama ile geçer sınırını zar zor korurken {devam} günlük devamsızlık tabloyu daha da zorlaştırmaktadır. Öğrencinin ders dışında da desteklenmesi, kaçırılan konuların telafi programıyla kapatılması büyük önem taşımaktadır.";
            matris[2, 3] = $"ALARM: {ad} için {ort:0.00} ortalama ve {devam} gün devamsızlık tehlikeli bir kombinasyon oluşturmaktadır. Öğrenci geçer not sınırında dengelenmeye çalışırken devamsızlık yükü onu aşağı çekmektedir. Bireysel destek ve aile iş birliği ile acil toparlanma planı devreye alınmalıdır.";
            matris[2, 4] = $"KRİTİK: {ad}, {ort:0.00} ortalama ile başarısızlık sınırının tam kenarındadır. Üstelik {devam} günlük devamsızlık, öğrencinin konuları takip etmesini ciddi ölçüde engellemektedir. Veli ile yüz yüze görüşme yapılmalı, öğrencinin okula bağlılığını artıracak motivasyon çalışmaları başlatılmalıdır.";
            matris[2, 5] = $"ACİL: {ad} için durum son derece vahimdir. {ort:0.00} ortalama başarısızlık eşiğinin tam sınırında seyrederken {devam} günlük devamsızlık dönem kaybını neredeyse kaçınılmaz kılmaktadır. Yönetim müdahalesi, veli toplantısı ve yoğunlaştırılmış bireysel destek programı derhal uygulamaya konulmalıdır.";

            matris[1, 0] = $"{ad}, {ort:0.00} ortalama ile başarısızlık bölgesindedir ancak hiç devamsızlık yapmamıştır. Bu da öğrencinin sorunu isteksizlik ya da ilgisizlik değil, öğrenme güçlüğü veya çalışma yöntemi eksikliği olduğuna işaret etmektedir. Bireyselleştirilmiş öğretim stratejileri ve temel konu taraması acilen başlatılmalıdır.";
            matris[1, 1] = $"{ad}, {ort:0.00} ortalama ile akademik olarak yetersiz kalmaktadır. {devam} günlük devamsızlık durumu daha da zorlaştırmaktadır. Derslere katılan ama başaramayan bu profil, öğrenme sürecinde derin bir metodoloji sorunu olduğuna işaret eder. Pedagojik destek ve rehberlik görüşmesi planlanmalıdır.";
            matris[1, 2] = $"UYARI: {ad}, {ort:0.00} ortalama ve {devam} gün devamsızlıkla çift taraflı bir baskı altındadır. Akademik başarısızlığa devamsızlığın eklenmesi, öğrencinin sisteme olan bağını ciddi ölçüde zayıflatmaktadır. Güven tazeleyici başarı deneyimleri yaşatılmalı, küçük hedefler belirlenerek motivasyon yeniden inşa edilmelidir.";
            matris[1, 3] = $"KRİTİK: {ad} için {ort:0.00} ortalama ve {devam} gün devamsızlık, başarısızlığın sistematik bir hal aldığını göstermektedir. Bu tablonun arkasında aile içi sorunlar, sağlık problemleri veya psikolojik etkenler yatıyor olabilir. Kapsamlı bir rehberlik değerlendirmesi yapılmalıdır.";
            matris[1, 4] = $"ACİL: {ad}, {ort:0.00} ortalama ve {devam} günlük devamsızlıkla birlikte ciddi bir dönem kaybı riski taşımaktadır. Öğrencinin okula olan bağlılığı neredeyse kopmuş durumdadır. Veli, rehber öğretmen ve yönetimin ortak müdahalesiyle acil bir kriz planı oluşturulmalıdır.";
            matris[1, 5] = $"ALARM: {ad} için tablo son derece endişe vericidir. {ort:0.00} ortalama başarısızlık bölgesinin derininde seyrederken {devam} günlük devamsızlık dönem kaybını fiilen gerçekleştirmiş sayılmaktadır. Sosyal hizmetler, aile ve okul yönetiminin koordineli müdahalesi zorunludur.";

            matris[0, 0] = $"{ad}, {ort:0.00} ortalama ile derin bir akademik kriz içindedir. Buna rağmen hiç devamsızlık yapmamış olması çok önemli bir veridir: öğrenci okula gelmek istemektedir. Sorun motivasyon değil, anlama güçlüğüdür. Acil temel konu taraması ve birebir destek programı uygulanmalıdır.";
            matris[0, 1] = $"{ad}, {ort:0.00} ortalama ile ağır bir başarısızlık tablosu çizmektedir. {devam} günlük devamsızlık bu tablonun doğal bir parçası haline gelmiştir. Öğrencinin okula olan bağlılığını yeniden tesis etmek için önce güven ilişkisi kurulmalı, küçük başarılarla motivasyon yeşertilmelidir.";
            matris[0, 2] = $"KRİTİK: {ad}, {ort:0.00} ortalama ve {devam} gün devamsızlıkla akademik çöküş sürecindedir. Öğrencinin bu noktaya gelmesinde birden fazla etken rol oynamıştır. Yalnızca akademik değil, sosyal ve psikolojik destek de dahil olmak üzere bütüncül bir yaklaşım benimsenmelidir.";
            matris[0, 3] = $"ACİL DURUM: {ad}, {ort:0.00} ortalama ve {devam} gün devamsızlıkla eğitim sürecinden fiilen kopmuş durumdadır. Bu profil, okul terkinin erken işaretlerini taşımaktadır. Yönetim, rehberlik servisi ve ailenin koordineli ve hızlı müdahalesi öğrencinin sisteme kazandırılması için son şanstır.";
            matris[0, 4] = $"YÜKSEK ALARM: {ad} için {ort:0.00} ortalama ve {devam} günlük devamsızlık, eğitim sürecinin fiilen durma noktasına geldiğine işaret etmektedir. Dönem kaybı artık yalnızca teknik bir mesele değil; öğrencinin geleceğine yönelik kalıcı bir tehdit haline gelmiştir. Multidisipliner destek ekibi devreye alınmalıdır.";
            matris[0, 5] = $"KRİZ PROTOKOLÜ: {ad} için mevcut tablo ({ort:0.00} ort., {devam} gün devamsızlık) bir eğitim krizidir. Öğrenci, hem akademik hem de kurumsal açıdan sistemden tamamen kopmuştur. Bu noktada standart önlemler yetersiz kalacaktır. Bireysel kriz yönetim planı, aile toplantısı, psikolojik destek ve gerekirse alternatif eğitim modeli değerlendirilmelidir.";

            rapor = matris[nGrup, dGrup] ?? $"{ad} için yeterli veri bulunamadı. Lütfen notları ve devamsızlık bilgilerini güncelleyiniz.";
            richTextBox1.ForeColor = Color.Black;
            button1.Enabled = true;
            string suankiSaat = DateTime.Now.ToString("HH:mm");
            lbl_son_analiz.Text = suankiSaat;
            // 3. ADIM: SONUCU YAZDIR
            richTextBox1.Text = rapor;
            richTextBox1.SelectionStart = 0;
            richTextBox1.SelectionLength = richTextBox1.Text.Length;
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left; // Metni sola yaslar
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. RichTextBox boş mu kontrol et (Boşsa kopyalamasın)
            if (!string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                // 2. Metni panoya (Clipboard) kopyala
                Clipboard.SetText(richTextBox1.Text);

                // 3. Kullanıcıya görsel geri bildirim ver (Dershane profesyonelliği)
                MessageBox.Show("Analiz metni başarıyla kopyalandı.",
                                "MODES | Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Önce bir öğrenci seçip 'Analiz Et' butonuna basmalısınız!",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void ogr_analiz_KeyDown(object sender, KeyEventArgs e)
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
