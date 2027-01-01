# Job: fields, yards, mines and harbours

Everything outside the houses where the country works, and a few things for the city's squares. The same model stands up to 150 times all over the land, so spend triangles on outline and big shapes. Most are seen from a road 20 to 60 m away and then up close when the player walks in.

**Class names must begin with `Village`** for list A (for example `static class VillageYards`), and with `City` for list B. The game uses this. Method names and sizes exactly as below, because people already live around them. The curtain rule does not count here, except for barns and houses with rooms where I write "curtain".

Outside work places need `Stand` too: `work` where a worker really stands, facing what he works on. Everything a person would bump into needs a simple `Solid`. A cart must get to it: leave the front (+z) open.

## List A, the country (class names Village...)
1. **Barn** Size(7.5, 5), 3,000. The classic great barn: stone foot, board walls, a huge steep thatch or shingle roof, two tall doors standing open, a threshing floor right through, hay on both sides, ladder. work 3. Curtain.
2. **HayBarn** Size(6.2, 4.2), 1,600. Open sided, four rows of posts, hay under a hipped roof. work 2.
3. **Granary** Size(4, 3.6), 1,800. Small store on mushroom stones, short stair. work 1.
4. **Haystack** Size(1.8, 1.8), 200. Round stack with a pole and a cap.
5. **Windmill** Size(3.4, 3.4), 3,000. Tapered boarded tower on a stone foot, cap, four lattice sails standing still at a nice angle, tail pole. Sails must be 2.4 m clear above the ground and may reach out sideways. work 1.
6. **Mill** Size(5, 6), 4,500. Water mill, wheel at the back, dry race. work 2, visit 1. Curtain.
7. **SawYard** Size(6, 4.6), 2,600. Saw pit under a roof on posts, logs on rollers, stacks of planks by length. work 3.
8. **MasonYard** Size(6, 4.6), 2,200. Blocks, half carved window, banker benches under a lean-to, a tripod hoist. work 3.
9. **SheepFold** Size(8, 6), 1,200. Dry stone wall, hurdle gate, shelter in a corner. No sheep. work 1.
10. **Pens** Size(9, 7), 1,400. Market pens of split rails with aisles. work 2, visit 2.
11. **ThreshingFloor** Size(5.2, 5), 700. Round paved floor, sheaves, flails on a rack. work 3.
12. **PressHouse** Size(5, 4), 2,800. Big timber beam press for apples and oil. work 2.
13. **DyeYard** Size(5, 4), 1,800. Six tubs in strong colours, lines of drying cloth. work 2.
14. **DryingRacks** Size(4.2, 2.4), 700. Racks for fish or herbs. work 1.
15. **CharcoalKiln** Size(2.6, 2.6), 500. Turf dome with a vent, ladder, tools. work 1.
16. **MineHead** Size(5, 5), 3,200. Timbered mouth in a rock face, a headframe with a wheel and a rope, ore cart on short rails, lamp. work 2.
17. **Smelter** Size(4.6, 4.6), 2,600. Tall stone furnace with a glowing mouth, two bellows, slag heap. work 2.
18. **AssayYard** Size(7, 5.2), 2,600. Office with scales, ore bins with marked samples. work 2, visit 1.
19. **SaltPans** Size(10, 7), 1,400. Six shallow basins with pale crust, rakes, a salt hut. work 3.
20. **Pier** Size(2.6, 10), 1,400. The walking deck is 0.695 above y=0, 4.2 wide, from z=-9.9 to 9.9, free of anything except bollards at its edges. Do NOT use Floor for it, the game knows it already.
21. **BoatShed** Size(5, 6), 2,600. A boat on the stocks under an open roof. work 2.
22. **FishWeir** Size(6, 5), 900. Wattle fences in a V, a plank walk, baskets. work 1.
23. **Watchtower** Size(2.6, 2.6), 2,200. Timber tower on stone, 9 m, platform with roof and a bell. guard 1 at the foot.
24. **Beacon** Size(2.4, 2.4), 900. Stone drum with an iron fire basket. guard 1.
25. **BridgePost** Size(3.4, 1.2), 500. Two stone posts with lanterns, the 5.5 m between them stays free. Lamp 2.
26. **Shrine** Size(1.8, 1.8), 600. Wayside shrine of the Dawn with a small roof. Lamp 1. pray 2.
27. **BurialGround** Size(9, 7), 1,800. Low wall, a lych gate, stones and small sun discs in rows, no crosses. visit 2.
28. **StoneCourt** Size(8, 8), 1,200. Ring of old standing stones with faint teal lines. visit 2.
29. **WashPool** Size(5, 4), 1,200. Roofed stone basin, washing stones. work 3.
30. **BellPool** Size(5, 4), 1,200. Round pool with a drowned bronze bell just visible. pray 2.
31. **DeepWell** Size(2.6, 2.6), 1,100. Roofed well with a big tread wheel. visit 2.
32. **Well** Size(1.4, 1.4), 600. Village well, windlass, bucket. visit 2.
33. **Cross** Size(7, 7), 1,500. The village green's market cross: NOT a cross, a stepped plinth with a pillar that carries a sun disc, a ring of low kerb, four short benches. sit 4.
34. **Statue** Size(7, 7), 1,500. A town square's founder on a plinth inside a low chain ring, benches. sit 4.
35. **Bench** Size(.9, .3), 90. Rustic log bench, seat top 0.45.

## List B, the city's squares (class names City...)
36. **CityStatue** Size(1.5, 1.5), 1,200. A knight resting both hands on his sword, 2.4 m tall on a 1.4 m plinth, broad flat planes.
37. **StallA, StallB, StallC, StallD** Size(1.9, 1.3), 700 each. Market stalls with a striped awning on four posts, counter to +z, seller behind it: A vegetables, B bread and cheese, C cloth and ribbons, D pots and small tools. Four different awning colours and roof shapes. The awning edge is at least 2.15 m high. work 1, visit 2 (visitors 0.6 in front of the counter).
38. **OldGate** Size(4, 1.6), 2,500. The first gate of the town, now standing between the houses inside the city: a mossy round arch, clear opening 5.2 wide and 4 high exactly in the middle, two worn towers left and right, 6 m high, one with a small roof.

Order: Barn, Windmill, SawYard, StallA to D, Well, Cross, OldGate, CityStatue, MineHead, then the rest. Make `row` pictures of groups to compare sizes.
