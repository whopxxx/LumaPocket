using System;
using System.Threading;

namespace Luma
{
    // A single pending frame prevents an unplugged or slow display from growing the queue.
    internal sealed class Output : IDisposable
    {
        readonly object sync=new object();
        readonly Thread thread;
        bool stop,waiting;
        byte[] jpeg;
        int light;
        public volatile string Status="仅预览";
        public volatile string Error="";
        public int Frames;
        public Output()
        {
            thread=new Thread(Work){IsBackground=true,Name="Coolleo USB"};
            thread.Start();
        }
        public void Post(byte[] data,int brightness)
        {
            lock(sync)
            {
                jpeg=data; light=brightness; waiting=true;
                Monitor.Pulse(sync);
            }
        }
        void Work()
        {
            PanelUsb panel=null;
            DateTime retryAfter=DateTime.MinValue;
            try
            {
                while(true)
                {
                    byte[] frame;
                    int level;
                    lock(sync)
                    {
                        while(!waiting && !stop)Monitor.Wait(sync);
                        if(stop)return;
                        frame=jpeg;level=light;waiting=false;jpeg=null;
                    }
                    if(frame==null)
                    {
                        if(panel!=null)panel.Dispose();
                        panel=null;
                        Status="仅预览"; Error="";
                        retryAfter=DateTime.MinValue;
                        continue;
                    }
                    if(DateTime.UtcNow<retryAfter)continue;
                    try
                    {
                        if(panel==null)
                        {
                            Status="连接中";
                            panel=new PanelUsb();
                            panel.Open();
                        }
                        panel.Send(frame,level);
                        Interlocked.Increment(ref Frames);
                        Status="投屏中";Error="";
                    }
                    catch(Exception e)
                    {
                        if(panel!=null)panel.Dispose();
                        panel=null;
                        Status="等待连接"; Error=e.Message;
                        retryAfter=DateTime.UtcNow.AddSeconds(4);
                    }
                }
            }
            finally{if(panel!=null)panel.Dispose();}
        }
        public void Dispose()
        {
            lock(sync){stop=true;Monitor.Pulse(sync);}
            thread.Join(2000);
        }
    }
}
