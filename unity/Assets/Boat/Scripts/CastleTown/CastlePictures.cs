using UnityEngine;

// The pictures woven and painted for the castle town's rooms (#1824), a letter a stitch: a stag in a wood, a ship coming home to the castle, a lady with a hound, the island as a map, and the nursery's beasts. Dye says what a letter is dyed.
public static class CastlePictures
{
    public static readonly string[] Stag =
    {
        "rrrrrrrrrrrrrrrrrrrrrrrr", "rgyggyggyggyggyggyggyggr", "rgbbbbbbbbbbbbbbbbbbbbgr", "rgbbbddbbbbbbbbbbbddbbgr", "rgbbddddbbobbobbbddddbgr", "rgbddDdddbobbobbddDdddgr", "rgbdddddDbbooobbdddDddgr", "rgbddDdddbbbobbbddddddgr", "rgbbdddDbbbooobbbdDddbgr", "rgbbbttbbbbowobbbbttbbgr", "rgbbbttbbbbbooooobttbbgr", "rgeebtteebbboooooottbegr", "rgeeettteebbooooooteeegr", "rgeeettteeeeoeeeeotteegr", "rgeyeeeeeeyeoeeyeoeeeegr", "rgeeeeyeeeeeoeeeeoeeyegr", "rgewfeeeeefeeeeeefweeegr", "rgeeefeewfeeeefeeefeewgr", "rgyggyggyggyggyggyggyggr", "rrrrrrrrrrrrrrrrrrrrrrrr",
    };

    public static readonly string[] Ship =
    {
        "bbbbbbbbbbbbbbbbbbbbbbbb", "bogoogoogoogoogoogoogoob", "bobbbbbbbbbbbbbbbbbbbbob", "bobbbbbbbyybbbbbbbbsbbob", "bobbbbbbyyyybbbbbbsssbob", "bobbbbtwwwwwbbbbbssSssob", "bobbbbtwrwrwwbbbbsSsSsob", "bobbbbtwwrwwwwbbbsssssob", "bobbbbtwrwrwwwbbbsSsSsob", "bobbbwtwwwwwwbbbbsssssob", "bobbwwtbbbbbbbbbbeeseeob", "bobbbbtbbbbbbbbbeeeeeeob", "boottttttttttobbeeeeeeob", "booottttttttoobbeedeeeob", "bocoottttttooccceddeeeob", "boccccwccccccwccccdeeeob", "bocwccccccwccccwcccccwob", "boccccwccccccccccwccccob", "bogoogoogoogoogoogoogoob", "bbbbbbbbbbbbbbbbbbbbbbbb",
    };

    public static readonly string[] Lady =
    {
        "rrrrrrrrrrrrrrrrrrrr", "rygyygyygyygyygyygyr", "rgCCCCCCCCCCCCCCCCgr", "rgCfCCCCCrrCCCCCwCgr", "rgCCCwCCrooRCCfCCCgr", "rgCCCCCCroporCCCCCgr", "rgCCddCCrpppRCCdCCgr", "rgCddddCCrpRCCdddCgr", "rgCddddCbbybbCdddCgr", "rgCdDddbbbybbbdDdCgr", "rgCCttCbpbybbpCtCCgr", "rgCCttCpbbybbCpwwCgr", "rgCCttCCbbybbCCwwwgr", "rgCfCCCbbbybbbCwCwgr", "rgCCCCCbbbybbbCwCwgr", "rgCCwCbbbbybbbbCCCgr", "rgeeeebbbbybbbbeeegr", "rgeefebbbyyybbbefegr", "rygyygyygyygyygyygyr", "rrrrrrrrrrrrrrrrrrrr",
    };

    public static readonly string[] Isle =
    {
        "oooooooooooooooooooooooooo", "occccccccccccccccccccccwco", "ocwccccccccccccccccccccccO", "occccccffffffccccccccccccO", "occcfffeedeeeffccccwcccccO", "occfeedDddeeeeeffccccccccO", "ocfeedddDdeeeeeeefcccccccO", "ocfeessddeeettteeefccccccO", "ocfeesSeeyyyrrtteeeffccccO", "ocfeessyyeeetrrtyyyeefwccO", "ocfeeesseeeetttteeeyyfwccO", "ocfeeeeeyeeeeeeeeeeefccccO", "occfeeyyyyyeeedddeeefccccO", "occcfeyyyyeeedddDdeefccccO", "occccffeeeeeeddddeefcccccO", "occcccccfffeeeeefffccccccO", "ocwccccccccfffffcccccwcccO", "occcccwcccccccccccccccccrO", "occccccccccccccccccccccrwr", "oooooooooooooooooooooooooo",
    };

    public static readonly string[] Bear =
    {
        "    oo      oo    ", "   oooo    oooo   ", "   oootttttttoo   ", "    tttttttttt    ", "    ttnttttntt    ", "    tttttttttt    ", "    ttttnntttt    ", "     tttoottt     ", "    tttttttttt    ", "   tttttwwtttttt  ", "  tttttwwwwtttttt ", "  tt tttwwttt  tt ", "     tttttttt     ", "     ttt  ttt     ", "    oooo  oooo    ",
    };

    public static readonly string[] Whale =
    {
        "       b  b       ", "      b bb b      ", "        bb        ", "    BBBBBBB       ", "  BBBBBBBBBBB   BB", " BBBBBBBBBBBBBBBB ", " BnBBBBBBBBBBBBB  ", " BBBBBBBBBBBBB BB ", " wwwwwwwwBBBB     ", "  wwwwwwwww       ",
    };

    public static readonly string[] Bird =
    {
        "      rr      ", "     rrrr     ", "    yrnrr     ", "     rrrrr    ", "     rrwwrrrr ", "    rrwwwwrrrr", "    rrrwwwrr r", "     rrrrrr   ", "       oo     ", "gg     oo   gg", " gtttttttttgg ",
    };

    public static readonly string[] Tree =
    {
        "      gggg      ", "    gGgggggg    ", "   gggGggrggg   ", "  ggrgggggGggg  ", "  gGggggrggggg  ", " ggggrggggGgrgg ", " gGgggggggggggg ", "  gggggGggrggg  ", "   ggrgttgggg   ", "    gg tt gg    ", "       tt       ", "       tt       ", "       tt       ", "      tttt      ",
    };

    public static Color32 Dyed(char c) => c switch
    {
        'r' => new Color32(140, 40, 36, 255),
        'R' => new Color32(96, 28, 30, 255),
        'g' => new Color32(78, 98, 58, 255),
        'G' => new Color32(104, 124, 68, 255),
        'y' => new Color32(198, 158, 80, 255),
        'b' => new Color32(56, 78, 112, 255),
        'B' => new Color32(72, 100, 126, 255),
        'C' => new Color32(34, 52, 58, 255),
        'd' => new Color32(50, 72, 46, 255),
        'D' => new Color32(90, 108, 58, 255),
        't' => new Color32(108, 76, 48, 255),
        'o' => new Color32(172, 124, 76, 255),
        'O' => new Color32(150, 106, 64, 255),
        'e' => new Color32(120, 126, 72, 255),
        'f' => new Color32(196, 172, 118, 255),
        'w' => new Color32(222, 212, 186, 255),
        'p' => new Color32(212, 172, 140, 255),
        'c' => new Color32(92, 122, 130, 255),
        's' => new Color32(196, 188, 170, 255),
        'S' => new Color32(70, 66, 70, 255),
        _ => new Color32(42, 34, 32, 255),
    };
}
