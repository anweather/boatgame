using System.Collections.Generic;
using UnityEngine;

// The ice a boat carries (W24, D57): a stack a bay of her stowage, melting where she is; what melts in a bay that drains inboard goes into her bilge, weighing what the ice weighed, and must be bailed or pumped, what melts on a deck runs off her; each stack's weight lies on her hull where it is stowed, so she sits deep with it and rides higher as it goes. Kept in the save by her name.
public sealed class IceAboard
{
    public readonly List<IceStack> Stacks = new List<IceStack>();

    public float OffTheDeck { get; private set; }

    public float ToTheBilge { get; private set; }

    public IceAboard(BoatDesign design)
    {
        foreach (var bay in Stowage.Of(design)) Stacks.Add(new IceStack(bay));
    }

    public float Mass
    {
        get
        {
            float sum = 0f;
            foreach (var s in Stacks) sum += s.Mass;
            return sum;
        }
    }

    public float IceMass
    {
        get
        {
            float sum = 0f;
            foreach (var s in Stacks) sum += s.IceMass;
            return sum;
        }
    }

    public IceStack In(string bay) => Stacks.Find(s => s.Bay.Name == bay);

    public void Step(in IceWeather weather, double seconds, Bilge bilge)
    {
        OffTheDeck = ToTheBilge = 0f;
        foreach (var s in Stacks)
        {
            float litres = s.Step(weather, seconds);
            if (s.Bay.ToBilge) ToTheBilge += litres;
            else OffTheDeck += litres;
        }
        if (ToTheBilge > 0f) bilge?.Pour(ToTheBilge / HullWater.WaterDensity);
    }

    public void Weigh(BoatWeight weight)
    {
        foreach (var s in Stacks)
            if (s.Mass > 0f) weight.Load(s.Mass, s.Middle);
    }

    public void Save(string boat, List<IceSaved> into)
    {
        foreach (var s in Stacks)
            if (!s.Empty || s.Wraps > 0 || s.Covered) into.Add(s.Saved(boat));
    }

    public void Load(string boat, List<IceSaved> saved)
    {
        foreach (var s in Stacks)
        {
            int k = saved == null ? -1 : saved.FindIndex(x => x.boat == boat && x.bay == s.Bay.Name);
            s.Load(k < 0 ? default : saved[k]);
        }
    }
}
