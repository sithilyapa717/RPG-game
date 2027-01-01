# Aldermere handoff
All edits are staged here. Leave the installed game and old jobs alone. Build inside each job with the installed SDK pinned by global.json and local NuGet.Config. Use dotnet build -c Release -o bin/out and ./bin/out/Workshop.exe check.

## 1 Castle in progress
Started from the game Castle.cs. Baseline 35277 near, 4231 far, 71 stations, all checks passed. Reviewed sheet. Upper keep is filled with masonry around the roof stair. Checking a 96 x 74 reservation against live site IDs in audit. No other parts opened.

### 1 complete | Castle
- Deliver castle2/models/{Castle,CastleKeep,CastleWings,CastlePrison}.cs together, castle2/CASTLE_PLAN.md and fixes/Assets/Aldermere/Land/Editor/TownLayout.cs. See fixes/NOTES.md. No edits in the game, no Unity or git used.
- Build clean. Workshop Castle **all checks passed**. 62,772 near, 4,791 far, 45.5 m, 96 × 74 m, 75 stations, 80 lamps, 1,230 colliders. The old 26k brief was exceeded even by the project's 35,277 triangle source. Performance of this larger unique landmark needs profiling. The room and cell count drove the increase. Far is 7.6%.
- Reviewed original and three revised rounds including front, back, interior, far, cutaway, garden, guard and staff, prison, keep, hall, chapel. Framed bare doors, dressed head walls, reduced repeated ironwork and improved corridor definition. Inspect final Castle.png, royal, family, service, intake, front, rear, far, hall, chapel in pictures. Other images are earlier development views.
- castle2/test independent collider walk reached 79/79 targets including all 60 cells. First dry run found 4 floor elevations off by sub-millimetre float rounding. Changed slab thicknesses and reran with exact comparison intact. Layout audit preserved every non-manor site, 788 homes. Yard reshuffle and pre-existing differences from installed CSV detailed in NOTES. No Unity playtest, performance or save load test. Prison doors open for inspection, no sentence logic yet. Gender designations by floor in plan. No upper or lower NPC stations.
- Next Part 2 NobleHouseA then B then C in noble2. Parts 2–12 have not been worked on at this checkpoint. Build from game copies. Do not edit previous job folders.

### 2 in progress | NobleHouseA complete
noble2/models/Noble*.cs use together, game sources plus NobleChambers.cs. Amsel retains its projection and roofed arcade, extends the tower and stair. Upper gallery west rear and middle are women's then men's household rooms, office in front. Opposite are women then men guards. Five family rooms above. Four reviewed rounds. Fixed a banner crossing glass, rear of the tower door on the wrong side and a desk/bench pinch. Workshop all checks passed, 17265 / 1189, 14 stations. noble2/test 12/12 room and landing probes passed. Above old 13k budget. To test run from noble2/test after building its parent, dotnet run -c Release -- A. Next B and C need their own layouts and review.

### 2 | NobleHouseB complete
Corvane. West guards and east household, women rear and men front. Private office between with fifth family chamber above, reading bay and lunar inlay. Corrected bay roof penetration, rear glazing and flicker at threshold. Five reviewed rounds. Workshop all checks passed 17468 / 1057, 14 stations. 13/13 route probes. Same legacy cost caveat. Next C.

### 2 | NobleHouseC complete, Part 2 complete
Merrow's office has the polygonal counting bay and sits apart from the loggia. Household rooms in the west rear range, watch on the east, women rear and men next along each side. Family rooms split 2 west and 3 east. Four rounds. Addressed bow threshold flicker and side lights straddling partitions in all three houses. Viewed final near and far sheets. Cost and NPC floor caveats as above. Install the five noble2/models/Noble*.cs files together. Preserve existing placement and 14 ground stations per house. Gender allocation is architectural, with separate rooms per group. No AI or save schema changes.
- Final rebuilt checks supersede earlier counts. A 17229/1185, B 17396/1049, C 17891/1383. All three **all checks passed**. Gate to upper room and landing routes A 12/12, B 13/13, C 14/14. No in-game tests.
- For faster builds append -p:UseSharedCompilation=false. Continue with Part 3 guilds.

