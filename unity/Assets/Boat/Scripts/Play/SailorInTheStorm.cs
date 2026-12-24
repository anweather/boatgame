using UnityEngine;

// The sailor out in the great storm at home (S10; StormOnFoot, behind -storm-over-home): leaned on by the wind where they stand, thrown down in its pushes, and when it takes them washed up under the hill. Without the switch, or away from home, nothing asks.
public partial class Sailor
{
    readonly StormOnFoot onFoot = new();

    Vector3 Blown { get; set; }

    void OutInTheStorm(float dt)
    {
        Blown = Vector3.zero;
        if (RuinKept.Blows == null || dt <= 0f || WashUp.Instance == null || WashUp.Instance.Washing) return;
        var at = World.Of(new Vector2(transform.position.x, transform.position.z));
        var wind = RuinKept.Blows(at);
        float felt = wind.magnitude;
        if (felt <= 0f) return;
        float sea = RuinKept.SeaOver?.Invoke(at) ?? 0f;
        var does = onFoot.Step(dt, felt, Swimming ? 1f : sea, Knocked.Down, boat != null);
        if (does == StormOnFoot.Does.Throws) KnockDown(StormOnFoot.DownFor);
        if (does == StormOnFoot.Does.Takes)
        {
            Debug.Log("STORM took the sailor: they wake under the hill");
            WashUp.Instance.Lose(RuinKept.ComesTo?.Invoke());
        }
        if (does == StormOnFoot.Does.Nothing && !Knocked.Down && boat == null && !Swimming) Blown = StormOnFoot.Push(felt, wind / felt);
    }
}
