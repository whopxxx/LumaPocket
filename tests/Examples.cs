using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Luma
{
    // Use the real renderer, with a synthetic load trace and scripted key presses.
    internal static partial class WalkPreview
    {
        static void Record(string name,int frames,int delay,Action<Renderer,int> draw)
        {
            string path="assets/"+name+".gif";
            using(var renderer=new Renderer())
            using(var indexed=new Bitmap(320,240,PixelFormat.Format8bppIndexed))
            using(var writer=new BinaryWriter(File.Create(path))){
                for(int i=0;i<frames;i++){
                    draw(renderer,i);
                    Reduce(renderer.Image,indexed,i==0);
                    Append(writer,indexed,i==0,delay);
                }
                writer.Write((byte)59);
            }
            using(var gif=Image.FromFile(path)){
                if(gif.GetFrameCount(FrameDimension.Time)!=frames || gif.Width!=320 || gif.Height!=240)
                    throw new InvalidDataException("Unexpected animation size in "+path);
            }
        }
        static double Load(int i){
            double p=i*Math.PI/12;
            return .37+.14*Math.Sin(p)+.10*Math.Cos(p*5)+.09*Math.Sin(p*7)+.20*Math.Pow(Math.Cos(p*2),14);
        }
        internal static void Examples(){
            var scene=Scene.Preset(1);
            using(var stats=new Stats()){
                stats.Samples=48;
                stats.Values=new double[]{26,53,18,46,21,67,3145728,12876,35120,62,2430,36,16,2,50};
                Record("pulse",24,50,(r,i)=>{
                    for(int j=0;j<48;j++)stats.History[0,j]=Load(i+1+j);
                    stats.Values[0]=Math.Round(100*Load(i));
                    stats.Values[2]=Math.Round(54*Load(i+3));
                    stats.Values[3]=Math.Round(42+14*Load(i-2));
                    stats.Values[11]=Math.Round(27+28*Load(i-3));
                    r.Render(scene,stats,new DateTime(2026,12,23,16,28,0).AddMilliseconds(i*500));
                });
            }
            var buddy=new BuddyLook();
            buddy.Dress(0);
            var runner=new JumpGames();
            runner.Reset(0);
            Record("runner",67,10,(r,i)=>{
                // Take off a few steps before the first two obstacles.
                if(i==17 || i==47)runner.Key(Keys.Space);
                runner.Step();
                using(var g=Graphics.FromImage(r.Image))runner.Draw(g,buddy,i*2/5);
            });
        }
    }
}
