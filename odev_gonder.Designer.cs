namespace MODES
{
    partial class odev_gonder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(odev_gonder));
            this.rtbOdevMesaji = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.lblBasarili = new System.Windows.Forms.Label();
            this.lblBasarisiz = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.SuspendLayout();
            // 
            // rtbOdevMesaji
            // 
            this.rtbOdevMesaji.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbOdevMesaji.Location = new System.Drawing.Point(12, 12);
            this.rtbOdevMesaji.Name = "rtbOdevMesaji";
            this.rtbOdevMesaji.Size = new System.Drawing.Size(512, 277);
            this.rtbOdevMesaji.TabIndex = 0;
            this.rtbOdevMesaji.Text = "";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(192, 295);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 57);
            this.button1.TabIndex = 1;
            this.button1.Text = "Gönder";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblBasarili
            // 
            this.lblBasarili.AutoSize = true;
            this.lblBasarili.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasarili.Location = new System.Drawing.Point(166, 403);
            this.lblBasarili.Name = "lblBasarili";
            this.lblBasarili.Size = new System.Drawing.Size(64, 25);
            this.lblBasarili.TabIndex = 3;
            this.lblBasarili.Text = "label1";
            this.lblBasarili.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBasarili.Visible = false;
            // 
            // lblBasarisiz
            // 
            this.lblBasarisiz.AutoSize = true;
            this.lblBasarisiz.Font = new System.Drawing.Font("Bahnschrift", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasarisiz.Location = new System.Drawing.Point(166, 444);
            this.lblBasarisiz.Name = "lblBasarisiz";
            this.lblBasarisiz.Size = new System.Drawing.Size(64, 25);
            this.lblBasarisiz.TabIndex = 4;
            this.lblBasarisiz.Text = "label1";
            this.lblBasarisiz.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBasarisiz.Visible = false;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "MODES";
            this.notifyIcon1.Visible = true;
            // 
            // odev_gonder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 521);
            this.Controls.Add(this.lblBasarisiz);
            this.Controls.Add(this.lblBasarili);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.rtbOdevMesaji);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "odev_gonder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödev Gönder";
            this.Load += new System.EventHandler(this.odev_gonder_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbOdevMesaji;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblBasarili;
        private System.Windows.Forms.Label lblBasarisiz;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
    }
}