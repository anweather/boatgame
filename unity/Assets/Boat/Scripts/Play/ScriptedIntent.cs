using UnityEngine;

// A test's or the scripted run's hands, feet and eyes for the player (B170; Sailor's Test hooks set it): take hold of one thing and push the move keys one way, or look at a place with the hands closed or open, a jump, the rest key, running. Laid over what the devices gave, in two steps as Sailor.Update did before: the thing to take (Sailor takes it), then the hands and the look, which need to know whether the left hand holds something. Plain C#, built in the core.
public sealed class ScriptedIntent
{
    public Grip? grip;
    public Vector2 move, aim;
    public int hold;
    public System.Func<Vector3?> look;
    public bool jump, rest, run;

    public SailorIntent Take(SailorIntent i)
    {
        i.jump |= jump;
        jump = false;
        i.rest |= rest;
        rest = false;
        i.runHeld |= run;
        if (grip.HasValue)
        {
            i.move = move;
            i.left = true;
            i.take = grip;
        }
        return i;
    }

    public SailorIntent Hands(SailorIntent i, bool leftHolds)
    {
        if (hold == 0) return i;
        i.stick = Vector2.zero;
        i.left = hold > 0 && hold != 3;
        i.right = hold == 2 || hold == 3 || (hold == 1 && look != null && leftHolds);
        i.look = aim;
        if (hold < 0) i.move = Vector2.zero;
        if (!grip.HasValue) i.move = move;
        var to = look?.Invoke();
        if (to.HasValue)
        {
            i.lookAtSet = true;
            i.lookAt = to.Value;
        }
        return i;
    }

    public void TakeHold(Grip? g, Vector2 push)
    {
        grip = g;
        move = push;
        if (g.HasValue)
        {
            hold = 0;
            look = null;
        }
    }

    public void LookAt(System.Func<Vector3?> where, bool closed)
    {
        look = where;
        hold = closed ? 1 : -1;
    }

    public void Close(bool closed) => hold = closed ? 1 : -1;

    public void HandsClosed(bool left, bool right) => hold = left && right ? 2 : left ? 1 : right ? 3 : -1;

    public void Haul(bool haul)
    {
        hold = haul ? 2 : 1;
        move = haul ? new Vector2(0f, 1f) : Vector2.zero;
    }
}
