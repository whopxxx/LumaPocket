using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class Orbit
    {
        const int Width = 320, Height = 240;

        // Smooth noise with a different orientation at each octave.
        sealed class Dust
        {
            readonly double[] field = new double[128 * 128];

            public Dust(Random seed)
            {
                for (int i = 0; i < field.Length; i++) field[i] = seed.NextDouble() * 2 - 1;
            }

            public double Sample(double x, double y)
            {
                int a = (int)Math.Floor(x), b = (int)Math.Floor(y);
                x -= a;
                y -= b;
                x *= x * (3 - 2 * x);
                y *= y * (3 - 2 * y);
                int left = a & 127, right = (a + 1) & 127;
                int top = (b & 127) << 7, bottom = ((b + 1) & 127) << 7;
                return (field[top + left] * (1 - x) + field[top + right] * x) * (1 - y)
                     + (field[bottom + left] * (1 - x) + field[bottom + right] * x) * y;
            }

            public double Cloud(double x, double y)
            {
                double n = 0, amplitude = 0.5;
                for (int i = 0; i < 6; i++)
                {
                    n += Sample(x, y) * amplitude;
                    double u = 1.71 * x + 1.27 * y;
                    y = 1.71 * y - 1.27 * x;
                    x = u;
                    amplitude *= 0.62;
                }
                return n;
            }
        }

        static double Falloff(double value) { return Math.Exp(-value * value); }
        static double Unit(double value) { return Math.Max(0, Math.Min(1, value)); }
        static int Pixel(double r, double g, double b)
        {
            return unchecked((int)0xff000000) | ((int)Math.Min(255, Math.Max(0, r)) << 16)
                     | ((int)Math.Min(255, Math.Max(0, g)) << 8) | (int)Math.Min(255, Math.Max(0, b));
        }

        static void Star(int[] pixels, int cx, int cy, double power)
        {
            for (int i = -8; i <= 8; i++)
            for (int j = -8; j <= 8; j++)
            {
                int p = (cy + j) * Width + cx + i, color = pixels[p];
                double d = Math.Sqrt(i * i + j * j);
                double light = Math.Exp(-d * .44) * 35 + Falloff(d / .86) * 170;
                if (i == 0 || j == 0) light += Math.Exp(-d * .65) * 104;
                light *= power;
                pixels[p] = Pixel(((color >> 16) & 255) + .77 * light,
                                  ((color >> 8) & 255) + .88 * light, (color & 255) + light);
            }
        }

        public static Bitmap Paint()
        {
            var rnd = new Random(275);
            var dust = new Dust(rnd);
            var pixels = new int[Width * Height];
            for (int x = 0; x < Width; x++)
            {
                double u = x - 184, dx = x - 235;
                double horizon = 476 - Math.Sqrt(340 * 340 - u * u);
                double sunrise = Falloff(dx / 62);
                for (int y = 0; y < Height; y++)
                {
                    double h = y - horizon, dy = y - 138;
                    double r, g, b;
                    double grain = rnd.NextDouble() - 0.5;
                    if (h < 0)
                    {
                        // Broken diagonal band of interstellar dust.
                        double n = dust.Cloud(x * .022, y * .027);
                        double lane = y - 179 + .00198 * x * x + n * 15;
                        double veil = Falloff(lane / 31) + .6 * Falloff(lane / 9);
                        double cloud = veil * Math.Max(0, .6 + n + .55 * dust.Cloud(x * .07, y * .08));
                        double night = .28 + .72 * Unit((x - 208) / 86 + (y - 88) / 52);
                        double nebula = night * (cloud * 49 + 6 * n);
                        double haze = Math.Exp(h / 34) * (.72 + n * .43);
                        r = 7 + nebula * (.77 + .42 * n) + haze * 29;
                        g = 8 + nebula * .52 + haze * 31;
                        b = 23 + nebula * 1.66 + haze * 120;
                        if (rnd.NextDouble() < .014 + cloud * .042)
                        {
                            double brightness = Math.Pow(rnd.NextDouble(), 3) * (66 + night * 99) + 10;
                            r += brightness * .86;
                            g += brightness * .89;
                            b += brightness;
                        }

                        double aurora = Math.Exp(h / 12) * (1.06 + .2 * n);
                        double edge = Math.Exp(h / 2.4);
                        r += aurora * (53 + 128 * sunrise) + 102 * edge;
                        g += aurora * (32 + 29 * sunrise) + 135 * edge;
                        b += aurora * (137 - 92 * sunrise) + 170 * edge;
                    }
                    else
                    {
                        // Compress the cloud tops in perspective toward the limb.
                        double z = Math.Sqrt(h * (680 - h));
                        double s = u * .038, t = z * .052;
                        double n = dust.Cloud(s, t);
                        double w = dust.Cloud(s + .8 * n, t - .95 * n);
                        double land = Unit(.28 + 1.5 * w + grain * .22);
                        double light = Math.Exp(-h / 23) * (.16 + land * 1.2);
                        double reflection = Falloff(dx / (14 + .35 * h)) * light;
                        double edge = Math.Exp(-h / 3.2);
                        r = 5 + light * (39 + 58 * sunrise) + 76 * reflection + 61 * edge;
                        g = 7 + light * (35 + 11 * sunrise) + 46 * reflection + 71 * edge;
                        b = 18 + light * (134 - 46 * sunrise) + 39 * reflection + 145 * edge;
                        // Scattered settlements on the dark side.
                        double city = Falloff((n + grain * .08) / .04) * Falloff((h - 22) / 16)
                                    * Unit((grain - .16) * 3) * Unit((dust.Sample(s * 1.5, t * 2) + .22) * 3);
                        r += city * 182;
                        g += city * 117;
                        b += city * 62;
                    }

                    // Sun just clearing the limb, with broad scattered light and a horizontal flare.
                    double d = Math.Sqrt(dx * dx + dy * dy);
                    double glow = Math.Exp(-d / 35) * Math.Exp(-Math.Max(0, h) / 5);
                    double core = Math.Exp(-d / 9);
                    double flare = Falloff(dy / .95) * Math.Exp(-Math.Abs(dx) / 32);
                    double rim = Falloff((h + .2) / .94);
                    r += 185 * glow + 275 * core + 115 * flare + 114 * rim + grain * 4;
                    g += 49 * glow + 220 * core + 70 * flare + 95 * rim + grain * 4;
                    b += 28 * glow + 37 * core + 65 * flare + 81 * rim + grain * 4;
                    pixels[y * Width + x] = Pixel(r, g, b);
                }
            }

            Star(pixels, 273, 29, 1.03);
            Star(pixels, 251, 48, .57);
            Star(pixels, 294, 97, .69);
            Star(pixels, 36, 144, .85);
            Star(pixels, 148, 117, .52);
            Star(pixels, 61, 11, .51);
            var result = new Bitmap(Width, Height, PixelFormat.Format32bppArgb);
            var data = result.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.WriteOnly, result.PixelFormat);
            try { Marshal.Copy(pixels, 0, data.Scan0, pixels.Length); }
            finally { result.UnlockBits(data); }
            return result;
        }
    }
}
