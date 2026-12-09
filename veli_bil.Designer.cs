namespace MODES
{
    partial class veli_bil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(veli_bil));
            this.btn_gonder = new System.Windows.Forms.Button();
            this.txt_icerik = new System.Windows.Forms.RichTextBox();
            this.txt_konu = new System.Windows.Forms.TextBox();
            this.txt_kime = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_sablonlar = new System.Windows.Forms.ComboBox();
            this.rtb_gecmis = new System.Windows.Forms.RichTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_gonder
            // 
            this.btn_gonder.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_gonder.Image = ((System.Drawing.Image)(resources.GetObject("btn_gonder.Image")));
            this.btn_gonder.Location = new System.Drawing.Point(656, 683);
            this.btn_gonder.Name = "btn_gonder";
            this.btn_gonder.Size = new System.Drawing.Size(195, 59);
            this.btn_gonder.TabIndex = 5;
            this.btn_gonder.Text = "Gönder";
            this.btn_gonder.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_gonder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_gonder.UseVisualStyleBackColor = true;
            this.btn_gonder.Click += new System.EventHandler(this.btn_gonder_Click);
            // 
            // txt_icerik
            // 
            this.txt_icerik.Font = new System.Drawing.Font("Bahnschrift", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_icerik.Location = new System.Drawing.Point(411, 182);
            this.txt_icerik.Name = "txt_icerik";
            this.txt_icerik.Size = new System.Drawing.Size(704, 479);
            this.txt_icerik.TabIndex = 4;
            this.txt_icerik.Text = "";
            // 
            // txt_konu
            // 
            this.txt_konu.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_konu.Location = new System.Drawing.Point(618, 112);
            this.txt_konu.Name = "txt_konu";
            this.txt_konu.Size = new System.Drawing.Size(325, 26);
            this.txt_konu.TabIndex = 3;
            this.txt_konu.TextChanged += new System.EventHandler(this.txt_konu_TextChanged);
            // 
            // txt_kime
            // 
            this.txt_kime.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_kime.Location = new System.Drawing.Point(618, 78);
            this.txt_kime.Name = "txt_kime";
            this.txt_kime.Size = new System.Drawing.Size(325, 26);
            this.txt_kime.TabIndex = 2;
            this.txt_kime.TextChanged += new System.EventHandler(this.txt_kime_TextChanged);
            this.txt_kime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_kime_KeyDown);
            this.txt_kime.Leave += new System.EventHandler(this.txt_kime_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(568, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Konu :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(568, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kime :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Modüler Eğitim Sistemi";
            this.notifyIcon1.Visible = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bahnschrift", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(658, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(180, 29);
            this.label3.TabIndex = 6;
            this.label3.Text = "G-MAİL Editörü";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(569, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "Şablonlar :";
            // 
            // cmb_sablonlar
            // 
            this.cmb_sablonlar.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_sablonlar.FormattingEnabled = true;
            this.cmb_sablonlar.Items.AddRange(new object[] {
            "Başarı ve Tebrik",
            "Kritik Risk",
            "Devamsızlık ve Katılım",
            "Ödev ve Sorumluluk",
            "Sosyal Gelişim ve Davranış",
            "Randevu ve Görüşme Talebi",
            "Sınav Kaygısı ve Motivasyon",
            "Teknolojik Cihaz Kullanımı Uyarısı",
            "İyileşme ve Teşekkür"});
            this.cmb_sablonlar.Location = new System.Drawing.Point(653, 144);
            this.cmb_sablonlar.Name = "cmb_sablonlar";
            this.cmb_sablonlar.Size = new System.Drawing.Size(290, 26);
            this.cmb_sablonlar.TabIndex = 8;
            this.cmb_sablonlar.SelectedIndexChanged += new System.EventHandler(this.cmb_sablonlar_SelectedIndexChanged);
            this.cmb_sablonlar.Enter += new System.EventHandler(this.cmb_sablonlar_Enter);
            this.cmb_sablonlar.Leave += new System.EventHandler(this.cmb_sablonlar_Leave);
            // 
            // rtb_gecmis
            // 
            this.rtb_gecmis.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtb_gecmis.Location = new System.Drawing.Point(411, 787);
            this.rtb_gecmis.Name = "rtb_gecmis";
            this.rtb_gecmis.ReadOnly = true;
            this.rtb_gecmis.Size = new System.Drawing.Size(704, 122);
            this.rtb_gecmis.TabIndex = 9;
            this.rtb_gecmis.Text = "";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(679, 766);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 18);
            this.label5.TabIndex = 10;
            this.label5.Text = "Son Gönderilen Mailler";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(688, 915);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 48);
            this.button1.TabIndex = 11;
            this.button1.Text = "Geçmişi Sil";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // veli_bil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1634, 992);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.rtb_gecmis);
            this.Controls.Add(this.cmb_sablonlar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_gonder);
            this.Controls.Add(this.txt_icerik);
            this.Controls.Add(this.txt_konu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_kime);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "veli_bil";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "veli_bil";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.veli_bil_FormClosing);
            this.Load += new System.EventHandler(this.veli_bil_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.veli_bil_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_konu;
        private System.Windows.Forms.TextBox txt_kime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_gonder;
        private System.Windows.Forms.RichTextBox txt_icerik;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_sablonlar;
        private System.Windows.Forms.RichTextBox rtb_gecmis;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
    }
}