// Who is where in the first quarter of the city under the sea (brief 316): somebody in most houses, sellers and buyers at the market, herders by the pens, a few in the streets, old ones on the bench of the deep street, and two guests with two of theirs in each bell of air.
using System.Collections.Generic;
using UnityEngine;

public struct DeepSoul
{
    public string pose;
    public int family;
    public Vector3 at;
    public float turn, size;
}

public static class DeepLives
{
    public static List<DeepSoul> All(DeepField field)
    {
        var laid = new Laid();
        for (int i = 0; i < field.town.homes.Count; i++) laid.Home(field.town.homes[i], i);
        laid.Streets(field.town);
        laid.Market();
        laid.Quarrel();
        laid.Chapels();
        laid.Young();
        laid.Bells();
        return laid.all;
    }

    sealed class Laid
    {
        public readonly List<DeepSoul> all = new();

        void Is(string pose, Vector3 at, float turn, int family, float size = 1f) => all.Add(new DeepSoul { pose = pose, at = at, turn = turn, family = family, size = size });

        void Facing(string pose, Vector3 at, Vector3 to, int family, float size = 1f) => Is(pose, at, Mathf.Atan2(to.x - at.x, to.z - at.z) * Mathf.Rad2Deg, family, size);

        public void Home(DeepHome h, int i)
        {
            if (h.kind == DeepKind.Stall)
            {
                Is("trades", h.World(new Vector3(0.1f, 1.75f, -1.35f)), h.yaw, i);
                Is(i % 3 == 0 ? "greets" : "trades", h.World(new Vector3(-0.5f, 1.9f, 1.75f)), h.yaw + 180f, i + 2, i % 4 == 1 ? 0.62f : 0.97f);
                if (i % 2 == 0) Is("hangs", h.World(new Vector3(1.1f, 2.3f, 2.2f)), h.yaw + 200f, i + 3);
                return;
            }
            if (h.rooms.Count == 0 || h.kind == DeepKind.Bell) return;
            if (h.steps.Count > 0)
            {
                var step_ = h.steps[0].c;
                if (i is 0 or 1 or 2 || (i % 4 == 3 && i != 6)) Is("shakes", h.World(step_ + new Vector3((step_.x < 0f ? 1f : -1f) * 1.25f, 1.2f, 0.95f)), h.yaw + (step_.x < 0f ? 38f : -38f), i);
                if (i is 1 or 7 || i % 5 == 4) Is("chats by the door", h.World(step_ + new Vector3((step_.x < 0f ? -1f : 1f) * 0.5f, 0.3f, 0.52f)), h.yaw + (step_.x < 0f ? 30f : -30f), i + 4);
            }
            var r = h.rooms[0];
            if (h.kind == DeepKind.Nest)
            {
                int k = h.eggs[1].c.x < 0f ? 1 : -1;
                if (i % 3 != 1) Is(i % 3 == 0 ? "hangs" : "trades", h.World(r + new Vector3(-0.35f * k, 0.1f, -0.75f)), h.yaw + 25f * k, i);
                if (i % 2 == 0) Is("sleeps", h.World(new Vector3(-2.3f * k * h.eggs[0].r.y / 2.4f, 1.32f * h.eggs[0].r.y / 2.4f - 0.24f, -0.45f)), h.yaw + (k > 0 ? 56f : 124f), i, 0.86f);
                if (i % 4 == 3) Is("hangs", h.World(new Vector3(1.2f * k, 0.2f, 0.3f)), h.yaw - 120f * k, i, 0.6f);
            }
            else if (h.kind == DeepKind.RibHall)
                for (int n = 0; n < 3; n++) Is(n == 1 ? "hangs" : "trades", h.World(new Vector3(-1.6f + 2.4f * n, 1.55f, 0.25f)), h.yaw + 180f, i + n);
            else
            {
                Is(i % 2 == 0 ? "hangs" : "floats old", h.World(r + new Vector3(0.45f, -0.1f, -0.35f)), h.yaw + 15f, i);
                if (h.rooms.Count > 2 && h.kind == DeepKind.Wreck)
                    for (int n = 0; n < 5; n++) Is(n % 2 == 0 ? "trades" : "hangs", h.World(new Vector3(-9f + 4.4f * n, 1.9f + 0.5f * (n & 1), 0.5f)), h.yaw + n * 77f, n);
            }
        }

        public void Streets(DeepTown town)
        {
            foreach (var (at, wide, _) in town.pens) Is(wide > 5f ? "carries" : "hangs", at + new Vector3(-wide - 1.1f, 1.6f, 0.8f), 80f, 0);
            Is("hangs", DeepRock.OnWall(-10f, -13.6f, 5f), 40f, 2);
            Is("greets", DeepRock.OnWall(47.5f, -14f, 5.5f), -20f, 1);
            Is("sits", DeepRock.OnWall(18.4f, -43.66f, 4.45f), 12f, 3);
            Is("sits", DeepRock.OnWall(20.2f, -43.66f, 4.5f), -15f, 4);
            Is("hangs", DeepRock.OnWall(0.5f, -43.4f, 4.4f), 30f, 1);
            Is("carries", DeepRock.OnWall(31f, -43.4f, 5.4f), 270f, 2);
            for (int i = 0; i < 15; i++)
            {
                float x = 56f - i * 6.7f;
                if (x is > -34f and < -21f) continue;
                float high = -43.6f + 0.6f * (i % 3), out_ = i % 2 == 0 ? 5.2f : 8.6f;
                Is(i % 5 == 0 ? "carries" : i % 3 == 0 ? "trades" : i % 4 == 1 ? "greets" : "hangs", DeepRock.OnWall(x, high, out_), i * 77f, i, i % 6 == 2 ? 0.6f : 1f);
                if (i % 3 == 0) Is("hangs", DeepRock.OnWall(x + 0.9f, high + 0.1f, out_ + 0.8f), i * 77f + 200f, i + 1);
            }
        }

