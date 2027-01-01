// What is the same in every game and dear to make, a painted sheet of leaves or a long loop of sound, kept on the disk after it was made once (brief 661), beside home's and as those a file of one build alone: named by what it is and by the code that makes it, which need not be the land's.
using System;
using System.IO;
using System.Reflection;
using System.Text;

public static class MadeKept
{
    public const int AnyLength = -1;

    public static T[] Of<T>(string what, Module by, int length, Func<T[]> make) where T : unmanaged
    {
        if (!WorkKept.On) return make();
        var print = WorkKept.Print(what, null);
        print.Add(Encoding.UTF8.GetBytes(by.ModuleVersionId.ToString("N")));
        string said = print.Said();
        T[] all = null;
        if (WorkKept.Read(said, r => all = Whole(r.Take<T>(), length))) return all;
        all = make();
        RockKept.Write(said, w => w.Put(all));
        return all;
    }

    static T[] Whole<T>(T[] read, int length) => read != null && (length == AnyLength || read.Length == length) ? read : throw new InvalidDataException("not as long as it was made");

    public static byte[] Leaves(LeafSheet sheet, Module by, int length, Func<byte[]> paint) => Of("the leaves of " + sheet, by, length, paint);
}
