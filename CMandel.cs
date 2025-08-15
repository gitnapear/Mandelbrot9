//    using System.Windows.Media;
using SNL;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Xml.Serialization;
using Color = System.Drawing.Color;
using MessageBox = System.Windows.Forms.MessageBox;
using Point = System.Drawing.Point;
using SD = System.Drawing;
using Size = System.Drawing.Size;

namespace Mandelbrot9
{
    public partial class MainWindow : Window
    {
        //////////////////////////////////////////////////////////////////////
        [Serializable]
        [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
        public class MSQ
        {               //Mandelbrot square
            private const string pe = "g4"; //"0.0000000000E+00";
            private double x;               //left side
            private double y;               //lower 
            private double side;            //width  height of square
            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            public MSQ(double left, double top, double wd) { x = left; y = top; side = wd; }
            //==================================================================
            public MSQ NewMSQ(Rect sq, ushort res)
            {
                double dx = x + side * sq.X / res;
                double bot = sq.Y + sq.Width;
                double yht = res - bot;
                double dy = y + side * yht / res;
                double sd = side * sq.Width / res;
                MSQ ans = new MSQ(dx, dy, sd);
                return ans;
            }
            //==================================================================
            public double Side { get { return side; } }
            public double Lft { get { return x; } }
            public double Top { get { return y + side; } }
            public double Rgt { get { return x + side; ; } }
            public double Bot { get { return y; } }
            public CSNplex CenterPoint { get { return new CSNplex(x + side / 2.0, y + side / 2.0); } }
            public override string ToString()
            {
                return "[X=" + x.ToString(pe) + ",Y=" + y.ToString(pe) + ",w=" + side.ToString(pe) + ']';
            }
            //---------------------------------------------------------------------
            private string GetDebuggerDisplay() => ToString();

        }
        //////////////////////////////////////////////////////////////////////////
        [Serializable]
        public class CMandel
        {           //holds a Mandelbrot object
            private const double E = Math.E;
            private const double PI = Math.PI;
            private const double MxAmp = 2 * PI;            //max amplitude for threshold
            private int equationix = 0;                 //index of generating equation
            public const uint Iteration = 1 + byte.MaxValue;//default iteration 256
            public const float ppi = 360.0f;            //resolution of image
            public MSQ newMSQ(Rect sq, ushort res) => msq.NewMSQ(sq, res);
            //================================================================
            public delegate uint NI(SNL.CSNplex C, uint Depth);
            ////////////////////////////////////////////////////////////////////
            protected class CNI //holds the method for iteration count, with its text 
            {
                public NI Calc;
                private string sformula = "xxx";
                private string scomment = "...";
                public string sFormula { get { return sformula; } }
                public string sComment { get { return scomment; } }
                public CNI(NI nix, string sf) { Calc = nix; sformula = sf; }
                public CNI(NI nix, string sf, string sc) { Calc = nix; sformula = sf; scomment = sc; }
            }
            //.................................................................
            public static int nGenEquations { get { return niA.Length; } }
            //..................................................................
            public static string sGenEQ(int ix) { return (ix < niA.Length) ? niA[ix].sFormula : "???"; }
            //..................................................................
            private static CNI[] niA = {
        new CNI(ni0,"f(z) = z**2 + C","Conventional Mandelbrot"),
        new CNI(ni13,"f(z) = z**3 + C"),
        new CNI(ni14,"f(z) = z**4 + C"),
        new CNI(ni15,"f(z) = z**5 + C"),
        new CNI(ni16,"f(z) = z**6 + C"),
        new CNI(ni17,"f(z) = z**7 + C"),
        new CNI(ni18,"f(z) = z**8 + C"),
        new CNI(ni19,"f(z) = z**64 + C"),
        new CNI(ni20,"f(z) = ln(z) + E + C"),
        new CNI(ni21,"f(z) = sin(z) + C"),
        new CNI(ni22,"f(z) = cos(z) + C"),
        new CNI(ni23,"f(z) = tan(z) + C"),
        new CNI(ni24,"f(z) = (z**2+C)/(Z**2-C)"),
        new CNI(ni9,"f(z) = exp(z) - C"),
        new CNI(ni25,"f(z) = exp(-z) + C"),
        new CNI(ni26,"f(z) = exp(z) + C"),
        new CNI(ni27,"f(z) = (exp(z)+(exp(-z))/2"),
        new CNI(ni1,"f(z) = z**3-z**2+z+C"),
        new CNI(ni2,"f(z) = (4*z**5 + C)/(5*z**4)"),
        new CNI(ni3,"f(z) = z**2-z + C"),
        new CNI(ni4,"f(z) = z**3 + z**2 - z + C"),
        new CNI(ni5,"f(z)=(1+C)*z - z**2"),
        new CNI(ni6,"f(z) = z**3/(1+C*z**2)"),
        new CNI(ni7,"f(z) = (z-1)*(z+0.5)*(z**2-1)-C"),
        new CNI(ni8,"f(z)=(z**2+1+C)/(z**2-1-C)"),
        new CNI(ni10,"f(z) =  z-1+C*exp(-z)"),
        new CNI(ni11,"f(z) =  C*z-1+C*exp(-z)"),
        new CNI(ni12,"f(z) =  C*z*ln(z)"),
        new CNI(ni28,"f(z) = z**3-2*z**2+4*z+C"),
        new CNI(ni29,"f(z)= z**2 - z + C")
        };
            //................................................................
            private Bitmap BM = null;               //depth must be 256
            private uint res = 0;                   //resolution (bytes/row)
            private MSQ msq;                        //Mandelbrot Square (X,Y,Width)
            private byte[][] A = null;              //A[row][col]
            private int[] H = null;                 //histogram
            private int mxH = 0;                    //maximum historgram value
            private const string pe = "g6";
            //===============================================================
            private void Initialize(int ixequ, Rect sq, uint resolution) => Initialize(ixequ, sq.Left, sq.Top, sq.Width, resolution);
            private void Initialize(int ixequ, double lft, double bot, double width, uint resolution)
            {
                res = resolution;
                res = 954;
                int depth = Byte.MaxValue;
                msq = new MSQ(lft, bot, width);
                if (res == 0) A = null;
                A = new byte[res][];
                for (int irow = 0; irow < res; irow++) A[irow] = new byte[res];
                H = new int[1 + depth];
                equationix = ixequ;
                Generate(ixequ);
                BM = GenBitMap(A);
            }
            //constructors++++++++++++++++++++++++++++++++++++++++++++++++++++
            public CMandel() { }
            public CMandel(Rect R, uint resolution, int ix) { Initialize(ix, sq0.Left, sq0.Y, sq0.Width, Resolution); }
            public CMandel(Rect R, ushort Res, int ix) { Initialize(ix, R, Res); }
            //            public CMandel(Rect R, uint Res, int ix) { Initialize(ix, R.X, R.Bottom, R.Width, Res); }
            public CMandel(double lft, double bot, double width, uint Res, int ix) { Initialize(ix, lft, bot, width, Res); }
            public CMandel(double width, uint Res, int ix) { Initialize(ix, -width / 2, -width / 2, width, Res); }
            public CMandel(MSQ m, int ix) { Initialize(ix, m.Lft, m.Bot, m.Side, res); }
            public override string ToString()
            {
                string stmsq = (msq == null) ? "(msq==null)" : msq.ToString();
                return "ll:" + stmsq + " [res x depth]=[" + res.ToString("N0") + 'x' + Depth.ToString("N0") + ']';
            }
            public string ToToolTip()
            {
                return msq.ToString() + "\nRes=" + res.ToString("N0") +
                " pixels.\nDepth=" + Depth.ToString("N0") + " iterations.";
            }
            //................................................................
            public uint Resolution { get { return res; } }
            //===============================================================
            public int Depth => Byte.MaxValue + 1;
            public double Left => msq.Lft;
            public double Top => msq.Top;
            public double Right => msq.Rgt;
            public double Bottom => msq.Bot;
            public string sLR => '(' + Left.ToString(pe) + ',' + Right.ToString(pe) + ")";
            public string sBT => '(' + Bottom.ToString(pe) + "," + Top.ToString(pe) + ")";
            public double Span { get { return msq.Side; } }
            public MSQ Square { get { return msq; } }
            public Bitmap GetBM { get { return (BM != null) ? BM : BM = GenBitMap(); } }
            public int[] Histogram { get { return H; } }
            public int MaxHistogram { get { return mxH; } }
            public byte GetValue(int icol, int irow) { if ((icol >= res) || (irow >= res)) return 0; return A[irow][icol]; }
            public int GenEqIndex { get { return equationix; } set { if (value < nGenEquations) equationix = value; } }
            public string sCurrentEquation { get { return sGenEQ(equationix); } }
            public CSNplex CenterPoint { get { return msq.CenterPoint; } }
            //================================================================
            public CSNplex PT2xy(Point loc, Size sz, out double x, out double y)//converts e.location to x,y Mandelbrot plane coordinates 
            { return PT2xy(loc, sz, Square, out x, out y); }
            //................................................................
            public static CSNplex PT2xy(Point loc, Size sz, MSQ sq, out double x, out double y)
            {
                double dx = (double)loc.X / (double)sz.Width;
                double dy = (double)(sz.Height - loc.Y) / (double)sz.Height;
                x = sq.Lft + sq.Side * dx;
                y = sq.Bot + sq.Side * dy;
                return new CSNplex(x, y);
            }
            public Rect GetMRect(Point loc, Rect rect, uint res) => GetMRect(rect, Square, res);
            //..................................................................
            public static Rect GetMRect(Rect r, MSQ sq, uint reso)  //get mandelbrot rectangle
            {
                double x, y, side, pc;
                MSQ mSQ = sq;
                pc = r.X / reso;
                x = sq.Lft + sq.Side * pc;
                pc = (reso - r.Y) / reso;
                y = sq.Bot + sq.Side * pc;
                side = sq.Side * (r.Width / reso);
                Rect ans = new Rect(x, y, side, side);
                return ans;
            }
            //================================================================
            public Rect FromChild(CMandel cm, int scale)
            {       //converts a mandelbrot scale area to pixel rect width=WD
                double dx, dy, x, y, wd, sc = (double)scale;
                MSQ nSQ = cm.Square;
                dx = (nSQ.Lft - Square.Lft);
                dy = (nSQ.Bot - Square.Bot);
                x = sc * dx / msq.Side;
                y = sc * (1.0 - (nSQ.Side + dy) / msq.Side);
                wd = sc * nSQ.Side / msq.Side;
                return new Rect(x, y, wd, wd);
            }
            //================================================================
            public byte GetIter(Point loc, Size sz, out int ix, out int iy)
            {
                double x, y;

                PT2xy(loc, sz, out x, out y);
                ix = (int)(res * (x - msq.Lft) / msq.Side);
                iy = (int)(res * (y - msq.Bot) / msq.Side);
                if (ix >= res) ix -= 1;
                if (iy >= res) iy -= 1;
                return A[iy][ix];
            }
            //================================================================
            public void Generate(int ixequ) //generates matrix A with 0-255 values for res x res matrix size
            {
                NI calc = niA[ixequ].Calc;      //select equation
                int i, ix, iy, yi; double start, inc; Byte u, uu;      //A[col,row] A[0,0] is in lower left hand corner of MSQ
                if (A == null) return;
                double x, y, near;
                uint minv = Byte.MaxValue;
                for (i = 0; i < H.Length; i++) H[i] = 0;   //zero out histogram
                start = msq.Side / (2.0 * res);
                near = start * 2;
                inc = msq.Side / (double)res;
                string six = sGenEQ(equationix);
                //start at lower left
                SNL.CSNplex z;
                z = new SNL.CSNplex(0, 0);
                u = (byte)calc(z, minv);
                //do rows
                for (iy = 0; iy < res; iy++)
                {
                    yi = (int)res - iy - 1; //reverse y index 
                    for (ix = 0; ix < res; ix++)
                    {
                        x = msq.Lft + start + inc * ix;
                        y = msq.Bot + start + inc * iy;
                        z = new CSNplex(x, y);
                        uu = (byte)calc(z, minv);
                        //if (Near(x, 0.5, near)) u = 1;
                        //else if (Near(x, 1, near)) u = 1;
                        //else if (Near(x, 0, near)) u = 1;
                        //                       if (u == uu) uu = 2;
                        A[yi][ix] = uu;
                        H[u] += 1;
                        if (H[u] > mxH) mxH = H[u];
                    }
                }
            }
            //================================================================
            private Bitmap GenBitMap() { return GenBitMap(A); }
            //================================================================
            public bool BinaryWrite(BinaryWriter bw)
            {
                bw.Write(res);
                bw.Write(Depth);
                bw.Write(msq.Lft);
                bw.Write(msq.Bot);
                bw.Write(msq.Side);

                //write out Mandelbrot array
                for (int row = 0; row < res; row++)
                {
                    for (int col = 0; col < res; col++)
                    {
                        byte v = A[row][col];
                        bw.Write(v);
                    }
                }
                return true;
            }
            //===========compute Mandelbrot value for this SNL.CSNplex point
            //public delegate uint NI(SNL.CSNplex C, uint Depth);
            public uint ni(CSNplex C, uint depth) //# of iterations for point C
            {
                int ix = (equationix < niA.Length) ? equationix : 0;
                NI calc = niA[ix].Calc; //get procedure with delegate NI
                return calc(C, depth);
            }
            //................................................................
            public static CSNplex zB1 = new SNL.CSNplex(-1.0, 0.0);
            //................................................................
            public static int BA2I(byte[] BA, int offset)   //Little Endian packing byte array to int value
            {
                int ans = 0, i, len = BA.Length;
                for (i = 0; i < 4; i++) ans |= (offset < len) ? (BA[offset++] << (i * 8)) : 0;
                return ans;
            }
            //................................................................
            public static Bitmap GenBitMap(byte[][] A)
            {   //creates a new bitmap and fills in values in A
                if (A == null) return null;
                int IAlen = 0, ix, irow, icol, len, v, res = A.GetLength(0);
                Bitmap BM = null; int[] IA = null;
                try
                {
                    BM = new Bitmap(res, res, SD.Imaging.PixelFormat.Format8bppIndexed);   //use indexed, 256 deep
                }
                catch (Exception exp)
                {
                    string se = "Couldn't allocate new bitmap with resolution = "
                        + res.ToString("f4")
                        + "/n Error: " + exp.Message;
                    System.Windows.MessageBox.Show(se);
                    return null;
                }
                try
                {
                    //transfer 8 bit index values to image via LockBits
                    len = (int)Math.Ceiling((double)res / 4);
                    IA = new int[res * len];
                    IAlen = IA.Length;
                    Rectangle rect = new Rectangle(0, 0, res, res);
                    System.Drawing.Imaging.BitmapData bmpData =
                        BM.LockBits(rect, ImageLockMode.ReadWrite, BM.PixelFormat);
                    IntPtr ptr = bmpData.Scan0;     // Get the address of the first line
                    ix = 0;
                    for (irow = 0; irow < res; irow++)
                    {   //start at lower
                        byte[] Row = A[irow];
                        for (icol = 0; icol < res; icol += 4)
                        {   //start at left side
                            v = CMandel.BA2I(Row, icol);
                            IA[ix++] = v;
                        }
                    }
                    System.Runtime.InteropServices.Marshal.Copy(IA, 0, bmpData.Scan0, IA.Length);
                    BM.UnlockBits(bmpData);
                    //				CMandel.Grayscale(BM);
                }
                catch (Exception exp)
                {
                    string se = exp.Message + "\nstack: " + exp.StackTrace;
                    MessageBox.Show(se, "***Error***");
                    return null;
                }
                NewPalette(BM, "Primaries");
                return BM;
            }
            //.................................................................
            public static bool Near(double v, double w, double e)
            {
                double d = v - w; if (d < 0) d = -d;    //make pos
                return (d < e);
            }
            //................................................................
            private static string[] spalettes = {"Random","Spectrum","Primaries","QColors","SteppedGray",
            "Grayscale","RedYellow","GreenBlue","YellowMagenta","YellowGreen","Copper","Prism" };
            //................................................................
            public static string[] sPalettes { get { return spalettes; } }
            //................................................................
            public static ColorPalette NewPalette(Bitmap BM, string s)
            {
                switch (s)
                {
                    case "Primaries": Primaries(BM); break;
                    case "Random": RandomColors(BM); break;
                    case "Spectrum": Spectrum(BM); break;
                    case "Grayscale": Grayscale(BM); break;
                    case "GreenBlue": Winter(BM); break;
                    case "RedYellow": Autumn(BM); break;
                    case "YellowMagenta": Spring(BM); break;
                    case "YellowGreen": Summer(BM); break;
                    case "Copper": Copper(BM); break;
                    case "QColors": QColors(BM); break;
                    case "SteppedGray":
                    default: SteppedGray(BM); break;
                }
                //make sure entries[255] is black
                BM.Palette.Entries[255] = SD.Color.Black;
                BM.Palette.Entries[0] = SD.Color.White;
                return BM.Palette;
            }
            //..................................................................
            public static void Saturated(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int hue, sat = byte.MaxValue, val = byte.MaxValue;

                for (hue = 1; hue < byte.MaxValue; hue++)
                    palette.Entries[hue] = Colormaps.FromHSV(hue * 359 / byte.MaxValue, sat, val);
                palette.Entries[0] = SD.Color.Black;
                //              palette.Entries[hue] = SD.Color.Black;
                BM.Palette = palette;
            }
            //................................................................
            public static void SteppedGray(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int mxv = byte.MaxValue + 1, len = palette.Entries.Length;
                for (int ix = 0; ix < len; ix++)
                {
                    byte v = (byte)(ix % mxv);
                    byte c = (byte)(((ix & 1) > 0) ? (byte.MaxValue - v) : mxv);
                    palette.Entries[ix] = SD.Color.FromArgb(255, c, c, c);
                }
                BM.Palette = palette;
            }
            //................................................................
            public static void RandomColors(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                int ix;
                for (ix = 1; ix < len - 2; ix++) palette.Entries[ix]
                        = SD.Color.FromArgb(255, rand.Next(256), rand.Next(256), rand.Next(256));
                palette.Entries[len - 1] = SD.Color.Black;
                palette.Entries[0] = SD.Color.DarkBlue;
                BM.Palette = palette;
            }
            //................................................................
            public static void Grayscale(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                for (int ix = 0; ix < len; ix++)
                {
                    byte c = (byte)(byte.MaxValue - (ix % (byte.MaxValue + 1)));
                    palette.Entries[ix] = SD.Color.FromArgb(255, c, c, c);
                }
                palette.Entries[len - 1] = SD.Color.Black;
                palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void Winter(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                palette.Entries[len - 1] = SD.Color.Black;
                palette.Entries[0] = SD.Color.White;
                for (int i = 1; i < len - 1; i++) palette.Entries[i] = Colormaps.Winter(i);
                palette.Entries[len - 1] = SD.Color.Black; palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void Autumn(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                palette.Entries[len - 1] = SD.Color.Black;
                palette.Entries[0] = SD.Color.White;
                for (int i = 1; i < len - 1; i++) palette.Entries[i] = Colormaps.Autumn(i);
                palette.Entries[len - 1] = Color.Black; palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void Summer(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                palette.Entries[len - 1] = Color.Black;
                palette.Entries[0] = Color.White;
                for (int i = 1; i < len - 1; i++) palette.Entries[i] = Colormaps.Summer(i);
                palette.Entries[len - 1] = Color.Black; palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void Spring(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                for (int i = 1; i < len - 1; i++) palette.Entries[i] = Colormaps.Spring(i);
                palette.Entries[len - 1] = Color.Black; palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void Spectrum(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                for (int ix, i = 1; i < len - 2; i++)
                {
                    Random rand = new Random();
                    rand.Next(255);
                    ix = rand.Next(255);
                    palette.Entries[i] = Colormaps.Spectrum(ix);
                }
                palette.Entries[0] = Color.Navy;
                palette.Entries[1] = Color.LightGray;   //debug
                                                        //                palette.Entries[2] = Color.DarkRed;
                palette.Entries[len - 1] = Color.Black;
                //               palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void Pink(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                for (int i = 1; i < len - 1; i++) palette.Entries[i] = Colormaps.Pink(i);
                palette.Entries[len - 1] = Color.Black;
                palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //................................................................
            public static void QColors(Bitmap BM)
            {
                if (BM is null) return;
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                for (int i = 1; i < len - 2; i++) palette.Entries[i] = Colormaps.QColor(i);
                palette.Entries[0] = Color.DarkBlue;
                palette.Entries[len - 1] = Color.Black;
                BM.Palette = palette;

            }
            //.................................................................
            public static void Primaries(Bitmap BM)
            {
                if (BM is null) return;
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                for (int i = 1; i < len - 2; i++) palette.Entries[i] = Colormaps.RGB(i);
                palette.Entries[0] = Color.Blue;
                palette.Entries[len - 1] = Color.Black;
                BM.Palette = palette;
            }
            //................................................................s
            public static void Copper(Bitmap BM)
            {
                ColorPalette palette = BM.Palette;
                int len = palette.Entries.Length;
                palette.Entries[len - 1] = Color.Black;
                palette.Entries[0] = Color.White;
                for (int i = 1; i < len - 1; i++) palette.Entries[i] = Colormaps.Copper(i);
                palette.Entries[len - 1] = Color.Black;
                palette.Entries[0] = Color.White;
                BM.Palette = palette;
            }
            //.............compute Mandelbrot value for this SNL.CSNplex point
            private static uint ni0(SNL.CSNplex z0, uint depth) //# of iterations for z0
            {
                uint ix = 0; SNL.CSNplex z = z0;
                //                    if ((z.r > lbad) && (z.r < rbad) && (z.i > bbad) && (z.i < tbad)) return depth;
                do
                {
                    z = z * z + z0;
                    if ((z.Amp >= 2)) return ix;
                } while (ix++ < (depth));
                return depth;
            }
            private static uint ni1(SNL.CSNplex C, uint depth)  //f(z) = z**3-z**2+z+C
            {
                uint ix = 0; SNL.CSNplex z1, z2, z = 0;
                do
                {
                    z1 = CSNplex.Cpower(z, 3); if (!z1.isValid) return ix;
                    z2 = z * z; if (!z2.isValid) return ix;
                    z = z1 - z2 + z + C;
                    if ((!z.isValid) || (z.Amp >= MxAmp)) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni2(SNL.CSNplex C, uint depth)//f(z) = (4*z**5 + C)/(5*z**4)
            {
                uint ix = 0; SNL.CSNplex z = C, z4, z5;
                do
                {
                    z4 = CSNplex.Cpower(z, 4); if (!z4.isValid) return ix;
                    z5 = z * z4;
                    z = (4 * z4 + C) / (5 * z5);
                    if ((!z.isValid) || (z.Amp >= MxAmp)) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni3(SNL.CSNplex C, uint depth) //"f(z) = z**2-z + C
            {
                uint ix = 0; SNL.CSNplex z = C;
                do { z = z * z - z - C; if ((!z.isValid) || (z.Amp >= MxAmp)) return ix; } while (ix++ < depth);
                return depth;
            }
            private static uint ni4(SNL.CSNplex C, uint depth) //f(z) = z**3 + z**2 - z + C
            {
                uint ix = 0; SNL.CSNplex z3, z2, z = C;
                do
                {
                    z2 = z * z; if (!z2.isValid) return ix;
                    z3 = z * z2; if (!z3.isValid) return ix;
                    z = z3 + z2 - z + C;
                    if ((!z.isValid) || (z.Amp >= MxAmp)) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni5(SNL.CSNplex C, uint depth)//f(z)=(1+C)*z - z**2
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = (1 + C) * z - z * z;
                    if ((!z.isValid) || (z.Amp >= MxAmp)) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni6(SNL.CSNplex C, uint depth) //f(z) = z**3/(1+C*z**2)
            {
                uint ix = 0; SNL.CSNplex z1, z2, z = C;
                do
                {
                    z2 = z * z; if (!z2.isValid) return ix;
                    z1 = (1 + C * z2); if (!z1.isValid) return ix;
                    if (z1.Amp == 0.0) return ix;
                    z = z2 * z / z1;
                    if ((!z.isValid) || (z.Amp >= MxAmp)) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni7(SNL.CSNplex C, uint depth) //f(z) = (z-1)*(z+0.5)*(z**2-1)-C
            {
                uint ix = 0; SNL.CSNplex z = 0, c5 = new CSNplex(0.5);
                do
                {
                    z = (z - 1) * (z + c5) * (z * z - 1) - C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni8(SNL.CSNplex C, uint depth) //f(z)=(z**2+1+C)/(z**2-1-C)
            {
                uint ix = 0; SNL.CSNplex z2, z1, z = C;
                do
                {
                    z2 = z * z;
                    z1 = z2 - 1 - C;
                    if (z1.Amp == 0.0) return ix;
                    z = (z2 + 1 + C) / z1;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < (depth));
                return depth;
            }
            private static uint ni9(SNL.CSNplex C, uint depth) //f(z) = exp(z) - C
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = CSNplex.Cexp(z) - C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni10(SNL.CSNplex C, uint depth) //f(z) =  z-1+C*exp(-z)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = z - 1 + C * CSNplex.Cexp(-z);
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni11(SNL.CSNplex C, uint depth) //f(z) =  C*z-1+C*exp(-z)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = C * z - 1 + C * CSNplex.Cexp(-z);
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni12(SNL.CSNplex C, uint depth) //f(z) =  C*z*ln(z);
            {
                uint ix = 0; SNL.CSNplex lnz, z = C;
                do
                {
                    lnz = CSNplex.Cln(z);
                    if (!lnz.isValid) return ix;
                    z = C * z * lnz;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni13(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,3)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 3) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni14(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,4)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 4) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni15(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,5)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 5) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni16(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,6)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 6) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni17(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,7)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 7) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni18(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,8)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 8) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni19(SNL.CSNplex C, uint depth) //f(z) = Cpower(z,64)
            {
                uint ix = 0; SNL.CSNplex z = 0;
                do
                {
                    z = CSNplex.Cpower(z, 64) + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni20(SNL.CSNplex C, uint depth) //f(z) = ln(z) + E +_C
            {
                uint ix = 0; SNL.CSNplex zln, z = C;
                do
                {
                    zln = CSNplex.Cln(z);
                    if (!zln.isValid) return ix;
                    z = zln + E + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni21(SNL.CSNplex C, uint depth) //(fz) = C + sin(z)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = CSNplex.CSin(z) + C;
                    if (!z.isValid) return ix;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni22(SNL.CSNplex C, uint depth) //(fz) = C + cos(z)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = CSNplex.CCos(z) + C;
                    if (!z.isValid) return ix;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni23(CSNplex C, uint depth) //f(z) = C + tan(z)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = CSNplex.CTan(z) + C;
                    if (!z.isValid) return ix;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni24(CSNplex C, uint depth) //f(z) - (z**2 + C)/(z**2 - C)
            {
                uint ix = 0; SNL.CSNplex z2, num, dem, z = C;
                do
                {
                    z2 = z * z;
                    num = z2 * C;
                    dem = z2 - C;
                    if (dem.Amp == 0) return ix;
                    z = num / dem;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni25(CSNplex C, uint depth) //f(z) = C + exp(-x)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = CSNplex.Cexp(-z);
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni26(CSNplex C, uint depth) //f(z) = C + exp(x)
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = CSNplex.Cexp(z);
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni27(CSNplex C, uint depth) //f(z) = C + (exp(-x) + exp(x))/2.0
            {
                uint ix = 0; SNL.CSNplex z1, z2, z = C;
                do
                {
                    z1 = CSNplex.Cexp(z);
                    z2 = CSNplex.Cexp(-z);
                    z = (z1 + z2) / 2.0;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni28(CSNplex C, uint depth) //f(z) = z**3-2*z**2+4*z+C
            {
                uint ix = 0; SNL.CSNplex z2, z3, z = C;
                do
                {
                    z2 = z * z;
                    z3 = z * z2;
                    z = z3 - 2.0 * z2 + 4 * z + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }
            private static uint ni29(CSNplex C, uint depth) //f(z)= z**2 - z + C;
            {
                uint ix = 0; SNL.CSNplex z = C;
                do
                {
                    z = z * z - z + C;
                    if (z.Amp >= MxAmp) return ix;
                } while (ix++ < depth);
                return depth;
            }

        }   //end class
            ///////////////////////////////////////////////////////////////////
        public class CMiter
        {
            private string sformula;
            public delegate uint Miter(object O, CSNplex C, uint depth);
            public Miter nix;                               //instance of delegate
            protected virtual uint ni(CSNplex C, uint Depth) { return (nix == null) ? Depth : nix(this, C, Depth); }
            public CMiter(string sFormula) { sformula = sFormula; }
            //		public CMiter(string sFormula,uint f(CSNplex C,uint d)){sformula=sFormula; nix += f;}
        }

        //////////////////////////////////////////////////////////////////////
        [Serializable]
        public class CColorTable    //used for palette manipulation
        {
            public int tag = 0;
            private Color[] A;
            //================================================================
            private void init()                     //internal initialization - set to black
            {
                A = new Color[256];
                for (int ix = 0; ix < A.Length; ix++) A[ix] = Color.Black;
            }
            //================================================================
            public int Length { get { return A.Length; } }
            public CColorTable() { init(); tag = 0; }
            public CColorTable(int tagix) { init(); tag = tagix; }
            public Color this[int ix]
            {
                get { return (ix < A.Length) ? A[ix] : Color.Black; }
                set { if (ix < A.Length) A[ix] = value; }
            }
            public Color color(int ix) { return this[ix]; }
            //===============================================================
            public void ToPalette(ref ColorPalette palette)
            {
                for (int ix = 0; ix < palette.Entries.Length; ix++) palette.Entries[ix] = this[ix];
            }
            //................................................................
            public static CColorTable FromPalette(ColorPalette palette) //copy colors from palette into new CColorTable object
            {
                CColorTable ct = new CColorTable();
                int ix = 0;
                while ((ix < palette.Entries.Length) && (ix < ct.Length))
                { ct[ix] = palette.Entries[ix]; ix += 1; }
                while (ix < ct.Length) ct[ix++] = Color.DarkBlue;
                return ct;
            }
        };
        //////////////////////////////////////////////////////////////////////
        [Serializable]
        public class CManList : List<CMandel>
        {
            private const int TWidth = 32;
            private uint res = CMandel.Iteration;
            private string _path;

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            public CManList() {  }
            public CManList(uint resolution) { Initialize(resolution); }
            //================================================================
            private void Initialize(uint reso)
            {
                res = reso;
                _path = string.Empty;
            }
            //================================================================

            private bool TCB() { return false; }
            public uint Res { get { return res; } private set { res = value; } }
            public string Path => _path;
            public int nMandels => Count;
            //================================================================
            public bool Remove(uint ix)
            {
                int oldcount = Count;
                int i = 1 + (int)ix;
                while (Count > i) this.RemoveAt(i);
                return (Count != oldcount);
            }
            //================================================================
            public CMandel GetTop() { return (Count > 0) ? this[Count - 1] : null; }
            public CMandel Get(uint ix) { return (ix < Count) ? this[(int)ix] : null; }
            public CMandel TopCM { get { return (Count == 0) ? null : this[Count - 1]; } }
            //..................................................................
            //===============================================================
            public bool SaveAsXML(string path) => XMLSerialize(this, path);
            //................................................................
            public static bool XMLSerialize(CManList list, string sPath)
            {
                if (list == null) return false;
                bool bOK = false;
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(CManList));
                    TextWriter writer = new StreamWriter(sPath);
                    xs.Serialize(writer, list);
                    writer.Close();
                    bOK = true;
                    list._path = sPath;
                }
                catch (Exception exp)
                {
                    string se = "Error while XML Serializing CManList "
                        + "\nError: " + exp.Message
                        + "\nStack: " + exp.StackTrace;
                    MessageBox.Show(se);
                    bOK = false;
                }
                finally
                {
                   
                }
                return bOK;
            }
            //................................................................
            public static CManList XMLDeSerialize(string sPath)
            {
                if (!File.Exists(sPath)) return null;
                CManList list = null; FileStream fs = null; string se;
                try
                {
                    fs = new FileStream(sPath, FileMode.Open, FileAccess.Read, FileShare.None);
                    XmlSerializer xs = new XmlSerializer(typeof(CManList));
                    list = (CManList)xs.Deserialize(fs);
                    fs.Close();
                    list._path = sPath;
                }
                catch (Exception exp)
                {
                    list = null;
                    se = "Error while deserializing XML file:\n"
                        + sPath
                        + "\nError: " + exp.Message
                        + "\nStack: " + exp.StackTrace;
                    MessageBox.Show(se);
                }
                finally
                {
                    if (fs != null) fs.Dispose();
                }
                return list;
            }
        }   //end class
    }
}

