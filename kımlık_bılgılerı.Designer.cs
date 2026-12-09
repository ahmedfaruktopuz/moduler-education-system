namespace MODES
{
    partial class kımlık_bılgılerı
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(kımlık_bılgılerı));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ogr_no = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ogr_ad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ogr_tel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ogr_veli = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ogr_mail_veli = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ogr_saglık = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_tel = new System.Windows.Forms.TextBox();
            this.txt_veli_ad = new System.Windows.Forms.TextBox();
            this.txt_veli_mail = new System.Windows.Forms.TextBox();
            this.cmb_saglık = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_ogr_no = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_ogr_ad = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_mail_gonder = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ogr_no,
            this.ogr_ad,
            this.ogr_tel,
            this.ogr_veli,
            this.ogr_mail_veli,
            this.ogr_saglık});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Location = new System.Drawing.Point(610, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1012, 940);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // ogr_no
            // 
            this.ogr_no.HeaderText = "Numara";
            this.ogr_no.Name = "ogr_no";
            // 
            // ogr_ad
            // 
            this.ogr_ad.HeaderText = "Ad Soyad";
            this.ogr_ad.Name = "ogr_ad";
            // 
            // ogr_tel
            // 
            this.ogr_tel.HeaderText = "Telefon Numarası(öğrenci)";
            this.ogr_tel.Name = "ogr_tel";
            // 
            // ogr_veli
            // 
            this.ogr_veli.HeaderText = "Veli Adı";
            this.ogr_veli.Name = "ogr_veli";
            // 
            // ogr_mail_veli
            // 
            this.ogr_mail_veli.HeaderText = "Veli İrtibat Maili";
            this.ogr_mail_veli.Name = "ogr_mail_veli";
            // 
            // ogr_saglık
            // 
            this.ogr_saglık.HeaderText = "Sağlık/Özel Durumu";
            this.ogr_saglık.Name = "ogr_saglık";
            // 
            // txt_tel
            // 
            this.txt_tel.ForeColor = System.Drawing.Color.Black;
            this.txt_tel.Location = new System.Drawing.Point(87, 382);
            this.txt_tel.Name = "txt_tel";
            this.txt_tel.Size = new System.Drawing.Size(366, 26);
            this.txt_tel.TabIndex = 1;
            this.txt_tel.TextChanged += new System.EventHandler(this.txt_tel_TextChanged);
            this.txt_tel.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_tel_KeyDown);
            // 
            // txt_veli_ad
            // 
            this.txt_veli_ad.Location = new System.Drawing.Point(87, 453);
            this.txt_veli_ad.Name = "txt_veli_ad";
            this.txt_veli_ad.Size = new System.Drawing.Size(366, 26);
            this.txt_veli_ad.TabIndex = 2;
            this.txt_veli_ad.TextChanged += new System.EventHandler(this.txt_veli_ad_TextChanged);
            this.txt_veli_ad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_veli_ad_KeyDown);
            // 
            // txt_veli_mail
            // 
            this.txt_veli_mail.ForeColor = System.Drawing.Color.Black;
            this.txt_veli_mail.Location = new System.Drawing.Point(87, 526);
            this.txt_veli_mail.Name = "txt_veli_mail";
            this.txt_veli_mail.Size = new System.Drawing.Size(366, 26);
            this.txt_veli_mail.TabIndex = 3;
            this.txt_veli_mail.TextChanged += new System.EventHandler(this.txt_veli_mail_TextChanged);
            // 
            // cmb_saglık
            // 
            this.cmb_saglık.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_saglık.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_saglık.FormattingEnabled = true;
            this.cmb_saglık.Items.AddRange(new object[] {
            "YOK",
            "Gıda Alerjisi (Fıstık vb. – Anafilaktik şok riski)",
            "İlaç Alerjisi (Penisilin vb.)",
            "Arı/Böcek Alerjisi",
            "Epilepsi (Sara)",
            "Diyabet (Şeker)",
            "Astım",
            "Kalp Rahatsızlığı",
            "Anemi (Kansızlık)",
            "Migren",
            "Görme Kusuru",
            "İşitme Kaybı",
            "Ortopedik Engel"});
            this.cmb_saglık.Location = new System.Drawing.Point(87, 601);
            this.cmb_saglık.Name = "cmb_saglık";
            this.cmb_saglık.Size = new System.Drawing.Size(366, 26);
            this.cmb_saglık.TabIndex = 4;
            this.cmb_saglık.SelectedIndexChanged += new System.EventHandler(this.cmb_saglık_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(181, 649);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(168, 62);
            this.button1.TabIndex = 5;
            this.button1.Text = "Kaydet";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_ogr_no);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_ogr_ad);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cmb_saglık);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_veli_mail);
            this.groupBox1.Controls.Add(this.txt_tel);
            this.groupBox1.Controls.Add(this.txt_veli_ad);
            this.groupBox1.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(39, 222);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(543, 740);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Öğrenci Kimlik Bilgileri";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(180, 32);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(164, 169);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(84, 296);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 18);
            this.label6.TabIndex = 9;
            this.label6.Text = "Öğrenci Ad Soyad :";
            // 
            // txt_ogr_no
            // 
            this.txt_ogr_no.Location = new System.Drawing.Point(87, 251);
            this.txt_ogr_no.Name = "txt_ogr_no";
            this.txt_ogr_no.ReadOnly = true;
            this.txt_ogr_no.Size = new System.Drawing.Size(366, 26);
            this.txt_ogr_no.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(84, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "Öğrenci Numarası :";
            // 
            // txt_ogr_ad
            // 
            this.txt_ogr_ad.Location = new System.Drawing.Point(87, 317);
            this.txt_ogr_ad.Name = "txt_ogr_ad";
            this.txt_ogr_ad.ReadOnly = true;
            this.txt_ogr_ad.Size = new System.Drawing.Size(366, 26);
            this.txt_ogr_ad.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(84, 580);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(204, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Öğrenci Sağlık/Özel Durumu :";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(84, 505);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(265, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Veli İrtibat Maili (kullanıcı@gmail.com):";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(84, 432);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Veli Adı Soyadı :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(84, 361);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Telefon Numarası ((555) 555 55 55):";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel3);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.btn_temizle);
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.btn_mail_gonder);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.textBox1);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(38, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(544, 203);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kontrol Paneli";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(145, 121);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(237, 2);
            this.panel3.TabIndex = 26;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel4.Location = new System.Drawing.Point(-303, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(2, 61);
            this.panel4.TabIndex = 25;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(114, 77);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(122, 18);
            this.label8.TabIndex = 28;
            this.label8.Text = "Öğrenci Adı Ara...";
            // 
            // btn_temizle
            // 
            this.btn_temizle.Font = new System.Drawing.Font("Bahnschrift", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_temizle.Image = ((System.Drawing.Image)(resources.GetObject("btn_temizle.Image")));
            this.btn_temizle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_temizle.Location = new System.Drawing.Point(136, 129);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(80, 60);
            this.btn_temizle.TabIndex = 27;
            this.btn_temizle.Text = "Temizle";
            this.btn_temizle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_temizle.UseVisualStyleBackColor = true;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(145, 53);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(237, 2);
            this.panel1.TabIndex = 24;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel2.Location = new System.Drawing.Point(-303, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2, 61);
            this.panel2.TabIndex = 25;
            // 
            // btn_mail_gonder
            // 
            this.btn_mail_gonder.Font = new System.Drawing.Font("Bahnschrift", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_mail_gonder.Image = ((System.Drawing.Image)(resources.GetObject("btn_mail_gonder.Image")));
            this.btn_mail_gonder.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_mail_gonder.Location = new System.Drawing.Point(223, 129);
            this.btn_mail_gonder.Name = "btn_mail_gonder";
            this.btn_mail_gonder.Size = new System.Drawing.Size(80, 60);
            this.btn_mail_gonder.TabIndex = 23;
            this.btn_mail_gonder.Text = "Mail Gönder";
            this.btn_mail_gonder.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_mail_gonder.UseVisualStyleBackColor = true;
            this.btn_mail_gonder.Click += new System.EventHandler(this.btn_mail_gonder_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(162, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(197, 18);
            this.label7.TabIndex = 22;
            this.label7.Text = "Eksik Bilgili Örenci Sayısı : 0";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Font = new System.Drawing.Font("Bahnschrift Light Condensed", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.Color.Black;
            this.textBox1.Location = new System.Drawing.Point(242, 73);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(161, 27);
            this.textBox1.TabIndex = 21;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Bahnschrift", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button2.Location = new System.Drawing.Point(309, 129);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(80, 60);
            this.button2.TabIndex = 20;
            this.button2.Text = "Excel kaydet";
            this.button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "MODES";
            this.notifyIcon1.Visible = true;
            // 
            // kımlık_bılgılerı
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1634, 992);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "kımlık_bılgılerı";
            this.Text = "Kimlik Bilgileri";
            this.Load += new System.EventHandler(this.kımlık_bılgılerı_Load);
            this.Shown += new System.EventHandler(this.kımlık_bılgılerı_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.kımlık_bılgılerı_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txt_tel;
        private System.Windows.Forms.TextBox txt_veli_ad;
        private System.Windows.Forms.TextBox txt_veli_mail;
        private System.Windows.Forms.ComboBox cmb_saglık;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ogr_no;
        private System.Windows.Forms.DataGridViewTextBoxColumn ogr_ad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ogr_tel;
        private System.Windows.Forms.DataGridViewTextBoxColumn ogr_veli;
        private System.Windows.Forms.DataGridViewTextBoxColumn ogr_mail_veli;
        private System.Windows.Forms.DataGridViewTextBoxColumn ogr_saglık;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_ogr_no;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_ogr_ad;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_mail_gonder;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}