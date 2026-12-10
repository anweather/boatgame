# The island flora palette and plant kit (F60)

Made by `dotnet run --project core/Islands -c Release -- flora <folder>`. Colours are sRGB hex; the game keeps them linear (`FloraPalette`).
Greens are sunlit, mid and shade; the tint is the range a plant's own hue (degrees) and brightness move in.

| Kind | Greens | Under | New | Dead | Bark | Flowers | Fruit | Forms | Tint | Height | Zone, band | Habit |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| coconut palm (today) | #C2C85A #7E9A38 #3A5A28 | #9AA67A | #D6D88A | #B07838 | #8C8070 | #E8D9A0 | #6E8E2A #D9902A #7A5530 |  | ±6°, 0.90-1.10 | 2.2-13 m | lowland 0-1; also salt scrub, village gardens | Grove |
| beach vine (today) | #8FB040 #4E7A2A #22482A | #8A9E6E | #A6B860 | #9A7A40 | #7A4E38 |  |  |  | ±8°, 0.88-1.12 | 0.08-0.18 m | strand 0.5-1 | Mat |
| sea grass tuft (today) | #C8C27A #9AA05A #5E6E3E | #B4B48A | #A8B864 | #D8C690 | #8A7A50 |  |  |  | ±8°, 0.90-1.10 | 0.3-0.7 m | strand 0.2-0.7 | Scatter |
| bush (today) | #9CB848 #557F2E #234A2C | #8FA37C | #B0683A | #B89A40 | #5A4632 |  | #3A2A4A |  | ±12°, 0.85-1.15 | 0.6-1.4 m | salt scrub 0.3-1 | Clump |
| flowering bush (today) | #9CB848 #557F2E #234A2C | #8FA37C | #B0683A | #B89A40 | #5A4632 | #E27A9A #F2E6C8 |  |  | ±12°, 0.85-1.15 | 0.6-1.4 m | salt scrub 0.4-1 | Clump |
| screwpine (today) | #A8B852 #627E34 #2E4A2A | #94A478 | #BCC878 | #C8A868 | #7A6650 | #EDE0B0 | #7E9A3A #E08A2A #C8442A | #B8B048 | ±8°, 0.90-1.10 | 3-6 m | salt scrub 0.6-1; also lowland | Clump |
| fern (today) | #A6C24E #5C8E34 #245234 | #88A070 | #B8B858 | #8E5A2E | #3E3426 |  |  |  | ±8°, 0.88-1.12 | 0.5-1.1 m | lowland 0.3-1; also stream bank | Clump |
| thicket (today) | #84A444 #456E2C #1C3E28 | #7E9070 | #A06A3A | #9A7E3C | #4E3E2E |  |  |  | ±8°, 0.88-1.12 | 1.2-2.5 m | stream bank 0.3-1 | Clump |
| beach naupaka | #C4DC6A #8CB848 #44783A | #B4C890 | #D2E48A | #C8B060 | #8A7A5E | #F4F0E8 #E2D4EC | #F2F2EA |  | ±6°, 0.90-1.10 | 1-3 m | salt scrub 0-0.6 | Hedge |
| beach morning glory | #9CC250 #5C9234 #2C5A2C | #9AB078 | #B4CC70 | #A88A48 | #8E4A3A | #D43C9A #C2368E | #7A6040 |  | ±6°, 0.90-1.10 | 0.1-0.3 m | strand 0.3-1 | Mat |
| tree heliotrope | #D2D8C2 #A8B4A0 #6E7E72 | #E0E2D6 | #C8D2B0 | #B4A47A | #8A8478 | #F2F0E6 | #9AA884 |  | ±4°, 0.94-1.06 | 3-6 m | salt scrub 0.1-0.5 | Lone |
| tropical almond | #8EB044 #4E7E2E #24502E | #8EA27A | #B4C46A | #C8402A | #7E7872 | #F0F0E0 | #6E9238 #8E3A4A | #D2442A #E88A2A #E2C03A | ±8°, 0.90-1.10 | 10-20 m | salt scrub 0.7-1; also village gardens | Lone |
| beach mahogany | #6E9E3E #2E6630 #123E2A | #7A9670 | #9AB458 | #B89040 | #6E665E | #F6F2E4 #F0C83A | #7A9A3A |  | ±8°, 0.90-1.10 | 8-16 m | salt scrub 0.3-0.7 | Row |
| breadfruit | #7EA640 #3C6E2E #163E2C | #88A070 | #A8C060 | #C8A040 | #B0ACA2 |  | #A8C850 |  | ±8°, 0.90-1.10 | 12-18 m | village gardens 0-1; also lowland | Lone |
| ti | #8CB84A #4A8A34 #1E5230 | #8AA07A | #B4D070 | #A88A50 | #6E5E4E | #E8D8E8 |  | #B0203A #5A1430 #7A2A6A #E47AA2 | ±10°, 0.88-1.12 | 2-4 m | village gardens 0-1 | Row |
| croton | #A8B83C #5E7E2A #2C4628 | #9AA06A | #E2C040 | #A86A30 | #6A5A44 |  |  | #E8C42E #E8762A #C8302A #8A1E32 #E87A8A | ±12°, 0.88-1.12 | 1-3 m | village gardens 0.2-0.8 | Row |
| red hibiscus | #6EA03E #2E6A2C #123E28 | #78926C | #8AB050 | #C0A040 | #6A5A48 | #D81E24 #F06A9A #F0862A #F2D03A |  |  | ±6°, 0.90-1.10 | 2-5 m | village gardens 0.1-0.9 | Lone |
| frangipani | #94BC50 #55883A #2A5630 | #9AB080 | #B4CC70 | #C8A050 | #A8A49A | #F8F4E6 #F2D04A #EE8AA8 #D83A4A |  |  | ±6°, 0.90-1.10 | 3-8 m | village gardens 0.4-0.6 | Lone |
| banana | #B4D054 #78A83A #3A6A30 | #A8C07A | #D0E07C | #8E6A3A | #8A9A5A | #5A1A3A | #9AB840 #E0B030 |  | ±6°, 0.90-1.10 | 3-6 m | village gardens 0.6-1; also stream bank | Clump |
| beach hibiscus (hau) | #8AB048 #4A7A30 #20482C | #C8CCBC | #A0BC60 | #C0A048 | #7E786C | #F2D838 #E8782A #C8302A |  |  | ±6°, 0.90-1.10 | 4-8 m | stream bank 0-0.5 | Clump |
| kukui | #D4E0A8 #A4BA78 #607E50 | #E2E6CC | #E6ECCC | #B8A060 | #8E8A80 | #F4F0E2 | #9AAA60 |  | ±4°, 0.94-1.06 | 10-18 m | stream bank 0.4-1 | Grove |
| ginger | #8EBA48 #4A8A34 #1E5432 | #88A078 | #ACCC68 | #A88848 | #6E8A44 | #D41E2E #F2E2E2 #E89AA8 |  |  | ±6°, 0.90-1.10 | 1.5-3 m | stream bank 0.2-0.8 | Clump |
| heliconia | #96BC4C #568E36 #245632 | #90A47C | #B0CC6A | #9E7A40 | #6A8240 | #E0281E #F2A02A #F2D23C |  |  | ±6°, 0.90-1.10 | 1.5-4 m | stream bank 0.1-0.6; also village gardens | Clump |
| birds-nest fern | #BCD860 #82B03E #3E7032 | #A8BE80 | #CCE07A | #8A6A3A | #1E1A16 |  |  |  | ±5°, 0.92-1.08 | 0.5-1.5 m | stream bank 0-1; also lowland | Perched |
| pili grass | #E0BC62 #B8783A #6A6232 | #CCB078 | #8EA84A | #9A6A3A | #3A2A20 | #4A3020 |  |  | ±8°, 0.90-1.10 | 0.3-1 m | dry slope 0-1 | Meadow |
| aalii | #B8C450 #748E36 #3C5A2C | #9EA878 | #C4C860 | #A88040 | #5E4E3E | #C8C478 | #C8384A #E07A8A #B8405A #ECDCB8 #B8946A |  | ±8°, 0.90-1.10 | 1-4 m | dry slope 0.3-1; also hilltop | Scatter |
| uluhe fern | #C2D454 #86AE3A #486E30 | #B4C488 | #D0DC78 | #A2522A | #6E4A30 |  |  |  | ±6°, 0.90-1.10 | 0.5-2 m | dry slope 0.4-1 | Mat |
| dwarf ohia | #9AA864 #5E7442 #304634 | #BCC0A4 | #C25A3A | #A87A40 | #5E5650 | #D41E2A #F0C030 |  |  | ±8°, 0.90-1.10 | 0.8-3 m | hilltop 0-1 | Lone |
| ohelo | #A4B05C #687C3C #3A4E30 | #A4AC84 | #C8503A | #B06A3A | #6E4E3A | #D86A5A | #D8283A #E8C040 |  | ±8°, 0.90-1.10 | 0.3-1 m | hilltop 0-1 | Scatter |
| amau fern | #9EB050 #5E7E36 #2E4C2C | #8E9C70 | #C83A2A | #7A4A2A | #2E2420 |  |  |  | ±6°, 0.90-1.10 | 0.6-2 m | hilltop 0-0.7; also dry slope | Scatter |
| lichen on rock | #D0D4BE #A4AE98 #6A766A | #C8C8B8 | #C8D0A8 | #A09A84 | #3E3A38 |  |  | #E0A040 | ±6°, 0.92-1.08 | 0.02-0.06 m | hilltop 0-1 | Scatter |
| ironwood | #A8B494 #74846A #3E5048 | #9CA890 | #B4C094 | #9A6E44 | #4E423A |  | #7A5A3A |  | ±4°, 0.94-1.06 | 10-25 m | salt scrub 0.2-0.8 | Row |
| sea purslane | #A8C050 #6E9A3C #3E6430 | #90A46C | #C8B040 | #B4482E | #B0403A | #E890B8 |  | #C84A3A #D8B03A | ±12°, 0.88-1.12 | 0.1-0.3 m | beach 0.6-1 | Mat |
| sea grass meadow | #8EA84A #5A7A34 #2E4A2C | #7E9060 | #A6BC5A | #8A7A48 | #6A5A40 |  |  |  | ±8°, 0.90-1.10 | 0.1-0.4 m | reef flat 0.1-0.9 | Meadow |
| red mangrove | #7AA03E #3A6A2C #183E28 | #B4B860 | #96B450 | #D0B040 | #7A4A34 | #EAE0A8 | #6A8A34 |  | ±6°, 0.90-1.10 | 3-10 m | reef flat 0.85-1; not on home | Hedge |

