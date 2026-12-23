using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace Luma
{
    // Coolleo SMP_V1_2_4. The caller supplies the final, oriented JPEG.
    internal sealed class PanelUsb : IDisposable
    {
        const int HeaderBytes = 32;
        const int IoPending = 997;
        const int TimeoutMs = 1500;
        readonly object gate = new object();
        SafeFileHandle file;
        ManualResetEvent completed;
        IntPtr io;
        byte[] report;
        int lastBrightness;
        int lastBeat;
        bool disposed;

        [StructLayout(LayoutKind.Sequential)]
        struct Attributes
        {
            public int Size;
            public ushort Vendor, Product, Version;
        }

        [StructLayout(LayoutKind.Sequential, Size = 64)]
        struct HidCaps
        {
            public ushort Usage, Page, InputBytes, OutputBytes, FeatureBytes;
        }

        [DllImport("hid.dll")]
        static extern void HidD_GetHidGuid(out Guid guid);
        [DllImport("hid.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.U1)]
        static extern bool HidD_GetAttributes(SafeFileHandle file, ref Attributes info);
        [DllImport("hid.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.U1)]
        static extern bool HidD_GetPreparsedData(SafeFileHandle file, out IntPtr data);
        [DllImport("hid.dll")]
        static extern int HidP_GetCaps(IntPtr data, out HidCaps caps);
        [DllImport("hid.dll")]
        [return: MarshalAs(UnmanagedType.U1)]
        static extern bool HidD_FreePreparsedData(IntPtr data);

        [DllImport("cfgmgr32.dll", ExactSpelling = true)]
        static extern int CM_Get_Device_Interface_List_SizeW(out int count, ref Guid guid, IntPtr id, int flags);
        [DllImport("cfgmgr32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        static extern int CM_Get_Device_Interface_ListW(ref Guid guid, IntPtr id, [Out] char[] paths, int count, int flags);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security,
                                               uint mode, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteFile(SafeFileHandle file, IntPtr data, int count, IntPtr written, IntPtr overlapped);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetOverlappedResult(SafeFileHandle file, IntPtr overlapped, out int written, bool wait);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool CancelIoEx(SafeFileHandle file, IntPtr overlapped);

        static string FindPanel()
        {
            Guid guid;
            HidD_GetHidGuid(out guid);
            for (int retry = 0; retry < 3; retry++)
            {
                int length;
                int error = CM_Get_Device_Interface_List_SizeW(out length, ref guid, IntPtr.Zero, 0);
                if (error != 0) throw new IOException("无法读取 HID 设备列表，错误码 " + error);
                var paths = new char[length];
                error = CM_Get_Device_Interface_ListW(ref guid, IntPtr.Zero, paths, length, 0);
                if (error == 0x1a) continue; // CR_BUFFER_SMALL, a device arrived during enumeration.
                if (error != 0) throw new IOException("无法枚举 HID 设备，错误码 " + error);
                string matched = null;
                foreach (string path in new string(paths).Split('\0'))
                {
                    if (!path.StartsWith(@"\\?\hid#vid_1600&pid_3006#", StringComparison.OrdinalIgnoreCase)) continue;
                    if (matched != null) throw new IOException("检测到多个同型号副屏，请只连接一台。");
                    matched = path;
                }
                if (matched == null) throw new IOException("未检测到 Coolleo 副屏，请检查 USB 连接。");
                return matched;
            }
            throw new IOException("USB 设备正在变化，请稍后再试。");
        }

        static SafeFileHandle Connect(bool write, out HidCaps caps)
        {
            // Probe needs no access rights. For output, deny other simultaneous writers.
            var handle = CreateFile(FindPanel(), write ? 0x40000000u : 0u, write ? 1u : 3u,
                                    IntPtr.Zero, 3, write ? 0x40000000u : 0u, IntPtr.Zero);
            try
            {
                if (handle.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error());
                var info = new Attributes { Size = Marshal.SizeOf(typeof(Attributes)) };
                if (!HidD_GetAttributes(handle, ref info)) throw new Win32Exception(Marshal.GetLastWin32Error());
                if (info.Vendor != 0x1600 || info.Product != 0x3006)
                    throw new IOException("副屏的 USB 标识不匹配。");
                IntPtr data;
                if (!HidD_GetPreparsedData(handle, out data)) throw new Win32Exception(Marshal.GetLastWin32Error());
                try
                {
                    if (HidP_GetCaps(data, out caps) != 0x110000 || caps.Page != 0xffa0 ||
                        caps.Usage != 1 || caps.OutputBytes != 1025 || caps.InputBytes != 513)
                        throw new IOException("此设备的 HID 接口与 Coolleo 副屏不兼容。");
                }
                finally { HidD_FreePreparsedData(data); }
                return handle;
            }
            catch { handle.Dispose(); throw; }
        }

        public static string Probe()
        {
            HidCaps caps;
            using (Connect(false, out caps))
                return string.Format("Coolleo SMP_V1_2_4 · 1600:3006 · HID {0:X4}:{1} · 输出 {2} B / 输入 {3} B",
                                     caps.Page, caps.Usage, caps.OutputBytes, caps.InputBytes);
        }

        public void Open()
        {
            lock (gate)
            {
                if (disposed) throw new ObjectDisposedException("PanelUsb");
                if (file != null) return;
                Process[] official = Process.GetProcessesByName("Coolleo_Center_Lite");
                foreach (var p in official) p.Dispose();
                if (official.Length > 0)
                    throw new InvalidOperationException("请先从系统托盘退出 Coolleo Center Lite，再连接副屏。");
                HidCaps caps;
                file = Connect(true, out caps);
                try
                {
                    completed = new ManualResetEvent(false);
                    report = new byte[caps.OutputBytes];
                    io = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(NativeOverlapped)) + report.Length);
                    lastBrightness = -1;
                    lastBeat = unchecked(Environment.TickCount - 2000);
                    StartReport("DIS");
                    WriteReport();
                }
                catch { Close(); throw; }
            }
        }

        void StartReport(string command)
        {
            Array.Clear(report, 0, report.Length);
            // HID report ID is zero. CRT and the command start at payload offsets 0 and 5.
            report[1] = (byte)'C';
            report[2] = (byte)'R';
            report[3] = (byte)'T';
            for (int i = 0; i < command.Length; i++) report[6 + i] = (byte)command[i];
        }

        public void Send(byte[] jpeg, int brightness)
        {
            if (jpeg == null || jpeg.Length < 4 || jpeg[0] != 0xff || jpeg[1] != 0xd8 ||
                jpeg[jpeg.Length - 2] != 0xff || jpeg[jpeg.Length - 1] != 0xd9)
                throw new ArgumentException("需要完整的 JPEG 画面。", "jpeg");
            if (brightness < 0 || brightness > 100) throw new ArgumentOutOfRangeException("brightness");
            lock (gate)
            {
                if (file == null) throw new InvalidOperationException("副屏尚未连接。");
                try
                {
                    if (brightness != lastBrightness)
                    {
                        StartReport("LIG");
                        report[11] = (byte)brightness;
                        WriteReport();
                        lastBrightness = brightness;
                    }

                    if (unchecked((uint)(Environment.TickCount - lastBeat)) >= 2000)
                    {
                        StartReport("CONNECT");
                        WriteReport();
                        lastBeat = Environment.TickCount;
                    }
                    // Full-screen frames leave rectangle fields at zero. The header
                    // and JPEG share the first report and there is no trailing command.
                    StartReport("DRA");
                    int total = checked(HeaderBytes + jpeg.Length);
                    for (int i = 0; i < 4; i++) report[9 + i] = (byte)((total >> (24 - 8 * i)) & 255);
                    report[13] = 0xb1;
                    int offset = 0, from = 1 + HeaderBytes;
                    while (offset < jpeg.Length)
                    {
                        int length = Math.Min(jpeg.Length - offset, report.Length - from);
                        Buffer.BlockCopy(jpeg, offset, report, from, length);
                        Array.Clear(report, from + length, report.Length - from - length);
                        WriteReport();
                        offset += length;
                        from = 1;
                    }
                }
                catch { Close(); throw; }
            }
        }

        void WriteReport()
        {
            completed.Reset();
            var operation = new NativeOverlapped { EventHandle = completed.SafeWaitHandle.DangerousGetHandle() };
            IntPtr buffer = io + Marshal.SizeOf(typeof(NativeOverlapped));
            Marshal.StructureToPtr(operation, io, false);
            Marshal.Copy(report, 0, buffer, report.Length);
            if (!WriteFile(file, buffer, report.Length, IntPtr.Zero, io))
            {
                int error = Marshal.GetLastWin32Error();
                if (error != IoPending) throw new Win32Exception(error);
                if (!completed.WaitOne(TimeoutMs))
                {
                    CancelIoEx(file, io);
                    // Cancellation can finish asynchronously. Keep both native buffers
                    // and the event alive until Windows signals completion.
                    var pending = completed;
                    var memory = io;
                    completed = null;
                    io = IntPtr.Zero;
                    ThreadPool.RegisterWaitForSingleObject(pending, delegate
                    {
                        Marshal.FreeHGlobal(memory);
                        pending.Dispose();
                    }, null, Timeout.Infinite, true);
                    throw new TimeoutException("副屏写入超时，请重新连接 USB。");
                }
            }
            int written;
            if (!GetOverlappedResult(file, io, out written, false)) throw new Win32Exception(Marshal.GetLastWin32Error());
            if (written != report.Length) throw new IOException("副屏报告传输不完整。");
        }

        void Close()
        {
            if (file != null) file.Dispose();
            if (completed != null) completed.Dispose();
            if (io != IntPtr.Zero) Marshal.FreeHGlobal(io);
            io = IntPtr.Zero;
            file = null;
            completed = null;
        }

        public void Dispose()
        {
            lock (gate)
            {
                Close();
                disposed = true;
            }
        }
    }
}