        public void Market()
        {
            for (int i = 0; i < 18; i++)
            {
                float a = i * 2.4f, r = 14f + 5f * (i % 3 - 1);
                Is(i % 4 == 0 ? "carries" : i % 4 == 2 ? "greets" : "hangs", new Vector3(8f + r * 1.1f * Mathf.Cos(a), -31.3f + 0.7f * (i % 4), -37f + r * 0.8f * Mathf.Sin(a)), i * 133f, i + 2, i % 5 == 1 ? 0.6f : 0.98f);
                if (i % 2 == 0) Is(i % 4 == 0 ? "trades" : "hangs", new Vector3(8f + r * 1.1f * Mathf.Cos(a) + 0.9f, -31.2f + 0.7f * (i % 4), -37f + r * 0.8f * Mathf.Sin(a) + 0.4f), i * 133f + 190f, i + 3);
            }
            for (int i = 0; i < 7; i++) if (i is not (3 or 4)) Is(i % 2 == 0 ? "hangs" : "trades", new Vector3(4f + 4.1f * Mathf.Cos(i * 0.9f), -31.4f + 0.5f * (i % 3), -37f + 4f * Mathf.Sin(i * 0.9f)), i * 100f, i, i % 3 == 2 ? 0.6f : 1f);
        }

        public void Quarrel()
        {
            Vector3 one = new(-3.3f, -31.5f, -32.1f), other = new(-1.5f, -31.35f, -32.95f);
            Facing("quarrels grower", one, other, 5);
            Facing("quarrels herder", other, one, 9);
            Facing("watches", new Vector3(-4.9f, -31.2f, -32.9f), (one + other) * 0.5f, 2);
            Facing("laughs", new Vector3(-0.3f, -31.9f, -34.6f), (one + other) * 0.5f, 6, 0.62f);
        }

        public void Chapels()
        {
            var teacher = DeepTown.InChapel(0, -0.55f, 1.95f, -1.9f);
            Facing("teaches", teacher, DeepTown.InChapel(0, 0f, 1.8f, 3f), 4);
            for (int i = 0; i < 6; i++)
            {
                float a = (-62f + 25f * i) * Mathf.Deg2Rad;
                Facing(i == 4 ? "learns badly" : "learns", DeepTown.InChapel(0, 2.7f * Mathf.Sin(a), 1.5f + 0.35f * (i & 1), -2f + 3f * Mathf.Cos(a)), teacher, i, 0.62f);
            }
            Facing("floats old", DeepTown.InChapel(1, 0.4f, 6.6f, -0.6f), DeepTown.InChapel(1, 0f, 6f, 6f), 4);
            Facing("fills", DeepTown.InChapel(2, -0.6f, 1.6f, -1.2f), DeepTown.InChapel(2, 0f, 1.4f, -4f), 1);
            Facing("trades", DeepTown.InChapel(3, 0.8f, 1.7f, -0.6f), DeepTown.InChapel(3, -0.8f, 1.7f, 0f), 3);
            Facing("hangs", DeepTown.InChapel(3, -0.8f, 1.7f, 0f), DeepTown.InChapel(3, 0.8f, 1.7f, -0.6f), 6);
            Facing("hangs", DeepTown.InChapel(4, 0.3f, 1.8f, -0.4f), DeepTown.InChapel(4, 0f, 1.6f, -3f), 2);
        }

        public void Young()
        {
            Facing("minds", new Vector3(26.8f, -7.6f, -28.4f), new Vector3(20f, -8f, -31f), 3);
            Facing("minds", new Vector3(17.6f, -7.9f, -33.6f), new Vector3(24f, -8f, -31f), 4);
            for (int i = 0; i < 4; i++) Facing("swings", new Vector3(19.6f + 2.5f * i, DeepRock.Lane + 1.0f, -27.05f - 0.5f * (i & 1)), new Vector3(19.6f + 2.5f * i, -8f, -40f), i, 0.6f);
            var young = DeepRock.OnWall(-1f, DeepRock.Street, 4.4f);
            Facing("grows", young + new Vector3(2.9f, 1.6f, 1.2f), young + Vector3.up * 1.4f, 5);
            Facing("grows", young + new Vector3(-2.6f, 2.2f, 1.4f), young + Vector3.up * 1.4f, 7);
        }

        public void Bells()
        {
            foreach (bool upper in new[] { true, false })
            {
                var c = DeepRock.BellAt(upper);
                float r = DeepRock.BellWide(upper) - 0.56f;
                void Seat(string pose, float a, int family, float high)
                {
                    float b = a * Mathf.Deg2Rad;
                    Is(pose, c + new Vector3(Mathf.Sin(b) * r, high, Mathf.Cos(b) * r), a + 180f, family);
                }
                Seat("guest sits", 170f, 0, 0.385f);
                Seat(upper ? "awaits" : "sits", 212f, upper ? 1 : 3, 0.385f);
                Seat("guest tells", 128f, 1, 0.385f);
                Seat("sits", 262f, upper ? 0 : 2, 0.385f);
            }
        }
    }
}
