using System.Diagnostics;
using System.Runtime.InteropServices;

namespace UfcMonsTrainer;

static class Native
{
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

    [DllImport("kernel32.dll")]
    public static extern bool CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool ReadProcessMemory(IntPtr handle, IntPtr address, byte[] buffer, int size, out int read);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool WriteProcessMemory(IntPtr handle, IntPtr address, byte[] buffer, int size, out int written);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr VirtualAllocEx(IntPtr handle, IntPtr address, UIntPtr size, uint type, uint protect);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool VirtualProtectEx(IntPtr handle, IntPtr address, UIntPtr size, uint protect, out uint oldProtect);
}

class Game
{
    const string ProcessName = "ufc3-launcher-l1";
    IntPtr handle;

    public long ModuleBase;
    public int ModuleSize;
    public bool Attached => handle != IntPtr.Zero;

    public bool Attach()
    {
        var proc = Process.GetProcessesByName(ProcessName).FirstOrDefault();
        if (proc == null) return false;
        handle = Native.OpenProcess(0x1FFFFF, false, proc.Id);
        if (handle == IntPtr.Zero) return false;
        ModuleBase = proc.MainModule.BaseAddress.ToInt64();
        ModuleSize = proc.MainModule.ModuleMemorySize;
        return true;
    }

    public void Detach()
    {
        if (handle != IntPtr.Zero) Native.CloseHandle(handle);
        handle = IntPtr.Zero;
    }

    public bool Alive()
    {
        return Read(ModuleBase, 1) != null;
    }

    public byte[] Read(long address, int size)
    {
        var buffer = new byte[size];
        return Native.ReadProcessMemory(handle, (IntPtr)address, buffer, size, out _) ? buffer : null;
    }

    public bool Write(long address, byte[] data)
    {
        Native.VirtualProtectEx(handle, (IntPtr)address, (UIntPtr)data.Length, 0x40, out uint old);
        bool ok = Native.WriteProcessMemory(handle, (IntPtr)address, data, data.Length, out _);
        Native.VirtualProtectEx(handle, (IntPtr)address, (UIntPtr)data.Length, old, out _);
        return ok;
    }

    public long Find(string pattern)
    {
        var parts = pattern.Split(' ');
        var bytes = new byte[parts.Length];
        var fixedByte = new bool[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            fixedByte[i] = parts[i] != "??";
            if (fixedByte[i]) bytes[i] = Convert.ToByte(parts[i], 16);
        }

        const int chunk = 0x100000;
        for (long offset = 0; offset < ModuleSize; offset += chunk - bytes.Length)
        {
            int length = (int)Math.Min(chunk, ModuleSize - offset);
            var data = Read(ModuleBase + offset, length);
            if (data == null) continue;
            for (int i = 0; i <= length - bytes.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < bytes.Length; j++)
                {
                    if (fixedByte[j] && data[i + j] != bytes[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) return ModuleBase + offset + i;
            }
        }
        return -1;
    }

    public long AllocNear(long target, int size)
    {
        for (long step = 0x10000; step < 0x70000000; step += 0x10000)
        {
            foreach (long direction in new[] { -1L, 1L })
            {
                long address = (target + direction * step) / 0x10000 * 0x10000;
                if (address <= 0x10000) continue;
                var block = Native.VirtualAllocEx(handle, (IntPtr)address, (UIntPtr)size, 0x3000, 0x40);
                if (block != IntPtr.Zero) return block.ToInt64();
            }
        }
        return 0;
    }
}
