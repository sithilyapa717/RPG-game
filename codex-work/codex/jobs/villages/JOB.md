# Job: the towns and villages outside the city

Fifty towns, villages and hamlets lie between the mountains, 30 to 700 people each. Their public buildings are smaller cousins of the city's: lower, thicker, more stone, more thatch and shingle, fewer colours, built by the neighbours and not by a guild master. The same model stands in many places, so each must be handsome from all sides and never look like a copy of a city building.

**Class names must begin with `Village`** (for example `static class VillageInn`), and helpers too. The game uses this to know they belong to the country. Method names exactly as below. They are open inside with real rooms, exactly like the city's buildings, with the curtain rule (one `door` station each, except where I write "no curtain").

Sizes are fixed, because people already live around them. Give `p.Size` exactly these half sizes.

1. **Inn** Size(5, 5), 5,500. Low long front under a deep thatch or shingle roof with two dormers, benches left and right of the door, a painted sign (a sleeping hare). Taproom with hearth, bar, three tables. work 2, visit 2, sit 10.
2. **Chapel** Size(4.6, 8), 5,500. Village chapel of the Dawn: thick white walls, small round-headed windows, a wooden bell-cote on the ridge, a gold sun over the door, eight short benches, a simple altar with the rising sun. pray 6, sit 10, work 1.
3. **VillageHall** Size(6.6, 4.9), 5,000. Timber hall on a stone foot with an open porch where the elder sits, long table, notice wall, map of the fields. work 2, visit 3, sit 8.
4. **School** Size(7, 5), 5,000. One big light room, three rows of low benches with desks, slate wall, stove, coat hooks low enough for children, a bell by the door. learn 16, work 1.
5. **Bakery** Size(4.5, 4.5), 4,500. Round oven bulging out of the back wall, sales hatch, kneading trough. work 2, visit 2, sit 2.
6. **ShopHouse** Size(4, 4.2), 4,500. Village shop with one bay window, everything from rope to soap. work 1, visit 2.
7. **Clinic** Size(5, 4.5), 4,500. Healer's house: four beds with curtains, herb shelves, herb garden strip along one wall. work 2, sleep 4, visit 1.
8. **Workshop** Size(5, 4), 3,500. A joiner's and wheelwright's shed with a wide door and a half made cart wheel. work 3, visit 1.
9. **OpenForge** Size(5, 4), 3,500. Country smithy, front open on two posts, stone hearth with chimney, a horse shoeing place. work 2, visit 1. No curtain, people go in and out by the front.
10. **WeavingShed** Size(6, 4), 3,500. Long low shed with a band of windows, three looms. work 3, visit 1.
11. **Guardhouse** Size(3, 3.2), 2,500. One room, weapon rack, one cell, a small covered porch. guard 2, work 1.
12. **Temple** Size(8, 15), 9,000. The town temple of Ironhold and Southport: like the city temple but half as rich, a square tower without a spire. pray 12, sit 20, work 2.
13. **GuildHall** Size(7, 5.5), 6,000. The branch house of the adventurers' guild: the open dividers sign in brass on a teal shield, job board under the porch, counter, two tables, trophies. work 2, visit 4, sit 8.
14. **Warehouse** Size(8, 6), 4,000. Plain big store with two cart doors and a hoist. work 3, visit 1.
15. **CustomsHall** Size(8, 6), 5,000. At the harbour of Southport: weigh beam, long counter, chests, a flag mast on the gable. work 3, visit 3, sit 2.
16. **Hospice** Size(8, 6), 5,000. Travellers' rest: long dormitory with eight beds, soup kitchen, bench along the front. work 2, sleep 8, sit 6.
17. **Brewery** Size(5.6, 4.6), 4,500. Two copper kettles seen through the open door, barrels, louvred roof. work 2, visit 1.
18. **Dairy** Size(4.6, 3.8), 3,000. Cool stone room half in the shade of its roof, churns, cheese shelves. work 2, visit 1.
19. **Stable** Size(6.5, 4), 3,500. Five boxes, hay loft, tack wall. No horses. work 2, visit 1. No curtain.
20. **FloodRefuge** Size(7, 5), 4,000. A house on stone piers with a broad stair (Ramp), benches and stores inside, a bell. sit 8, work 1. No curtain.

Order: Inn, Chapel, VillageHall, ShopHouse, School, then the rest. After the first three make a `row` picture of them together and check that they look like one village.
