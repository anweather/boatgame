using UnityEngine;

// A boat a view holds where it laid her (T65): kept at her place and heading each physics step, riding the sea there, so a view taken alone and in the whole set has her in the same place however long it waited for the islands, her sail squared again once the view's weather is set (Again), drawn where she is held rather than between physics steps, and stowed again when the view lets go if she was a spare stowed before it, so she sails into no later view; the view lets go by destroying it.
[DefaultExecutionOrder(100)]
public sealed class ViewHeld : MonoBehaviour
{
    Boat boat;
    Vector3 at;
    float heading;
    bool stowed;
    RigidbodyInterpolation drawn;

    public static ViewHeld Hold(Boat boat, Vector3 at, float heading, bool stowed)
    {
        var held = boat.gameObject.AddComponent<ViewHeld>();
        held.boat = boat;
        held.at = new Vector3(at.x, 0f, at.z);
        held.heading = heading;
        held.stowed = stowed;
        held.drawn = boat.Body.interpolation;
        boat.Body.interpolation = RigidbodyInterpolation.None;
        held.Keep();
        return held;
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("ViewHeld.FixedUpdate");
        Keep();
    }

    void Keep()
    {
        var body = boat.Body;
        var sea = SeaInScene.Handed;
        var turned = Quaternion.Euler(0f, heading, 0f);
        var p = sea.Here ? boat.Afloat.Floating(sea, at) : at;
        var q = sea.Here ? boat.Afloat.Level(sea, p, turned) : turned;
        if (!body.isKinematic) body.isKinematic = true;
        body.position = p;
        body.rotation = q;
        boat.transform.SetPositionAndRotation(p, q);
    }

    public void Again()
    {
        if (boat.Sail != null) boat.Sail.Square();
        Keep();
    }

    public void LetGo()
    {
        if (boat != null && boat.Body != null)
        {
            boat.Body.interpolation = drawn;
            boat.Body.isKinematic = false;
            if (stowed) boat.Stow(true);
        }
        Destroy(this);
    }
}
