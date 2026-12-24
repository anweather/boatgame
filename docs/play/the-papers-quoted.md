# The papers, quoted: the sentences behind `the-papers.md`

Read at their sources on 2026-12-24. No lawyer has seen this.

## Unity's terms for a game one hands out

| What | In Unity's words | Where |
|---|---|---|
| May it go out | "you may distribute the Unity Runtime as an integrated part of your Projects, solely as embedded or incorporated into your Projects, and solely to third parties to whom you license or sell your Projects [...] in each case pursuant to an agreement that is no less protective of Unity and its licensors and its service providers than this Agreement." | [Editor Software Terms](https://unity.com/legal/editor-terms-of-service/software), 2.2 |
| What it costs | "Unity grants you the right to distribute the Unity Runtime without royalty, revenue share, or a runtime fee, for any Projects created with Unity 6 or any earlier versions" | the same, 2.2 |
| Who may use Personal | "The Financial Threshold for Unity Personal is $200,000 USD for the most recent twelve (12) month period." | the same, 1.1 |
| What a credits page must say | "If a Project you develop using Unity Software includes credits and attributions, you must display the following notice" (the two lines `licences.txt` begins with) | the same, 2.12 |
| The splash | "Added the option on Unity Personal to disable or customize the Made with Unity splash screen", of Unity 6 | [Unity's support page](https://support.unity.com/hc/en-us/articles/212165803-How-do-I-remove-the-Splash-Screen-from-my-build) |
| The packages | "as long as you authored content using the Work under an Engine License, you may distribute the Work in connection with that content as you see fit"; "This License, including the copyright notice associated with the Work, must be provided in all substantial portions of the Work" | [Companion License](https://unity.com/legal/licenses/unity-companion-license), 1 and 5 |
| Burst | "distribution of the Work as binaries integrated with your Project Content, solely to third parties to whom you license or sell your Project Content" | [Package Distribution License](https://unity.com/legal/licenses/unity-package-distribution-license), 1 |
| Privacy | "you will at all times maintain, display and abide by a conspicuously placed privacy policy that makes appropriate disclosures to End Users [...] which privacy policy shall also include a link to the Unity Privacy Policy" | [Terms of Service](https://unity.com/legal/terms-of-service), 8.5 |
| Voices | "To the extent such data is biometric information, including any voice, audio, or facial features, you will obtain any necessary consents for both collection and storage of such information." | the same, 8.5 |
| Children | "If a Project is "directed or enticing to children" under child data laws (including COPPA), and your use of an Offering with that Project triggers those laws, you must notify Unity before you begin use of such Offering." | the same, 8.6 |
| DirectX's file (`D3D12Core.dll`) | "require distributors and external end users to agree to terms that protect it and Microsoft at least as much as this agreement". Unity's own notices call the same part MIT, which asks for less | [its licence](https://www.nuget.org/packages/Microsoft.Direct3D.D3D12/1.618.1/License) |

Nothing found asks a player to click "I agree", or tells a free game among friends apart from any other.

## A draft for the players (not in the game, nothing switched on)

As `terms.txt` beside `Boat.exe`, and one line in the message to friends: "By playing you agree to terms.txt, beside the game."

1. Boat is free. You may play it and give it, whole and unchanged, to a friend.
2. Please do not sell it.
3. It is lent to you to play, not sold: it stays its makers'.
4. Parts of it are other people's. `licences.txt` names them; their own licences hold for those parts.
5. Do not take those parts, Unity's above all, out of the game to use elsewhere, or take them apart, but where the law or their licence lets you.
6. It is unfinished. It comes as it is, with no promise that it works or keeps your saved game.
7. As far as the law allows, neither its makers nor Unity, Microsoft and the others in `licences.txt` answer for any harm from it.
8. Alone, you send us nothing. The launcher asks GitHub whether there is a new version.
9. Playing together over the internet signs you in with Unity by a number, with no name or address, and Unity sees your internet address.
10. Your microphone is then open and your voice goes to the others through Unity's Vivox. M mutes it. We record nothing.
11. What Unity does with that: https://unity.com/legal/privacy-policy
12. If you are under 13, play online only when a parent has said yes to these lines.
13. If you do not agree, delete the game. That ends it.

Lines 8 to 10 are from the code (`NetSession.SignIn`, `NetVoice`, `unity/Assets/Boat/Scripts/Net/`); line 12 does not by itself meet Unity's 8.6.

## The old figure (Unity's Starter Assets)

- [Its shop page](https://assetstore.unity.com/packages/essentials/starter-assets-character-controllers-urp-267961): "Asset is under Unity Companion License." "All the assets can be repurposed and added to your own projects. Review the full licence for usage and redistribution terms: Unity Companion License". The page also says it is deprecated: "If you've already purchased this asset, you will still be able to use it in new and existing projects."
- If a copy came under the shop's [common licence](https://unity.com/legal/as-terms) instead, that too allows "to reproduce, publicly display, publicly perform, transmit, and distribute the Asset as incorporated and embedded in that Licensed Product", never the files by themselves. The licence file in the folder `unity/Assets/Starter Assets` on the PC says which; it was not seen from here.

**Why it was not taken out now.** The brief took it for the old game's alone. It is not:

- The new people stand, walk and run by its three motions (`RobotBody.Set` plays them on every body; `RobotKit.Whole` asks for all of them). With them gone, players fall back to the plain body of limbs.
- The release ships the very files the tools checked, and those tools play the old game (`-nothing-new`), whose body is the figure.

**How it would go,** each step to be looked at in Unity:

1. Let a person's body stand and go by our own moves (`Stand`, `Walk`, `Chase` in `unity/Assets/Boat/People/Moves/`), as `core/PeoplePosed/GamePoses.cs` already does without Unity; the stride must match the ground's speed. Some hours, most of it looking.
2. Without a figure, let `RobotBody.Make` take a person in the old game too, and `RobotKit.Whole` ask only for the people.
3. Take the figure and the motions out of `RobotKitPart`, and the row out of `tools/make/licences/parts.json`; a test that no scene part names `Starter Assets`.
4. Take the old game's golden views and the two-player runs anew: every body in them changes.

Of the rest that only the old game used, nothing is others' work but recordings in the public domain or CC0.

## How the sounds were checked

Each of the 254 recordings' own pages on freesound was read once by a program, on 2026-12-24, for its licence and its author; all say CC0 1.0. The site asks programs to stay away (`docs/research/sound/cap-town.md`), which was not known to this work then: it is not to be done again. A name still missing later is left open, or taken from FSD50K's published list. The 27 from archive.org were read by its public interface.

## What the scan cannot see

`tools/check/private.mjs` reads files as they lie: not inside packed ones (a picture, a sound, the launcher, which is packed small). It was tried on the published 0.0.13 and on our 51 code files compiled here without Unity; the PC's new build is the first whole one.
`licences.txt` holds Velopack's own licence; the notices of the parts inside its setup program were not found in its package.
