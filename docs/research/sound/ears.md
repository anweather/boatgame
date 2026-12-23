# Ears for those who cannot hear (brief 221)

Who makes our sounds cannot hear them. This is a machine that says what it hears, and where it may be believed.

```
node tools/sound/sound.mjs listen <wav or folder> [--ask "rain on a thatched roof"] [--as rain,surf]
node tools/sound/sound.mjs critic <folder> --out unity/Builds/sound/mine --title "My round 2"
node tools/sound/hear.mjs render                 # the ten places as files, as the game plays them today and with -ears
node tools/sound/hear.mjs fire                   # the page: stand by the fire and listen, walk, turn the head
node tools/sound/sound.mjs prove                 # hold the listener itself to the real recordings again
```

The first run makes a Python venv beside the clone (`sound-venv`) and fetches the models (2.3 GB, `sound-models`) and the real
recordings (`sound-refs/ears`); nothing of it is in the repository. A clip takes about 5 s, and none is listened to twice.

`--as` says which real sets it should lie near; without it the file's name does (`sea-`, `surf-`, `rain-`, `hull-` and so on, `ours` in
`ears.json`). The sets, the words asked and AudioSet's names for each: `ears.json`; the proof's numbers: `listener.json`.

## The three ears

| Model | What it says | Licence |
|---|---|---|
| PANNs Cnn14 (zenodo.org/records/3987831) | which of AudioSet's 527 sounds | code MIT, weights CC BY 4.0 |
| Audio Spectrogram Transformer (huggingface.co/MIT/ast-finetuned-audioset-10-10-0.4593) | the same, another way | BSD 3-Clause |
| CLAP, larger general (huggingface.co/laion/larger_clap_general) | how near a sound lies to any words | Apache 2.0 |

**The real recordings** are 130 clips in 14 sets, each released CC0 on freesound and published in FSD50K (`ears.json` has each one's
number: freesound.org/s/ and the number). T181's own recordings lie on the machine that made them; freesound turns this one away.
Everything, real and ours, is heard at the game's 22,050 Hz, or the machine would tell ours by its missing highs.

