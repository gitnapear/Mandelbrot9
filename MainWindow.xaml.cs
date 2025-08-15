using SNL;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;
using Point = System.Windows.Point;

namespace Mandelbrot9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
#if DEBUG
        public bool bDebug = true;
#else
		public bool bDebug = false;
#endif
        public double QuarterlyRate;
        public SNL.CSN_Asm Info = null;
        public SNL.CSN_Security security = null;
        public int RenderTier = 0;
        public string sDir;
        public CManList mlist = null;
        public CMandel mandel = null;
        public ushort resolution;
        public double CanvasSide = 0;
        public bool bOn = false;
        public Rect sq;
        public static Rect sq0 = new Rect(-2, -1.5, 3, 3);  //initial range
        public Rect sq1 = new Rect(-0.8223, -0.6053, 0.2846, 0.2846);
        public Point IPoint;
        public Point C0Pt;
        public Bitmap C0bmp;
        public MSQ nmsq = null;
        public System.Drawing.Imaging.ColorPalette curpal = null;
        //................................................................
        public static Random rand ;

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public MainWindow()
        {
            InitializeComponent();
        }
        //=================================================================
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Info = new CSN_Asm(Assembly.GetExecutingAssembly());
            security = new CSN_Security();
            sDir = security.sExeDirectory;

            bool b = security.isAdministrator; string st;
            RenderTier = (RenderCapability.Tier >> 16);
            st = Info.sTitle + " ver " + Info.sVersion + ", for " + security.sUser +
           ", Render Tier " + RenderTier.ToString("D")
           + ", " + (Info.Is64 ? "64" : "32") + "-bit "
          + (bDebug ? " -Debug-" : "-Release-");

            rand = new Random(1019);
            this.Title = st;
            //do status bar
            int i, nc = SBR.Items.Count;
            double wd = SBR.ActualWidth / nc;
            for (i = 0; i < nc; i++)
            {
                TextBlock t = (TextBlock)SBR.Items[i];
                if (t is null) continue;
                t.Width = wd;
                t.TextAlignment = TextAlignment.Left;
                t.FontFamily = new System.Windows.Media.FontFamily("New Times Roman");
                t.FontWeight = FontWeights.Bold;
            }
            SetupPrinterCB();
            //setup comboboxs
            int neq = CMandel.nGenEquations;
            EQUCB.BeginInit();
            EQUCB.Items.Clear();
            for (i = 0; i < neq; i++)
            {
                st = CMandel.sGenEQ(i);
                EQUCB.Items.Add(st);
            }
            EQUCB.EndInit();
            EQUCB.SelectedIndex = 0;

            //setup palettes
            string[] pals = CMandel.sPalettes;
            int npal = pals.Length;
            PalCB.BeginInit();
            PalCB.Items.Clear();
            for (i = 0; i < npal; i++)
            {
                st = pals[i];
                PalCB.Items.Add(st);
            }
            PalCB.EndInit();
            PalCB.SelectedIndex = 0;

            //setup new mandel
            resolution = (ushort)C0.ActualWidth;
            mlist = new CManList(resolution);
            mandel = new CMandel(sq0, resolution, EQUCB.SelectedIndex);
            mlist.Add(mandel);
            C0bmp = mandel.GetBM;
            string sp = (string)PalCB.SelectedItem;
            curpal = C0bmp.Palette; 
            Display();
        }
        //================================================================
        private void OnQuit(object sender, RoutedEventArgs e)
        {
            Close();

        }
        //===================================================================
        private void Display()
        {
            DrawCanvas(C0);
            DrawPalette(Pal);
            DrawImageList(ImList);

            MandelTB.Text = "Mandel = " + mandel.Square.ToString();
            S5.Text = "Manlist has " + mlist.Count.ToString("n0") + " entries.";
        }
        //====================================================================
        private void OnNew(object sender, RoutedEventArgs e)
        {
            sq.Width = 0;
            Rect rect = new Rect(0, 0, resolution, resolution);
            mandel = new CMandel(sq0, resolution, EQUCB.SelectedIndex);
            mlist = new CManList(resolution);
            C0bmp = mandel.GetBM;
            string sp = (string)PalCB.SelectedItem;
            CMandel.NewPalette(C0bmp, sp);
            mlist.Add(mandel);
            Display();
        }
        //======================================================================
        private void OnC0move(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (mandel is null) { S1.Text = "mandel is null"; return; }
            int sp = (int)mandel.Resolution;
            System.Windows.Point pt = e.GetPosition(C0);
            int value = mandel.GetValue((int)pt.X, sp - (int)pt.Y);

            if (e.LeftButton == MouseButtonState.Pressed && sq.Width > 0)
            {
                sq.X = pt.X; sq.Y = pt.Y;
            }
            else if (e.RightButton == MouseButtonState.Pressed)
            {
                if (pt.X != sq.Left || pt.Y != sq.Top)
                {
                    double wd = sq.Left - pt.X;
                    if (wd < 0) wd = -wd;
                    sq.Width = wd; sq.Height = wd;
                    System.Drawing.Color color = Colormaps.QColor(value);
                }
                else
                {
                    sq = new Rect(pt.X, pt.Y, 0, 0);
                }
            }
            double X = GetPos(mandel.Left, mandel.Right, CanvasSide, pt.X);
            double Y = GetPos(mandel.Top, mandel.Bottom, CanvasSide, pt.Y);
            S1.Text = '(' + pt.X.ToString("f0") + ',' + pt.Y.ToString("f0") + ')'
                + "=>[" + X.ToString("f6") + ',' + Y.ToString("f6") + ']'
                + " value: " + value.ToString("000");
            if (sq.Width > 0) Display();
        }
        //==================================================================
        private void OnC0Down(object sender, MouseButtonEventArgs e)
        {
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                OnNextMandel(null, null);
                return;
            }
            if (e.LeftButton == MouseButtonState.Pressed && sq.Width > 0) return;
            if (e.RightButton != MouseButtonState.Pressed) return;
            C0Pt = e.GetPosition(C0);
            if (sq.Width == 0 || !sq.Contains(C0Pt)) sq = new Rect(C0Pt.X, C0Pt.Y, 0, 0);
            bOn = true;
            Display();
        }
        //===============================================================
        private void OnNextMandel(object sender, RoutedEventArgs e)
        {
            if (sq.Width == 0) return;
            MSQ msq = mandel.Square;
            MSQ nmsq = mandel.newMSQ(sq, resolution);
            S3.Text = msq.ToString();
            mandel = new CMandel(nmsq, EQUCB.SelectedIndex);
            mlist.Add(mandel);
            C0bmp = mandel.GetBM;
            string sp = PalCB.SelectedItem.ToString();
            CMandel.NewPalette(C0bmp, sp);
            DrawPalette(Pal);
            sq.Width = 0;
            Display();
        }
        //=======================================================================
        private void OnWheel(object sender, MouseWheelEventArgs e)
        {
            OnNextMandel(null, null);
        }
        //====================================================================
        private void ONequchanged(object sender, SelectionChangedEventArgs e)
        {
            sq.X = 0;
            sq.Y = 0;
            sq.Width = resolution;
            OnNextMandel(null, null);
        }
        //=====================================================================
        private void OnRandomPalette(object sender, RoutedEventArgs e)
        {
            C0bmp = mandel.GetBM;
            CMandel.NewPalette(C0bmp, "Random");
            sq.Width = 0;
            Display();
        }
        //====================================================================
        private void OnPalchanged(object sender, SelectionChangedEventArgs e)
        {
            if (mandel is null) return;
            string sp = PalCB.SelectedItem.ToString();
            C0bmp = mandel.GetBM;
            curpal = CMandel.NewPalette(C0bmp, sp);
//            sq.Width = 0;
            Display();
        }
        //================================================================
        private void OnC0Up(object sender, MouseButtonEventArgs e)
        {
            if (sq.Width == 0) return;
            MSQ msq = mandel.Square;
            MSQ nmsq = msq.NewMSQ(sq, resolution);
            S4.Text = nmsq.ToString();
            bOn = false;
            Display();
        }
        //===================================================================
        double GetPos(double a, double b, double wd, double x) => a + (b - a) * x / wd;
        //===================================================================
        private void C0KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            DrawingCanvas dc = sender as DrawingCanvas;
            if (e.Key != Key.Enter) return;
            MSQ msq = mandel.Square;
            MSQ nmsq = msq.NewMSQ(sq, resolution);
            S4.Text = nmsq.ToString();
            bOn = false;
            Display();
        }
        //===================================================================
        private void OnBack(object sender, RoutedEventArgs e)
        {
            S4.Text = string.Empty;
            if (mlist.Count < 2) return;
            mandel = mlist[mlist.Count - 2];
            mlist.RemoveAt(mlist.Count - 1);
            C0bmp = mandel.GetBM;
            string sp = PalCB.SelectedItem.ToString();
            CMandel.NewPalette(C0bmp, sp);
            sq.Width = 0;
            Display();
        }
        //====================================================================
        private void OnAbout(object sender, RoutedEventArgs e)
        {
            AboutBox1 box = new AboutBox1();
            box.ShowDialog();
        }
        //======================================================================
        private void OnSaveAsXML(object sender, RoutedEventArgs e)
        {
            if(mlist is null) return;
            SaveFileDialog dlg = new();
            dlg.AddExtension = true;
            dlg.DefaultExt = ".xml";
            dlg.Filter = "XML file (*.xml)|*.xml|Any File (*.*)|*.*";
            dlg.Title = "Enter XML file name:";
            dlg.FileName = CSNUtil.yymmdd(DateTime.Now) + " Mandelbrot";
            if(dlg.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
            string path = dlg.FileName;
            mlist.SaveAsXML(path);
        }
        //======================================================================
        private void OnAdj(object sender, RoutedEventArgs e)
        {
            if(mlist is null) return;
            Button B = sender as Button;
            if (B is null) return;
            MSQ msq = mandel.Square;


        }
    }
}