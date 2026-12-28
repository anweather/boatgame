# The ice (`Boat.Ice`)

The ice wall in the north and what comes off it (W03 to W07; its own module since R38, out of the far view): the wall's
plain sums (`IceWall`: its line, bays, headlands and seracs fixed by the seed; `IceStrip`: its face as mesh data; `IceFoot`:
the brash and the surge at its foot; `IceMist`), the drifting ice before it (`IceDrift` where each piece lies, `IceShape` its
shape), the calvings (`IceCalving`), the brash at its foot (`IceBrash`) and the ice broken by a meteor or a calving
(`IceBreaks`: the bites out of the wall and the drifting ice shattered, filled back in from the north, saved as the
save's `ice`), each drawn by its `*Drawn` component laid on the sea by the sea's part (`Sea/Editor/SeaPart.cs`). Near
things solid to a hull, above the sea. It is not the iceberg charm (the meteor's `Iceberg`), the warmth or the ice a
body holds (the world's `IceBody`, `IceMelt`), nor the far view's islands.

- **Faces:** `IceFaces`: the weather's clock the mist comes and goes by (`WeatherClock`, the game's pace; the world's
  clock while unfilled), the sea's wave height the mirror lies on (`SeaHeight`), the sea's surface the near drifting ice
  and the brash ride (`Surface`, W05; none while unfilled, and the ice then rides still water) and the water a ring
  wave adds at many places at once (`AddedWater`, W27) and where each boat this machine runs lies (`HullsRunHere`,
  #1380: the drifting ice and the wall's face are made solid round each and the camera, `IceSolidNear`), all filled by the game with the sea's and the sky's
  (`Play/SeaFacesFilled.cs`); the islands' seed and which islands are near come through the far view's face
  (`FarFaces.Islands`, `IslandsSeen`; `IceDrift.LandNear`, #1553). The sky's view through the mist is handed to the sky the other way, `SkyFaces.MistSee`
  (`IceMist.See`), filled there too, so the sky names no ice.
- **Faces' rules (R31):** `IceFaces.Reset` (`SubsystemRegistration`) begins each play session unfilled and clears the
  broken ice (`IceBreaks.Clear`); `SeaFacesFilled.Fill` (`AfterAssembliesLoaded`, and as the Editor loads) fills it.
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Climate`, `Boat.Far` (the map lets it use the sky, the air and the sea too).
  Used by the boats (`BoatAfloat`: a hull striking the ice is holed as on rock, `IceWallDrawn.IsIce`), the meteor
  (`IceCalvings`, `IceStrikes`), the player (the hurry's dangers, `HurryDangers`; the faces filled), the menu and the
  network (the broken ice saved, loaded and sent to a joiner), the Editor's parts (`SeaPart`) and the measurers.
- **Shaders:** `Shaders/IceWall.shader`, `Shaders/IceReflect.shader` (its mirror in calm water), `Shaders/IceSurge.shader`
  (foam and spray at its foot) and `Shaders/IceMist.shader` over `Shaders/IceWall.hlsl` and `Shaders/IceFace.hlsl`;
  `Shaders/IceDrift.shader` (the drifting ice and the calving's crack in the face) and `Shaders/IceBrash.shader` (the
  packed brash). IceDrift and IceWall keep DepthNormals passes so the brash's depth test sees them. They include the
  air's `../../Air/Shaders/Air.hlsl` and `CloudShadow.hlsl`. `IceWallDrawn` hands the sea's shader the wall's cold
  (`_IceWall`, read by `Sea/Shaders/Sea.shader`: the sea greys and cools from 30 km).
- **The wall made off the frame's thread (T181):** each time the eye has sailed `IceWall.MoveBy` along it, the wall's
  strip, shelter, dents, normals, brash, surge and mist are worked out by `IceWallMake` (plain, in the core) on a worker
  from a copy of what they read; `IceWallDrawn` hands the finished lists to spare meshes a list a frame (`Hands`, #1647; at once they took
  4 to 6 ms) and draws the old wall until the last, when all are swapped together. Only a scripted run waits for the first make, and a new seed for its own.
- **Gathered by hand (W24, plain, not in play yet):** `IceGather`: which piece or face a hand reaches (`Reaches`, `FaceAt`), the
  blows a block takes by what is held (`Blows`: drift 6, the face 4, a face cracking or fresh from a fall 2 with a point; twice that with a
  blunt thing; below 0 it cannot) and the block (`FromDrift`, `FromFace`); small brash is lifted whole. `IceTaken` counts the blocks each piece has given;
  the last one hands back an `IceBreaks.Shatter` for the caller to `IceBreaks.Add` and send as a meteor's (they share its `Most`, 256).
- **Tests:** `core/Tests.Ice/` (`IceGatherTests`, `IceWallTests`, `IceDriftTests`, `IceBreaksTests`, `IceSolidNearTests`, `IceWallMakeTests`, `IceLandTests`), its own project; no Unity tests yet.
- **Prove a change:** `picked.mjs --run`; the ice's views (`tools/views/far/ice-wall-views.txt`),
  `tools/measure/meteor/ice-bite.mjs` and `ice-look.mjs`, and two players (`make/net.mjs <folder> 70 local ice`,
  `icelate`, and `260 local icenear` for the ice solid round a friend's boat the host runs); the golden views and the horizon set for anything the far views see.
- **Gotchas:** the world's drop and the horizon's dip are `Air.hlsl`'s alone, never copied into an ice shader (the
  lint); every peer lays the same ice from the seed and the world's clock, and the broken ice only by the strikes
  every peer runs, so nothing here may read a chance or the real clock.
- **Doc:** `../../../../docs/sky-and-light.md` (the ice wall, the drifting ice, the calvings, the ice broken).
