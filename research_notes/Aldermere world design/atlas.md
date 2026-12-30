# Aldermere from the heights to the river

![Roads across the estate and distances to its main settlements](estate.svg)

## Why are there two market towns?

### Takeaway
The [opening census by settlement](settlements.csv) covers 16,000 residents across 200 sites. Ironhold breaks up northern ore and ringstone convoys before the descent. At Southport shallow upriver barges meet larger salt boats. Neither hub can replace the bridge market where the eastern wool road meets the western herb traffic.

### Cited findings
[Historic England on settlements](https://historicengland.org.uk/images-books/publications/iha-medieval-settlements/heag210-medieval-settlements/#page=4) distinguishes areas of dispersed farms from clusters of villages and documents seasonal outlying accommodation. [Historic England on roads](https://historicengland.org.uk/images-books/publications/iha-preindustrial-roads-trackways-canals/heag224-pre-industrial-roads-trackways-canals/#page=5) discusses route planning and journeys by medieval royal households reaching about twenty miles a day. An organized household is a poor speed standard for a lone burdened traveler. The following rates are game assumptions.

### Inferences
The estate spans 120 by 100 km. The census counts 4,800 at the crossing, 1,500 in each secondary town, 4,800 in twelve villages, 2,280 in 38 hamlets, 840 on 140 standalone farms and 280 at seven staffed outposts. A resident belongs to exactly one primary site. Attached farmland can be worked by villagers. Give seasonal herders a second sleeping location without a duplicate census record. Density averages 1.33 per square kilometre. Concentrate encounters along inhabited valleys. Most of this territory is sparsely settled high ground, forest and floodplain. Area alone promises neither constant encounters nor a sustainable harvest.

**Three road decisions.** A westbound wagon of lamp collars can make Westwick on its first day. Beyond Woodhaven the road climbs toward Ashcombe's coppices. East of the crossing the floodplain forces wool carts onto Larkwell's dry ridge. South of Siltbank the courier can continue by boat to Southport or turn for Reedwater to find out why the spring fish run failed. Protect the Mere's shallows upstream of Old Ford even when southern fisheries bid for more harvesting rights.

**Generate the roads first.** Read x east and y south in kilometres from the northwest corner. Site IDs persist across saves. For each row draw a path to parent_id of length leg_km, bending around obstacles. road_km sums these lengths to Market Cross. walk_hours uses 4 km/h while moving under ordinary conditions. The map joins sites with straight schematic strokes. Use leg lengths for scheduling. The parent tree defines guaranteed routes. Before building terrain, add local paths, alternate fords and ferry timetables, recalculate journeys and preserve a test with the bridge out. A crossing drawn across a watercourse requires an actual bridge, ford or boat before final navigation approval.

**Walk the estate.** Budget seven moving hours per day. At 28 km/day a traveler reaches Larkwell after 27 km, then reaches Willow's Rest after 25 more on day two. The hamlet's 56 people live in ten households of 6, 5, 7, 5, 6, 5, 8, 4, 5 and 5. They pool grain rent for a collector who visits from Larkwell. Neighboring independent farms have separate leases. Woodhaven and Eastmere each take two days. Ashcombe takes three at 84 km. From West Bar via Market Cross to East Post allow 142.5 km, finishing on day six. Add overnight costs, short winter daylight and fatigue. Loaded wagons need their own pace. The external routes to Cinder Tor and Selwick include the internal journey through Ironhold or Southport respectively. Never add an entire second external trip at the boundary.

**True size.** The land is built at 1:1. One map kilometre is 1,000 walkable metres. In open country the clock runs in real time, so a 56 km walk takes 14 real hours of movement. A 60× [carriage ride or route advance](travel.md) reduces walking pace to 14 real minutes, plus meals, camp and interruptions, while the whole world lives through the same 14 hours. Preserve duties and arrivals through every stop. A coach, private carriage or mounted journey uses an actual team, freight limit and route. The three charged passenger stations are Stone Court in Aldermere, the Assay Yard in Ironhold and Customs Hall in Southport. Any pair costs 96 copper and one charged ringstone per traveler, with a half-hour estate cycle. No gate carries a harvest cart.

### Gaps
Road centre points, smallholding coordinates and service catchments are proposed positions. Test slopes, watershed boundaries, accessible plots, collision-free buildings and river crossings before treating them as parcel surveys. Population totals are fixed at the first bell alone.

## Old Ford and the approach wards

[Population overlays](communities.md) stay within existing boundaries. Rainbough counts 120 residents within Woodhaven’s 290. Fell Steps counts 84 within Pinewatch’s 380. The Low Ropes houses 310 of the eastern extension’s 1,050. Count every resident once. Assign each home a [burial ground](burial.csv). A [dungeon catchment](discoveries.md) identifies a search area. Keep its actual entrance off the traveler’s public map until learned.

The original map below covers the historic core and selected nearby fields. Its 1,200 residents count toward the capital's 4,800. Add 950 in western workshops and cottages, 1,050 in the eastern warehouse and textile wards, 900 in the southern caravan quarter and 700 in the northern mill and garden wards. For capacity tests add 750 plots on another 54 developed hectares at the same density. Government and the academy share central sites. Add bread ovens, wells, refuse routes and night patrols in each extension. Keep the South Gate as the entrance to the older wall, after the caravan quarter. The opening scene starts here.

![Aldermere with a numbered location key and two banks of the Mere](atlas.svg)

## What fits the central district?

### Takeaway
Concentrate homes around work. Give the player a straight walk from South Gate to the Cross and a direct sightline from the market to the bridge. Keep the manor service stair and east steps hidden from the square.

### Cited findings
- Narrow frontages, elongated plots and rear access in Hungerford give a useful pattern for keeping goods moving behind occupied shops. Surviving structures span later rebuilding. [Hungerford Historical Association, Burgage plots](https://www.hungerfordvirtualmuseum.co.uk/?catid=19&id=954&view=article)
- An English example combines shop and residential functions. [Southampton merchant house](https://production.english-heritage.org.uk/visit/places/medieval-merchants-house/) · [Interior photograph](photos/15.jpg)

### Inferences
All dimensions, capacities, walking rates and allocations below are design trials. The map shows connections and landmarks. Each roof represents a cluster, and rural acreage continues beyond the frame. Dashed ward boundary marks the central ward only. Central district residents also live east of the Mere and outside South Gate.

|Residential catchment|People|Sample occupied addresses|What the player sees|
|---|---:|---:|---|
|Manor rise and court|120|20|Stable, wash yard, kitchen deliveries and servants returning keys|
|Temple and mill|180|39|Alms line, schoolroom, burial ground, granary and mill race|
|Market and Remedy Row|240|50|Stalls in front, workshops behind, families overhead|
|Weaver Lane and west road|300|65|Shared yards, rented rooms, weavers, smith and carter|
|Gate and approach|160|34|Stables, inns, watch and porters' lodgings|
|East bank|200|42|Landing, warehousing, workshops, cottages and flood markers|
|Central district total|1,200|250|Include live-in servants and long-term lodgers once|

Start with 400 × 450 m of developed land distributed across the banks. At 6 × 24 m per standard plot, 250 plots require 3.6 ha of 18 ha, leaving 14.4 ha for wider compounds, lanes, institutions, gardens and courts. Stack a 6 × 12 m house and rear work yard on a single plot. Use the [modular kit](visuals.md) with removable roofs and one continuous walking surface through each doorway. Try a gatehouse, merchant bay and service yard before commissioning unique models.

For the retired 1,800-person benchmark only, distribute rural residents between the north strips (220), west holdings (200) and east crofts (180). Give each of the three test areas 1,200 arable acres including 400 resting at a time, with other land uses additional. See [food test A](society.md). Draw representative strips in the walkable fringe. Beyond the playable estate, outgoing roads end at transfer points for scheduled couriers and cargo. Record departure, expected arrival and loss risk before changing any outside balance.

### Gaps
Test room counts, bed sharing, workshops, gardens and street frontage with the generated households. No surveyed street or census is reproduced.

## How long do journeys take?

### Takeaway
Measure along usable paths. A visible destination across the water can be a long trip.

### Cited findings
- Real historic case reconstructions locate encounters and testimony in specific streets. Use the spatial approach cautiously given reporting bias. [Cambridge Medieval Murder Maps](https://medievalmurdermap.co.uk/)
- Compare [river crossing](photos/201.jpg) and [narrow street](photos/211.jpg) from the [photo register](photos/credits.csv).

### Inferences
Inside the town use 1.25 metres per real second on foot and 0.8 with a loaded handcart. The table gives real movement seconds during ordinary play, rounded to the nearest second. Multiply by six for estate seconds. Add queues, door unlocking and loading separately.

|Trip by map number|Trial path|Walk|Loaded cart|
|---|---:|---:|---:|
|01 → 03 South Gate to Cross|245 m|196 s|306 s|
|03 → 07 Cross to Lantern House|95 m|76 s|119 s|
|03 → 12 Cross to east steps|205 m|164 s|256 s to ramp|
|12 → 13 East landing to wharf|130 m|104 s|163 s via ramp|
|10 → 06 Spring to temple|115 m|92 s|144 s|

Tie arrival times to the same clock during travel and combat. When the player draws a weapon, preserve distance remaining for witnesses and guards. A guard at the South Gate alerted by a runner from the Cross cannot respond until the runner arrives. If both run at 3.5 m/s along a clear road, the round trip takes 140 real seconds (14 estate minutes) plus recognition and discussion. Another guard might already be close.

Route refuse via rear lanes to a collection point off the west cart road beyond the orchard and away from the spring. Keep clean loads separate. Send hides to 14 below the wharf. Flood the lower wharf first, then close the steps while leaving the graded cart approach usable until a higher threshold. A full bridge closure strands westbound cargo on the east bank. Never teleport supplies or workers across a closed connection. Link each closure to the affected [services](services.csv).

### Gaps
Benchmark queue spillback, cart turning circles, clock acceleration, bridge congestion, winter detours, occluded interiors and emergency access before fixing dimensions. Water quality needs its own simulation even with upstream collection.
