namespace MODES
{
    partial class terminal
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
            this.rtb_terminal = new System.Windows.Forms.RichTextBox();
            this.txt_komut = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // rtb_terminal
            // 
            this.rtb_terminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(12)))), ((int)(((byte)(16)))));
            this.rtb_terminal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtb_terminal.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtb_terminal.ForeColor = System.Drawing.Color.White;
            this.rtb_terminal.Location = new System.Drawing.Point(12, 12);
            this.rtb_terminal.Name = "rtb_terminal";
            this.rtb_terminal.Size = new System.Drawing.Size(1896, 1024);
            this.rtb_terminal.TabIndex = 0;
            this.rtb_terminal.Text = "";
            // 
            // txt_komut
            // 
            this.txt_komut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(12)))), ((int)(((byte)(16)))));
            this.txt_komut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_komut.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_komut.ForeColor = System.Drawing.Color.White;
            this.txt_komut.Location = new System.Drawing.Point(709, 1042);
            this.txt_komut.Name = "txt_komut";
            this.txt_komut.Size = new System.Drawing.Size(530, 30);
            this.txt_komut.TabIndex = 1;
            this.txt_komut.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_komut_KeyDown);
            // 
            // terminal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.txt_komut);
            this.Controls.Add(this.rtb_terminal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "terminal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "terminal";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.terminal_FormClosing);
            this.Load += new System.EventHandler(this.terminal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtb_terminal;
        private System.Windows.Forms.TextBox txt_komut;
        private System.Windows.Forms.Timer timer1;
    }
}