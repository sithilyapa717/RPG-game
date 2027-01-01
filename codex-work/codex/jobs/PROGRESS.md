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

