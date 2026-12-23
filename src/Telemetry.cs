using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Luma
{
    // Sample and dispose on one thread. Values < 0 indicate unavailable readings.
    internal sealed class Telemetry : IDisposable
    {
        public double Cpu = -1, Ram = -1, Gpu = -1, GpuTemp = -1, Vram = -1;
        // ACPI thermal zones are not a reliable CPU package sensor.
        public double CpuTemp = -1;
        public double RamGB = -1, RamTotalGB = -1, Up = -1, Down = -1, Disk = -1, Uptime = -1;
        public double GpuPower = -1, GpuClock = -1, GpuFan = -1, VramGB = -1, VramTotalGB = -1;
        public double DiskFreeGB = -1, DiskTotalGB = -1;
        // Set before the first Sample() to avoid loading the graphics driver for clock-only themes.
        public bool GpuEnabled = true;

        const double GiB = 1073741824.0;
        readonly string systemDrive = System.IO.Path.GetPathRoot(Environment.SystemDirectory);
        long lastTotal, lastIdle;
        double nextDiskSample;
        bool disposed;

        public void Sample()
        {
            if (disposed) return;
            Uptime = GetTickCount64() / 1000.0;
            ReadProcessor();
            ReadMemory();
            ReadNetwork();
            ReadGpu();
            if (Uptime >= nextDiskSample)
            {
                nextDiskSample = Uptime + 15;
                ulong available, total, free;
                if (GetDiskFreeSpaceEx(systemDrive, out available, out total, out free) && total > 0)
                {
                    DiskFreeGB = available / GiB;
                    DiskTotalGB = total / GiB;
                    Disk = 100.0 * (1.0 - (double)available / total);
                }
                else Disk = DiskTotalGB = DiskFreeGB = -1;
            }
        }

        void ReadProcessor()
        {
            long idle, kernel, user;
            if (!GetSystemTimes(out idle, out kernel, out user))
            {
                Cpu = -1;
                lastTotal = 0;
                return;
            }
            // Kernel time includes idle time. The first reading only establishes a baseline.
            long total = kernel + user;
            if (lastTotal != 0 && total > lastTotal)
                Cpu = Math.Max(0, Math.Min(100, 100.0 * (1 - (double)(idle - lastIdle) / (total - lastTotal))));
            lastIdle = idle;
            lastTotal = total;
        }

        void ReadMemory()
        {
            MemoryStatus status = new MemoryStatus();
            status.Size = (uint)Marshal.SizeOf(typeof(MemoryStatus));
            if (GlobalMemoryStatusEx(ref status) && status.Physical > 0)
            {
                RamTotalGB = status.Physical / GiB;
                RamGB = (status.Physical - status.Available) / GiB;
                Ram = 100.0 * RamGB / RamTotalGB;
            }
            else Ram = RamGB = RamTotalGB = -1;
        }

        struct Traffic { public long Received, Sent; }
        Dictionary<long, Traffic> previous = new Dictionary<long, Traffic>();
        Dictionary<long, Traffic> current = new Dictionary<long, Traffic>();
        double lastNetworkSample;

        void ReadNetwork()
        {
            double elapsed = Uptime - lastNetworkSample;
            if (elapsed < 0.1) return;
            Up = Down = -1;
            IntPtr table;
            if (GetIfTable2(out table) != 0) return;
            try
            {
                current.Clear();
                long received = 0, sent = 0;
                bool any = false;
                int count = Marshal.ReadInt32(table);
                for (int i = 0; i < count; i++)
                {
                    // MIB_IF_TABLE2 / MIB_IF_ROW2, Windows x64, aligned on 8 bytes.
                    // Skip virtual NICs and packet filter copies of physical counters.
                    IntPtr row = IntPtr.Add(table, 8 + 1352 * i);
                    byte flags = Marshal.ReadByte(row, 1152);
                    int status = Marshal.ReadInt32(row, 1156);
                    if ((flags & 3) != 1 || status != 1) continue;
                    long luid = Marshal.ReadInt64(row);
                    Traffic now = new Traffic {
                        Received = Marshal.ReadInt64(row, 1208),
                        Sent = Marshal.ReadInt64(row, 1280)
                    };
                    current[luid] = now;
                    Traffic old;
                    if (!previous.TryGetValue(luid, out old)) continue;
                    // An adapter may have reset since the last sample.
                    if (now.Received < old.Received || now.Sent < old.Sent) continue;
                    received += now.Received - old.Received;
                    sent += now.Sent - old.Sent;
                    any = true;
                }
                if (any)
                {
                    Down = received / elapsed;
                    Up = sent / elapsed;
                }
                var swap = previous;
                previous = current;
                current = swap;
                lastNetworkSample = Uptime;
            }
            finally { FreeMibTable(table); }
        }

        bool nvml;
        IntPtr gpuHandle;
        double nextGpuAttempt;

        void ReadGpu()
        {
            Gpu = GpuTemp = Vram = VramGB = VramTotalGB = -1;
            GpuPower = GpuClock = GpuFan = -1;
            if (!GpuEnabled)
            {
                if (nvml) ReleaseGpu();
                return;
            }
            if (Uptime < nextGpuAttempt) return;
            try
            {
                if (!nvml)
                {
                    nextGpuAttempt = Uptime + 30;
                    if (nvmlInit_v2() != 0) return;
                    nvml = true;
                    if (nvmlDeviceGetHandleByIndex_v2(0, out gpuHandle) != 0)
                    {
                        ReleaseGpu();
                        return;
                    }
                    nextGpuAttempt = 0;
                }

                Utilization utilization;
                VideoMemory memory;
                uint value;
                if (nvmlDeviceGetUtilizationRates(gpuHandle, out utilization) == 0)
                    Gpu = utilization.Gpu;
                if (nvmlDeviceGetTemperature(gpuHandle, 0, out value) == 0)
                    GpuTemp = value;
                if (nvmlDeviceGetMemoryInfo(gpuHandle, out memory) == 0 && memory.Total > 0)
                {
                    VramGB = memory.Used / GiB;
                    VramTotalGB = memory.Total / GiB;
                    Vram = 100.0 * VramGB / VramTotalGB;
                }
                if (nvmlDeviceGetPowerUsage(gpuHandle, out value) == 0)
                    GpuPower = value / 1000.0;
                if (nvmlDeviceGetClockInfo(gpuHandle, 0, out value) == 0)
                    GpuClock = value;
                if (nvmlDeviceGetFanSpeed(gpuHandle, out value) == 0)
                    GpuFan = value;
                if (Gpu < 0 && GpuTemp < 0 && Vram < 0)
                {
                    // Reopen the device after a driver restart or resume.
                    ReleaseGpu();
                    nextGpuAttempt = Uptime + 10;
                }
            }
            catch (DllNotFoundException) { nextGpuAttempt = double.MaxValue; }
            catch (BadImageFormatException) { nextGpuAttempt = double.MaxValue; }
            catch (EntryPointNotFoundException) { nextGpuAttempt = double.MaxValue; }
        }

        void ReleaseGpu()
        {
            if (!nvml) return;
            nvml = false;
            gpuHandle = IntPtr.Zero;
            try { nvmlShutdown(); }
            catch (EntryPointNotFoundException) { }
        }

        public void Dispose()
        {
            disposed = true;
            ReleaseGpu();
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MemoryStatus
        {
            public uint Size, Load;
            public ulong Physical, Available, PageFile, AvailablePageFile, Virtual, AvailableVirtual, Extended;
        }

        [DllImport("kernel32.dll")] static extern long GetTickCount64();
        [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
        [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern bool GetDiskFreeSpaceEx(string root, out ulong available, out ulong total, out ulong free);
        [DllImport("iphlpapi.dll")] static extern uint GetIfTable2(out IntPtr table);
        [DllImport("iphlpapi.dll")] static extern void FreeMibTable(IntPtr table);

        [StructLayout(LayoutKind.Sequential)]
        struct Utilization { public uint Gpu, Memory; }
        [StructLayout(LayoutKind.Sequential)]
        struct VideoMemory { public ulong Total, Free, Used; }

        // Use only the NVIDIA driver library installed in System32.
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlInit_v2();
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlShutdown();
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetUtilizationRates(IntPtr device, out Utilization rates);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetTemperature(IntPtr device, uint sensor, out uint degrees);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetMemoryInfo(IntPtr device, out VideoMemory memory);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetPowerUsage(IntPtr device, out uint milliwatts);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetClockInfo(IntPtr device, uint domain, out uint mhz);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetFanSpeed(IntPtr device, out uint percent);
    }
}
