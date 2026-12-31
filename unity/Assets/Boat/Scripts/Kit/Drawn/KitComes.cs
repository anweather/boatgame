using UnityEngine;

// The Unity side of KitComing (brief 638): each mesh it hands over is raised out of sight, and the whole is shown, and given to whoever asked, once the last one stands.
public sealed class KitComes
{
    readonly KitComing coming;
    readonly string name;
    Transform raising;

    public KitComes(string name, KitComing.Pictures pictures)
    {
        this.name = name;
        coming = new KitComing(pictures);
    }

    public void Ask(System.Func<KitMesh> make) => coming.Ask(make);

    public Transform Step(Transform under)
    {
        if (!coming.Waits) return null;
        if (coming.Next(GameClock.Frame) is { } group)
        {
            if (raising == null)
            {
                raising = KitDrawn.Root(under, name);
                raising.gameObject.SetActive(false);
            }
            using (Cost.Of("KitComes.Raise")) KitDrawn.Raise(raising, name, group, false);
        }
        if (coming.Failure != null) Debug.LogException(coming.Failure);
        if (!coming.Whole) return null;
        coming.Taken();
        var stands = raising != null ? raising : KitDrawn.Root(under, name);
        raising = null;
        stands.gameObject.SetActive(true);
        return stands;
    }

    public void Gone()
    {
        coming.Forget();
        KitDrawn.Gone(raising);
        raising = null;
    }
}
