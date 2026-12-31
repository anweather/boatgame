using UnityEngine;

// The crew of players walked one after another by foreach with nothing made for the walk (one's own body first, then the friends that are here), what is asked of each read only when it is asked: every game of the village and of the trade walks them, some for every one of its people at every frame.
public readonly struct CrewWalked
{
    public Walk GetEnumerator() => new(-2);

    public struct Walk
    {
        int at;

        public Walk(int at) => this.at = at;

        public One Current => at < 0 ? new One(Crews.Here, null) : new One(null, Crews.Shared[at]);

        public bool MoveNext()
        {
            while (++at < Crews.Shared.Count)
            {
                if (at < 0)
                {
                    if (Crews.Here != null) return true;
                    continue;
                }
                var c = Crews.Shared[at];
                if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) return true;
            }
            return false;
        }
    }

    public readonly struct One
    {
        readonly IHere me;
        readonly IShared friend;

        public One(IHere me, IShared friend) => (this.me, this.friend) = (me, friend);

        public bool own => me != null;
        public int id => own ? Shared.Me : friend.Who;
        public string key => own ? OwnRafts.MyKey : friend.Key;
        public Vector3 feet => own ? me.transform.position : friend.Feet;
        public Vector3 eyes => own ? me.transform.position + Vector3.up * SongInPlay.EyesUp : friend.Eyes;
        public bool ashore => own ? !me.Aboard && !me.Swimming : !friend.InWater && friend.Deck == null;
        public bool raised => own ? me.HandRaised : friend.HandRaised;
        public int purse => own ? me.PurseHand : friend.PurseHand;
    }
}
