using UnityEngine;

// The town in the caps lit as it is drawn: its lids, lamps and rooms (CapTownLight) handed to the shaders at the place it stands, what glows on it told how brightly (_KitGlow on the lanterns, the moss and the coals), and the rooms nearest the eye chosen as it moves (CapTownNear). Its people are CapFolkShown's.
public static class CapTownShown
{
    static readonly int GlowId = Shader.PropertyToID("_KitGlow");
    static CapTownLight light;
    static Vector3 place;

    public static CapTownLight Light => light;

    public static void Show(CapTownLight town, Vector3 at)
    {
        light = town;
        place = at;
        CanopyLight.Show(light.canopies, light.lamps, light.grid, at, CapTownLight.LeastOpen);
    }

    public static void Hide()
    {
        light = null;
        CanopyLight.None();
        IndoorLight.None();
    }

    public static int Glowing(Transform under)
    {
        int n = 0;
        foreach (var r in under.GetComponentsInChildren<MeshRenderer>(true))
        {
            string name = r.gameObject.name;
            var glow = CapTownLight.GlowOf(name.Substring(name.LastIndexOf(", ") + (name.Contains(", ") ? 2 : 1)));
            if (glow == Vector2.zero) continue;
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);
            block.SetVector(GlowId, glow);
            r.SetPropertyBlock(block);
            n++;
        }
        return n;
    }

    public static void Near(Vector3 eye, float fire, float lamp)
    {
        if (light == null) return;
        var near = new CapTownNear(light.rooms, place, eye, IndoorLight.Rooms, fire, lamp);
        EmberBook.Here.Rooms(typeof(CapTownShown), GameClock.Now, near.fires, near.Count, TownHours.HearthHigh);
        IndoorLight.Lit(near.at, near.size, near.door, near.doorTwo, near.fires, near.lamps, near.Count);
        CanopyLight.Near(near.boxes, near.halves);
    }
}
