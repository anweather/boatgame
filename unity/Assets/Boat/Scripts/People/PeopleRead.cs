using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

// The people's files read once for every village, ship and singer (#149, #1708): the rows, the moves and the far figures whole. Of a near figure only its squares of colour are kept (Painted); whoever packs its body reads it whole and lets it go (Whole), for the forty of them are a hundred megabytes read and five in their files. Who acts by the moves (PersonActing) keeps what it is laying, so every village makes its own.
public sealed class PeopleRead
{
    public readonly PeopleRows rows;
    public readonly PersonMoves moves = new();
    public readonly LighterFolk lighter;
    public readonly Dictionary<string, PersonShape> far = new();
    readonly Dictionary<string, byte[]> near = new();
    readonly ConcurrentDictionary<string, PersonShape> painted = new();

    public PeopleRead(string people, string parts, IEnumerable<(string name, byte[] data)> moves, IEnumerable<(string name, byte[] data)> crowd, IEnumerable<(string name, byte[] data)> whole, byte[] lighter = null)
    {
        this.lighter = lighter != null ? new LighterFolk(lighter) : null;
        rows = new PeopleRows(people, parts);
        foreach (var (name, data) in moves) this.moves.Add(name, data);
        foreach (var (name, data) in crowd) far[name] = new PersonShape(name, data);
        foreach (var (name, data) in whole) near[name] = data;
    }

    public PersonShape Whole(string name)
    {
        var shape = new PersonShape(name, near[name]);
        painted[name] = shape.Bare();
        return shape;
    }

    public PersonShape Painted(string name) => painted.TryGetValue(name, out var kept) ? kept : Whole(name).Bare();
}
