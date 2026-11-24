# Maritime weather systems and their clouds (basis for a procedural weather model)

Note on sourcing: several key primary pages could not be reached this session. NOAA JetStream URLs now redirect to noaa.gov/jetstream and many subpages 404; the NOAA AOML TC FAQ refused connections; the AMS Glossary staging site returned 403; two PDFs were too large or unreadable. Every item under "Cited Findings" comes from a source I reached or a search summary of one. Items under "Inferences" marked **[background]** are standard textbook values from general meteorological knowledge that I could not verify against a source this session. Treat them as plausible starting values to check, not citations.

## 1. Synoptic systems: mid-latitude cyclones and fronts

### Takeaway
A warm front announces itself a long way off: cirrus appears many hundreds of km ahead (sources give 500 to 900+ km), roughly 12 to 24 h before the front, followed by cirrostratus (halo), altostratus, then nimbostratus with steady rain. A cold front is narrow and fast-moving, with a band of cumulonimbus or a squall line, a sudden wind veer (NH), a pressure jump and then clearing. The sources I could reach agree on the order of the clouds but give no firm figures for distances and speeds.

### Cited Findings
- Warm-front cloud order: cirrus, then cirrostratus (often a halo round the sun or moon), altostratus, nimbostratus (rain), then low stratus and fog near the surface front — [Search summary of multiple aviation/met sources, e.g. Ohio Univ. TPE](https://people.ohio.edu/dyer/TPE/tpe_3e/weather_systems/warm_front_weather.html); [Wikipedia: Warm front](https://en.wikipedia.org/wiki/Warm_front)
- High clouds run "many hundreds of kilometers ahead of the front", so they appear about half a day before the warm front arrives. Stratiform cloud is 100 m to 6 km thick and 100 to 1,000 km across. The textbook cross-section spans 10 km in height and 1,000 km in horizontal distance — [UBC ATSC 113 Weather for Sailing, Flying & Snow Sports](https://www.eoas.ubc.ca/courses/atsc113/flying/met_concepts/01-met_concepts/01a-clouds/stratiform.html)
- The distance of the first cirrus ahead of the warm front varies by source: 800 to 900 km ([Windy.app textbook](https://windy.app/ko/textbook/cirrus-uncinus-clouds.html)); 500 to 700 miles, about 800 to 1,100 km ([York Soaring coursework](https://yorksoaring.com/wp-content/uploads/coursework/GPGSDEC11/warm_front.html)). I found a 1,000 km figure only in a less authoritative table, and I could not check the Bowditch wording.
- In unstable moist warm air, the warm-front sequence can instead run cirrus, cirrocumulus, altocumulus, cumulonimbus, with thunderstorms embedded in the stratiform rain — [search summary of warm-front sources](https://en.wikipedia.org/wiki/Warm_front)
- Cold fronts move faster than warm fronts. The boundary slopes steeply, with cold air undercutting the warm air. Precipitation falls in a narrow band. In the NH the wind veers (SW to NW); in the SH it backs. Pressure falls steadily before the front, is lowest at passage, then rises suddenly. A squall line may run ahead of the front in summer. The sky usually clears behind it as high pressure builds. The temperature difference across a front can exceed 30 °C (that figure is continental, not maritime) — [Wikipedia: Cold front (citing Markowski & Richardson; Holton)](https://en.wikipedia.org/wiki/Cold_front)

### Inferences
- **[background]** Frontal slopes: warm front about 1:100 to 1:200, cold front about 1:50 to 1:100. At a 1:150 slope, cirrus at 9 km lies about 1,350 km ahead of the surface front, which is consistent with the 800 to 1,100 km figures above.
- **[background]** Front speeds: cold fronts typically 25 to 35 km/h (15 to 20 kt), sometimes 50+ km/h. Warm fronts 10 to 25 km/h, about half the cold-front speed. At about 20 km/h, cirrus 1,000 km ahead gives roughly 2 days of warning, and the altostratus/nimbostratus rain shield (about 300 km wide) gives 12 to 24 h of steady rain at a point.
- **[background]** Cold-front rain band: about 50 to 100 km wide, so 1 to 4 h at a point. Behind it come cold-air cumulus and showers ("open-cell" cumulus over the sea) with good visibility and gusty winds.
- **[background]** Warm sector: low cloud (stratus or stratocumulus), drizzle, poor visibility at sea, steady wind. Occlusion: the warm sector is lifted off the surface, giving a cloud sequence like a warm front's followed by cold-front-like convection, all in one band.
- **[background]** Mid-latitude cyclones are about 1,000 to 3,000 km across, live 3 to 7 days and move at 30 to 50 km/h. A map tens to hundreds of km wide would therefore be covered by only part of one frontal system at a time.
- For gameplay (fact-based): the warning sign is a sequence of thickening, lowering high cloud. The halo stage, cirrostratus, comes before the rain.

### Gaps
- I could not verify the Bowditch (APN) or NOAA JetStream figures for distances and speeds. The 1,000 km cirrus figure is not confirmed by an authoritative source.
- I found no reliable sourced numbers for frontal band widths or for the time a front takes to pass a point.

## 2. Tropical maritime weather

### Takeaway
Trade-wind seas are dominated by shallow cumulus. Cloud bases sit near the lifting condensation level, about 500 to 700 m. Tops are capped by the trade inversion at about 2 to 4 km. Cloud fraction is small (a few percent at any level, more as total cover). Around 50 to 200 km scales the clouds organise into recognisable patterns (Sugar, Gravel, Fish, Flowers). Easterly waves pass every 3 to 4 days, each with a wavelength of 2,000 to 4,000 km and moving west at 5 to 12 m/s; they bring spells of deeper convection. Open-ocean convection peaks before dawn. Island convection peaks in the afternoon and evening, driven by the sea breeze.

### Cited Findings
- Trade cumulus: first-detected cloud bases peak strongly near the LCL (small, optically thin cumuli), and cloud with its base near the LCL supplies about two-thirds of total cloud cover. Clouds based higher, near the inversion, make up the rest — [Nuijens et al., QJRMS 2014, Barbados](https://downloads.psl.noaa.gov/BLO/Air-Sea/ATOMIC/References/nuijens_BarbadosCloudqj2307.pdf) (search summary)
- Average fraction of boundary-layer trade cumulus is about 6% near cloud base and under 1% just below the trade inversion (fraction by level, not total cover) — [Ghate et al. 2010 JGR](https://downloads.psl.noaa.gov/BLO/Air-Sea/NOAA_SFIP/MassFlux_cloud/ghate_verticalVel2010JD015344.pdf) (search summary)
- Trade cumuli typically reach no higher than about 4 km, the height of the trade inversion (RICO descriptions). Higher inversions and deeper clouds go with more rain — [Rauber RICO page](https://www.atmos.uiuc.edu/~rauber/researchRICO.htm); [NASA ESPO RICO precipitation paper](https://espo.nasa.gov/firex-aq/node/33506) (search summaries)
- Deeper clouds produce a shallower, warmer, drier trade-wind layer with much less cloud cover (model result) — [Nuijens, scite](https://scite.ai/authors/louise-nuijens-gZkmZK)
- EUREC4A mesoscale patterns (east of Barbados): Sugar, Gravel, Fish, Flowers. Sugar is very shallow cloud only; the others mix shallow and deeper cloud. Sugar and Gravel occur in more unstable conditions, Fish and Flowers in more stable ones. Gravel favours stronger winds, Sugar calmer ones. Flowers are roughly round cloud patches about 50 to 200 km across, separated by similar clear areas — [Stevens et al. 2019, arXiv 1906.01906](https://arxiv.org/pdf/1906.01906.pdf); [egusphere-2023-1999](https://eprints.whiterose.ac.uk/id/eprint/235650/1/egusphere-2023-1999.pdf); [egusphere-2025-2839](https://egusphere.copernicus.org/preprints/2025/egusphere-2025-2839/egusphere-2025-2839-ATC1.pdf) (search summaries)
- A transition from Sugar to Flowers has been simulated, driven by cold pools, with cloud water and optical depth rising where flowers aggregate — [Narenpitak et al. 2021, JAMES](https://doaj.org/article/fec6b78ec74f4cc899799074ae25ff58)
- Cloud cover varies little at the LCL across the patterns; most of the variation is at the trade inversion (stratiform outflow) — [EUREC4A AGU poster (preliminary)](https://agu2020.pages.gwdg.de/agu2020poster/copenhagen2021.html)
- Easterly (tropical) waves: NHC gives a period of about 3 to 4 days and a wavelength of 2,000 to 2,500 km — [NOAA AOML/NHC TC FAQ A4](https://www.aoml.noaa.gov/hrd/tcfaq/A4.html) (search summary; the page itself refused connections). Wider literature gives periods of 3 to 6 days, wavelengths of 2,500 to 4,000 km and westward phase speeds of 5 to 10 m/s ([Frontiers in Earth Science 2023](https://www.frontiersin.org/articles/10.3389/feart.2023.1223939/full)). Other studies: about 4,000 km and 12 m/s near 8°N; about 3,200 km and 9 m/s over West Africa ([AMS 1999 conference abstract](https://ams.confex.com/ams/older/99annual/abstracts/163.htm)).
- Diurnal cycle: over open tropical ocean, the night or early-morning rainfall maximum comes from deep organised systems, and a weaker afternoon peak from shallow convection. Islands peak in the late afternoon or evening. A daytime sea breeze triggers convection over an island in the afternoon and early evening. At night the land breeze carries convection offshore. Strong background winds weaken the sea-breeze circulation and its diurnal cycle — [Chen et al. 2017 JAS](https://adapt.psu.edu/ZHANG/papers/Chenetal2017JAS.pdf); [Coppin et al. 2019 JAMES](https://climate.fas.harvard.edu/resource/coppinetal-2019-journalofadvancesinmodelingearthsystemspdf); [JMSJ 72/5](https://www.jstage.jst.go.jp/article/jmsj1965/72/5/72_5_627/_article); [Springer s00382-021-06012-3](https://link.springer.com/10.1007/s00382-021-06012-3) (search summaries)
- Hurricanes rarely exceed 500 nmi (about 930 km) in diameter — [Stormsurf wave basics](https://stormsurf.com/page2/tutorials/wavebasics.shtml)

### Inferences
- **[background]** Typical trade-cumulus numbers: base about 500 to 700 m; inversion about 1.5 to 2.5 km (higher, about 2 to 4 km, further downwind toward the ITCZ); total cloud cover about 10 to 30% in suppressed conditions; individual cumuli 0.5 to 2 km across, each living tens of minutes. Trade winds are typically 5 to 10 m/s (10 to 20 kt).
- **[background]** Trade-wind showers come from cumulus congestus reaching 3 to 4 km. They are often backed by a thin stratiform shelf at the inversion (the "flowers") and drop warm rain within 20 to 30 min of forming. Each shower gives a short gust and cooling at the surface.
- **[background]** An easterly wave passing a point: fair, suppressed weather ahead (the wave axis tilts eastward with height). Behind the trough, the trade wind veers (NH) and deep convection with towering cumulus and cumulonimbus develops. Rain lasts about 1 to 2 days. Only about 1 in 5 Atlantic waves becomes a tropical cyclone; about 60 African easterly waves cross the Atlantic per year.
- **[background]** Tropical-cyclone stages (NHC): disturbance; depression (sustained wind under 34 kt); tropical storm (34 to 63 kt); hurricane/typhoon (64 kt or more). Development takes days. TCs move at about 10 to 25 km/h in the tropics and need sea surface temperatures of about 26.5 °C or more and low wind shear.
- **[background]** ITCZ: a band about 300 to 500 km wide, with weak and variable winds (the doldrums), clusters of deep cumulonimbus about 100 to 1,000 km across, and cloud tops 12 to 16 km.
- With a 3 to 4 day wave period and a map 100 to 300 km across, a whole wave sweeps the map in about 3 to 15 h at 5 to 12 m/s. This fits a model of regional weather that is not hyper-local.

### Gaps
- I could not open the NHC FAQ page directly, so the figures for the fraction of waves that develop and for how many waves form per year are unverified.
- I found no quantitative total cloud fraction per EUREC4A pattern. The Stevens et al. PDF could not be parsed.

## 3. Convective life cycles and the signs a sailor reads

### Takeaway
A single cell lives about 30 to 60 minutes and passes through three stages: towering cumulus, mature (updraft and downdraft together, rain and gusts) and dissipating (downdraft only, then a leftover anvil). An MCS has a contiguous rain area about 100 km or more across and lasts several hours or more; the MCC subtype must keep its large cold cloud shield for at least 6 h. Whether towers become cumulonimbus depends on instability, moisture above cloud base, the strength of the inversion, and wind shear.

### Cited Findings
- Single-cell stages (NOAA JetStream): (1) towering cumulus to about 6 km (20,000 ft), with warm moist updrafts dominating and turbulent eddies at the edges; (2) mature cumulonimbus, tops about 12 to 18 km (40,000 to 60,000 ft), with updrafts and downdrafts together; this is the most dangerous stage (hail, damaging winds, flash flooding); (3) dissipating, where the downdraft cuts off the updraft, light rain and weak outflow linger, and the anvil remains. The whole cycle takes about 30 minutes — [NOAA JetStream: Life cycle of a thunderstorm](https://www.noaa.gov/jetstream/thunderstorms/life-cycle-of-thunderstorm)
- MCS (AMS Glossary): a cloud system tied to an ensemble of thunderstorms, producing a contiguous precipitation area on the order of 100 km or more in at least one direction. It contains deep moist convection with a mesoscale circulation that the convection at least partly drives. A squall line is a type of MCS with a larger length-to-width ratio — [AMS Glossary: Mesoscale convective system](https://glossarystaging.ametsoc.net/wiki/Mesoscale_convective_system); [AMS Glossary: Squall line](https://glossarystaging.ametsoc.net/wiki/Squall_line)
- An MCS typically lasts several hours or more. An MCC must meet size and shape thresholds for at least 6 h — [NWS Spotter Glossary (M)](https://www.weather.gov/spotterguide/glossary_m); [AMS Glossary: MCC](https://glossarysandbox.ametsoc.net/wiki/Mesoscale_convective_complex)
- Over the ocean, the nocturnal or early-morning rain maximum comes from deep organised systems (MCS-type) — [Chen et al. 2017](https://adapt.psu.edu/ZHANG/papers/Chenetal2017JAS.pdf) (search summary)

### Inferences
- **[background]** Stage durations: cumulus stage about 10 to 15 min, mature 15 to 30 min, dissipating about 30 min, so a cell lasts 30 to 60 min. A multicell cluster renews itself every 5 to 15 min on the gust-front side and lasts hours. A squall line is tens to hundreds of km long, 10 to 50 km wide, and moves at 30 to 60 km/h. MCSs last 6 to 12+ h. Outflow boundaries can run 10 to 50+ km out from the parent storm and trigger new cells where they meet.
- **[background]** Growth or decay. Growth needs CAPE (in a typical tropical maritime atmosphere about 1,000 to 2,000 J/kg), a moist mid-troposphere (dry air at 2 to 5 km erodes the towers by entrainment), and either a weak inversion or forcing strong enough to break it. Moderate shear (10 to 20 m/s through 0 to 6 km) organises multicells and lines; weak shear gives short-lived pulse cells; very strong shear tears weak towers apart.
- **[background]** Visual signs. A growing tower has hard, cauliflower-like edges that keep rising. A dying or capped tower goes soft and fibrous, or flattens and spreads out under the inversion. Glaciation shows as a fibrous, smooth top; this is the shift from cumulus congestus to cumulonimbus calvus and then capillatus with an anvil (incus). As the anvil spreads downwind, the storm is mature. A dark, flat base with rain shafts or virga marks precipitation. A shelf or arcus cloud on the leading edge marks the gust front: the wind shifts and strengthens, often gusting 15 to 25 m/s or more under a mature cell, and the temperature drops by about 3 to 8 °C as the cold pool arrives. A cumulonimbus anvil lit from below at sunset is visible from about 100+ km away.

### Gaps
- I could not reach a sourced table of stage durations for multicells, squall lines or MCSs beyond the definitions above (the JetStream subpages 404'd). This needs checking against Houze (Cloud Dynamics) or COMET.
- I found no sourced quantitative thresholds for the conditions that let towering cumulus grow into cumulonimbus.

## 4. Stratocumulus decks: closed and open cells; marine layer

### Takeaway
Marine stratocumulus forms under a strong subsidence inversion over cool water off subtropical west coasts. It organises into closed cells (cloudy centres, clear rims) and open cells (clear centres, cloudy rims). Pockets of open cells (POCs) are holes in the deck, sustained by drizzle and walled by precipitating cells. Cells are roughly 2 to 20 km across, and mesoscale structure spans 10 to 100 km.

### Cited Findings
- POCs were first described in DYCOMS-II (July 2001, off California) as clear patches surrounded by walls of heavy precipitation — [Stevens et al. 2005, BAMS, "Pockets of open cells and drizzle in marine stratocumulus"](https://atmos.washington.edu/~robwood/papers/drizzle/pocs.pdf); [UCAR dataset](https://data.ucar.edu/dataset/d605599e-b03b-42f6-b799-f76e46874e25)
- Drizzle reaches the surface in the walls of precipitating open cells, while the interiors are thin or clear. Drizzle is thought to be needed to keep the open-cell structure going. POCs are long-lived features within broader stratocumulus — [Stevens et al. 2005](https://atmos.washington.edu/~robwood/papers/drizzle/pocs.pdf); [typeset.io copy](https://typeset.io/pdf/pockets-of-open-cells-and-drizzle-in-marine-stratocumulus-3w1vaopr1q.pdf) (search summaries)
- Individual drizzle cells are about 2 to 20 km across, and drizzle patches cover about 100 km². Mesoscale structure spans 10 to 100 km. Open-cell convection either forms spontaneously as POCs in overcast stratocumulus or is advected in from mid-latitudes — [Comstock et al., AMS conference paper](https://ams.confex.com/ams/pdfpapers/80200.pdf) (search summary)
- The VOCALS RF06 flight found a 20 to 30 km wide transition zone between a POC and the surrounding closed cells, often holding thick "boundary cell" clouds — [Wood et al., VOCALS RF06](https://atmos.washington.edu/~robwood/papers/rf06/vocals_rf06_submit.pdf)

### Inferences
- **[background]** Closed-cell stratocumulus: tops about 1 to 1.5 km under a sharp inversion (5 to 10 K), cloud 200 to 500 m thick, base about 400 to 800 m, cells 10 to 40 km across (aspect ratio about 30:1 relative to boundary-layer depth). Main regions: off California, Peru/Chile, Namibia/Angola, Western Australia and the Canaries. The deck thickens at night (cloud-top radiative cooling) and thins or breaks in the afternoon (solar absorption). As air flows downwind over warmer water, the deck breaks up into cumulus under stratocumulus and then trade cumulus over about 2 to 3 days of travel (the "stratocumulus to cumulus transition").
- **[background]** The "broken Sc/Cu with blue holes" look the designer wants is this transitional regime or open cells, typical of the subtropical eastern oceans and of cold-air outbreaks behind cold fronts.

### Gaps
- I could not open Wood (2012, MWR) "Stratocumulus Clouds" (the standard review); the PDFs were too large or unparsable. Cell sizes and aspect ratios above are unverified.

## 5. Sea state and wind linkage

### Takeaway
Swell travels faster than the storm that makes it and outruns it. Longer-period waves travel faster, so the first swell from a distant storm has a long period, and the period shortens as the storm nears or as slower waves arrive. Swell crosses thousands of km with little loss of period, and reaches distant shores at about 25 to 35% of its height in the generating area.

### Cited Findings
- Speed depends on period, and longer periods travel faster. Example: 3 days after a storm, long-period waves have travelled 4,000 km but slower waves only 1,500 km — [Sea kayak navigation, ground swell](https://www.bookdown.org/rbown250/sea_kayak_navigation/ground-swell.html)
- Forerunners are the leading edge of a swell (the longest periods in its band). The distance to the storm and the travel time can be estimated from the recorded period and the rate at which it changes — [Ifremer/Archimer paper](https://archimer.ifremer.fr/doc/00092/20328/17977.pdf)
- Swell can travel thousands of miles with little change in height and period. Winter swells that travel 2,000 miles or more to Hawaii arrive at only 25 to 35% of the wave height in the fetch area — [Stormsurf](https://stormsurf.com/page2/tutorials/wavebasics.shtml); [NWS Honolulu surf page](https://www.weather.gov/hfo/nov_surf/)
- A 20 s swell at an outer buoy reaches San Francisco 87 h later in the Stormsurf example — [Stormsurf](https://stormsurf.com/page2/tutorials/wavebasics.shtml)

### Inferences
- **[background]** Deep-water group speed is about 0.78 × T m/s, with T in seconds, so a 10 s swell travels about 7.8 m/s (670 km/day) and a 15 s swell about 11.7 m/s (1,000 km/day). Tropical cyclones move at about 10 to 25 km/h (240 to 600 km/day), so their swell can arrive 1 to 2+ days ahead. This is the classic "long, low swell from an unusual direction" sign.
- **[background]** Wind-sea growth depends on wind speed, fetch and duration. A fully developed sea at 20 kt takes about 10 h and about 75 nmi of fetch; at 30 kt, about 23 h and 280 nmi. Squalls are too short-lived (under 1 h) and too small (fetch a few km) to raise large seas, but they make short, steep chop and sudden gusts, typically 1.5 to 2× the ambient wind on the gust front.
- **[background]** Before a TC or deep low, the barometer drops slowly at first, then faster. In the tropics, the semi-diurnal pressure tide (about 2 to 3 hPa) hides small falls, so a fall of 3 hPa or more below normal is a warning sign.

### Gaps
- I found no authoritative source for the hurricane-specific seamanship rule of "swell X hours or days ahead". Bowditch's tropical cyclone chapter would cover it but was not reached.

## 6. Cloud heights and types (WMO genera)

### Takeaway
WMO sorts clouds into low, middle and high étages. Cloud levels are higher in the tropics than in mid-latitudes. The Met Office gives mid-latitude base bands: low below 6,500 ft (about 2 km), medium 6,500 to 20,000 ft (about 2 to 6 km), high above 20,000 ft (about 6 km).

### Cited Findings
- Met Office (British Isles): low clouds (cumulus, cumulonimbus, stratocumulus, stratus) have bases below 6,500 ft (about 1,980 m); medium clouds (altocumulus, altostratus, nimbostratus) 6,500 to 20,000 ft; high clouds (cirrus, cirrocumulus, cirrostratus) 20,000 ft or above. Cumulus forms from sun-heated rising air or converging airstreams; nimbostratus forms where warm air rises over cold air at a front — [Met Office: Clouds](https://weather.metoffice.gov.uk/learn-about/weather/types-of-weather/clouds)
- Towering cumulus reaches about 6 km; mature cumulonimbus tops reach 12 to 18 km — [NOAA JetStream](https://www.noaa.gov/jetstream/thunderstorms/life-cycle-of-thunderstorm)
- Trade cumulus bases sit at the LCL, and tops are capped near the trade inversion at up to about 4 km — [Nuijens et al. 2014](https://downloads.psl.noaa.gov/BLO/Air-Sea/ATOMIC/References/nuijens_BarbadosCloudqj2307.pdf); [RICO](https://www.atmos.uiuc.edu/~rauber/researchRICO.htm)

### Inferences
**[background]** WMO International Cloud Atlas étage limits (I could not fetch cloudatlas.wmo.int this session):

| Étage | Polar | Temperate | Tropical |
|---|---|---|---|
| High (Ci, Cc, Cs) | 3–8 km | 5–13 km | 6–18 km |
| Middle (Ac, As; Ns spans levels) | 2–4 km | 2–7 km | 2–8 km |
| Low (Sc, St, Cu, Cb bases) | surface–2 km | surface–2 km | surface–2 km |

Typical values at sea (tropical vs mid-latitude), all **[background]**:

| Cloud | Tropics | Mid-latitudes |
|---|---|---|
| Cumulus humilis/mediocris | base 0.5–0.7 km; tops 1–2.5 km (trade inversion) | base 0.5–1.5 km |
| Cumulus congestus | tops 3–7 km | tops 3–6 km |
| Cumulonimbus | tops 12–16+ km; anvil spreads 10s–100s of km | tops 8–12 km |
| Stratocumulus | 0.4–1.5 km | 0.5–2 km |
| Altocumulus | 2–8 km | 2–6 km |
| Altostratus | 2–7 km | 2–7 km |
| Cirrus | 8–16 km | 6–12 km |

Coverage is reported in oktas.

### Gaps
- Cloud heights by latitude and étage limits were not verified directly against the WMO Cloud Atlas this session.
