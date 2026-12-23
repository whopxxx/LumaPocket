using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Luma
{
    // Motion is a function of time, so dropped frames and scene changes do
    // not accumulate work. The only shared state is the fixed particle seed.
    internal static class Effects
    {
        public static readonly string[] Names = {
            "无特效", "飘雪", "细雨", "流星", "萤火虫", "樱花",
            "极光", "魔法星尘", "海底气泡", "复古扫描线", "烟花"
        };

        struct Seed
        {
            public float X, Y, Size, Phase;
        }

        static readonly Seed[] Seeds = MakeSeeds();
        static Seed[] MakeSeeds()
        {
            var rng = new Random(739);
            var seeds = new Seed[80];
            for (int i = 0; i < seeds.Length; i++)
                seeds[i] = new Seed { X = (float)rng.NextDouble(), Y = (float)rng.NextDouble(),
                    Size = (float)rng.NextDouble(), Phase = (float)(rng.NextDouble() * Math.PI * 2) };
            return seeds;
        }

        static float Sin(double a) { return (float)Math.Sin(a); }
        static float Cos(double a) { return (float)Math.Cos(a); }
        static float Cycle(double t) { return (float)(t - Math.Floor(t)); }

        // Graphics state and brushes are local to the draw, including for thumbnail rendering.
        public static void Draw(Graphics g, int id, int frame, int accent, int strength)
        {
            if (id < 1 || id >= Names.Length || strength <= 0) return;
            var state = g.Save();
            try
            {
                g.SetClip(new Rectangle(0, 0, 320, 240), CombineMode.Intersect);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingMode = CompositingMode.SourceOver;
                using (var brush = new SolidBrush(Color.White))
                using (var pen = new Pen(Color.White))
                {
                    var fx = new Painter(g, brush, pen, frame * 0.25, accent, Math.Min(strength, 100) * .01f);
                    switch (id)
                    {
                        case 1: fx.Snow(); break;
                        case 2: fx.Rain(); break;
                        case 3: fx.Meteors(); break;
                        case 4: fx.Fireflies(); break;
                        case 5: fx.Petals(); break;
                        case 6: fx.Aurora(); break;
                        case 7: fx.Stardust(); break;
                        case 8: fx.Bubbles(); break;
                        case 9: fx.Scanlines(); break;
                        case 10: fx.Fireworks(); break;
                    }
                }
            }
            finally { g.Restore(state); }
        }

        sealed class Painter
        {
            readonly Graphics g;
            readonly SolidBrush brush;
            readonly Pen pen;
            readonly double t;
            readonly int accent;
            readonly float opacity;

            public Painter(Graphics g, SolidBrush brush, Pen pen, double t, int accent, float opacity)
            {
                this.g = g;
                this.brush = brush;
                this.pen = pen;
                this.t = t;
                this.accent = accent;
                this.opacity = opacity;
                pen.StartCap = pen.EndCap = LineCap.Round;
            }

            Color Tint(int rgb, float alpha)
            {
                int a = Math.Max(0, Math.Min(255, (int)(alpha * opacity + .5f)));
                return Color.FromArgb((a << 24) | (rgb & 0xffffff));
            }

            static int Mix(int a, int b)
            {
                return ((a & 0xfefefe) >> 1) + ((b & 0xfefefe) >> 1);
            }

            void Dot(int c, float alpha, float x, float y, float r)
            {
                brush.Color = Tint(c, alpha);
                g.FillEllipse(brush, x - r, y - r, r * 2, r * 2);
            }

            void Glow(int c, float a, float x, float y, float r)
            {
                Dot(c, a * .065f, x, y, r * 4.2f);
                Dot(c, a * .16f, x, y, r * 2.45f);
                Dot(c, a * .5f, x, y, r * 1.3f);
                Dot(Mix(c, 0xffffff), a, x, y, r * .75f);
            }

            void Stroke(int c, float alpha, float width)
            {
                pen.Color = Tint(c, alpha);
                pen.Width = width;
            }

            public void Snow()
            {
                for (int i = 0; i < 68; i++)
                {
                    Seed s = Seeds[i];
                    float z = s.Size;
                    float x = 338 * s.X - 9 + 10 * Sin(.47 * t + s.Phase) + 5 * Sin(.73 * t);
                    float y = 258 * Cycle(s.Y + t * (.028 + .053 * z)) - 9;
                    if (i % 11 != 0)
                    {
                        Dot(0xeaf8ff, 95 + 140 * z, x, y, .65f + 1.15f * z);
                        continue;
                    }
                    Dot(0xd8faff, 22, x, y, 5);
                    Stroke(0xf5fcff, 210, 1.1f);
                    for (int j = 0; j < 3; j++)
                    {
                        double angle = s.Phase + j * Math.PI / 3 + t * .4;
                        float dx = (3 + z) * Cos(angle), dy = (3 + z) * Sin(angle);
                        g.DrawLine(pen, x - dx, y - dy, x + dx, y + dy);
                    }
                }
            }

            public void Rain()
            {
                for (int i = 0; i < 74; i++)
                {
                    Seed s = Seeds[i];
                    float y = 268 * Cycle(s.Y + t * (.145 + .17 * s.Size)) - 18;
                    float x = 398 * s.X - 7 - y * .25f;
                    float h = 5 + 10 * s.Size;
                    Stroke(0xcce9ff, 65 + 96 * s.Size, .8f + .3f * s.Size);
                    g.DrawLine(pen, x, y, x - .25f * h, y + h);
                }
                for (int i = 0; i < 11; i++)
                {
                    Seed s = Seeds[i + 18];
                    float v = Cycle(s.Y + t * .56), r = 2 + 12 * v;
                    float x = 320 * s.X, y = 158 + 81 * s.Size;
                    Stroke(0xdff9ff, 150 * (1 - v), 1);
                    g.DrawEllipse(pen, x - r, y - .22f * r, 2 * r, .44f * r);
                }
            }

            public void Meteors()
            {
                int ice = Mix(accent, 0xdaecff);
                for (int i = 0; i < 32; i++)
                {
                    Seed s = Seeds[i];
                    Dot(0xf6faff, 116 + 52 * Sin(t + s.Phase), 320 * s.X, 200 * s.Y, .55f + s.Size * .6f);
                }
                for (int i = 0; i < 4; i++)
                {
                    double clock = t / 12 + i * .25 + .1;
                    float v = Cycle(clock) * 2.15f;
                    if (v >= 1) continue;
                    int lane = ((int)Math.Floor(clock) * 3 + i * 5) % 19;
                    float x = 356 - v * 420;
                    float y = -25 + lane * 7 + v * 142;
                    float a = 250 * Sin(Math.PI * v);
                    Stroke(ice, a * .12f, 5.4f);
                    g.DrawLine(pen, x, y, x + 33, y - 11.17f);
                    for (int j = 1; j <= 10; j++)
                    {
                        float px = x + (j - 1) * 7, py = y - (j - 1) * 2.37f;
                        Stroke(ice, a * (11 - j) * .1f, 2.1f - j * .115f);
                        g.DrawLine(pen, px, py, px + 7, py - 2.37f);
                    }
                    Glow(0xe8f8ff, a, x, y, 2.4f);
                }
            }

            public void Fireflies()
            {
                int lime = Mix(accent, 0xe3ff4a);
                for (int i = 0; i < 23; i++)
                {
                    Seed s = Seeds[i];
                    float x = s.X * 316 + 13 * Cos(.5 * t + s.Phase) + 5 * Sin(.87 * t + i);
                    float y = 25 + 195 * s.Y + 8 * Sin(.8 * t + s.Phase) + 12 * Sin(.23 * t + i);
                    float glow = .5f + .5f * Sin(t * (1 + s.Size * .7) + i);
                    Glow(i % 3 == 0 ? lime : 0xf1ff73, 48 + 207 * glow, x, y, 1.1f + s.Size * 1.85f);
                }
            }

            public void Petals()
            {
                using (var petal = new GraphicsPath())
                {
                    petal.AddBezier(0, 4, -2.9f, 1.8f, -5, -6, -1.1f, -4);
                    petal.AddLine(-1.1f, -4, 0, -2.8f);
                    petal.AddBezier(0, -2.8f, 3.2f, -7.3f, 5.3f, .4f, 0, 4);
                    petal.CloseFigure();
                    for (int i = 0; i < 26; i++)
                    {
                        Seed s = Seeds[i];
                        float y = Cycle(s.Y + t * (.028 + .038 * s.Size)) * 262 - 11;
                        float x = s.X * 394 - 18 - y * .22f + 14 * Sin(t * .89 + i);
                        float z = .6f + .84f * s.Size;
                        float fold = .28f + .72f * Math.Abs(Sin(.83 * t + s.Phase));
                        var state = g.Save();
                        g.TranslateTransform(x, y);
                        g.RotateTransform(84 * Sin(t * .72 + i) + 32);
                        g.ScaleTransform(z * fold, z);
                        brush.Color = Tint(i % 3 == 0 ? 0xff91ae : 0xffdbe3, 164 + 87 * s.Size);
                        g.FillPath(brush, petal);
                        Stroke(0xff729c, 155, 1);
                        g.DrawLine(pen, 0, 3.4f, 0, .4f);
                        g.Restore(state);
                    }
                }
            }

            public void Aurora()
            {
                // Build two folded curtains from translucent ribbons. Layers thin out
                // towards the sky, keeping the foreground below the horizon clear.
                const int n = 65;
                var edge = new PointF[n];
                var height = new float[n];
                var stripe = new PointF[n * 2];
                for (int k = 0; k < 2; k++)
                {
                    int c = k == 0 ? Mix(accent, 0x9776ff) : 0x5affc4;
                    for (int i = 0; i < n; i++)
                    {
                        float y = 39 + 34 * k + 23 * Sin(i * .108 + t * .39 + k * 2.3)
                            + 9 * Sin(i * .23 - t * .46 + k) + 4 * Sin(i * .55 + t * .25);
                        edge[i] = new PointF(i * 5, y);
                        stripe[i] = edge[i];
                        height[i] = 3.4f + 1.4f * Sin(.31 * i + t * .34) + .9f * Sin(i * 1.95 + k);
                    }
                    for (int j = 1; j <= 17; j += 2)
                    {
                        for (int i = 0; i < n; i++)
                        {
                            float h = j * height[i];
                            stripe[n * 2 - 1 - i] = new PointF(edge[i].X + h * .18f, edge[i].Y - h);
                        }
                        brush.Color = Tint(c, (k == 0 ? 11 : 16) * (1 - j / 24f));
                        g.FillPolygon(brush, stripe);
                    }
                    Stroke(c, 33, 4.5f);
                    g.DrawLines(pen, edge);
                    Stroke(Mix(0xffffff, c), 102, 1.2f);
                    g.DrawLines(pen, edge);
                }
            }

            public void Stardust()
            {
                var points = new PointF[8];
                for (int i = 0; i < 79; i++)
                {
                    Seed s = Seeds[i];
                    float x = Cycle(s.X + t * .043) * 350 - 15;
                    float y = 125 + 46 * Sin(.021 * x + t * .44)
                        + 12 * Sin(.04 * x - t * .41) + (s.Y - .5f) * 75;
                    float a = .5f + .5f * Sin(t * 1.43 + i);
                    int c = i % 3 == 0 ? 0xffe6a1 : Mix(0xffffff, accent);
                    if (i % 5 != 0)
                    {
                        Dot(c, 62 + a * 145, x, y, .5f + s.Size * .72f);
                        continue;
                    }
                    float r = 1.6f + a * (3.8f + 2 * s.Size);
                    for (int j = 0; j < 8; j++)
                    {
                        double angle = j * Math.PI / 4 + .27 * Sin(t + i);
                        float d = j % 2 == 0 ? r : .28f * r;
                        points[j] = new PointF(x + .76f * Cos(angle) * d, y + Sin(angle) * d);
                    }
                    Dot(c, a * 36, x, y, r);
                    brush.Color = Tint(c, 135 + 120 * a);
                    g.FillPolygon(brush, points);
                    Dot(0xffffff, 230, x, y, 1);
                }
            }

            public void Bubbles()
            {
                int c = Mix(0x91e8ff, accent);
                for (int i = 0; i < 19; i++)
                {
                    Seed s = Seeds[i];
                    float v = Cycle(s.Y + t * (.028 + .047 * s.Size));
                    float x = 320 * s.X + 8 * Sin(t + s.Phase);
                    float y = 262 - 287 * v;
                    float r = (2.5f + 8.6f * s.Size * s.Size) * (.86f + .25f * v);
                    Dot(0x66c5ff, 21, x, y, r);
                    Stroke(0x9be6ff, 145, .9f);
                    g.DrawEllipse(pen, x - r, y - r, 2 * r, 2 * r);
                    Stroke(0xf0fffe, 230, 1.35f);
                    g.DrawArc(pen, x - .76f * r, y - .76f * r, 1.52f * r, 1.52f * r, 201, 50);
                    Stroke(c, 156, 1.2f);
                    g.DrawArc(pen, x - .82f * r, y - .82f * r, 1.64f * r, 1.64f * r, 20, 54);
                    if (i % 3 == 0) Dot(0xe0faff, 154, x + r + 2, y + r + 3, 1.45f);
                }
            }

            public void Scanlines()
            {
                g.SmoothingMode = SmoothingMode.None;
                brush.Color = Tint(0x070c14, 64);
                for (int y = 1; y < 240; y += 3)
                    g.FillRectangle(brush, 0, y, 320, 1);
                int row = (int)(Cycle(t * .073) * 324) - 42;
                int c = Mix(0x99f7de, accent);
                for (int i = -31; i <= 31; i++)
                {
                    brush.Color = Tint(c, 46 * (1 - Math.Abs(i) / 32f));
                    g.FillRectangle(brush, 0, row + i, 320, 1);
                }
                brush.Color = Tint(c, 75);
                g.FillRectangle(brush, 0, row, 320, 1);
            }

            public void Fireworks()
            {
                for (int i = 0; i < 3; i++)
                {
                    double clock = t / 9 + i / 3.0 + .15;
                    float v = Cycle(clock) * 2;
                    if (v >= 1) continue;
                    int seed = ((int)Math.Floor(clock) * 7 + i * 13) % 51;
                    float x = 48 + 112 * i + Seeds[seed].X * 32 - 16;
                    float y = 47 + 80 * Seeds[seed].Y;
                    int c = i == 0 ? 0xffae73 : i == 1 ? Mix(accent, 0xffffff) : 0xff90bd;
                    if (v < .25f)
                    {
                        float h = (1 - 4 * v) * (1 - 4 * v);
                        float py = y + (256 - y) * h;
                        Stroke(c, 150, 1.2f);
                        g.DrawLine(pen, x, py, x, py + 7 + 36 * h);
                        Glow(c, 218, x, py, 2);
                        continue;
                    }
                    float u = (v - .25f) / .75f;
                    float fade = Math.Min(1, 12 * u) * (1 - u * u);
                    float radius = 58 * u * (2 - u);
                    for (int j = 0; j < 27; j++)
                    {
                        Seed s = Seeds[seed + j];
                        double theta = j * 2.39996 + .1 * s.X;
                        float dx = Cos(theta) * (.52f + .48f * s.Size);
                        float dy = Sin(theta) * (.52f + .48f * s.Size);
                        float px = x + dx * radius;
                        float py = y + dy * radius + u * u * 39;
                        float tail = Math.Min(radius, 9 * (1 - u));
                        Stroke(c, 201 * fade, 1.35f);
                        g.DrawLine(pen, px, py, px - dx * tail, py - dy * tail - 5 * u);
                        Dot(c, 42 * fade, px, py, 3);
                        Dot(Mix(c, 0xffffff), 254 * fade, px, py, 1.42f);
                    }
                }
            }
        }
    }
}
