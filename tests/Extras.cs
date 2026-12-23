using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Luma
{
    // Importable examples using the same layers as the editor.
    internal static class Extras
    {
        public static void Build(Stats stats,Renderer r,DateTime t)
        {
            Directory.CreateDirectory("scenes");
            using(var b=new Bitmap(996,256))
            using(var g=Graphics.FromImage(b))
            {
                g.Clear(Art.C(0x1c1d20));
                int x=9;
                for(int j=0;j<48;j++)stats.History[3,j]=.56+Math.Sin(j*.27)*.1+Math.Sin(j*.8)*.05;
                foreach(var s in new[]{Library.Decorated(18),Library.Decorated(19),Library.Decorated(20)}){
                    var name=Path.Combine("scenes",s.Name+".luma.json");
                    Settings.Export(name,s);
                    r.Render(Settings.Import(name),stats,t);
                    g.DrawImageUnscaled(r.Image,x,8);
                    x+=330;
                }
                b.Save("assets/extras.png",ImageFormat.Png);
            }
        }
    }
}
