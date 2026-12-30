using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// Many kinds of plants in one call (PlantsTogetherShown draws them): where each list of places lies in the one buffer they share, and the orders of a frame put together look by look, each with its own kind's numbers beside it.
public sealed class PlantsTogether
{
    public const int LeastRoom = 8, LeastPlaces = 1024;

    public sealed class Row
    {
        internal int from, room;
        public int count;
        public bool asked, moved;

        public int From => from;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Numbers
    {
        public const int Bytes = 64;
        public static readonly (Vector4 crown, Vector4 lets) NoLeaves = (new Vector4(0f, 0f, 0f, 1f), new Vector4(0f, 0f, 1f, 0f));
        public Vector4 far, crown, lets;
        public float barked;
        public int from;
        public Vector2 spare;

        public bool Like(in Numbers other) => from == other.from && barked == other.barked && Alike(far, other.far) && Alike(crown, other.crown) && Alike(lets, other.lets);

        static bool Alike(Vector4 a, Vector4 b) => a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Order
    {
        public const int Bytes = 20;
        public int indices, plants, start, corner, first;

        public bool Like(in Order other) => indices == other.indices && plants == other.plants && start == other.start && corner == other.corner && first == other.first;
    }

    public struct Part
    {
        public int look, indices, start, corner;
        public Row row;
        public Numbers numbers;
    }

    public struct Call
    {
        public int look, from, count;
        public long triangles;
    }

    readonly List<Row> rows = new();
    readonly List<Part> parts = new();
    readonly List<Call> calls = new();
    Order[] orders = new Order[64], ordersBefore = new Order[64];
    Numbers[] numbers = new Numbers[64], numbersBefore = new Numbers[64];
    int before, used;

    public int Places { get; private set; }

    public IReadOnlyList<Call> Calls => calls;

    public Order[] Orders => orders;

    public Numbers[] Kinds => numbers;

    public int Count => parts.Count;

    public Row NewRow()
    {
        var row = new Row();
        rows.Add(row);
        return row;
    }

    public void Begin()
    {
        parts.Clear();
        calls.Clear();
        foreach (var row in rows) row.asked = row.moved = false;
    }

    public void Ask(Row row, int count) => (row.asked, row.count) = (true, count);

    static int PowerOfTwo(int least)
    {
        int power = 1;
        while (power < least) power *= 2;
        return power;
    }

    static int RoomFor(int count) => PowerOfTwo(Mathf.Max(count, LeastRoom));

    public bool Lay()
    {
        foreach (var row in rows)
        {
            if (!row.asked || row.count <= row.room) continue;
            int room = RoomFor(row.count);
            if (used + room > Places) return LaidAnew();
            Put(row, room);
        }
        return false;
    }

    bool LaidAnew()
    {
        int wanted = 0;
        foreach (var row in rows)
            if (row.asked) wanted += RoomFor(row.count);
        Places = Mathf.Max(LeastPlaces, PowerOfTwo(wanted * 2));
        used = 0;
        foreach (var row in rows)
        {
            row.room = 0;
            if (row.asked) Put(row, RoomFor(row.count));
        }
        return true;
    }

    void Put(Row row, int room)
    {
        (row.from, row.room, row.moved) = (used, room, true);
        used += room;
    }

    public void Add(in Part part) => parts.Add(part);

    public bool Close(int looks)
    {
        if (orders.Length < parts.Count)
        {
            Array.Resize(ref orders, PowerOfTwo(parts.Count));
            Array.Resize(ref numbers, orders.Length);
        }
        int at = 0;
        for (int look = 0; look < looks; look++)
        {
            var call = new Call { look = look, from = at };
            foreach (var part in parts)
            {
                if (part.look != look) continue;
                orders[at] = new Order { indices = part.indices, plants = part.row.count, start = part.start, corner = part.corner };
                numbers[at] = part.numbers;
                numbers[at++].from = part.row.from;
                call.triangles += part.indices / 3 * (long)part.row.count;
            }
            call.count = at - call.from;
            if (call.count > 0) calls.Add(call);
        }
        return Changed();
    }

    bool Changed()
    {
        int n = parts.Count;
        bool same = n == before;
        for (int k = 0; same && k < n; k++) same = orders[k].Like(ordersBefore[k]) && numbers[k].Like(numbersBefore[k]);
        if (same) return false;
        if (ordersBefore.Length < orders.Length)
        {
            ordersBefore = new Order[orders.Length];
            numbersBefore = new Numbers[numbers.Length];
        }
        Array.Copy(orders, ordersBefore, n);
        Array.Copy(numbers, numbersBefore, n);
        before = n;
        return true;
    }
}
