# The rest of the map

Aldermere is described in TOWN.md. This note covers the other 199 places, the houses people build, and the bridges and ruins.

## What is there
- 2 towns, 12 villages, 38 hamlets, 140 farms and 7 outposts, on the spots the land map gives them. All 16,000 people of the census live in one of these places or in Aldermere.
- Each place has its own small scene in `Assets/Aldermere/Land/Settlements`. Scenes load by themselves within 1.5 km and unload again behind you. `Land.unity` and the shape of the land were not changed.
- 13 bridges where roads cross rivers, and 216 sealed ruin entrances from `dungeons.csv`. Their real names are kept off the map. Each one can be entered, see PLAN_GAPS.md.
- Around Aldermere: 30 building plots, 18 fields, 3 pastures, timber and stone yards, a burial ground, the Stone Court and a windmill.

## Editing by hand
- **Aldermere > Land map**, click a square: the land opens together with the buildings on it. Move, delete or add anything, then **Save everything**.
- After sculpting: **Aldermere > Settlements > Set open settlements on the ground again**.
- **Rebuild open settlements from their plan** throws away hand changes inside the settlements that are open.
- Streets, fields and country roads lie on the ground by themselves and follow it when you sculpt.
- Before making a finished game: **Aldermere > Add all land to the build list**.

## Houses (`Town/Rules/Housing.cs`)
A family with enough money can buy a plot and build, add a room, repair, or pull its old house down and build a better one. The price is paid in stages and held in a building fund, so no coin appears or vanishes. Timber and stone come from the yards, cut by woodworkers and miners. A crew then does the work: plot, footings, frame, walls, finished house. Houses wear out, empty ones faster, and can collapse.

## People
- `Routine.cs` plans a day for each of the 16,000 people, and `Lives.cs` lives it minute by minute everywhere, see NEXT_LIVING_SOCIETY.md. The twelve in Aldermere are still the only ones who change their minds from minute to minute.
- `Folk.cs` places everybody of the settlement you are in, and of those within sight, on every frame. The nearest 120 or so have full bodies and `Crowd` draws the rest. People come and go through doors. Nobody is added or removed where you can see it.
- `Footpaths.cs` and `WalkMap.cs` lead walks round everything solid. The maps are in `StreamingAssets/Estate/walk`, one file for each place.
- **After moving a stall, wall or building by hand**, choose **Aldermere > Settlements > Teach people the way around everything**. Until then people walk round the old spot.
- `FarPlaces.cs` shows settlements too far away to be loaded.

## Checks (`trials/Households`)
After `dotnet build -c Release`, use `dotnet run -c Release --no-build -- <name>`:
- `walls` for the city, `walls 0 4` to `walls 3 4` for the rest: does anybody walk through something solid?
- `leaps C01` or `leaps`: does anybody jump from one spot to another during a day?
- `lively C01`: how many people are outside in every street, hour by hour
- `indoors 0 3` to `indoors 2 3`: do stairs, furniture and people fit in every home?
- `lives 3`, `samelives place`, `samelives 505`: does everybody live the same life near, far and after loading?
- `drift 77 1 15`: ordinary years without a disaster (seed, first year, how many years)
- `shock farmers 77 15`: a disaster, then many years. Others are listed in `ShockChecks.cs`
- `journey`, `fair`: the player's adventure and the vote about the river
- `feet`, `street`, `network`, `estate`, `land`, `plans`, `choices`, `reserve`, `opening`, `places`, `houses 21 3`, `saving 1459 25 12`, `season 60`, `years 7 3`, `decade 7 6`

`check` stops at "no invented rescuer". The check expects a baby to go hungry, but neighbours now feed the baby. It was left as it is.

Saves are now called `land-v5.save`. Older saves do not load.
