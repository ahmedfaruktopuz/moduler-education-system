using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MODES
{
    public partial class acilis : Form
    {
        public acilis()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); // Zamanlayıcıyı durdur
            this.Close();  // Bu formu kapat (Böylece Program.cs bir sonraki satıra yani Form1'e geçer)
        }
    }
}
