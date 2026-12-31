// The people's moves as the crowd's shader reads them (CrowdBake), kept on the disk after they were laid once, a file a build of body (brief 655): the same in every world, three seconds of one core's work and 800 MB asked for at every start. Named by the moves' own files, the body's bones and the acts, beside the build of the game (WorkKept).
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public static class CrowdBakesKept
{
    public static CrowdBake[] Of(IReadOnlyList<PersonFrame> frames, PersonMoves moves, IEnumerable<PersonAct> acts)
    {
        var made = new CrowdBake[frames.Count];
        string same = WorkKept.On ? Same(moves, acts ?? PersonActs.All) : null;
        LowWork.For(0, made.Length, k => made[k] = same == null || frames[k].told == null ? new CrowdBake(frames[k], new PersonActing(moves), acts) : Of(frames[k], moves, acts, same));
        return made;
    }

    static string Same(PersonMoves moves, IEnumerable<PersonAct> acts)
    {
        var print = WorkKept.Print("the people's moves for the crowd", null);
        foreach (var (name, data) in moves.Files)
        {
            print.Add(Encoding.UTF8.GetBytes(name));
            print.Add(data);
        }
        foreach (var act in acts) print.Add(Encoding.UTF8.GetBytes(act.name));
        return print.Said();
    }

    static CrowdBake Of(PersonFrame frame, PersonMoves moves, IEnumerable<PersonAct> acts, string same)
    {
        var print = WorkKept.Print(same, null);
        print.Add(Encoding.UTF8.GetBytes(frame.told));
        string said = print.Said();
        ushort[] known = null;
        WorkKept.Read(said, r => known = Halves(r));
        var bake = new CrowdBake(frame, new PersonActing(moves), acts, known);
        if (!ReferenceEquals(bake.halves, known)) RockKept.Write(said, w => w.PutNearBytes(MemoryMarshal.AsBytes<ushort>(bake.halves).ToArray(), bake.Width * 4, CrowdBake.BytesEach));
        return bake;
    }

    static ushort[] Halves(BinaryReader r) => MemoryMarshal.Cast<byte, ushort>(r.TakeNearBytes(CrowdBake.BytesEach)).ToArray();
}
