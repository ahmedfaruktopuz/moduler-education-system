using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
namespace MODES
{
    public static class Efektler
    {

     

        public static void ButonZiplatmaEfekti(Button btn, int ziplamaMiktari = 4, int hiz = 10)
        {
            int mevcutKayma = 0;
            Timer t = new Timer();
            t.Interval = hiz;

            t.Tick += (s, e) =>
            {
                // Fare butonun üzerinde mi kontrol et
                bool fareUstunde = btn.ClientRectangle.Contains(btn.PointToClient(Control.MousePosition));

                if (fareUstunde && mevcutKayma < ziplamaMiktari)
                {
                    mevcutKayma++;
                    btn.Top -= 1; // Butonu 1 piksel yukarı kaydır
                }
                else if (!fareUstunde && mevcutKayma > 0)
                {
                    mevcutKayma--;
                    btn.Top += 1; // Butonu eski yerine geri indir
                }
                else if (!fareUstunde && mevcutKayma == 0)
                {
                    t.Stop();
                }
            };

            // MouseEnter ve MouseLeave olaylarını bağla
            btn.MouseEnter += (s, e) => t.Start();
            btn.MouseLeave += (s, e) => t.Start();
        }

        public static void PanelBuyutmeEfekti(Panel pnl, int buyumeMiktari = 10, int hiz = 10)
        {
            Size orijinalBoyut = pnl.Size;
            Point orijinalKonum = pnl.Location;
            int artis = 0;

            Timer t = new Timer();
            t.Interval = hiz;

            t.Tick += (s, e) =>
            {
                // Fare hala panelin veya içindeki bir nesnenin üstünde mi?
                bool fareUstunde = pnl.ClientRectangle.Contains(pnl.PointToClient(Control.MousePosition));

                if (fareUstunde && artis < buyumeMiktari)
                {
                    artis++;
                    PanelAyarlariniGuncelle(pnl, 1);
                }
                else if (!fareUstunde && artis > 0)
                {
                    artis--;
                    PanelAyarlariniGuncelle(pnl, -1);
                }
                else if (!fareUstunde && artis == 0)
                {
                    t.Stop();
                    t.Dispose();
                }
            };

            pnl.MouseEnter += (s, e) => t.Start();
            // Panelin içindeki her şey (Label vb.) için de tetiklenmesini sağlar
            foreach (Control c in pnl.Controls)
            {
                c.MouseEnter += (s, e) => t.Start();
            }
        }

        private static void PanelAyarlariniGuncelle(Panel pnl, int miktar)
        {
            pnl.Width += miktar * 2;
            pnl.Height += miktar * 2;
            pnl.Left -= miktar;
            pnl.Top -= miktar;
        }
        public static void PanelGelismişZoomEfekti(Panel pnl, int buyumePiksel = 10, int hiz = 10)
        {
            // Başlangıç değerlerini saklamak için bir değişken (Timer içinde erişilecek)
            int artis = 0;
            Timer t = new Timer();
            t.Interval = hiz;

            t.Tick += (s, e) =>
            {
                // Fare panelin veya içindeki herhangi bir kontrolün üstünde mi?
                bool fareUstunde = pnl.ClientRectangle.Contains(pnl.PointToClient(Control.MousePosition));

                if (fareUstunde && artis < buyumePiksel)
                {
                    artis++;
                    NesneleriBoyutlandir(pnl, 1); // 1 birim büyüt
                }
                else if (!fareUstunde && artis > 0)
                {
                    artis--;
                    NesneleriBoyutlandir(pnl, -1); // 1 birim küçült
                }
                else if (!fareUstunde && artis == 0)
                {
                    t.Stop();
                }
            };

            // Tetikleyicileri bağla
            pnl.MouseEnter += (s, e) => t.Start();
            BaglaMouseEnter(pnl, t); // İçindeki nesnelere de bağla ki titreme yapmasın
        }

        private static void NesneleriBoyutlandir(Panel pnl, int miktar)
        {
            // 1. Paneli Büyüt/Küçült
            pnl.Width += miktar * 2;
            pnl.Height += miktar * 2;
            pnl.Left -= miktar;
            pnl.Top -= miktar;

            // 2. İçindeki Her Şeyi Orantılı Boyutlandır
            foreach (Control c in pnl.Controls)
            {
                // Konumlarını kaydır (Merkezde kalmaları için)
                c.Left += miktar / 2;
                c.Top += miktar / 2;

                if (c is Label lbl)
                {
                    // Yazıyı büyüt (0.05 birimlik artış font için idealdir)
                    float yeniSize = lbl.Font.Size + (miktar * 0.05f);
                    if (yeniSize > 1) lbl.Font = new Font(lbl.Font.FontFamily, yeniSize, lbl.Font.Style);
                }
                else if (c is PictureBox pb)
                {
                    // Resmi büyüt
                    pb.Width += miktar;
                    pb.Height += miktar;
                    // Resmin bozulmaması için SizeMode'un Zoom olduğundan emin olmalısın
                }
            }
        }

        private static void BaglaMouseEnter(Control anaKontrol, Timer t)
        {
            foreach (Control altKontrol in anaKontrol.Controls)
            {
                altKontrol.MouseEnter += (s, e) => t.Start();
                if (altKontrol.HasChildren) BaglaMouseEnter(altKontrol, t); // İç içe kontroller varsa
            }
        }
    }
}
