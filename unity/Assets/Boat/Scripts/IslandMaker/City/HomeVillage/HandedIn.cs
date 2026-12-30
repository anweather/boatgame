using System;

// A village's plan that play lays and the places are drawn from, and the ground it stands on: handed in by whoever lays it, made once when first asked for, and made anew when another is handed in. Asked for before anything was handed, it says what is missing.
public sealed class HandedIn<T> where T : class
{
    readonly string missing;
    Func<T> from;
    T made;

    public HandedIn(string missing) => this.missing = missing;

    public ITestGround Ground { get; private set; }

    public bool There => from != null;

    public T Value => made ??= from?.Invoke() ?? throw new InvalidOperationException(missing);

    public void Hand(Func<T> laid, ITestGround drawn) => (from, Ground, made) = (laid, drawn, null);
}
