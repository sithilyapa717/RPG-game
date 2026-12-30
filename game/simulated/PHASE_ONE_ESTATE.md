# Phase One — neighbourhood and estate trial

The current playable entry is Assets/Scenes/Neighbourhood.unity. Use Play in the desktop editor. This scene starts at the west gate. The separate Live estate designer window and SampleScene are earlier experiments. This integration was compiled offline against the installed Unity 6000.6.12f1 assemblies. Play Mode, visuals, input and frame rate still need a live check.

## Walk the ward

Use Right Arrow from the gate to reach the main street. At junction a go north for the smithy, or continue east to b and go north to the food shop. Arrows follow world directions, including diagonals. Each press commits to a road segment. Hold to continue. Locks and closed roads restrict movement. WASD pans, Q and E turn, the wheel zooms and Home follows your traveller again.

At a stop press T to speak to an awake resident, G to give one of six meals or B to buy from an available trader or cook with spare food. Select a resident to prefer them for conversation or gifts. Traveller purchases cost the local meal price and start from 20 copper. Gifts affect inventory and a simple rapport score. The message line reports outcomes. Save and load use estate-v2.save, leaving the earlier file untouched. No conversion of old saves is provided.

## What runs

The scene uses the same household rules as trials/Households. Its twelve decision makers and twelve dependents are excluded by ID from the regional roster. Only the twelve decision makers have moving NPC figures. The other 15,976 records advance daily at 06:00. The HUD shows population and latest regional news. The two economies remain separate. Local households retain their detailed time and care model. Regional ageing, death, crime and inheritance currently apply only to regional records. There is no long-distance travel, real-time combat or visually rendered estate beyond the existing neighbourhood in this prototype.

The regional trial infers couples from existing co-parents living together. One record tracks the 270-day pregnancy. Health, household cash, age, number of children and spacing affect conception. A newborn has an ID and provisional label. Annual birthdays, ageing and prolonged hunger can lead to death. Living children and a partner split coins. Unclaimed copper passes to the treasury. Goods, land, funerals and guardianship for regional orphans are pending. The regional granary pools production and holds 21 days of food. This omits local shortages and seasonal transport.

Road encounters sample residents of the same area. Habit, household hunger and outstanding debt can motivate robbery. A hungry household can receive food instead. Witnesses report theft, and a local guard can recover the money, fine the offender and impose three days of detention. There is no investigation or court yet. This is separate from the existing neighbourhood haul hazard. Regional incidents do not attack the traveller.

## Reproduction

From trials/Households run dotnet run -c Release -- check for neighbourhood, household, school and integrated replay checks, estate for controlled birth, inheritance and robbery, and bench for the full regional roster. The original trials/Neighbourhood check covers the original rules without the household extension.

On seed 1459 the standalone daily benchmark took 34 ms for eight days, 69 ms for thirty and 538 ms for 365 on this machine in one Release run. Timing excludes loading, audits, detailed household choices and rendering. Opening population 16,000, final 16,090, births 106, deaths 16. Recorded 177 robberies, 55 reports, seven sentences and no food aid. These are trial parameters, not calibrated demographic rates. The audits reconcile cash, food including spoilage and living population. The regional roster in StreamingAssets/Town is a deployment copy of Assets/Aldermere/Data/Residents.csv.
