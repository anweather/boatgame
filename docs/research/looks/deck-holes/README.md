# Holes in the cloud deck without marble rims

Brief 680, 31 December 2026, branch `look/deck-holes`, from `bugfix/1762-flying-faults`. Issue #1762. **No Unity was here:** all pictures are the sky bench's, by the game's own shaders. Nobody has flown it and no frame was timed.

**In short.** The marble is gone: the holes in a grey deck are open now, and nothing is drawn round them. Noon, moonlight and fair skies are the same to the dot. **Not right yet:** the hole itself still looks cut out of paper, all strangers say so; that is the shape of the clouds, not their light. Of the film's two faults, the tilting horizon was already mended; the step in the sea's shade I could not find. I found and mended another step of the same kind.

| Before, above; now, below |
|---|
| ![](before-after.jpg) |

## 1. The cause

Under a grey sky with a low sun a last wash (`OvercastEvening.hlsl`) paints the deck slate. It filled every hole to 95 % with slate, but took its light and dark from the clouds under it. The sunlit edge of a hole came through as a pale line, the hole did not: only the outline was left.

![One thing taken away at a time](one-thing-away.jpg)

The number: of the 2,818 dots along the holes' edges, how many are paler than both the deck and the hole beside them.

| | Outlined |
|---|---|
| as it was, at 960x540 | 45 % |
| as it was, at 480x270 (the rows below are too) | 35 % |
| without the lit rims, the gold, the afterglow, or the sea of cloud | 42, 37, 35, 35 % |
| marched at once, no kept picture | 42 % |
| with the sheet's own shade at a low sun (what I first suspected) | 36 % |
| no sunlight on the clouds | 6 % |
| without the wash | 10 %, but a nearly black deck with orange edges, which the wash was made against |
| **mended**, at 960x540 | **2 %** |

The hole was 3 of 255 paler than the deck; it is 75 now. So it was not a thin shell, a step of the march or the kept picture. The length of the march's step and the far quarter's picture were not tried by themselves.

## 2. What it should look like

![](photographs.jpg)

NASA/Jim Ross, ED04-0056-072 and ED04-0056-074, 6 March 2004, from NASA's image library (not copyrighted, by NASA's media guidelines; the library's entries name no licence). They are **sunsets**, not first light. Slate clouds, paler gaps with streaks of lit high cloud in them, no outline of one width. Only these two: Wikimedia Commons and Openverse refused my requests, so I left them; there I would have looked for "stratocumulus, sunrise, over sea".

## 3. Mended, at every hour and cover

A hole stays open, its edge is a little wider, and the light on its edge is held to the deck's, less so toward the sun. From 0.6 to 0.8 cover the holes close: a closed overcast stays the one deck it was, with its faint rolls.

![24 views, before over after](row-of-24.jpg)

| | Largest mean change, of 255 | Largest of any dot |
|---|---|---|
| noon and moon, all 12 | 0 | 0 |
| a fair sky at first light (cover 0.2) | 0 | 0 |
| low sun, cover 0.8 and 0.95 | 0.5 | 16 |
| low sun, cover 0.65 | 3.7 | 49 |
| low sun, cover 0.5 | **8.9** | 66 |

**The change to look at is cover 0.5:** the clouds keep their light, but the sky between them is a deeper blue, for no slate lies over it any more.

## 4. The film's two faults

- **The horizon at 22.68 s: mended before this branch.** By the play's script it is the moment of flying off the heeled raft. The filmed build dropped the raft's lean in one frame; since then `ViewTilt.cs` eases it, and its 9 tests pass, "flown or stepped off" among them.
- **The step in the sea's shade at 61.98 s: not found.** By the flight's plan the eye comes down through about 1,400 m then, near the clouds' floor at 1,500 m. Drawn 2 m apart on both sides of that floor, the clouds' shade on the sea is the same.
- **Another one, found on the way and mended.** Since the film, all cloud shadows on sea and land went out in one frame as one climbed past some 2,135 m, and came back in one going down. They fade now over 270 m (`_CloudShadowOver`). A test holds it; no picture was made of it.

## 5. What it costs

Under a grey sky with a low sun 42 sums a dot more, of 8769 for the whole sky (0.5 %), so "no dearer" is not quite kept. No texture is read more. At noon, by night and in a fair sky the wash is not run. Every surface that takes cloud shadow has one blend more.

## Strangers

Three, twice; new ones the second time.

- **First round:** nobody saw veins in the four other skies. In the marbled view all three found the hole hard-edged like torn paper, with a smoky ribbon beside it. I widened the edge and took the ribbon away.
- **Second round:** one was shown old and new, unnamed: the new is "clearly" more like a real sky; in the old one "strong" outlines, veins and "a ghostly face with two ringed eyes". Two still called the marbled view "no": a hole cut out and pasted on, brush strokes in it, a faint curved line on its left.
- Of the others, broken cloud and evening heaps were "nearly", the heavy deck at 0.65 "no": flat, with a brown glow in front of it.

## Left

1. **The hole's hard, torn shape.** It is in how the sheet's thickness is cut (`CastDensity`), which noon has too, so a change there touches skies the user likes.
2. **The streaks in the hole** are the torn high veils, a look of its own; they go when that is taken away. The hole now shows them.
3. The deck at 0.65 is flat, and its brown glow lies on it like a stain. It was so before.
4. The film's step at 61.98 s: film the way down again, one line a frame with the weather map's landing and the height.

## Proved

- `tools/sky-bench/deck-holes.test.mjs` (new): fails on the old shader (39 % outlined), passes now (1 %).
- After the last change to the shader: that test, soft edges (2), and every shader that reads it compiles for Windows and the Mac.
- Before the last change (it touches this wash alone): the sky's 830 tests, the view's tilt 9, the bench's own 25, no specks, no boxes, samplers, level stripes; all 88 assemblies; Sea, Reef and CliffRock with the fading shadow. The other shaders that take cloud shadow were not compiled one by one.
- The lint ends "no errors".