### 3 | GuildHall complete
guilds2/models/GuildHall.cs, GuildFittings.cs, GuildTrials.cs, GuildSquare.cs from game. InnDependency.cs outside models supplies the game's unchanged Saddle helper in standalone tests only. Never copy that file into the project. Replaced triplet of gables with a single broad brow, rank standards, separate rank desk by field exit, screened first aid, coin payment beside specimen desk. Kept porch board, double-height common hall, registration, gallery bunks, armoury and map. 4 rounds including attaching chevrons and furnishing the rank counter. Workshop all checks passed 16052/1701, 41 places. Old brief 15k, source 15512.
- Research for flow only. [A fantasy guild arrival](https://shintranslations.com/chapter/tng-vol-1-chapter-2-part-1/) groups posted work, a counter and a tavern in one space. [A second account](https://www.wuxiaworld.eu/chapter/lets-manage-the-tower-10) treats the counter as the place to accept work. Aldermere queues outside, issues ranks at the testing exit and receives specimens from behind. No visual design taken.
- Checked TownLayout and Town/buildings.csv. Only guild CityGuildHall and its training site. No merchants' guild row or additional named guilds sharing it. Estate/buildings.csv T01 and T02 office:0 share the smaller village GuildHall. CityShopHouse is reused by registry, market shops, apothecary and customs. Six workshops weave1..6 share LoomHall. These are not labelled guilds. Next TrainingGround then new merchant site.

### 3 | TrainingGround complete
guilds2/models/TrainingGround.cs uses the new Dividers in GuildTrials.cs. Four rounds including gate from both sides, master inside and out, combined near/far. Matched door at hall z 5.45 with exam gate z 9.95 on the yard 38 m east and 4.5 m back. Corrected lane border running through gate. Workshop all checks passed 8709/1068, 21 stations. Legacy target 8k, game source 8469. guilds2/test combined passage clear on both sets of colliders at same base height. Check real terrain on integration. Next merchant exchange.

### 3 | MerchantsGuild complete, Part 3 complete
New guilds2/models/MerchantsGuild.cs and placement in fixes, see notes. Six review rounds. Raised roof lantern opened up to the room, scales sign moved out from under eave, suspended hoist, bars aligned to windows, cleared office cross aisle and fixed hovering wheel tracks. Reviewed near, far, low outside views, top, clerestory, vault, contract desk and weighing counter. **All checks passed** for all three. Exchange 6268/651, 20 stations, 10 lamps, 59 colliders. Test sampled a 4 x 4 m lane along the entire plot. No cart turning test or save test. Current audit includes castle and exchange. Next Part 4a then 4b.


### 4a | Spacing complete
Staged Fronts.cs and TownLayout.cs, audit and shape. See fixes/NOTES.md for commands, scope, new placement and warnings. 6/6 reported cases reproduced, 652 conservative flags including 497 shared timber contacts before, 0 after. 497 aligned joins remain. Reviewed six before/after pictures. 302 inconclusive. No save/player test. The source of record is fixes, not the temporary assembly drafts in audit. Next 4b.

### 4b | Sleeping complete (Claude, on branch claude/aldermere-codex-finish)
From here on the fixes go straight into game/simulated on this branch, which starts at game-now. The user pulls it and tests in Unity. Nothing goes on main, codex-work or game-now.
- Cause: PersonRig.Apply tipped the body back with Euler(-90,0,0), which points the head away from the body's own front, while every caller turns the sleeper round as if the head came to the front. So everybody lay from the foot of the bed outwards, through the room wall. Every bed had it: homes, bunks, pallets, the twelve, clinic, watch house, Lantern House. The player fell the same way.
- Files: Land/PersonRig.cs (direction, short people on the pillow, a bedroll), Town/Rules/Flats.cs (places for spare pallets, which floor they are on), Land/HouseMaker.cs (pallets by the hearth were drawn on the top floor while their sleepers lay by the hearth), Land/LivingTown.cs (the twelve's children sat asleep on the floor; now they lie on bedrolls), Town/Scene/Figure.cs (old test scene, same mistake).
- Proof: jobs/sleep runs the game's own routine, furniture, city models and PersonRig. `dotnet build -c Release -o bin/out`, then `dotnet bin/out/Sleep.dll <game/simulated> part parts`. Before: all 5358 sleepers in the first twelfth had the head off the pillow. After: 16,000 of 16,000 sleepers in 200 places lie on their bed, 48 cases in the public beds, 85,564 places in made-up families of up to 13. Households `indoors 0..5 6` still passes.
- Not tested: Unity itself. Look at a bedroom at night, a bunk, the clinic by day, a house of the twelve with children after bedtime, and fall once in a fight. No save change.

### 1 to 4a | Installed in the game
castle2, noble2, guilds2 and fixes/ now lie in game/simulated/Assets/Aldermere/Land on this branch. Unity has to rebuild Aldermere from its plan once (menu Aldermere > Town) for them to show.

### 5 | Fire complete
- New: Land/Fires.cs (Hearth, Forge, Torch, Candle, Camp, Jet, Slit), Land/Fire.shader, Land/Resources/Fire.mat. Curved tongues, burning logs, glowing coal, sparks and a little smoke. The shape is baked once, the shader moves it, so a fire costs 35 (candle) to 680 (campfire) triangles and no script time. Kit got one more part, flame, with two extra uv channels, only in models that burn.
- Every old flame is replaced: home stoves (HouseMaker, now a real opening in the brick), smith's forge and hearths (Fittings), bake house (Market), inn (InnFittings), Lantern House (CivicRooms), castle hall, kitchen and chamber (Castle), guild hall, noble houses, bath house furnace and stove slits, temple candles, village forge, smelter, charcoal kiln, beacon, used:forge, used:pot, torches and fire trap in ruins (RuinRooms), lamp at the east steps (BuildStory). The village forge bed used to float in the air, it has a hearth under it now. The lamp at the east steps floated too.
- Lanterns and window light are no flames and stay as they were.
- Proof: jobs/details, `dotnet bin/out/Details.dll fires`: 191 models and 136 homes at 40 moments each. No flame goes through masonry or wood, nothing burns in the old way. `family file.png` draws the five kinds. Not tested: Unity, the shader itself on a graphics card.

### 6 | Tavern and floors complete
- New: Land/Boards.cs, part of Kit. `k.Lay()` turns every large level piece of Wood, Oak, Plank or Light that carries somebody into boards: lengths 1.5 to 3.9 m, widths 17 to 31 cm, staggered joints, 8 mm gaps, nails, cracks. CityModels calls it for every building, HouseMaker for every open home. `k.Planks(...)` lays one floor directly. Plain (far) keeps one piece. 75,683 triangles over the whole city set, about 5,000 per open home.
- New: City/InnRooms.cs. The Lifted Horseshoe keeps its plan, stable and every place for people. Taproom: laid tables with plates, mugs, jugs and candles, kegs, hanging food, notice board, cloaks, target, lute, horseshoes. Kitchen: pans, herbs, chopping block, sacks, buckets, oven shovel. Eight guest rooms: washstand, mirror, night table, curtains, boots, hooks, each with its own things. Lounge: bookshelf, board game, plants. Stable: straw, harness, tools, a shoe for each horse. The two smaller taverns (Tavern2) got laid tables, kegs, food, board and cloaks.
- Found on the way: the lamp at the door of all six wall towers hung in the air, it has an arm now. The jugs on the round tables were two plain prisms.
- Proof: `Details.dll check` runs the workshop check on all 62 city models, all passed. 37,656 triangles for the inn, 2,010 from afar.

### 7 | Back alleys, doorsteps and wood complete

- `Town/Rules/Hearths.cs`: every household burns billets (more in winter). When wood for two days is left, somebody fetches a log from the store, splits it on the block in front of the house and stacks it. Whoever cannot gets a split bundle from a neighbour. Woodworkers split logs at the store. Doorsteps get dirty and are clean after sweeping; at least every two days somebody of the house does it.
- `Land/Yardwork.cs`, `Housework.cs`: stack, block, axe, logs, chips and dirt, all drawn from the rules. New `Act.Chop` with axe, log and bundle in the hand.
- `Land/Editor/City/Alleys.cs`: nine small models and the rule for where they lie. `BuildTown` sets them down.
- Found on the way: washing racks could stand in front of a door that is not in the middle; people leaned into the front wall where things stand. Both fixed (`Frontage`).
- Checks: `trials/Households hearths 3`, `hearths 9 274 40` (winter, one home in forty ill), `hearths C01 1`, `hearths V03 2`, `hearths T01 1`, `oldsave`, `samelives 500`, `details alleys` on the shipped and on the new layout. All ok. Six days with and without the new chores give the same food per person (63.6).
- `jobs/compile/compare.sh old new` compiles the whole game, editor scripts too, against a stand-in for Unity and lists errors that the old game did not have.
- Trees: see `jobs/FELLING.md`.

### 8 | Stalls, statue, old gate complete
City/Squares.cs with helpers in City/Rural.cs. Four kinds of stall with roofs, goods and a place behind the counter, the knight, and the ruined old gate. Workshop **all checks passed** for each. Over the triangle limit of the brief (stalls 1,316 to 2,872 against 700). There are about a hundred stalls and each has a plain far version, so it was left.

### 9 | Horses, carts, carriage, animals complete
City/Beasts.cs. Bodies are skins drawn over rings, not boxes. Horse, cow, pied cow, goat, sheep, chicken, harnessed freight cart, hand cart, travelling carriage, boat. Checks passed. HorseCart 2,772 and Carriage about 4,200 triangles are over the brief (1,500 and 2,600).

### 10 | Twenty village buildings complete
City/Village*.cs (Shell, Halls, Trades, Offices). All with real rooms, counters, curtains, windows that are openings, and far versions. Most are 1.2 to 2 times the triangles of the brief. About 300 of them stand in the whole estate, never many at once.

### 11 | Thirty-five things of the country complete
VillageFarms, VillageWorks, VillageGreens. Farms, mills, yards, mine, harbour, wells, shrines, graves. Checks passed. The windmill is closed, the miller goes in by the door and is out of sight.
- Every model with a fire goes through `details fires`: none is hidden or cut by a wall (bakery and brewery had been).

### 8 to 11 | Walked through without Unity
- `details walk <copy of game folder> [area]` places every building the way BuildTown and BuildEstate do and stamps the walking maps the way BakeWalk does. Checked with the old models against the maps Unity itself baked for V03 and C01: 9,086 of 9,099 and 292,994 of 294,702 solid squares are the same, the extra ones are the insides of closed houses. Never run it on the game folder itself, Unity writes those files.
- `Households walls` on all 199 places outside with the new buildings: 11,200 people, 21 spots out of reach (79 before). City on the new plan: 209 (273 before), nearly all at the foot of the north wall, people choose another spot.
- `Households spots` is new: who stands in a room without a place for it, or vanishes into something too small to hold a person. It found three old faults, now fixed in the rules: people at the temple went through the private curtain and left the pews empty, hamlet children and worshippers went inside a shrine 3.6 m wide, and about 600 people spent the evening inside a well because their hamlet has no inn. They now pray in the pews, stand before the shrine and talk round the well.
- leaps, lives, hearths 12 days, oldsave, talks, purpose, indoors, wall all pass afterwards.
- New menu **Aldermere > Rebuild the whole land from its plans...** does city, villages, story places, walking maps and far views in the right order. Village scenes must be laid out again, because buildings with doors now bring their own door component.
- Not run: Unity itself.

### 12 | Crime, investigation and guards complete, with two things left as a plan
- `Town/Rules/Crimes.cs`. A robbery or a killing happens at one minute in one place. Whoever stood within 7 m saw the face, up to 18 m somebody glimpsed it. The one who was robbed goes to the watch the next morning. An officer looks over the place, calls on victim and witnesses at home in the evening, and hears what each of them really knows: a name if they know the face, otherwise an age and a trade. Friends and family keep silent. Statements are added up and 50 points are needed for a name.
- The name can be wrong: a person of the same look who was there too can be taken. Three days after the arrest everything is heard again, and a better witness can set somebody free. Without a name the case goes cold after 45 days. Nobody is named without a statement, and nothing is decided by a dice roll alone. (Whether somebody is tempted to rob was there before and was kept.)
- Whoever is named has to be met: officers wait at the door at dawn, every third time in the evening. Officer and prisoner then walk to the cells together. A guard within 12 m catches a robber in the act.
- There was not one guard in any village or town outside the city. A place of thirty people or more now swears in a neighbour as constable.
- `Town/Rules/Gaol.cs`, `Land/Prison.cs`, `Land/Cellgate.cs`: the sixty cells under the castle. People of the city go down the stair into their own cell, sleep, sit and stand there, and walk out and home on the morning their time is over. A barred gate shuts behind them, never on the player. Elsewhere the cells are behind the curtain of the court or the watch house, in a hamlet the constable's house.
- Sentences: robbery 10 days and 15 more for every earlier conviction, killing a year. Coins are given back by whoever was convicted. Robbers stopped on a road start their time the next morning, so nobody vanishes on the way.
- Two in a feud now have to meet before one kills the other.
- The city wall: guards take turns by day, evening and night as before (`Households wall`).
- Found on the way: a building site was as large as the old house until the game was loaded, so a loaded day could go on differently (fixed in `Routine.Renew`). 42 benches of the villages stood in front of house doors (`jobs/benches/clear_doors.py` moved them, in buildings.csv). `Households check` had failed in the game as it was: the test did not know that a neighbour may bring a baby food; it now asks for a neighbour with a name.
- Checks: `Households crimes` (nine cases), `crimes 8 60 file` (whole land, 417 thieves, 38 arrests: 0 leaps in 12.6 million looks, officer and prisoner 1.1 m apart, everybody in their own cell, saved and loaded in the middle of an arrest and the same afterwards), `crimes long 730`, samelives 240, 600 and 900, lives, leaps, hearths 12, oldsave, talks, purpose, indoors, wall, walls, spots, estate, decade, check. `details check` (142 models), `details fires`. `details prison` draws the cells. All ok. `years 1459 10` was stopped after 110 seconds without a failure.
- Not run: Unity itself. So the gates, the height of people in the vault and the light down there have only been seen in the stand-in renderer.
- Plan for later: (1) bring killers from the villages to the castle by cart, with the officer, over two days. Until then they stay in the cells of their own place. (2) A jailer with the keys at the desk by day, and visits by the family.

