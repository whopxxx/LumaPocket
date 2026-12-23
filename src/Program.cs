using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Luma
{
    internal static class Program
    {
        [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
        [STAThread]
        public static void Main(string[] args)
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                bool preview=Array.IndexOf(args,"--snapshot")>=0;
                bool fresh;
                using(var guard=new Mutex(true,preview?null:@"Local\LumaPanelStudio2026",out fresh))
                using(var open=new EventWaitHandle(false,EventResetMode.AutoReset,preview?null:@"Local\LumaPanelShow2026"))
                {
                    if(!fresh){open.Set();return;}
                    Settings settings=preview?new Settings():Settings.Load();
                    if(preview)for(int i=0;i<6;i++)settings.Scenes.Add(Scene.Preset(i));
                    if(!preview && Array.IndexOf(args,"--connect")>=0){settings.Output=true;settings.Save();}
                    using(var form=new Studio(settings,open,preview))
                    {
                        if(preview){form.Snapshot();return;}
                        if(Array.IndexOf(args,"--library")>=0)form.ShowLibrary();
                        if(Array.IndexOf(args,"--buddy")>=0)form.ShowBuddy();
                        if(Array.IndexOf(args,"--tray")<0)form.Show();
                        Application.Run();
                    }
                }
            }
            catch(Exception e)
            {
                MessageBox.Show(e.Message,"Luma",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}
