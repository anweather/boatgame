# A closed economy: what games and history show (2026-11-24)

Research for K05 (issue #218), on the user's questions of 2026-11-24: barter between villages with no coins, what
treasure does to a world with a fixed amount of money, many currencies with rates that move, and prices from supply
and demand. The prototype today is `tools/loop/economy.js`: every coin in the world is counted (134,660 in the
runs on #218), each village and great city keeps a chest, its people make and eat goods by their jobs, a good's price
at a stall is its worth times a week's need over its stock (from a quarter of its worth to four times), asks are paid
from the giver's chest, and traders buy cheap and sell dear along the sea lanes.

One thing to know before reading on: **in `economy.js` a price follows stock only, not money.** A village with an
empty chest charges what a rich one does; being short of coins shows as asks it can't pay, not as lower prices. So
today, adding or moving coins changes who can pay, never what things cost. The `liquid` knob (prices times the
chest's coins a person against the start, to a power) is what lets money move prices. Several answers below depend on it.

Words: this uses the glossary's (village, great city, chest, purse, strongbox, coin, bronze, stall, glut, ask, board,
trader, sea lane, standing). **Treasure**, **barter** and **faction** are not in `docs/GLOSSARY.md` yet. Add them
before any of this is built.

---

## 1. Closed and open economies in games

**What it is.** In an *open* economy (a "faucet and sink" one) money is made from nothing (loot, bounties, selling to
a shop that never runs dry) and destroyed (fees, repairs, taxes, rent). In a *closed* one money is only moved. Prices
stay steady in either only if what comes in matches what goes out. In a closed one that means coins keep moving and
nobody sits on them.

**What games show.**
- **Ultima Online (1997)** first tried a closed loop: a fixed pool of resources, with what decayed going back to a
  central bank to spawn again. Players hoarded (one kept over ten thousand shirts), the pool ran dry, and a gold-copying
  bug brought inflation "from multiples of hundreds of thousands to millions". Players fell back on barter. Koster: the
  gold went from crafters to miners to hoarders "and stayed there because there was little to buy". The coin lost
  about a hundredfold before UO moved to faucets and drains (vendor rent, decay). Koster also wrote that UO "had to
  take OUT realistic economy sim aspects because they weren't fun." UO's shopkeepers did simulate supply and demand:
  overproduction "deflated prices of many basic goods" and they refused to buy surplus.
- **EVE Online** hires economists (Eyjólfur Guðmundsson from 2007) and publishes a Monthly Economic Report: money in
  from faucets (bounties, missions), out through sinks (broker fees, taxes), plus production and destruction indices.
  Ships blown up are the big sink for *goods*, which keeps the builders in work. CCP has also stepped into a market
  itself, selling PLEX from a reserve to stop a runaway price.
- **RuneScape** fights inflation with sinks. The Old School Grand Exchange took a 1% tax on sales from December 2021
  and later 2%, billed as a way to take gold out. An Aalto thesis found inflation while gold poured in and deflation
  once the tax came. The Grand Exchange also capped how far a price could move each time it was worked out (5%, now
  20% according to the RS wiki).
- **Albion Online**: nearly everything is made by players. 30% of the gear on a player killed in open PvP is
  destroyed and the rest can be looted, so goods are always needed and making them pays. Its Black Market buys gear
  and hands it to monsters to drop: a sink that turns into loot.
- **Diablo II, III and WoW**: Diablo II's gold was everywhere and capped, so players used the Stone of Jordan ring as
  money. Copied rings made it worthless, and high runes replaced it. In Diablo III gold piled up from bots in 2012, and
  in May 2013 patch 1.0.8's gold-copying bug made trillions and closed the auction houses. Blizzard removed the auction
  houses in 2014 because the best items were bought there, not found. In WoW the price of everything creeps up between
  expansions as more gold is farmed ("mudflation").
- **Dwarf Fortress** had dwarves earn and spend coins, with rent and a tax collector. Dwarves "ended up super broke
  all the time and then miserable" and spent their days strewing tiny piles of coins. It was removed in v0.31.01. A
  closed economy where a settlement can go broke makes its people miserable unless coins come back to it.
- **Mount & Blade II: Bannerlord** gives each good in each town one number, the market's supply against its base.
  What the town makes pushes the price down, what it eats pushes it up, and buying or selling moves it. Towns and
  villages buy goods from their own budgets, and their caravans carry goods. When stock runs low the town "panic
  buys", grabbing "the last item on the shelf". **Kenshi**'s towns price by faction "trade culture" multipliers and
  distance, not by stock, and modders call it broken.

**Sources.** [Koster, The evolution of UO's economy](https://www.raphkoster.com/?p=16263) ·
[Simpson, The In-game Economics of Ultima Online (1999)](https://gwern.net/doc/economics/mechanism-design/1999-04-07-simpson-theingameconomicsofultimaonline.html) ·
[Koster, Did players destroy the UO ecology?](https://www.raphkoster.com/?p=46439) ·
[EVE Monthly Economic Report, April 2026](https://www.eveonline.com/news/view/monthly-economic-report-april-2026) ·
[EVE Fanfest 2014 economy talk](https://www.engadget.com/2014-05-01-eve-fanfest-2014-economy-talk-highlights-plex-prices-and-reveal.html) ·
[OSRS: Grand Exchange tax and item sink](https://oldschool.runescape.wiki/w/Update:Grand_Exchange_Tax_&_Item_Sink) ·
[OSRS wiki: Economy](https://oldschool.runescape.wiki/w/Economy) ·
[Aalto thesis on RuneScape inflation](https://aaltodoc.aalto.fi/server/api/core/bitstreams/d7f6a081-0abb-4b5c-af61-c85340bc8eef/content) ·
[Albion's Black Market](https://gamingonlinux.com/2017/06/albion-onlines-new-black-market-feature-is-sounding-really-interesting) ·
[Diablo II gold](https://diablo.gamepedia.com/Gold_(Diablo_II)) ·
[Diablo II and the Stone of Jordan](https://metaversus.substack.com/p/diablo-ii) ·
[Diablo III gold copying, 2013](https://www.engadget.com/2013/05/08/diablo-3-ah-bug-sees-trillions-in-gold-duping-auction-houses-sh/) ·
[Diablo III's auction houses closed](https://www.gamespot.com/news/diablo-iii-auction-houses-closing-march-2014-6414544) ·
[Dwarf Fortress wiki: Economics](https://www.dwarffortresswiki.org/index.php/Economics) ·
[Bannerlord's economy and trade](https://www.pcgamesn.com/mount-blade-ii-bannerlord/economy-trade-system) ·
[Bannerlord market supply, Steam discussion](https://steamcommunity.com/app/261550/discussions/0/2149847049319804212) ·
[Kenshi trade, Steam discussion](https://steamcommunity.com/app/233860/discussions/0/2561864094352929000).

**What it suggests here.**
- Closed is workable at our size: there are no bots, no gold copying and no thousands of players, and every coin is
  already counted turn by turn. The two ways it failed elsewhere were **hoarding** (UO, and our own traders' chest,
  which grew from 2,000 to 50,000) and **a holder that only pays out** (Dwarf Fortress's broke dwarves, and our home
  village going broke). Both are already showing in the loop. The rule that fixes both: **every chest spends what
  it doesn't need**, and every place that pays asks has something to sell.
- The world still needs a way for *goods* to leave: food is eaten, boats wear and sink, and a wrecked strongbox lies
  on the sea floor (D25). Coins can stay where they are.

## 2. Barter

**What it is.** Trading goods for goods. Its trouble is the *double coincidence of wants*: I must have what you want
and you must have what I want, at the same time. History works round it in three ways: a **counting good** that
everyone values (salt, cowries, cloth, cigarettes), **credit** among neighbours (a tally of who owes whom, settled
later), and **middlemen** who carry the mismatch.

**What history and games show.**
- **Radford (1945), a prisoner-of-war camp:** cigarettes "rose from the status of a normal commodity to that of
  currency", with barter going on beside them. Prices rose when the Red Cross parcels came and fell as cigarettes
  were smoked, and with too few cigarettes trade went back to barter. A paper note backed by food (the "Bully Mark")
  worked until the food ran short, then lost its value. Prices were posted on notice boards and evened out across the
  camp. In the disorganised transit camps they did not: "a tin of salmon is known to have varied by two cigarettes in
  20" within one hut. Credit was common ("bread now" was not "bread Thursday"). Thin hand-rolled cigarettes were
  passed on and good ones kept for smoking, the way bad money drives out good.
- **Cowries, salt, wampum:** the Chinese character for money (貝) is a cowrie. Salt was money because it keeps food.
  Wampum (shell beads) was legal tender in New England and New Netherland, at different rates in each colony (four
  beads to the penny in Connecticut, six in Massachusetts). Steel drills made beads cheap, fakes of glass and bone were
  passed "near par", and it lost its value.
- **Credit first (Graeber, *Debt*):** among neighbours who meet again, people mostly ran tallies and debts. Barter
  happened between strangers who might never meet again. Economists dispute how far that goes (Selgin), but it fits
  villages well.
- **Games:** Path of Exile has no gold. Its money is "currency items", orbs that do something to gear (reroll it,
  upgrade it), so every coin is also a good someone wants to use up. Its developers saw that players "prefer to barter
  item-for-item, inventing their own currencies". Its own trade now settles on one or two orbs as the money. Sunless
  Sea's ports have fixed prices, and its makers said trade "was never the focus". Valheim's trader takes only gold
  coins, which the player finds or gets for amber and rubies, so treasure is the money. In Bannerlord the player
  barters with lords for fiefs, prisoners and peace, all priced in one hidden unit of worth.

**Sources.** [Radford, The Economic Organisation of a P.O.W. Camp (1945)](https://gwern.net/doc/economics/1945-radford.pdf) ·
[the same, transcribed](https://gist.github.com/vwkd/feab35e71288746faad401eb13911c8b) ·
[Barter (Wikipedia)](https://en.wikipedia.org/wiki/Barter) ·
[Wilson, Money (2026), on cowries](https://sites.utexas.edu/swilson/wp-content/uploads/sites/3975/2026/02/Wilson_Money_2026.pdf) ·
[Notre Dame: wampum as colonial money](https://coins.nd.edu/ColCoin/ColCoinIntros/Wampum.intro.html) ·
[Library of Congress: shell money](https://blogs.loc.gov/inside_adams/2024/07/shell-money/) ·
[Debt: The First 5000 Years](https://en.wikipedia.org/wiki/Debt:_The_First_5000_Years) ·
[Selgin, The Myth of the Myth of Barter](https://www.cato.org/blog/myth-myth-barter) ·
[Path of Exile: Rethinking Gold as a Currency](https://www.pathofexile.com/forum/view-thread/55102) ·
[Sunless Skies on Sunless Sea's trade](https://www.failbettergames.com/news/trade-in-the-skies-roche-limit) ·
[Valheim's trader Haldor](https://valheim.fandom.com/wiki/Haldor).

**What it suggests here.**
- A village with no coins doesn't need a barter screen. It needs **a counting good and a tally**. Price every good at
  a far village in one thing it values (salt, or salted fish), let the crew pay in any goods worth that much, and keep
  what each side owes. The stall already has a price for every good, so barter is just two prices in the same
  counting good.
- To keep the double-coincidence problem (it's what makes a crew carry the right goods), have a village **take goods
  it doesn't need at a loss**, say 50%, since it must trade them on. Goods it needs go at full worth.
- A broke village can pay asks in goods ("a sail, salted fish": the open question on #218) or on its tally, paid
  when the trader next comes. Both fit how real villages worked.
- Salt as the money is worth one run (`money: 'salt'`): a counting good that is also eaten swings like Radford's
  cigarettes. It's a reason to watch the salt-makers, and a warning sign the player can read.

## 3. A fixed amount of money, and treasure

**What it is.** The *equation of exchange*, MV = PQ: the coins in the world (M) times how often each changes hands in
a day (V) equals the prices (P) times the goods traded (Q). With V and Q steady, prices follow the amount of money.
That is a claim about **the price level, the average**. Each good's price *against the others* is set by its own
supply and demand.

**What history shows.**
- **The price revolution (about 1500 to 1650):** silver from Potosí and Mexico flowed into Spain, which spent it into
  Europe. Prices across Europe rose roughly sixfold over 150 years, a percent or two a year, earliest and most in
  Spain. Azpilcueta (1556) and Bodin (1568) blamed the silver. Hamilton's price series (1934) backed them for about
  1540 to 1600, though historians since give more weight to more people and other causes.
- **Mansa Musa in Cairo (1324):** Mali's king spent and gave away so much gold that its price fell. Al-Umari says the
  mithqal of gold dropped from over 25 silver dirhams to 22 or less and stayed down about twelve years (Britannica: a
  10 to 25% fall). That was gold the *good* losing value against silver. In Cairo, silver prices for other things
  hardly moved.
- **Games:** Diablo II's gold and III's, WoW's farmed gold, UO's copied gold. In each, new money with too little to
  buy raised the price of everything worth having, and players moved to something scarce (Stones of Jordan, runes,
  barter).

**Sources.** [Price revolution (Wikipedia)](https://en.wikipedia.org/wiki/Price_revolution) ·
[Munro on Hamilton's American Treasure and the Price Revolution in Spain](https://eh.net/book_reviews/american-treasure-and-the-price-revolution-in-spain-1501-1650/) ·
[Equation of exchange](https://en.wikipedia.org/wiki/Equation_of_exchange) ·
[Quantity theory of money](https://en.wikipedia.org/wiki/Quantity_theory_of_money) ·
[Britannica: Musa I's pilgrimage](https://www.britannica.com/question/What-happened-on-Musa-Is-pilgrimage) ·
[Boston University: al-Umari on Mansa Musa in Cairo](https://www.bu.edu/africa/outreach/teachingresources/history/k_o_mali/).

**The answer to the user's question: does treasure make other goods dearer or cheaper?** It depends on whether the
treasure *is* money or is *sold for* money.

1. **The treasure is money** (gold coins found in a wreck, or a city that mints the gold it's sold). Coins are added
   to the world. Once they're spent, **every price goes up** by about the share of new coins (10% more coins, about
   10% dearer), first where the crew spends them and spreading out along the trade routes, as Spain's silver did.
   Everyone else's coins buy less. That's the price revolution, or WoW.
2. **The treasure is a good sold for the world's coins** (pearls, a statue, amber sold at a great city's stall).
   **No coins are added**, so the average price doesn't rise. Coins move from whoever buys the treasure to the crew.
   - **The treasure's own price falls** the more is found: each pearl gluts the stall, as gold did in Cairo.
   - **Prices rise where the crew spends** its coins and fall where the buyer's chest is emptied. That's only true
     if prices follow money (the `liquid` knob). Today in `economy.js` nothing changes but who can pay.
   - **Goods the crew buys get dearer** for as long as it keeps buying, because it carries off stock. Goods
     people give up to buy treasure (if villages bought it to keep) get a little cheaper.
3. **In between**: a treasure that people take *as* money (pearls passed around like coins) works like 1 while it's
   scarce, until it gluts and falls like 2.

So with the money fixed and treasure sold as a good, **other prices don't go up on average. They shift**: dearer
where the crew spends and cheaper where the treasure's buyers are, and the treasure itself gets cheaper the more is
found. To have finding treasure make the whole world dearer, it has to be minted into coins.

## 4. Many currencies, and rates that move

**What it is.** Each power's own money, exchanged at a rate. A *floating* rate is set by how much of each money
people want: a city that sells more than it buys has its coin wanted abroad, so its coin rises. Over time the rate
settles where a basket of goods costs the same in both coins (*purchasing power parity*, the law of one price). Fixed
rates between moneys that aren't really worth the same set off Gresham's law: people pay with the worse coin and keep
the better one.

**What history and games show.**
- **The Hanse and medieval Europe:** every city minted its own coin. The Lübeck mark was a weight of silver that
  Hamburg, Wismar and Rostock matched in the Wendish coin union (1379 to 1569). Money changers in each port
  exchanged coins by their silver. The Lübeck mark against the Flemish pound groot moved from about 9 in 1350 to 5 to
  7 by the 1410s, a rate that moved over decades. Clipped coins passed at full value where nobody weighed them.
- **Shell money and beads:** wampum stood at a different rate in each colony and fell as beads got cheaper to make
  and fakes spread.
- **Games:** few let rates float. **Fallout: New Vegas** has three moneys at fixed rates: the NCR dollar (backed by
  gold, then not, and worth less as the war went on), the Legion's silver denarius (4 caps) and gold aureus
  (100 caps), and caps "backed" by water. **WoW**'s faction tokens and badges are each a faction's own money, bought
  with play and never exchanged. A Giant Bomb post says the many badges of WoW's middle years made the mechanic
  unloved. **Sea of Thieves**' trading companies share one gold coin. Each takes only its own kinds of treasure and
  pays standing with itself alongside the gold, and the Bilge Rats' doubloons can be changed into gold.
  **Elite Dangerous** has one credit. Its factions move prices through their states (boom, famine, war). One indie
  game's devlog ("the three golds") floats a rate set by a market between three moneys.
- **Forged money:** UO's and Diablo's copied gold, fake wampum, thin cigarettes, clipped coins. Each lowered the
  money it copied until people checked every coin ("each cigarette was examined before it was accepted").

**Sources.** [Volckart and Wolf, medieval market integration from exchange rates](https://core.ac.uk/download/199428418.pdf) ·
[Spufford's currency exchange data](https://memdb.libraries.rutgers.edu/spufford-currency?page=240) ·
[Hamburg and Lübeck agree on coinage, 1255](https://sourcebooks.web.fordham.edu/source/1255hanse-coins.asp) ·
[Gresham's law](https://en.wikipedia.org/wiki/Gresham%27s_law) ·
[Rolnick and Weber, Gresham's law or Gresham's fallacy?](https://www.minneapolisfed.org:443/research/qr/qr1012.pdf) ·
[OpenStax: supply and demand for currencies](https://openstax.org/books/principles-economics-3e/pages/29-2-demand-and-supply-shifts-in-foreign-exchange-markets) ·
[Maskus: purchasing power parity notes](https://www.colorado.edu/faculty/kmaskus/sites/default/files/attached-files/notes16-ppp.pdf) ·
[Fallout wiki: NCR dollar](https://fallout.fandom.com/wiki/NCR_dollar) ·
[Fallout wiki: Legion denarius](https://fallout.fandom.com/wiki/Legion_denarius) ·
[WoW: reputation tokens](https://warcraft.wiki.gg/wiki/Reputation_token) ·
[Giant Bomb: multiple currencies in MMOs](https://www.giantbomb.com/profile/gamer_152/blog/money-troubles-multiple-currencies-in-mmos/254259/) ·
[Sea of Thieves wiki: Trading Companies](https://seaofthieves.wiki.gg/wiki/Trading_Companies) ·
[Sea of Thieves wiki: Black Market](https://seaofthieves.wiki.gg/wiki/Black_Market) ·
[Elite Dangerous supply, demand and the background sim](https://forums.frontier.co.uk/goto/post?id=8395846) ·
[The Three Golds (devlog)](https://goblinsama.itch.io/omct/devlog/82014/issue7-the-three-golds).

**What it suggests here.**
- D25 already says the coins are "minted by the great cities". **Each great city's coin** is the plain way to have
  "different currencies for different peoples": five coins, one per city, with the villages near each city using
  its coin.
- The user's "cleanest way" is a rate that **moves with trade and is posted** at each city's money changer, on its
  board. That fits D2: nothing rolled, and the warning signs are there to read (a city selling more than it buys
  has a rising coin, a city whose coin is being forged has a falling one). Two forces are enough. Each day the rate
  moves a little toward parity (the same basket of goods at the same price), and each exchange pushes it a little
  (selling a city's coin lowers it).
- The changer's cut (a few percent) is a cost that stays inside the closed world: it goes into the city's chest.
- A forged coin is a ready-made story ("the second city's silver is light this season"): its rate falls by a known
  share a day, and the sign is in the prices.

## 5. Supply-and-demand prices in games

**What it is.** A stall's price as a curve of its stock: dear when low, cheap when high. The curve has a **shape**
(how fast the price climbs as stock runs out), **bounds** (a floor and a ceiling), a **rest point** (the stock it
drifts back to) and a **recovery** (how fast). A market maker, a stall that always buys and sells, works the same way:
the more it holds, the lower its prices, so its stock is pulled back to its rest point.

**What games show.**
- **Patrician III** (Hanse trading): players report a price that climbs slowly while a town holds plenty, then
  sharply once stock falls under about **two weeks' use**.
- **Elite Dangerous**: each station has a most it will take or sell, set by its population and state. The price
  moves roughly in a line as you trade it away from that, down to a floor, and creeps back over days (players measure
  about 2 days plus a little per credit of worth for supply, and 2.5 times that for demand).
- **Bannerlord**: one multiplier per good and town, pushed by what is made, eaten, bought and sold, with panic
  buying when stock nears none.
- **RuneScape**: caps on how far a price moves at once (5%, later 20%) slowed sudden swings.
- **Market makers**: the log of a price moves with the excess of buys over sells divided by how deep the market is,
  and a maker that holds too much lowers its price to sell it off. One game-economy write-up suggests demand
  elasticity of −0.2 to −1.0 and a daily loss of stock of 2 to 10%.

**Sources.** [Patrician III prices, Steam discussion](https://steamcommunity.com/app/33570/discussions/0/135507855755812062) ·
[Elite Dangerous supply and demand, forum analysis](https://forums.frontier.co.uk/goto/post?id=8517328) ·
[RS wiki: Grand Exchange prices](https://runescape.wiki/w/Prices) ·
[Bouchaud et al., market makers and price formation](https://arxiv.org/pdf/cond-mat/0008387) ·
[Simulating supply shocks in game economies](https://pulsegeek.com/articles/simulating-supply-shocks-in-game-economies/) ·
[Mercatorio: price elasticity](https://www.moddb.com/features/price-elasticity).

**What it suggests here.** `economy.js`'s curve, worth × (a week's need + 1)/(stock + 1) held between ¼ and 4, is
already a market maker's curve with a rest point of a week's stock. Three things to try: a **shape** knob (the ratio
to a power, under 1 for gentler, over 1 for Patrician's sharp climb), a **rest point** of two weeks rather than one,
and a **gap between buying and selling** at the stall, so a crew can't buy and sell back for nothing. The gap goes
into the chest, so it stays closed. Recovery is already there: stock is made and eaten each day.

---

## Options to try in the loop, best first

Each one runs in `tools/loop/money.mjs` or `bot.mjs --closed` for a game year. Watch the world's coins (they must
hold, apart from coins lost at sea), the average price over worth, the treasure's own price, hunger, home's chest
and the crew's income from trade.

1. **Treasure sold as a good, and prices that follow money.** This answers the user's question in play. Pearls
   (worth 400 bronze each) sold only at the great cities' stalls, glutting there (6% off for each one sold, half the
   loss back every two game days, as `--outward` does), at **3 and 10 pearls a day**. Run each with `liquid` at
   **0, 0.5 and 1**. Expect the average price to stay flat, the pearl's price to fall, and (with `liquid` above 0)
   prices to rise where the crew spends and fall in the city that buys. As a control, the same pearls **minted as new
   coins** (`as: 'coin'`): every price should rise by about the share of coins added.
2. **Every chest spends what it doesn't need, and home has something to sell.** This fixes the two failures already
   seen (the traders' hoard, home going broke). Any chest above **30 days of its people's need** in coins spends the
   rest on goods or building that day. A carry ask takes home's flax and salted fish to the city for **a quarter of
   the sale**. Pass if home's chest never stays under a tenth of its start for more than ten game days.
3. **A sharper price curve with a gap.** Ratio to the power **0.5, 1 and 1.5**, rest point **7 and 14 days**,
   stall buys at **0.8** and sells at **1.2** of the price. Watch whether the crew's trade share rises above the
   one fifth seen at ten times the worth (#218), and how many days prices take to settle after a crew buys a village out.
4. **Barter at far villages.** Villages more than a day's sail from any great city hold no coins
   (`money: 'barter'`). Every good there is priced in **salted fish**. Goods the village needs are taken at full
   worth and others at **half**. A broke village pays asks in goods or on a **tally** paid when the trader next comes.
   Then try `money: 'salt'` once, to see salt's price swing like Radford's cigarettes. Watch hunger at far villages
   and whether the crew carries what each one needs.
5. **A coin for each great city, with a rate that moves.** `factions: true`, rate moving toward parity at
   **`rateMoves` 0.02, 0.05 and 0.1** a day, the changer's cut **3%**, rates posted on each city's board. Run once
   with one city's coin forged (**0.5% a day**). Pass if no rate leaves **0.5 to 2** of its start in a year without
   a cause the player can see (a forged coin, a city that only sells), and if a crew can make a living carrying
   coins as well as goods, but less than carrying goods.

Not recommended: an open economy with faucets and sinks. Every game above that let money in without counting it
fought inflation for years, and the loop already shows that closed holds.

## What the loop's runs showed (2026-11-24, `node tools/loop/money.mjs`, a game year)

- **Treasure sold as a good** (pearls, 400 at their worth, sold at the city): the coins in the world stay 134,660; the
  pearl's own price falls from 1,600 to about 1,450 with prices by stock alone, to about 360 with prices that follow
  the money held; the city's chest runs dry, so its buying stops at about 64,000 to 88,000 coins of pearls a year;
  other prices rise where the crew spends (the price level 1.54 with no treasure, 1.6 by stock alone, 2.2 with
  prices following money) because the crew buys goods away.
- **Treasure as new coins**: 3 pearls a day make the money 4.2 times as much in a year, 10 a day 11.7 times; with
  prices by stock alone the price level hardly moves (1.67 and 1.70, money buys nothing new), with prices following
  money it doubles (3.13 and 3.35, near the cap of three times), and the pearl itself grows dearer (2,319 and 3,164).
- **Barter**: of 2,626 pairs of settlements within 30 km, 2,337 could swap (each makes about five goods), so the
  double want is rarely the trouble here. Barter between the cities kept everyone fed and the food prices as even as
  coins did (spread 0.25 in both); salt or salted fish as the money changed nothing, as a swap was always found first.
- **A coin for each city**: with no treasure the five rates settle in 30 days at 1.20, 0.88, 1.12, 0.84 and 1.05 (by
  what each coin buys). Ten pearls a day minted as Rik's coin take Rik's rate from 1 to 0.40 in 90 days and the
  others up to 1.3 to 1.8. The second city's coin forged 0.5% a day falls from 1 to 0.63 in a year.
- **Buying a village out**: home's 82 coconuts, the first at 35 and the last at 40, the cap of four times their worth.
  The curve is too flat to stop a crew; a steeper curve (the research's option 3) would.
- **Home's market** (an ask to sell home's goods for it, a quarter to the crew): taken by the canoe, it sent the crew
  across the open sea to Rik, and the ship came at 19 to 21 h instead of 8; for the ship only, home's flax and fish
  fetch little where the money is (the dear markets are the poor ones, whose chests cannot pay), so home still ends
  near empty. Home needs a good the cities want.
