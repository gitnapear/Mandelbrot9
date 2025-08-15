
using SNL;
using System.Drawing.Printing;
using System.Windows;
using System.Windows.Interop;
using Brush = System.Drawing.Brush;
using Brushes = System.Drawing.Brushes;
using Color = System.Drawing.Color;
using Pen = System.Drawing.Pen;
using Point = System.Drawing.Point;
using PrintDialog = System.Windows.Forms.PrintDialog;

namespace Mandelbrot9
{
    //////////////////////////////////////////////////////////////////////
    public partial class MainWindow : Window
    {
        private uint pageno = 0;
        private int ixItem;
        private PrinterSettings PS = null;
        private PrintDocument PD = null;
        public bool bPreview = false;
        private StringFormat sfl;
        private StringFormat sfc;
        private StringFormat sfr;
 //       private string sFF = "Courier New";
        private string sVF = "Times New Roman";

//        private System.Drawing.FontStyle fsreg = System.Drawing.FontStyle.Regular;
 //       private System.Drawing.FontStyle fsb = System.Drawing.FontStyle.Bold;
//        private System.Drawing.FontStyle fsi = System.Drawing.FontStyle.Italic;
        private const float emd = 60.0f;
        //================================================================
        public void InitializePrint()
        {
            sfl = new StringFormat(StringFormatFlags.FitBlackBox);
            sfl.LineAlignment = StringAlignment.Center;
            sfc = new StringFormat(sfl);
            sfc.Alignment = StringAlignment.Center;
            sfr = new StringFormat(sfc);
            sfr.Alignment = StringAlignment.Far;
            sfl.LineAlignment = StringAlignment.Near;
            sfl.Alignment = StringAlignment.Near;
            sfr.LineAlignment = StringAlignment.Near;
            sfr.Alignment = StringAlignment.Far;
            sfc.Alignment = StringAlignment.Center;
            sfc.LineAlignment = StringAlignment.Near;
        }
        //================================================================
        private void SetupPrinterCB()
        {
            string sdp, st; int ix, np, i = -1;
            PrintDialog dlg = new PrintDialog();
            PS = dlg.PrinterSettings;
            PD = new PrintDocument();
            sdp = dlg.PrinterSettings.PrinterName;

            PrintersCB.BeginInit();
            PrintersCB.Items.Clear();
            np = PrinterSettings.InstalledPrinters.Count;

            for (i = 0, ix = 0; ix < np; ix++)
            {
                st = PrinterSettings.InstalledPrinters[ix];
                PrintersCB.Items.Add(st);
                if (sdp == st) i = ix;
            }
            if (i >= 0) PrintersCB.SelectedIndex = i;
            PrintersCB.EndInit();
            InitializePrint();
            dlg.Dispose();
        }
        //===================================================================
        private void OnPrinterSetup(object sender, RoutedEventArgs e)
        {
#pragma warning disable CS0168 // The variable 'sp' is declared but never used
            string sp, sPrinter = PrintersCB.SelectedItem.ToString();
#pragma warning restore CS0168 // The variable 'sp' is declared but never used
            if (PS is null) return;
            if (!PS.IsValid)
            {
                System.Windows.MessageBox.Show(PS.PrinterName + " not a valid printer.");
                return;
            }
            WindowInteropHelper helper = new WindowInteropHelper(this);
            if (helper is null) return;
            CSN_Printing.OpenPrinterPropertiesDialog(PS, helper.Handle);
        }
        //==================================================================
        private void OnChangePrinter(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ChangePrinter((string)PrintersCB.SelectedItem);
        }
        //================================================================
        public void ChangePrinter(string sname)
        {
            PS.PrinterName = sname;
        }
        //================================================================
        private PrintPreviewDialog SetupToPrint(bool bLandscape, string DocName)
        {
            PrintPreviewDialog dlg = new PrintPreviewDialog();
            PrintDocument doc = new PrintDocument();
            doc.DocumentName = DocName;
            PS.DefaultPageSettings.Landscape = bLandscape;
            doc.PrinterSettings = PS;
            dlg.Document = doc;

            System.Windows.Forms.Form form = dlg.FindForm();
            form.WindowState = FormWindowState.Maximized;
            form.Text = "To print on " + PS.PrinterName + " click on printer icon on far left.";
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;

            dlg.ShowIcon = false;
            dlg.UseAntiAlias = true;
            ixItem = 0;
            pageno = 0;
            return dlg;
        }
        //================================================================
        private void OnPreview(object sender, RoutedEventArgs e)
        {
            PrintPreviewDialog dlg = SetupToPrint(false, "Mandelbrot");
            PrintDocument doc = dlg.Document;
            doc.PrintPage += new PrintPageEventHandler(PrintMandelPage);
            System.Windows.Forms.DialogResult dr = dlg.ShowDialog();
            doc.Dispose();
            dlg.Dispose();
        }
        //=================================================================
        private void OnPrintImage(object sender, RoutedEventArgs e)
        {
            PrintPreviewDialog dlg = SetupToPrint(true, "Mandelbrot");
            PrintDocument doc = dlg.Document;
            doc.PrintPage += new PrintPageEventHandler(PrintMandelPage);
            System.Windows.Forms.DialogResult dr = dlg.ShowDialog();
            doc.Dispose();
            dlg.Dispose();
        }