## The section (world seed 1)

254 m, 98 plants.

| Zone | From (m) | To (m) | Plants |
|---|---|---|---|
| open sea | 0 | 31 |  |
| reef flat | 32 | 81 | sea grass meadow 30 |
| beach | 82 | 87 | sea purslane 1 |
| strand | 88 | 96 | beach vine 2, sea grass tuft 2, beach morning glory 3 |
| salt scrub | 97 | 101 | bush 1, flowering bush 1, beach naupaka 2, tree heliotrope 1, tropical almond 1, beach mahogany 1, ironwood 1 |
| village gardens | 102 | 152 | coconut palm 2, breadfruit 2, ti 4, croton 4, red hibiscus 1, frangipani 1, banana 1, heliconia 2 |
| lowland | 153 | 196 | coconut palm 4, screwpine 3, breadfruit 1, birds-nest fern 1 |
| stream bank | 197 | 206 | thicket 2, heliconia 1 |
| lowland | 207 | 223 | coconut palm 2, screwpine 1, fern 1, birds-nest fern 1 |
| stream bank | 224 | 244 | fern 1, thicket 1, banana 1, beach hibiscus (hau) 1, kukui 2, ginger 2, heliconia 2 |
| hilltop | 245 | 254 | aalii 1, dwarf ohia 1, ohelo 1, amau fern 1, lichen on rock 2 |
