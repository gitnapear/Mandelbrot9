using SNL;
using System.Drawing.Imaging;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using FlowDirection = System.Windows.FlowDirection;
using FontStyle = System.Windows.FontStyle;
using Pen = System.Windows.Media.Pen;
using Point = System.Windows.Point;
using Size = System.Drawing.Size;

namespace Mandelbrot9
{
    public partial class MainWindow : Window
    {
        public Size szCanvas;

        private FontStyle FSN = FontStyles.Normal;
        private FontStyle FSI = FontStyles.Italic;

        public CultureInfo CI = CultureInfo.GetCultureInfo("en-us");
        public FlowDirection FD = FlowDirection.LeftToRight;
        public Typeface TR = new Typeface("Times New Roman");
        public Rect CR = new Rect();
        //=================================================================
        private void DrawCanvas(DrawingCanvas DC)
        {
            DC.ClearAllVisuals();
            DrawingVisual V = new DrawingVisual();
            DrawingContext dc = V.RenderOpen();

            Pen p1 = new Pen(Brushes.Black, 2);
            double wd = DC.ActualHeight;
            CanvasSide = wd;
            if (DC.ActualWidth < wd) wd = DC.ActualWidth;
            Rect R = new Rect(0, 0, wd, wd);
            Point cp = new Point(R.Left + R.Width / 2, R.Top + R.Height / 2);
            double radius = R.Width / 2;
            dc.DrawRectangle(Brushes.White, null, R);   //make background white
            Bitmap bmp = mandel.GetBM;
            bmp.Palette = curpal;
            ColorPalette temp = bmp.Palette;
            string ps = PalCB.SelectedItem.ToString();
            S3.Text = ps;
 //           CMandel.NewPalette(bmp, ps);
            BitmapImage img = CBMI.Bitmap2Image(bmp, ImageFormat.Jpeg);
            dc.DrawImage(img, R);

            //overlay rectangle of interest
            System.Windows.Media.SolidColorBrush sbr = new SolidColorBrush(Color.FromArgb(64, 0, 0, 180));
            if (sq.Width > 0) dc.DrawRectangle(sbr, p1, sq);
            dc.Close();
            DC.AddVisual(V);
        }
        //===============================================================
        private void DrawImageList(DrawingCanvas imList)
        {
            imList.ClearAllVisuals();
            DrawingVisual V = new DrawingVisual();
            DrawingContext dc = V.RenderOpen();

            double x, y; int ix = mlist.Count;
            if (ix == 0) return;
            double wd = ImList.ActualWidth;
            double ht, hht = ImList.ActualHeight;
            ht = hht / wd;
            //            hht = ht - wd;
            int nimages = (int)(ht);
            nimages = imList.Count;
            Pen p1 = new Pen(Brushes.White, 1);
            for (ix = 0; ix < mlist.Count; ix++)
            {
                x = 0.0;
                y = hht - wd * (ix + 1);
                if (y < 0) break;
                Rect ir = new Rect(x, y, wd, wd);
                dc.DrawRectangle(Brushes.White, null, ir);   //make background white
                Bitmap bmp = mlist[ix].GetBM;
                string ps = PalCB.SelectedItem.ToString();
//                CMandel.NewPalette(bmp, ps);
                BitmapImage img = CBMI.Bitmap2Image(bmp, ImageFormat.Jpeg);
                dc.DrawImage(img, ir);
            }
            dc.Close();
            imList.AddVisual(V);
        }
        //================================================================
        public void DrawPalette(DrawingCanvas PA)
        {
            PA.ClearAllVisuals();
            DrawingVisual V = new DrawingVisual();
            DrawingContext dc = V.RenderOpen();
            double wd = PA.ActualWidth;
            Brush br = Brushes.Red;
            Pen pn = new(br, 1);
            double x = 0, y, dy = PA.ActualHeight / 256;
            ColorPalette cpl = mandel.GetBM.Palette;
            for (int ix = 0; ix < 256; ix++)
            {
                y = dy * (ix + 1);
                Rect r = new Rect(x, y, wd, wd);
                System.Drawing.Color sb = mandel.GetBM.Palette.Entries[ix];
                System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(255, sb.R, sb.G, sb.B);
                SolidColorBrush sbb = new SolidColorBrush(color);
                dc.DrawRectangle(sbb, pn, r);
            }
            dc.Close();
            PA.AddVisual(V);
        }
        //================================================================
        private void DrawMandel(DrawingContext dc, Rect R)
        {
            BitmapImage img = CBMI.Bitmap2Image(C0bmp, ImageFormat.Jpeg);
            dc.DrawImage(img, R);
        }
        //=================================================================
        private void DrawText(DrawingContext dc, Point pt, string sText, int FontSize)
        {
            DrawText(dc, pt, sText, FontSize, FontStyles.Normal, Brushes.Black, TextAlignment.Center);
        }
        //=================================================================
        private void DrawText(DrawingContext dc, Point pt, string sText, double FontSize, FontStyle FS, Brush br, TextAlignment txtalign)
        {
            FormattedText FT = new FormattedText(sText, CI, FD, TR, FontSize, br, 12);
            FT.SetFontStyle(FS);
            FT.TextAlignment = txtalign;
            dc.DrawText(FT, new System.Windows.Point(pt.X, pt.Y - FontSize / 2));
        }
        //=================================================================
        private void DrawCross(DrawingContext dc, Rect R, Brush BR)    //draw cross lines
        {
            Pen pen = new Pen(BR, 1.0);
            dc.DrawLine(pen, new Point(0, 0), new Point(R.Right, R.Bottom));
            dc.DrawLine(pen, new Point(0, R.Bottom), new Point(R.Right, 0));
        }
        //=================================================================
        private void DrawMark(DrawingContext dc, Point P, Pen pen)    //draws a mark
        {
            const double delta = 4.0;
            Point p1 = new Point(P.X - delta, P.Y), p2 = new Point(P.X + delta, P.Y);
            dc.DrawLine(pen, p1, p2);
            dc.DrawLine(pen, new Point(P.X, P.Y - delta), new Point(P.X, P.Y + delta));
        }

    }
}