        //==================================================================
        private void PrintMandelPage(object sender, PrintPageEventArgs e)
        {
            PrintDocument Doc = sender as PrintDocument;
            bPreview = Doc.PrintController.IsPreview;
            string sdoc = Doc.DocumentName;
            Graphics g = e.Graphics; string st; int ix;
            RectangleF R = e.MarginBounds;
            SizeF hm = new SizeF(e.PageSettings.HardMarginX, e.PageSettings.HardMarginY);
            if (!bPreview) { R.X -= hm.Width; R.Y -= hm.Height; }
            Rectangle rA = new Rectangle((int)R.X, (int)R.Y, (int)R.Width, (int)R.Height);
            int wd = (rA.Width > rA.Height) ? rA.Height : rA.Width;
            ix = rA.Left + (rA.Width - wd) / 2;
            Rectangle rS = new Rectangle(ix, rA.Top, wd, wd);
            Bitmap bmp = mandel.GetBM;
 //           CMandel.NewPalette(bmp,"Primaries");
            g.DrawImage(bmp, rS);
            Font f1 = new Font(sVF, 20, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel);
            Point cp = new Point(rS.Left + rS.Width / 2, rS.Top + rS.Height / 2);
            g.DrawLine(Pens.Black, cp.X, rS.Top, cp.X, rS.Bottom);
            g.DrawLine(Pens.Black, rS.Left, cp.Y, rS.Right, cp.Y);
            st = "Mandelbrot Set Generating Equation: " + mandel.sCurrentEquation;
            PrtHdrFtr(g, rA, hm, st, mandel.ToString(), 0);
            st = mandel.sLR;
            g.DrawString(st, f1, Brushes.Black, cp.X, rS.Top - f1.Size, sfc);
            st = mandel.sBT;
            g.TranslateTransform(rS.Left - f1.Size, cp.Y);
            g.RotateTransform(270.0f);
            g.DrawString(st, f1, Brushes.Black, 0, 0, sfc);
            g.ResetTransform();
            f1.Dispose();
            e.HasMorePages = false;
        }

