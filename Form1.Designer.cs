namespace MODES
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lanel1 = new System.Windows.Forms.Label();
            this.txt_ad = new System.Windows.Forms.TextBox();
            this.txt_pass = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_yetkı = new System.Windows.Forms.ComboBox();
            this.btn_gırıs = new System.Windows.Forms.Button();
            this.cmb_okul = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.elipseTool1 = new MODES.ElipseTool();
            this.btn_sıfre = new System.Windows.Forms.Button();
            this.elipseTool2 = new MODES.ElipseTool();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lanel1
            // 
            this.lanel1.BackColor = System.Drawing.Color.White;
            this.lanel1.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lanel1.ForeColor = System.Drawing.Color.Black;
            this.lanel1.Location = new System.Drawing.Point(385, 96);
            this.lanel1.Name = "lanel1";
            this.lanel1.Size = new System.Drawing.Size(120, 22);
            this.lanel1.TabIndex = 0;
            this.lanel1.Text = "Kullanıcı İsmi :";
            // 
            // txt_ad
            // 
            this.txt_ad.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ad.Location = new System.Drawing.Point(511, 96);
            this.txt_ad.Name = "txt_ad";
            this.txt_ad.Size = new System.Drawing.Size(132, 23);
            this.txt_ad.TabIndex = 1;
            this.txt_ad.TextChanged += new System.EventHandler(this.txt_ad_TextChanged);
            this.txt_ad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_ad_KeyDown);
            // 
            // txt_pass
            // 
            this.txt_pass.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pass.Location = new System.Drawing.Point(511, 122);
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.PasswordChar = '*';
            this.txt_pass.Size = new System.Drawing.Size(132, 23);
            this.txt_pass.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(385, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "Kullanıcı Şifresi :";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(385, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Branşınız :";
            // 
            // cmb_yetkı
            // 
            this.cmb_yetkı.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_yetkı.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_yetkı.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_yetkı.FormattingEnabled = true;
            this.cmb_yetkı.Items.AddRange(new object[] {
            "Matematik",
            "Türk Dili ve Edebiyatı",
            "Biyoloji",
            "Kimya",
            "Fizik",
            "İngilizce",
            "Seçmeli Dersler",
            "Uçak Bakım",
            "Bilişim Teknolojileri",
            "Motorlu Araçlar Teknolojisi",
            "Raylı Sistemler Teknolojisi",
            "Mobilya ve İç Mekan Tasarımı",
            "Metal Teknolojisi",
            "Plastik Teknolojisi",
            "Makine ve Tasarım Teknolojisi"});
            this.cmb_yetkı.Location = new System.Drawing.Point(511, 181);
            this.cmb_yetkı.Name = "cmb_yetkı";
            this.cmb_yetkı.Size = new System.Drawing.Size(132, 24);
            this.cmb_yetkı.TabIndex = 5;
            // 
            // btn_gırıs
            // 
            this.btn_gırıs.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_gırıs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_gırıs.FlatAppearance.BorderSize = 0;
            this.btn_gırıs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_gırıs.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_gırıs.Location = new System.Drawing.Point(410, 228);
            this.btn_gırıs.Name = "btn_gırıs";
            this.btn_gırıs.Size = new System.Drawing.Size(200, 49);
            this.btn_gırıs.TabIndex = 7;
            this.btn_gırıs.Text = "Giriş Yap";
            this.btn_gırıs.UseVisualStyleBackColor = false;
            this.btn_gırıs.Click += new System.EventHandler(this.btn_gırıs_Click);
            // 
            // cmb_okul
            // 
            this.cmb_okul.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_okul.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_okul.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_okul.FormattingEnabled = true;
            this.cmb_okul.Items.AddRange(new object[] {
            "Akyurt Mesleki ve Teknik Anadolu Lisesi ",
            "Altındağ Mesleki ve Teknik Anadolu Lisesi ",
            "Altındağ Atatürk Mesleki ve Teknik Anadolu Lisesi ",
            "Ankara Mesleki ve Teknik Anadolu Lisesi ",
            "Aselsan Mesleki ve Teknik Anadolu Lisesi ",
            "Aydınlıkevler Mesleki ve Teknik Anadolu Lisesi ",
            "Ayaş Mesleki ve Teknik Anadolu Lisesi ",
            "Balgat Ali Naili Erdem Mesleki ve Teknik Anadolu Lisesi ",
            "Bala Mesleki ve Teknik Anadolu Lisesi ",
            "Beypazarı Mesleki ve Teknik Anadolu Lisesi ",
            "Çankaya İMKB Mesleki ve Teknik Anadolu Lisesi ",
            "Çubuk Mesleki ve Teknik Anadolu Lisesi ",
            "Dikmen Mesleki ve Teknik Anadolu Lisesi ",
            "Elmadağ Mesleki ve Teknik Anadolu Lisesi",
            "Elvanköy İMKB Mesleki ve Teknik Anadolu Lisesi ",
            "Etimesgut Mesleki ve Teknik Anadolu Lisesi ",
            "Etlik Mesleki ve Teknik Anadolu Lisesi ",
            "Fatih Mesleki ve Teknik Anadolu Lisesi ",
            "Fatih Sultan Mehmet Mesleki ve Teknik Anadolu Lisesi ",
            "Gazi Mesleki ve Teknik Anadolu Lisesi",
            "Gölbaşı Mesleki ve Teknik Anadolu Lisesi ",
            "Güdül Mesleki ve Teknik Anadolu Lisesi ",
            "Haymana Mesleki ve Teknik Anadolu Lisesi ",
            "İskitler Mesleki ve Teknik Anadolu Lisesi",
            "Kahramankazan Mesleki ve Teknik Anadolu Lisesi ",
            "Kalecik Mesleki ve Teknik Anadolu Lisesi ",
            "Kanuni Mesleki ve Teknik Anadolu Lisesi ",
            "Keçiören Mesleki ve Teknik Anadolu Lisesi ",
            "Kızılcahamam Mesleki ve Teknik Anadolu Lisesi ",
            "Layika Akbilek Mesleki ve Teknik Anadolu Lisesi ",
            "Mamak Mesleki ve Teknik Anadolu Lisesi ",
            "Mehmet Rüştü Uzel Mesleki ve Teknik Anadolu Lisesi ",
            "Mimar Sinan Mesleki ve Teknik Anadolu Lisesi ",
            "Mogan Mesleki ve Teknik Anadolu Lisesi ",
            "Nallıhan Mesleki ve Teknik Anadolu Lisesi ",
            "Ostim Şehit Alper Zor Mesleki ve Teknik Anadolu Lisesi ",
            "Özdemir Bayraktar Havacılık ve Uzay Teknolojileri MTAL ",
            "Polatlı Mesleki ve Teknik Anadolu Lisesi ",
            "Pursaklar Mesleki ve Teknik Anadolu Lisesi ",
            "Sincan Mesleki ve Teknik Anadolu Lisesi ",
            "Şereflikoçhisar Mesleki ve Teknik Anadolu Lisesi ",
            "Türk Telekom Mesleki ve Teknik Anadolu Lisesi ",
            "Ulus Mesleki ve Teknik Anadolu Lisesi ",
            "Yenimahalle Mesleki ve Teknik Anadolu Lisesi ",
            "Zeynep-Salih Alp Mesleki ve Teknik Anadolu Lisesi"});
            this.cmb_okul.Location = new System.Drawing.Point(511, 151);
            this.cmb_okul.Name = "cmb_okul";
            this.cmb_okul.Size = new System.Drawing.Size(132, 24);
            this.cmb_okul.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(385, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 18);
            this.label3.TabIndex = 8;
            this.label3.Text = "Okulunuz :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(715, 437);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // elipseTool1
            // 
            this.elipseTool1.CornerRadius = 45;
            this.elipseTool1.TargetControl = this.btn_gırıs;
            // 
            // btn_sıfre
            // 
            this.btn_sıfre.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_sıfre.Font = new System.Drawing.Font("Bahnschrift", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sıfre.Location = new System.Drawing.Point(449, 295);
            this.btn_sıfre.Name = "btn_sıfre";
            this.btn_sıfre.Size = new System.Drawing.Size(114, 26);
            this.btn_sıfre.TabIndex = 13;
            this.btn_sıfre.Text = "Şifremi Unutdum";
            this.btn_sıfre.UseVisualStyleBackColor = true;
            this.btn_sıfre.Click += new System.EventHandler(this.btn_sıfre_Click);
            // 
            // elipseTool2
            // 
            this.elipseTool2.CornerRadius = 0;
            this.elipseTool2.TargetControl = this.btn_sıfre;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(715, 437);
            this.Controls.Add(this.btn_sıfre);
            this.Controls.Add(this.btn_gırıs);
            this.Controls.Add(this.cmb_okul);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmb_yetkı);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_pass);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_ad);
            this.Controls.Add(this.lanel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş Yap";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lanel1;
        private System.Windows.Forms.TextBox txt_ad;
        private System.Windows.Forms.TextBox txt_pass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_yetkı;
        private System.Windows.Forms.Button btn_gırıs;
        private System.Windows.Forms.ComboBox cmb_okul;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ElipseTool elipseTool1;
        private System.Windows.Forms.Button btn_sıfre;
        private ElipseTool elipseTool2;
    }
}

