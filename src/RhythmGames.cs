using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Luma
{
    internal sealed class RhythmGames : MiniGame
    {
        const int Duration = 240; // All timing is in 100 ms game steps.
        const int Beat = 6, Strike = 190, Left = 8, Top = 33;
        const string Piano = "DFJK", Grid = "QWEASDZXC";
        static readonly int[] Candy = { 0xff8eaf, 0xffd374, 0x70efcc, 0xaea6ff };
        static readonly int[] Friends = { 0, 1, 2, 3, 9, 11, 12, 13 };
        // The four phrases introduce the lanes before adding offbeats.
        const string Song = "DFJKJFDFJK" + "KJFDJFKJDF" + "DFKJFDFKJK" + "JFKDJFKJFD";
        const int Dark = 0x1e1939, White = 0xfff6e9, Gold = 0xffd575, Mint = 0x82f8ce, Red = 0xff778f;
        readonly Random rng = new Random();
        readonly int[] due = new int[Song.Length];
        readonly bool[] hit = new bool[Song.Length];
        readonly int[] target = new int[9], expiry = new int[9], born = new int[9];
        readonly int[] flash = new int[9];
        int type, tick, streak, messageUntil, messageColor;
        string message;

        public override void Reset(int type)
        {
            this.type = type;
            Score = tick = streak = 0;
            Ended = Won = false;
            Array.Clear(flash, 0, flash.Length);
            Array.Clear(hit, 0, hit.Length);
            Array.Clear(expiry, 0, expiry.Length);
            Say("GO!", Gold, 12);
            int at = 15;
            for (int i = 0; i < due.Length; i++)
            {
                due[i] = at;
                at += i >= 12 && (i % 8 == 4 || i % 8 == 5) ? Beat / 2 : Beat;
            }
            if (type == 1) Spawn(false);
        }

        void Say(string text, int color, int duration = 5)
        {
            message = text;
            messageColor = color;
            messageUntil = tick + duration;
        }

        void Spawn(bool bomb)
        {
            int cell = rng.Next(9);
            // At most two friends and one bomb are visible at a time.
            for (int i = 0; i < 9; i++, cell = (cell + 1) % 9)
            {
                if (expiry[cell] > tick || Math.Abs(flash[cell]) > tick) continue;
                target[cell] = bomb ? -1 : Friends[rng.Next(Friends.Length)];
                born[cell] = tick;
                expiry[cell] = tick + (bomb ? 13 : 13 - tick / 75);
                return;
            }
        }

        public override void Step()
        {
            if (Ended) return;
            tick++;
            if (tick >= Duration)
            {
                Ended = true;
                Won = Score >= (type == 0 ? 260 : 150);
                return;
            }
            if (type == 0)
            {
                for (int i = 0; i < due.Length; i++)
                    if (!hit[i] && tick == due[i] + 3)
                    {
                        streak = 0;
                        Say("MISS", Red);
                    }
            }
            else
            {
                for (int i = 0; i < 9; i++)
                    if (tick == expiry[i] && target[i] >= 0)
                    {
                        streak = 0;
                        Say("MISS", Red, 3);
                    }
                if (tick % 8 == 0) Spawn(false);
                if (tick % 24 == 16) Spawn(true);
            }
        }

        public override void Key(Keys k)
        {
            if (Ended) return;
            int key = (int)k;
            int slot = (type == 0 ? Piano : Grid).IndexOf((char)key);
            if (type == 1)
            {
                if (key >= (int)Keys.D1 && key <= (int)Keys.D9) slot = key - (int)Keys.D1;
                if (key >= (int)Keys.NumPad1 && key <= (int)Keys.NumPad9)
                {
                    int n = key - (int)Keys.NumPad1;
                    slot = (2 - n / 3) * 3 + n % 3;
                }
            }
            if (slot >= 0) Press(slot);
        }

        public override void Click(int x, int y)
        {
            if (Ended || x < Left || x >= Left + 210 || y < Top || y >= Top + 198) return;
            int cell = type == 0 ? (x - Left) * 4 / 210 : (x - Left) / 70 + (y - Top) / 66 * 3;
            Press(cell);
        }

        void Press(int slot)
        {
            if (type == 0)
            {
                for (int i = 0; i < Song.Length; i++)
                {
                    int gap = Math.Abs(tick - due[i]);
                    if (gap > 2 || hit[i] || Song[i] != Piano[slot]) continue;
                    hit[i] = true;
                    Score += gap <= 1 ? 10 : 7;
                    streak++;
                    flash[slot] = tick + 3;
                    Say(gap <= 1 ? "PERFECT" : "GOOD", gap <= 1 ? Gold : Mint);
                    return;
                }
            }
            else if (expiry[slot] > tick)
            {
                expiry[slot] = 0;
                if (target[slot] < 0)
                {
                    flash[slot] = -(tick + 4);
                    Score = Math.Max(0, Score - 10);
                    streak = 0;
                    Say("BOOM!", Red);
                }
                else
                {
                    Score += 10;
                    streak++;
                    flash[slot] = tick + 4;
                    Say("+10", Mint);
                }
                return;
            }
            // An empty tap breaks a combo and costs less than a bomb.
            if (type == 1) target[slot] = 0;
            flash[slot] = -(tick + 2);
            streak = 0;
            Score = Math.Max(0, Score - 2);
            Say("OOPS", Red, 3);
        }

        static Color C(int rgb) { return Art.C(rgb); }
        static void Text(Graphics g, string str, float x, float y, float w, float h, int rgb)
        {
            Renderer.Label(g, str, x, y, w, h, C(rgb), "Consolas", true);
        }

        static void Box(Graphics g, float x, float y, float w, float h, float radius, int rgb)
        {
            using (var path = new GraphicsPath())
            using (var b = new SolidBrush(C(rgb)))
            {
                float d = Math.Min(radius * 2, Math.Min(w, h));
                path.AddArc(x, y, d, d, 180, 90);
                path.AddArc(x + w - d, y, d, d, 270, 90);
                path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
                path.AddArc(x, y + h - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(b, path);
            }
        }

        static void Star(Graphics g, float x, float y, float size, int color)
        {
            using (var b = new SolidBrush(C(color)))
                g.FillPolygon(b, new[] {
                    new PointF(x,y-size),new PointF(x+1,y-1),new PointF(x+size*.76f,y),
                    new PointF(x+1,y+1),new PointF(x,y+size),new PointF(x-1,y+1),
                    new PointF(x-size*.76f,y),new PointF(x-1,y-1)
                });
        }

        public override void Draw(Graphics g, BuddyLook look, int frame)
        {
            var state = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Art.Rect(g, C(Dark), 0, 0, 320, 240);
                Text(g, type == 0 ? "BEAT" : "POP!", 8, 7, 48, 17, type == 0 ? Mint : Gold);
                Text(g, Score.ToString("000"), 66, 3, 50, 24, White);
                Text(g, type == 0 ? "/260" : "/150", 118, 9, 37, 14, 0xbcb1dc);
                Text(g, ((Duration - tick + 9) / 10) + "s", 174, 6, 40, 17, Gold);
                Art.Rect(g, C(0x463963), 8, 27, 208, 2);
                Art.Rect(g, C(type == 0 ? Mint : Gold), 8, 27, 208f * (Duration - tick) / Duration, 2);
                if (type == 0) Notes(g);
                else Meadow(g, frame);
                Box(g, 225, 8, 87, 223, 14, 0x30254c);
                Art.Dot(g, C(0x4a3968), 268, 57, 36);
                var s = g.Save();
                g.TranslateTransform(231, 17 + (tick % 6 < 2 ? 0 : 2));
                int mood = messageUntil > tick && messageColor == Red ? 2 : streak > 0 ? 1 : 0;
                if (look != null) Arcade.DrawLook(g, look, 74, frame, mood);
                else Sprites.Draw(g, 0, 74, frame, mood);
                g.Restore(s);
                Star(g, 238, 28, 5, Gold);
                Star(g, 300, 77, 4, Mint);
                Text(g, "COMBO", 235, 102, 66, 14, 0xc9bbec);
                Text(g, streak.ToString("00"), 231, 120, 74, 32, White);
                int tone = tick < messageUntil ? messageColor : 0xa696cb;
                Box(g, 230, 163, 77, 26, 9, Dark);
                Text(g, tick < messageUntil ? message : type == 0 ? "DFJK" : "TAP!", 235, 168, 67, 16, tone);
                for (int i = 0; i < 5; i++)
                {
                    int x = 241 + 14 * i;
                    int lit = streak == 0 ? 0 : 1 + (streak - 1) % 5;
                    Star(g, x, 209, i < lit ? 7 : 4, i < lit ? Gold : 0x645180);
                }
            }
            finally { g.Restore(state); }
        }

        static int Center(int lane) { return Left + 26 + (lane * 105 + 1) / 2; }

        void Notes(Graphics g)
        {
            for (int i = 0; i < 4; i++)
            {
                int x = Center(i), c = Candy[i];
                bool active = Math.Abs(flash[i]) > tick;
                Box(g, x - 24, Top, 48, 198, 11, i % 2 == 0 ? 0x312b50 : 0x3a3059);
                for (int y = Strike - 180 + (tick + 3) % Beat * 10; y < Strike; y += 60)
                    if (y > Top + 4) Art.Line(g, Art.A(c, 54), 1, x - 21, y, x + 21, y);
                Box(g, x - 21, Strike - 10, 42, 20, 10, active && flash[i] < 0 ? Red : c);
                if (!active) Box(g, x - 19, Strike - 8, 38, 16, 8, 0x211d34);
                Text(g, Piano[i].ToString(), x - 14, 205, 28, 21, active ? White : c);
                if (active && flash[i] > 0)
                {
                    Star(g, x - 15, Strike - 18, 6, Gold);
                    Star(g, x + 14, Strike - 23, 4, White);
                }
            }
            var state = g.Save();
            g.SetClip(new Rectangle(Left, Top, 210, 172), CombineMode.Intersect);
            for (int i = 0; i < Song.Length; i++)
            {
                int y = Strike + (tick - due[i]) * 10;
                if (hit[i] || y < Top - 10 || y > Strike + 16) continue;
                int lane = Piano.IndexOf(Song[i]);
                int x = Center(lane);
                Box(g, x - 19, y - 7, 38, 18, 9, Dark);
                Box(g, x - 19, y - 9, 38, 17, 8, Candy[lane]);
                Art.Dot(g, C(Dark), x - 6, y - 1, 1.65f);
                Art.Dot(g, C(Dark), x + 6, y - 1, 1.65f);
                using (var p = new Pen(C(Dark), 1.25f)) g.DrawArc(p, x - 2, y, 4, 3, 0, 180);
                Art.Line(g, Art.A(White, 195), 1.4f, x - 12, y - 6, x - 6, y - 6);
            }
            g.Restore(state);
        }

        void Meadow(Graphics g, int frame)
        {
            for (int i = 0; i < 9; i++)
            {
                int x = Left + i % 3 * 70 + 34, y = Top + i / 3 * 66;
                bool live = expiry[i] > tick, active = Math.Abs(flash[i]) > tick;
                bool danger = live && target[i] < 0;
                int tile = active ? (flash[i] > 0 ? 0x336b65 : 0x713957) :
                    danger ? 0x693349 : live ? 0x34605c : 0x393556;
                Box(g, x - 33, y, 66, 62, 11, tile);
                using (var b = new SolidBrush(C(Dark))) g.FillEllipse(b, x - 26, y + 32, 52, 18);
                if (live)
                {
                    int rise = Math.Max(0, 2 - Math.Min(tick - born[i], expiry[i] - tick)) * 4;
                    var state = g.Save();
                    g.SetClip(new Rectangle(x - 31, y, 62, 43), CombineMode.Intersect);
                    if (danger)
                    {
                        int cy = y + 27 + rise;
                        Art.Line(g, C(Gold), 2.3f, x + 8, cy - 12, x + 14, cy - 19);
                        Star(g, x + 15, cy - 20, 5, Gold);
                        Art.Dot(g, C(Red), x, cy, 16);
                        Art.Dot(g, C(0x40223d), x, cy, 13);
                        Art.Line(g, C(Red), 3.6f, x - 5, cy - 5, x + 5, cy + 5);
                        Art.Line(g, C(Red), 3.6f, x - 5, cy + 5, x + 5, cy - 5);
                    }
                    else
                    {
                        g.TranslateTransform(x - 23, y + rise);
                        Sprites.Draw(g, target[i], 46, frame, 0);
                    }
                    g.Restore(state);
                }
                else if (active)
                {
                    Text(g, flash[i] > 0 ? "+10" : target[i] < 0 ? "-10" : "-2",
                        x - 27, y + 12, 54, 22, flash[i] > 0 ? Mint : Red);
                }
                Text(g, Grid[i].ToString(), x - 14, y + 45, 28, 14, live ? White : 0xbbaedb);
            }
        }
    }
}
