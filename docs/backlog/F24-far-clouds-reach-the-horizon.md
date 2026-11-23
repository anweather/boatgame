# F24. Far clouds reach the horizon, by day and by night

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **Found by the review of the far field's batch (`docs/studies/audit-2026-11-22/review-batch2.md`, findings 2 and 3)**

## Goal

Two faults left on the line, both in the sky's clouds. At night the sky just over the horizon is a black bank of far cloud (1 to 5 of 255) over a cloudless strip, so the sea under it looks brighter than the sky (the user: "the night sea should not be brighter than the night sky"): far clouds melt toward air that never gets the night's glow (`SkyCommon.hlsl:873-874`, `CloudPass.shader:73`). And from 250 and 500 m a band about 15 pixels tall stands on the line, because no cloud is drawn at or under level or past 60 km (`SkyCommon.hlsl:72, 797`); its slope of 4 of 255 let it past the blank-block rule and its views came off the known list.

## Build

1. Far clouds melt toward the far haze on their bearing as it is at that hour (the night's glow in it), not toward unlit air.
2. Clouds are drawn to the horizon as the eye sees it, at and under level for an eye up to 500 m, thinning into the haze; no cloudless strip between the far cloud and the line.
3. The blank-block rule fails a band on the line with a slight slope (the 250 and 500 m pictures of the last batch's take as fixtures); their views go back on `tools/guards/horizon-known.txt` until this task takes them off.

## Done when

- Seen wrong first: the two faults in pictures from the tip's build, in `docs/backlog/pictures/F24/`, and the tightened block rule failing the 250 and 500 m level views.
- At midnight and 20:00 in fair, fog, storm and wind: the sky in the 2 degrees over the line no darker than the sky 10 degrees up but by the air's own haze (the numbers before and after).
- From 250 and 500 m, level and 30 degrees down: no band on the line (the block and untextured rules' numbers, and the pictures).
- The cloud views' frame rate within their kept lines; the far clouds not streaked (B194's view).
- The check layers the change touches.

## Not in this task

- The sea's own reflected light (F11). Clouds seen from above 500 m (F18, F22).
