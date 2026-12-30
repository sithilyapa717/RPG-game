# Phase One — neighbourhood and estate trial

See [planning and original works](PLANNING.md) for intelligence, public works, exceptional crafts and the latest council panel.

The current playable entry is Assets/Scenes/Neighbourhood.unity. Use Play in the desktop editor. This scene starts at the west gate. The separate Live estate designer window and SampleScene are earlier experiments. This integration was compiled offline against the installed Unity 6000.6.12f1 assemblies. Play Mode, visuals, input and frame rate still need a live check.

## Walk the ward

Use Right Arrow from the gate to reach the main street. At junction a go north for the smithy, or continue east to b and go north to the food shop. Arrows follow world directions, including diagonals. Each press commits to a road segment. Hold to continue. Locks and closed roads restrict movement. WASD pans, Q and E turn, the wheel zooms and Home follows your traveller again.

Press I at the forge, gate or letter office to investigate discoveries. J opens the journal. At a stop press T to speak to an awake resident, G to give one of six meals or B to buy from an available trader or cook with spare food. Select a resident to prefer them for conversation or gifts. Traveller purchases cost the local meal price and start from 20 copper. Gifts affect inventory and a simple rapport score. The message line reports outcomes. Save and load use estate-v7.save, leaving the earlier file untouched. No conversion of old saves is provided.

## What runs

The scene uses the same household rules as trials/Households. Its twelve decision makers and twelve dependents are excluded by ID from the regional roster. Local dependents also have age-scaled figures outside school. See [admission and care](SCHOOL_AND_CARE.md). The other 15,976 records advance daily at 06:00. The HUD shows population and latest regional news. The two economies remain separate. Local households retain their detailed time and care model. Regional ageing, death, crime and inheritance currently apply only to regional records. There is no long-distance travel, real-time combat or visually rendered estate beyond the existing neighbourhood in this prototype.

The opening regional roster infers couples from existing co-parents living together. One record tracks the 270-day pregnancy. Health, household cash, age, number of children and spacing affect conception. A newborn has an ID and provisional label. Annual birthdays, ageing and prolonged hunger can lead to death. Living children and a partner split coins. Unclaimed copper passes to the treasury. Goods, land, funerals and guardianship for regional orphans are pending. The [economy trial](ECONOMY_TRIAL.md) supersedes the opening granary and career assumptions with district markets, seasonal food production and apprenticeships. Annual figures below are historical benchmarks from prior rule versions.

Road encounters sample residents of the same area. Habit, household hunger and outstanding debt can motivate robbery. A hungry household can receive food instead. Witnesses report theft, and a local guard can recover the money, fine the offender and impose three days of detention. The simplified theft response is separate from homicide inquiries. This is separate from the existing neighbourhood haul hazard. Regional incidents do not attack the traveller.

## Reproduction

From trials/Households run dotnet run -c Release -- check for neighbourhood, household, school and integrated replay checks, estate for controlled birth, inheritance and robbery, and bench for the full regional roster. The original trials/Neighbourhood check covers the original rules without the household extension.

Before the council extension, on seed 1459 the standalone daily benchmark took 34 ms for eight days, 69 ms for thirty and 538 ms for 365 on this machine in one Release run. Timing excludes loading, audits, detailed household choices and rendering. Opening population 16,000, final 16,090, births 106, deaths 16. Recorded 177 robberies, 55 reports, seven sentences and no food aid. These are trial parameters, not calibrated demographic rates. The audits reconcile cash, food including spoilage and living population. The regional roster in StreamingAssets/Town is a deployment copy of Assets/Aldermere/Data/Residents.csv.

## Council and mortality extension

Press N to toggle Aldermere council news and cumulative city figures. The council first convenes at the next daily regional step. Detailed Old Ford conversations can turn on the balance between extra patrols and healing. Other new life events apply to the regional records. The isolated benchmark includes all 4,800 city residents. In the scene, the detailed sample is removed from regional processing, so totals will differ. The new save filename preserves old saves without loading their incompatible schema.

Every 30 days available adults vote with occupation-weighted influence. Watch and Commons are trial political blocs. Patrols can deter field hazards and provide witnesses. Prioritising healers increases weekly treatment capacity. A divided vote can make a cross-bloc match attractive to influential households. Both parties can decline. A 21-day engagement is checked again before the wedding. Alliances influence later votes according to district danger. Household membership changes and children move with a marrying caregiver. Kin checks use known links up to grandparents. The opening roster lacks ancestry for many adults.

Political disagreements can harden into feuds after repeated losses. Friends can help with debt or ease conflict. Homicide can arise during robbery or a sustained feud. A witness and available guard can lead to detention after three days. This is a simplified evidence rule without a trial, appeals or detective work. One benchmark year had four homicides and no convictions. A controlled witnessed case and an unwitnessed case exercise both outcomes.

A subset of adults undertake expeditions lasting three to eight days. They miss normal work. Success can earn treasury money, increase experience and reduce local danger. District threats affect exposed occupations. Encounters use risk rolls rather than individual monster battles. Fever, finite treatment, lingering wounds, bereavement and guardian availability affect later outcomes. The system does not model a fully staffed clinic or guarantee care for an orphan.

From trials/Households run dotnet run -c Release -- compare for matched seed controls and bench 1459 for city and estate ledgers. The reference annual run took 1,019 ms for the daily model. It recorded 104 births and 227 deaths, ending at 15,877. Causes were fever 77, failed expeditions 57, direct monster encounters 49, age 16, complications of wounds 15, work accidents 9 and homicide 4. Aldermere city recorded 26 deaths and 13 marriages including one alliance. Whole estate marriages totalled 62 including four alliances.

| Seed | Deaths | Monster hazards off | Marriages | Alliances | Politics off marriages |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1459 | 227 | 104 | 62 | 4 | 102 |
| 17 | 239 | 107 | 68 | 12 | 113 |
| 83 | 225 | 103 | 72 | 10 | 109 |

These are simulated outcomes from invented rates. The controls change subsequent life histories too. The difference in totals therefore includes indirect effects. Three years with different starting seeds cannot establish long-term balance. The declining reference population merits a multi-generation check before expanding the model.
