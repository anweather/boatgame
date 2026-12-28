using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

// A program running on the Mac, asked of the system's own library: when it began and its name, how much processor time this one has used, and another started. A player compiled ahead (IL2CPP, #1791) can do none of it through .NET's Process. Called on a Mac only (OwnProcess).
public static class MacProcess
{
    const string Library = "/usr/lib/libSystem.B.dylib";
    const int ShortInfo = 3, InfoBytes = 136, NameAt = 48, NameBytes = 16, SecondsAt = 120, MicrosecondsAt = 128;
    const double ClocksASecond = 1000000.0;

    [DllImport(Library)] static extern ulong clock();
    [DllImport(Library)] static extern int proc_pidinfo(int process, int kind, ulong more, byte[] into, int bytes);
    [DllImport(Library)] static extern int posix_spawn(out int process, byte[] program, IntPtr files, IntPtr how, IntPtr[] words, IntPtr surroundings);
    [DllImport(Library)] static extern IntPtr _NSGetEnviron();

    public static double ProcessorSeconds => clock() / ClocksASecond;

    public static bool Runs(int process, out DateTime began, out string name)
    {
        var info = new byte[InfoBytes];
        (began, name) = proc_pidinfo(process, ShortInfo, 0, info, InfoBytes) == InfoBytes ? Read(info) : default;
        return name != null;
    }

    public static (DateTime began, string name) Read(byte[] info)
    {
        int length = Array.IndexOf(info, (byte)0, NameAt, NameBytes) - NameAt;
        var began = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(BitConverter.ToInt64(info, SecondsAt) * TimeSpan.TicksPerSecond + BitConverter.ToInt64(info, MicrosecondsAt) * 10);
        return (began.ToLocalTime(), Encoding.UTF8.GetString(info, NameAt, length < 0 ? NameBytes : length));
    }

    public static int Start(string program, IReadOnlyList<string> words)
    {
        var given = new IntPtr[words.Count + 2];
        try
        {
            given[0] = Kept(program);
            for (int i = 0; i < words.Count; i++) given[i + 1] = Kept(words[i]);
            int refused = posix_spawn(out int process, Ended(program), IntPtr.Zero, IntPtr.Zero, given, Marshal.ReadIntPtr(_NSGetEnviron()));
            if (refused != 0) throw new InvalidOperationException($"{program} was not started: error {refused}");
            return process;
        }
        finally { Array.ForEach(given, Marshal.FreeHGlobal); }
    }

    static byte[] Ended(string word) => Encoding.UTF8.GetBytes(word + "\0");

    static IntPtr Kept(string word)
    {
        var bytes = Ended(word);
        var at = Marshal.AllocHGlobal(bytes.Length);
        Marshal.Copy(bytes, 0, at, bytes.Length);
        return at;
    }
}
