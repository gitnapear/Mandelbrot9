namespace Mandelbrot9
{
    using System;
    using System.Drawing;
    using System.Windows.Input;

    //====================================================================
    public static class Colormaps
    {
        //.................................................................
        public static Color RGB(int val)
        {
            Color color; int bkg = 255;
            if (val % 3 == 0) color = Color.FromArgb(255, val, bkg, bkg);
            else if (val % 3 == 1) color = Color.FromArgb(255, bkg, val, bkg);
            else color = Color.FromArgb(255, bkg, bkg, val);
            return color;
        }

        //.................................................................
        public static Color QColor(int val)
        {
            Color color; int maxiterations = 256;
            double quotient = 256 * (double)val / (double)maxiterations;
            int qv = (int)quotient;
            if (quotient > 127)
            {
                // Close to the mandelbrot set the color changes from green to white
                //                mapping.setRgbF(color, 1.f, color);
                color = Color.FromArgb(255, 255-qv, 1, qv);
            }
            else
            {
                // Far away it changes from black to green
                //                mapping.setRgbF(0.f, color, 0.f);

                color = Color.FromArgb(255, qv, qv, 255-qv);
            }
            return color;
        }
        //.................................................................

        // Prism color map.  Really quite ugly.
        //.................................................................
        public static Color Prism(int val)
        {
            Color[] prismColors = {
                Color.Red, // R
                Color.Orange, // O
                Color.Yellow, // Y
                Color.Green, // G
                Color.Blue, // B
                Color.Indigo, // I
                Color.Violet}; // V

            return prismColors[val % prismColors.Length];
        }
        // Winter map is mostly greens and blues (you know, icy colors)
        //.................................................................
        public static Color Winter(int val)
        {
            int v = val / (1 + byte.MaxValue);
            int r = v % (1 + byte.MaxValue);
            int g = byte.MaxValue - val;
            int b = val;
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // summer is reds and yellows
        //.................................................................
        public static Color Summer(int val)
        {
            int r = byte.MaxValue - val;
            int g = 128 + r / 2;
            int b = 96;
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // spring is yellows and greens
        //.................................................................
        public static Color Spring(int val)
        {
            int r = byte.MaxValue;
            int g = byte.MaxValue - val;
            int b = val;
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // The rainbow map runs along the outer edge of the HSV color wheel
        //.................................................................
        public static Color Spectrum(int val) { return FromHSV(val, 255, 255); }
        // Pink is logs of pink colors
        //.................................................................
        public static Color Pink(int val)
        {
            int r = (val < 96) ? (14 * val / 9) : (val * 2 / 3 + 85);
            int g = (val < 96) ? (2 * val / 3) : (val < 192) ? (14 * val / 9 - 86) : (2 * val / 3 + 85);
            int b = (val < 192) ? (2 * val / 3) : (2 * val - 256);
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // THe hot colors are reds and oranges.
        //.................................................................
        public static Color Hot(int val)
        {
            int r = (val < 103) ? (5 * val / 2) : 255;
            int g = (val < 103) ? 0 :
                (val < 205) ? 5 * val / 2 - 256 : 255;
            int b = (val < 205) ? 0 :
                (5 * val - 1024);
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // redish / yellow (copper kinds of colors)
        //.................................................................
        public static Color Copper(int val)
        {
            int r = (val < 205) ? (5 * val / 4) : 255;
            int g = 4 * val / 5;
            int b = val / 2;
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // bone is white /blue / beige.
        //.................................................................
        public static Color Bone(int val)
        {
            int r = (val < 192) ? (7 * val / 8) :
                (11 * val / 8 - 96);
            int g = (val < 96) ? (7 * val / 8) :
                (val < 192) ? (29 * val / 24 - 32) :
                (7 * val / 8 + 32);
            int b = (val < 96) ? (29 * val / 24) :
                (7 * val / 8 + 32);
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        // autumn is yellows and reds.
        //.................................................................
        public static Color Autumn(int val)
        {
            int r = 255;
            int g = val;
            int b = 0;
            return Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
        }
        //..................................................................
        // Convert from HSV to RGB.  (Why isn't this in the framework?)
        public static Color FromHSV(int h, int s, int v)
        {
            if ((h == 0)) return Color.Black;
            if (h == byte.MaxValue) return Color.Navy;
            double hue = ((double)h / 255.0 * 360.0) % 360;
            double sat = (double)s / 255.0;
            double val = (double)v / 255.0;

            double blue = 0;
            double green = 0;
            double red = 0;

            if (sat == 0) { red = green = blue = val; }
            else
            {
                // Divide the color wheel into 5 sectors
                double sectorPos = hue / 60;
                int sectorNumber = (int)Math.Floor(sectorPos);
                double fractionalSector = (sectorPos - sectorNumber);
                double p = val * (1 - sat);
                double q = val * (1 - (sat * fractionalSector));
                double t = (val * (1 - (sat * (1 - fractionalSector))));
                switch (sectorNumber)
                {
                    case 0:
                        red = val;
                        green = t;
                        blue = p;
                        break;

                    case 1:
                        red = q;
                        green = val;
                        blue = p;
                        break;

                    case 2:
                        red = p;
                        green = val;
                        blue = t;
                        break;

                    case 3:
                        red = p;
                        green = q;
                        blue = val;
                        break;

                    case 4:
                        red = t;
                        green = p;
                        blue = val;
                        break;

                    case 5:
                        red = val;
                        green = p;
                        blue = q;
                        break;
                }
            }
            return Color.FromArgb(255, (byte)(red * 255), (byte)(green * 255), (byte)(blue * 255));
        }
    }
}
