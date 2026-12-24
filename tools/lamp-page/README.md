# The lamp's page

Two rafts, a dark sea, a kilometre between them, a lamp with a lid in each (`docs/design/studies/lamp-with-a-lid/`). The lid, the winks, how far they are seen, the lamp's shape and the light that answers from the hills are the game's own C#
(`Land/LampLid`, `WinkLine`, `LampSeen`, `LidLampShape`, `WinkAnswer`), turned to JavaScript; the sea, the sky, rowing at 5 m/s and the four places are the page's stand-ins.

```sh
node tools/lamp-page/make.mjs                    # makes out/
node tools/lamp-page/make.mjs --push "what"      # and puts it on pages/lamp, by force, that branch only
node tools/lamp-page/look.mjs folder             # its pictures
node --test tools/lamp-page/page.test.mjs        # two tabs: every wink as long as it was made
node tools/lamp-page/play.mjs serve 8331 folder quiet   # a night for two who play by words; then: play.mjs do 8331 0 "wink 0.3 0.4 0.3; wait 5"
```

With friends it asks the live room an artifact is offered (`window.claude.use('room')`, the capability `room`); without one it is played alone, against a raft that gives back every wink and comes to a lamp left open. `#quiet` in the address leaves out the light on the hills.
