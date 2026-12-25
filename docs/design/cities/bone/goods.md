# The bone city: its goods

Describes: the whalefall's `goods` in `Biomes.cs` (whalebone, ambergris, baleen) and its fish (hagfish, squid), the
goods' values and weights in `Goals/Goods.cs`, how prices move in the Goals module (`Market.PriceAt`: worth times a
week's need over the stock to the power 1.5, between a quarter and four times the worth) and `Shipyard`. What the
city's ships carry and to whom is proposed for the owner.

## What it makes

- **Whalebone** (the biome's good; not yet listed in `Goods.cs`, so worth the default 4 bronze): ribs, vertebrae,
  carved bone.
- **Baleen** (the biome's good; not yet listed, worth 4): plates, screens, combs.
- **Ambergris** (listed: worth 120 bronze, 2 kg): the dearest small thing in the city's market.
- **Oil**: the oil seller's shop and the oil store sell lamp oil from the try-works. No "whale oil" good exists in
  the code; the nearest is "seal oil" (14 bronze, 8 kg), which is the ice-bound skerry's. Proposed: a whale oil good
  (see the open questions).
- **Fish**: hagfish and squid (neither listed in `Goods.cs` yet).
- **Kelp** and **beach rye**, used at home.

## What it needs

Timber (12 bronze, 60 kg a log), resin, sailcloth, flax, grain, fruit and anything iron. The island grows no tree and
no crop.

## Its ships: what they carry and to whom

Proposed: out with oil, baleen, bone and ambergris; home with timber, grain and cloth. On seed 13 the nearest of its
region for timber are the downs farmsteads (Sagon, Popas, Vilopas) and the pine fells' (Kali, Nimuth, Polo); for
grain the downs. Oil goes to every city, most of all to the cities that light their streets all night (the terraced
cone's rings of lamplight, the town in the caps).

## Prices

The direction only (the Goals module's rule: plenty is cheap, scarce is dear):

- **Cheap here**: whalebone, baleen, lamp oil, squid.
- **Dear here**: timber, grain, cloth, iron, anything that grows.
- **Dear everywhere, cheapest here**: ambergris.

## Only here

The listeners' count: the knowledge of which way the great whales are passing, heard in the rib hall at night. It
is not a good and cannot be carried in a hold; a crew takes it away in their heads (and, proposed, as a line on
their chart). The one thing you can buy only here is a bone city lamp: whale oil in a vertebra's cup.
