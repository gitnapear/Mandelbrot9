using Mandelbrot9;
using SNL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Mandelbrot9
{
    /// <summary>
    /// Interaction logic for SplashScreen.xaml
    /// </summary>
    public partial class SplashScreen : Window
    {
#if DEBUG
        public bool bDebug = true;
#else
		public bool bDebug = false;
#endif
        DispatcherTimer dT = new DispatcherTimer();
        public CSN_Security Security = null;
        public CSN_Asm Info = null;

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public SplashScreen()
        {
            try
            {
                InitializeComponent();
                Info = new CSN_Asm(Assembly.GetExecutingAssembly());
                Security = new CSN_Security();
                dT.Tick += new EventHandler(dT_tick);
                int delay = bDebug ? 1 : 5;
                dT.Interval = new TimeSpan(0, 0, delay);
                dT.Start();
            }
            catch (Exception ex)
            {
                string se = "Error in startup.  /nError code: " + ex.Message;
                System.Windows.MessageBox.Show(se);
            }
        }
        //===============================================================
        private void dT_tick(object sender, EventArgs e)
        {
            MainWindow W = new MainWindow();
            W.Show();
            dT.Stop();
            this.Close();
        }
        //===============================================================
        private void OnSplashLoaded(object sender, RoutedEventArgs e)
        {
            char cpy = (char)169;
            BitmapImage bitmapImage = new BitmapImage();
            SplashImage.Width = bitmapImage.DecodePixelWidth = 800;
            // Natural px width of image source.
            // You don't need to set Height; the system maintains aspect ratio, and calculates the other
            // dimension, as long as one dimension measurement is provided.
            ImageSource ixm =
            CBMI.Bitmap2Image(Properties.Resources.Mandelbrot, System.Drawing.Imaging.ImageFormat.Jpeg);
            double wd = ixm.Width;
            SplashImage.Source = ixm;

            string  st = Info.sTitle
            + " version " + Info.sVersion
            + ", Tier " + (RenderCapability.Tier >> 16).ToString("d")
            + ", " + cpy + Info.sCopyright;
            InfoTB.Text = st;
        }
    }
}
