// A part of the chart's sheet taken by something drawn, in pixels from its top left corner, so that what comes after keeps clear of it.
internal struct SheetBox
{
    public int x, y, w, h;

    public SheetBox(int x, int y, int w, int h)
    {
        this.x = x;
        this.y = y;
        this.w = w;
        this.h = h;
    }

    public int xMin => x;
    public int yMin => y;
    public int xMax => x + w;
    public int yMax => y + h;

    public bool Overlaps(SheetBox o) => x < o.x + o.w && o.x < x + w && y < o.y + o.h && o.y < y + h;
}
