# Aldermere Castle | The three towers

Reserve **96 × 74 m**, centre **u −460, v 177**, facing south. Keep the west limit at −508. The extra four metres on the east give the stable and two lodging blocks room while retaining the stair, court levels and processional view of the hall. The central gate shifts two metres along Castle Place. Plot corners below use model coordinates. The entrance is at the bottom, +z. The map is rotated 180° from the local city axes.

```
           −41           −23       −10        0        15         30       41 x
 −33    (O)===================== rear walk  +9 =============================(O)
 −30     |   wall stair          stores / kitchen             records &      |
 −24     |    ↓        DAWN     ┌───────────────┐            treasury       |
 −20     | HOUSEHOLD  chapel    │  GREAT HALL   │           ┌─────────────┐ |
 −15     | & stores     │       │  seat → aisle │           │ LORD'S KEEP │ |
 −10     |    ↓         ↓       └────────────↓──┘           └─────↓───────┘ |
  −6     |                    petition court +6                             |
  −2     |---------- arch --------------------[gaol below]--stairs----------|
  +3     | stable     ║   targets    well             steps     arcade smith|
  +9     | 6 bays     ║   drill                 ┌─────┬─────┐   │        │  |
 +13     |            ║   yard                → │bed  │ bed │   │           |
 +16     |     ramp up╝                 ╔══╗    ├─────●─────┤   │    stair  |
 +21     |   ARMOURY    watch room      ║  ║    │bed  │ bed │   │      ↓    |
 +27     |   barracks     yard +3       ║  ║    └─────┴─────┘   │           |
 +33    (O)========================= GATEHOUSE =============================(O)
 +37                                  ↑ street
```

The six stalls and forge face the working yard. Soldiers draw weapons opposite the targets. The armourer has a clear work side at the issue desk. The watch can eat in the adjacent guardroom. Household stores receive provisions through the broad arch at the top of the ramp. The kitchen also has a direct service door to the hall.

## Sleeping floors

| Building | Ground | One up | Two up | Three up |
|---|---|---|---|---|
| Keep, x 27.2 z −17 | Records, treasury guard, stair | Two guest chambers and steward's office | Two family chambers and solar | Lord's chamber with separate study and dressing room |
| Household, x −34.5 z −15.5 | Dry stores and clerk | Women servants, four beds | Men servants, four beds | Roof |
| Barracks, x −27 z 22.7 | Armoury | Women guards, four beds | Men guards, four beds | Roof |

Each lodging floor has a side landing outside the bedroom, a washstand with jug and towel, and two banded trunks. The more senior rooms have desks and seating. The lord sleeps in a 3.56 m wide curtained bed facing the three gold towers of the gate woven into the carpet. His stair continues to the roof above. Floor assignments above are design intent. As in the workshop, ordinary station records are confined to public surfaces. Upstairs beds are built for exploration and are not new simulation assignments.

## Under the upper court

```
    x   −36                   0          12             36
z −29   ┌── nine cells ───────┬─ bench ───┬── six cells ─┐
  −23   │ west corridor ══════╪═══════════╪════════ east │
        ├── nine cells ───────┤           ├── six cells ─┤
  −16   ├─────────────────────┤  archway  ├──────────────┤
        ├── nine cells ───────┤           ├── six cells ─┤
   −9   │ west corridor ══════╪═══════════╪════════ east │
        └── nine cells ───────┤ keys   ↑  ├── six cells ─┘
   −2                         └─ desk  ↑ ─┘
                                nine steps down from +3
```

**60 cells, 120 pallets.** Four banks of fifteen at 4 m pitch. The centre aisle of each cell is clear. The two leaves are shown open for inspection. Lock state, sentencing and occupant tracking belong to part 12. A future custody route should address each bank by its corridor and side, then use the cell centre x = 4i + 2 for i = −9 through −1 or 3 through 8. Use the local floor height 1.2 and transform through the actual manor placement.

The prison sits 4.8 m below the petition court, entirely inside its masonry. The 1.2 m level is above the original terrain. BuildTown.Rest samples 25 heights for the base. Hero uses terrain as a fallback and corrects a drop more than 0.4 m below it. Floors.Height and Place.Height take the highest applicable surface and BakeWalk samples that height. Hence the upper court stays in the single-height map. Real colliders carry the lower floor, stair and ceiling. Never put a prisoner at a normal outdoor station at these coordinates.

The 216 ruins use Adventure's separate interior route. It builds RuinRooms at ground minus 420 m, records a return point and switches the hero into the underground state. That would split this short continuous walk, require a second custody location and risk losing sight of escorts. The built vault instead needs no terrain cuts, warp, scene switch, save fields or changes to normal interior loading. Test the terrain margin in the installed scene, particularly between placement samples.

