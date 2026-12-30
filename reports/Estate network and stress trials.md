# Estate network and stress trials

## Watch a community respond

Open the existing Land scene. Press J for the journal. Press F8 outside a ride to suspend the main session and visit a separate Millbrook flood trial. It starts at 09:00 with a ruined public granary, flooded fields, one closed road and 204 children who missed breakfast. These are injected conditions. Residents, brokers, relief workers and councils then use their normal rules.

Press T for an hour. At 10:00 compare the gifts, inbound loads and prices in the journal. Press Y while the journal is open to move forward a day. G spends four hours helping drain a flooded field. F8 returns to the original position and world. Saving and loading are disabled in the trial. In the main world use F5 and F9 while off the carriage. The network uses land-v2.save. The earlier land-v1.save is left alone and cannot load in this build.

C and X retain the carriage and early exit controls. H still handles the player's Millbrook consignment. The new market replaces the pilot's recurring single cart in Land. Commercial shipments can use any connected pair. A flood closes the affected road to freight. The passenger carriage still travels normally.

## What the map represents

The opening roster matches 16,000 distinct IDs across 200 places. It includes 24 detailed household members and 15,976 regional residents. Births join the roster. Regional decisions run daily, household activities run in minutes and convoy events follow departure and arrival times. The earlier standalone neighbourhood remains a separate experiment.

The view reuses up to 96 simple figures within 85 metres. Gold marks drivers, orange indicates hunger. Local positions interpolate between approximate home and daytime points. These are visual estimates without building assignments, physical collision avoidance or exact door-to-door walking. Freight uses the 199 existing road paths. Convoy positions interpolate over travel time, with robbery resolved at the scheduled delivery check. An active driver cannot simultaneously work at home. The map data and terrain were unchanged.

## Exchange rules and assumptions

At 10:00 the exchange counts grain already in transit. Producers protect 42 days of local supply and seek imports below 14 days. Consumer markets replenish toward 60 days, consolidating small orders while safe. The poorest-stocked markets bid first. Connected suppliers are searched by distance. A named local buyer funds grain, wages and brokerage. The best eligible quote among up to five traders wins, with one contract per broker per day. Up to 220 rations travel per load. Fees above one copper contribute one copper to the outpost watch payroll. These values are initial balance decisions.

Below seven days of supply the council seeks relief to reach two weeks. Porters must move grain from the city reserve over open roads. Imports draw down foreign stocks and the treasury. Households can share pantry food. An eligible robber needs a motive and an opportunity. Stolen cargo enters personal food. Witnessed losses can trigger a paid or volunteer watch for two days. The journal exposes information across the estate for debugging.

## Reproducing the tests

Run each mode from the repository root with the household runner.

    dotnet run --project trials/Households -c Release -- network
    dotnet run --project trials/Households -c Release -- season 365
    dotnet run --project trials/Households -c Release -- land
    dotnet run --project trials/Households -c Release -- check
    dotnet run --project trials/Households -c Release -- plans
    dotnet run --project trials/Households -c Release -- estate

Seed 1459, offline .NET. The first auction awarded 187 contested contracts carrying 38,905 rations. The longest itinerary advanced 60.35 game hours in 269 ms in a warm run. Across 600 slices, deliveries, bulletins, incidents and total stock matched a single advance. Timings exclude Unity rendering and tile streaming.

| Trial | Result |
|---|---|
| Millbrook deprived of public stock, personal food and spending cash | 66 hungry without public transport, zero with 27 relief loads |
| Flood with local traders able to pay | 5,674 rations stored after two days and another 66 in transit, no public relief required |
| Separate F8 scenario | 88 gifts, zero regional Millbrook residents hungry at the next morning check |
| Forced risk and debt | Theft delayed delivery and triggered a named two-day watch |

The first 365-day run recorded 45 hunger deaths. Consolidating small orders alone yielded 48. After rejecting tiny supplier lots when safe and funding outpost watch pay from brokerage, the annual test recorded zero hunger deaths. Changes affect downstream choices, so the combined result does not isolate each change.

The final run recorded 12,043 deliveries, 400 relief trips, 114 raids, 114 watch responses, 135 births and 255 regional deaths. Opening households have no pre-existing pregnancies in the regional model, so births lag until at least day 271. The reserve ended at 44 rations although total stocks exceeded two million. Test reserve replenishment, multiple seeds and later years before relying on long-term balance. Daily checks reconcile public food including carts and regional money including the traveller. They do not audit every private food transfer. Unity scripts compiled offline. Visual behaviour and live frame performance remain unverified.