        //======================================================================
        private void PrtHdrFtr(Graphics g, System.Drawing.Rectangle rA, SizeF hm,
        string sTitle, string subtitle, uint pgno)
        {//header
            string st, sn; PointF cp; SizeF cwd; float dh, x, y;
            const float ppi = 96; char cpy = (char)169;

            System.Windows.Media.ImageSource sgycicon = this.Icon;

            //compute height of font for title
            System.Drawing.FontStyle fs = System.Drawing.FontStyle.Bold;
            System.Drawing.FontStyle fsi = fs | System.Drawing.FontStyle.Italic;
            dh = rA.Y / 5;                  //available print height (assume 1" at top)
            if (dh <= 0) return;                        //safety check
            if (hm.Width < 11) { hm.Width = 11; hm.Height = 11; }

            float raw = rA.Width / 100.0f, wdf;
            cwd = new SizeF(dh * 1.78f / 3.0f, dh * 0.75f);
            Font font = new Font(sVF, cwd.Height, fs, GraphicsUnit.Pixel);
            SizeF szz = g.MeasureString(sTitle, font); //assume 96 pixels/inch
            wdf = szz.Width / ppi;
            if (wdf > raw)
            {
                do
                {
                    float oldsize = font.Size;
                    font = new Font(sVF, font.Size * 0.9f, fs, GraphicsUnit.Pixel);
                    float newsize = font.Size;
                } while ((g.MeasureString(sTitle, font).Width / ppi) > raw);
            }

            y = dh;
            Rectangle rTitle = new Rectangle(rA.Left, (int)(hm.Height), 3 * rA.Width / 6, (int)(y));
            x = (rA.Width - rTitle.Width) / 2;
            rTitle.X = rA.Left + (int)x;
            Bitmap himp = Properties.Resources.Title;
            g.DrawImage(himp, rTitle);
            y = 1.5f * hm.Height + dh;
            cp = new PointF((float)(rA.Left + rA.Width / 2), y);            //midpoint
            Font fonti = new Font(font.FontFamily, font.Height * 0.7f, fsi, GraphicsUnit.Pixel);

            SolidBrush blkBrush = new SolidBrush(Color.Black);
            Pen blkpen = new Pen(Color.Black); blkpen.Width = 1;    //create pen
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            //draw header
            g.DrawString(sTitle, fonti, blkBrush, cp, sf); cp.Y += dh;
            g.DrawString(subtitle, fonti, blkBrush, cp, sf); cp.Y += font.Height;
            fonti.Dispose();
            font.Dispose();

            //create new font for footer
            Font bfont = new Font(font.FontFamily, cwd.Height * 0.9f, fs, GraphicsUnit.Pixel);
            Font smlfont = new Font(font.FontFamily, bfont.Height / 2, fs, GraphicsUnit.Pixel);

            //draw footer
            sn = DateTime.Now.ToLongDateString(); st = sn;
            if (pgno > 0) { sn = pgno.ToString(); st += ", page "; st += sn; }
            cp.Y = rA.Bottom;
            g.DrawString(st, smlfont, blkBrush, cp, sf);
            sfl.LineAlignment = StringAlignment.Near;
            sfr.LineAlignment = StringAlignment.Near;
            g.DrawString(cpy + Info.sCopyright, smlfont, blkBrush, rA.Left, rA.Bottom, sfl);
            st = Info.sTitle + ", version:" + Info.sVersion;
            g.DrawString(st, smlfont, blkBrush, rA.Right, rA.Bottom, sfr);

            //draw border
            blkpen.Width = 1;
            g.DrawRectangle(blkpen, rA);

            //draw SGYC logo in corner
            int iwd = 100, iht = 80;
            float dx = rA.Left - hm.Width, dy = rA.Top - hm.Height;
            x = hm.Width + dx / 2 - iwd / 2;
            y = hm.Height + dy / 2 - iht / 2;
            Rectangle rIC = new Rectangle((int)(x), (int)y, iwd, iht);
            // Create image.
            Bitmap imp = Properties.Resources.Orion;
            g.DrawImage(imp, rIC);

            //same for right side
            x = rA.Right - hm.Width;
            Rectangle rID = new Rectangle((int)x, (int)y, iwd, iht);
            imp = Properties.Resources.M87;
            g.DrawImage(imp, rID);

            Point ulCorner = new Point(100, 100);
            smlfont.Dispose();
            bfont.Dispose();
            sf.Dispose();
            blkBrush.Dispose();
            blkpen.Dispose();
            font.Dispose();
        }
        //................................................................
        private static float DrawHeader(Graphics g, RectangleF rA, Font font, Pen p1, Brush black, float[] colwd, string[] sHeader)
        {
            float x, y; int ix; StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            //draw vertical lines
            x = rA.Left;
            y = rA.Top;
            for (ix = 0; ix < colwd.Length; ix++)
            {
                g.DrawLine(p1, x + colwd[ix], rA.Top, x + colwd[ix], rA.Bottom); x += colwd[ix];
            }
            //draw header
            for (x = rA.Left, ix = 0; ix < colwd.Length; ix++)
            {
                g.DrawString(sHeader[ix], font, Brushes.Black, x + colwd[ix] / 2, y, sf); x += colwd[ix];
            }
            y += font.Height;
            g.DrawLine(p1, rA.Left, y, rA.Right, y);
            return y;

        }
        //......................................................................
        private static float[] GetColVector(float width, float[] pcv)
        {
            float sum = 0; int i;
            float[] v = new float[pcv.Length];
            for (i = 0; i < pcv.Length - 1; i++)
            {
                v[i] = pcv[i] * width;
                sum += v[i];
            }
            v[i] = width - sum; //last element is remaining width
            return v;
        }
    }
}