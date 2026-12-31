using System.Collections.Generic;
using UnityEngine;

// The colour each painting has on the whole, written down: averaging one holds a frame for up to half a second, and a town read from its file asks all of its own in one frame.
public static class PaintedMeans
{
    static readonly Dictionary<string, Color> known = new()
    {
        { "cask-256x256", new Color(0.4540577f, 0.40690735f, 0.33485144f) },
        { "cask-dark-256x256", new Color(0.2269311f, 0.18668088f, 0.14821255f) },
        { "cliff-face-2048x3584", new Color(0.4815883f, 0.46992207f, 0.39457223f) },
        { "cliff-rock-2048x512", new Color(0.5035869f, 0.48960555f, 0.46400058f) },
        { "crown-under-1024x512", new Color(0.38239172f, 0.32638705f, 0.109877415f) },
        { "dead-coral-512x512", new Color(0.51285547f, 0.47498f, 0.40456146f) },
        { "drift-boards-2048x512", new Color(0.5934424f, 0.5357637f, 0.4543597f) },
        { "dry-stone-2048x512", new Color(0.27412105f, 0.26804283f, 0.22496566f) },
        { "flagstones-2048x768", new Color(0.34168777f, 0.32217005f, 0.29228732f) },
        { "home-bands-1024x256", new Color(0.54428303f, 0.44965655f, 0.28345153f) },
        { "home-fire-128x256", new Color(0.8826286f, 0.45950997f, 0.10493269f) },
        { "hull-bleached-2048x1024", new Color(0.46107954f, 0.42506313f, 0.36702445f) },
        { "hull-brown-2048x1024", new Color(0.32098696f, 0.2657517f, 0.20078161f) },
        { "hull-old-tar-2048x1024", new Color(0.24211305f, 0.20356938f, 0.1591486f) },
        { "hull-tarred-2048x1024", new Color(0.1509755f, 0.1324113f, 0.108472265f) },
        { "laid-line-512x128", new Color(0.5126138f, 0.41260502f, 0.2751412f) },
        { "laid-rope-1024x256", new Color(0.4097868f, 0.3547465f, 0.24430823f) },
        { "lamp-panes-64x64", new Color(0.7362697f, 0.55137265f, 0.2921331f) },
        { "log-ends-1024x256", new Color(0.31270087f, 0.2455858f, 0.17031133f) },
        { "market-boards-2048x512", new Color(0.33273473f, 0.28789034f, 0.22071132f) },
        { "quay-boards-2048x512", new Color(0.43442434f, 0.39387715f, 0.32534558f) },
        { "quay-stone-2048x512", new Color(0.31356004f, 0.30357292f, 0.30024582f) },
        { "raft-log-1024x1024", new Color(0.39127618f, 0.32185605f, 0.24952748f) },
        { "raft-mat-512x1536", new Color(0.5271418f, 0.4288131f, 0.25622648f) },
        { "raft-mat-worn-512x1536", new Color(0.48331434f, 0.38971424f, 0.23194066f) },
        { "roof-hem-256x256", new Color(0.47446233f, 0.39811632f, 0.25682107f) },
        { "roof-leaf-256x256", new Color(0.47446233f, 0.39811632f, 0.25682107f) },
        { "roof-thatch-1024x512", new Color(0.39111373f, 0.323809f, 0.19439745f) },
        { "roof-under-1024x768", new Color(0.44098756f, 0.3572696f, 0.20689842f) },
        { "rope-128x128", new Color(0.44267204f, 0.35604134f, 0.2377933f) },
        { "sack-cloth-1024x512", new Color(0.41085574f, 0.3283853f, 0.24134406f) },
        { "scales-2048x1024", new Color(0.468525f, 0.507133f, 0.4896872f) },
        { "shelf-boards-2048x512", new Color(0.29738942f, 0.23648363f, 0.17357767f) },
        { "ship-deck-1024x512", new Color(0.544923f, 0.49202114f, 0.40600368f) },
        { "split-fish-256x512", new Color(0.6410915f, 0.5142739f, 0.36221853f) },
        { "stilt-boards-2048x512", new Color(0.25208274f, 0.20167962f, 0.16257429f) },
        { "stilt-boards-pale-2048x512", new Color(0.28359675f, 0.23201427f, 0.18530661f) },
        { "stilt-leaf-2048x1536", new Color(0.3986336f, 0.35088843f, 0.24531475f) },
        { "stilt-lime-2048x640", new Color(0.51516587f, 0.48784995f, 0.4214439f) },
        { "stilt-lime-fresh-2048x640", new Color(0.63382375f, 0.6031741f, 0.5304913f) },
        { "stilt-mud-2048x640", new Color(0.37999803f, 0.359819f, 0.30113763f) },
        { "stilt-plait-1024x192", new Color(0.5454765f, 0.4214851f, 0.22319373f) },
        { "stilt-post-1024x512", new Color(0.35284021f, 0.28868377f, 0.2461257f) },
        { "street-boards-512x1024", new Color(0.56316876f, 0.5103335f, 0.42234913f) },
        { "thrown-clay-256x256", new Color(0.5040664f, 0.30979323f, 0.2062766f) },
        { "water-cask-512x512", new Color(0.30083856f, 0.26924258f, 0.22259584f) },
        { "wet-rock-2048x512", new Color(0.2956587f, 0.2781249f, 0.25332108f) },
        { "white-blocks-2048x512", new Color(0.63788265f, 0.6227799f, 0.5749648f) },
        { "woven-green-1024x512", new Color(0.31540367f, 0.32938784f, 0.2509325f) },
        { "woven-weed-1024x512", new Color(0.4155167f, 0.4283028f, 0.33050236f) },
        { "wrap-blue-1024x512", new Color(0.37521026f, 0.38113457f, 0.38012677f) },
        { "wrap-red-1024x512", new Color(0.42510295f, 0.16968045f, 0.11484971f) },
        { "wreck-planks-1024x1024", new Color(0.58205444f, 0.5283866f, 0.44626105f) },
    };

    public static Color? Of(KitPainting p) => known.TryGetValue(Called(p), out var mean) ? mean : null;

    public static string Called(KitPainting p) => p.name + "-" + p.width + "x" + p.height;
}
