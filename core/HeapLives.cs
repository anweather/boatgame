// The one measure of plain memory for every core test project (Tests.props links it): the bytes that live on the heap once all that can be collected is, the heap's size less the gaps in it. Not GC.GetTotalMemory, for on the Mac .NET 8 counts small objects about twice in it (#1763).
using System;

public static class HeapLives
{
    public static long Bytes()
    {
        for (int k = 0; k < 3; k++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true);
        var heap = GC.GetGCMemoryInfo(GCKind.FullBlocking);
        return heap.HeapSizeBytes - heap.FragmentedBytes;
    }
}
