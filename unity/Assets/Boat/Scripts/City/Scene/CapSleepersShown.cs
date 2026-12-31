using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The town in the caps' sleepers drawn (CapNights): who lies in which bed worked out on a worker the first evening it is needed, a mesh a house made as somebody comes near it by night, and a house's sleepers shown only from a few metres off, so a town asleep costs less than one awake.
public sealed class CapSleepersShown : MonoBehaviour
{
    const float From = 18f, To = 7f;

    sealed class House
    {
        public List<CapSleeper> all;
        public Vector3 middle;
        public Task<CapFolkLaid[]> laid;
        public MeshRenderer[] drawn;
        public bool sleeps;
    }

    readonly List<House> houses = new();
    readonly List<Object> made = new();
    Task<List<CapSleeper>> asked;

    public static bool Near(float hour) => hour > From || hour < To;

    public static CapSleepersShown In(Transform parent)
    {
        var shown = new GameObject("Those who sleep").AddComponent<CapSleepersShown>();
        shown.transform.SetParent(parent, false);
        shown.asked = LowWork.Run(() => CapNights.Of(TestGroundVillages.Plan(CapLanding.Key), CapLanding.HeightAt));
        return shown;
    }

    static readonly List<FolkAsked> nobody = new();
    TownDressed dressed;
    float now;

    void Update()
    {
        using var cost = Cost.Of("CapSleepersShown.Update");
        if (!CityWardrobe.On) return;
        foreach (var h in houses)
        {
            if (!h.sleeps) continue;
            dressed ??= TownDressed.For(CapFolkShown.Clothes, this, nobody);
            foreach (var s in h.all)
                if (CapNights.Abed(s.number, s.child, now)) dressed.Ask(Asleep(s), null);
        }
    }

    FolkAsked Asleep(CapSleeper s)
    {
        var feet = transform.TransformDirection(new Vector3(s.feet.x, 0f, s.feet.y));
        var one = TownDress.Asked(new PlacePerson(s.at, 0f, PlacePose.Sleep, s.number, TownDress.Tall(s.child, s.number)), wears: null, false, s.number * 2);
        (one.at, one.heading) = (transform.TransformPoint(one.at), new Vector2(feet.x, feet.z));
        return one;
    }

    public void At(float hour, Transform eye)
    {
        now = hour;
        if (asked is { IsCompleted: true })
        {
            if (asked.IsFaulted) Debug.LogException(asked.Exception);
            else
                foreach (var home in asked.Result.GroupBy(s => s.party))
                    houses.Add(new House { all = home.ToList(), middle = home.Aggregate(Vector3.zero, (sum, s) => sum + s.at) / home.Count() });
            asked = null;
        }
        if (eye == null) return;
        var from = transform.InverseTransformPoint(eye.position);
        foreach (var h in houses)
        {
            bool near = Near(hour) && (h.middle - from).magnitude < CapNights.Shown;
            h.sleeps = near && CityWardrobe.On;
            if (CityWardrobe.On) continue;
            if (near && h.laid == null) h.laid = LowWork.Run(() => h.all.ConvertAll(s => CapFolkLaid.Abed(new[] { s })).ToArray());
            if (near && h.drawn == null && h.laid.IsCompletedSuccessfully) h.drawn = System.Array.ConvertAll(h.laid.Result, Drawn);
            if (h.drawn == null) continue;
            for (int i = 0; i < h.drawn.Length; i++) h.drawn[i].enabled = near && CapNights.Abed(h.all[i].number, h.all[i].child, hour);
        }
    }

    MeshRenderer Drawn(CapFolkLaid laid)
    {
        var go = new GameObject("Asleep", typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        var m = new Mesh { name = "Asleep" };
        m.SetVertices(laid.vertices);
        m.SetNormals(laid.normals);
        m.SetUVs(0, laid.uvs);
        m.SetTriangles(laid.triangles, 0);
        m.RecalculateBounds();
        made.Add(m);
        go.GetComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = CapFolkShown.Cloth();
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        drawn.enabled = false;
        return drawn;
    }

    void OnDestroy()
    {
        foreach (var o in made) Destroy(o);
    }
}
