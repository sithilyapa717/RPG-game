# Job: the old quarter of the twelve

This is the heart of the game. Twelve people live here with their own thoughts, and the player begins on this street. The quarter is **older than the rest of the city**: lower, free standing cottages and workshops from the time before the wall was moved outwards, crooked in a loving way, with little gardens in front. But they obey the same art direction (sit at the same table as out/01 and out/02).

The rules of the simulation have fixed the size of these houses, their door and the place of every working object. The objects themselves (forge, anvil, workbench, chest, pot, counter, chair, loom, desk, bed) are separate models that I place. So **do not draw them**, and keep 0.75 m free around each place in the list, also between them and the door. Draw everything else: shell, roof, windows, floor, ceiling beams, wall shelves, hooks, tools, rugs, lamps, things hanging from the beams, wood boxes in corners that nobody needs to reach.

Walls: inside measure Hx-0.2 and Hz-0.2, inside height at least 3.1 m (old ones were 2.6 and felt cramped; open the roof to the rafters where you can, that gives air). One doorway in the middle of the front at (0, +Hz), as wide as given and 2.35 high; leave the opening empty, I hang the door leaves. No steps higher than .2, floor at y = .1. No other doors. Lots of window light. All upper floors are only suggested from outside (dormer, loft hatch), because people do not go up. Limit 5,000 triangles each. Positions are x, z.

1. **Smithy** Size(4.4, 3.7), door 2.6 wide with a deep pent roof and post in front, stone walls, huge chimney over (2.6, -2). Sign: three gold nails. Objects: forge (2.6, -2), anvil (0, -.4), workbench (-2.8, -2.2), chests (3, 1.4), (-3, 1.4).
2. **Storehouse** Size(4.4, 3.7), door 2.6, plank and stone, hoist in the gable. Objects: chests (-2.6, -2), (2.6, -2), workbench (0, -2.4).
3. **FoodShop** Size(4.4, 3.7), door 1.6, red striped awning over a sales window 2.2 wide right of the door, baskets of bread, cheese and apples, sign: a golden loaf. Objects: pot (2.4, -2), counter (-.4, .6), chest (-2.8, -2).
4. **Tavern** Size(4.4, 3.7), door 1.6, two floors and a tall roof, the liveliest front of the street, lantern and barrel sign, bench outside. Objects: pot (3, -2.4), counter (0, -1.6), chest (-3.2, -2.4), chairs (2.8, 1), (1.4, 1.6), (-1.4, 1.6), (-2.8, 1).
5. **WeaverShop** Size(4.4, 3.7), door 1.6, wide loom window, red shuttle sign, cloth drying on a rack in front at one side. Objects: loom (1.6, -1.6), workbench (-1.8, -1.8), chest (-2.8, 1).
6. **LetterOffice** Size(4.4, 3.7), door 1.5, white plaster, small and proud, letter slot, shelves of pigeonholes with letters, sign: sealed letter. Objects: desk (0, -1.8), chest (-2.8, -2).
7. **SmallHome1**, **SmallHome2**, **SmallHome3** Size(3.3, 3), door 1.4, three different little houses for one or two people. Objects: beds (1.9, -1.6), (-1.9, -1.6), pot (0, -1.8), chairs (-.9, .6), (.9, .6). Limit 3,500 each.

No `Stand` places are needed here. Give `Lamp` places over the shop doors and one inside each house.
