# Aldermere: a living-world RPG in Unity

Aldermere is a fantasy role-playing game set on one large estate where **16,000 people live their own lives**, whether or not the player is looking. They work, eat, learn, marry, quarrel, build houses, rob each other, grieve and die. You arrive as a traveller with two silver, a travel staff, half a brass token and a letter from a surveyor called Tavia.

This README explains what is in the repository, how the simulation works, how the dialogue works, every other system that runs, and where to start if you want to change something.

**What this describes:** the branch `game-now`, commit `aa6c144` ("Current game", 1 January 2027). Names, paths and numbers were checked against that code. Anything that is only planned, or only in a test, says so.

> Story spoilers are included, because this is written for developers.

---

## Contents

1. [The game in one page](#1-the-game-in-one-page)
2. [Open and run it](#2-open-and-run-it)
3. [Controls](#3-controls)
4. [Folder structure](#4-folder-structure)
5. [How the code is built up](#5-how-the-code-is-built-up)
6. [The simulation](#6-the-simulation)
   - [People](#61-people) · [Time and the main loop](#62-time-and-the-main-loop) · [A day in a life](#63-a-day-in-a-life) · [How people decide](#64-how-people-decide) · [Needs and health](#65-needs-and-health) · [Work, food and money](#66-work-food-and-money) · [Homes and building](#67-homes-and-building) · [Families and growing up](#68-families-and-growing-up) · [Politics, crime and danger](#69-politics-crime-and-danger) · [Recovery](#610-how-society-recovers) · [Movement](#611-movement-and-finding-the-way) · [Running 16,000 people](#612-how-16000-people-run-at-once) · [Saving](#613-saving-and-loading)
7. [The dialogue system](#7-the-dialogue-system)
8. [The player's systems](#8-the-players-systems)
9. [The world on screen](#9-the-world-on-screen)
10. [Roads, freight and disasters](#10-roads-freight-and-disasters)
11. [Data files](#11-data-files)
12. [Editor tools](#12-editor-tools)
13. [Trials: how it was tested](#13-trials-how-it-was-tested)
14. [How it was achieved, step by step](#14-how-it-was-achieved-step-by-step)
15. [On the way, not in this branch](#15-on-the-way-not-in-this-branch)
16. [Planned, and known limits](#16-planned-and-known-limits)
17. [Where a new developer should start](#17-where-a-new-developer-should-start)
18. [Glossary](#18-glossary)

---

## 1. The game in one page

| | |
|---|---|
| **Engine** | Unity 6000.6.12f1, Universal Render Pipeline 17.6.0, Input System 1.20.1 |
| **Language** | C# |
| **Map** | 120 × 100 km at true scale, in 750 land pieces of 4 × 4 km |
| **Settlements** | 200: the walled city Aldermere, 2 towns, 12 villages, 38 hamlets, 140 farms, 7 outposts |
| **People** | 16,000, in 4,222 households, read from `Residents.csv` |
| **Ruins** | 216, each with rooms you can enter |
| **Creatures** | 210 kinds, 508 placed in the wild from a table, plus a few placed by code |
| **AI services** | None. All decisions are rules and all dialogue is written by hand. The game works offline |
| **Sound** | None yet |

**The main idea is a strict split between rules and picture.** The rules decide everything: who is where, who is hungry, who owns which coin, who says what to whom. They are plain C# with no Unity code in them. The Unity side only looks at the rules and draws them.

That split is why the same code can run in the game and in a console program that simulates years of history in seconds, and it is how the simulation was tested.

**The story you can play.** Somebody is trapped in the old works under the bridge. The low galleries flood at 06:00 on 18 Reaping, eight days after you arrive, and the game never tells you that unless you find it out. You can work the hoist yourself, send the watch, or miss it, and the town talks about the result either way.

---

## 2. Open and run it

**You need:** Unity Hub with editor version **6000.6.12f1** and, if you want to run the tests, the **.NET 8 SDK**. The repository is large (more than 1 GB), so the first clone and the first import take a while.

1. Clone the repository and switch to the branch `game-now`.
2. In Unity Hub choose **Add project** and pick the folder `game/simulated`. Not the repository root.
3. Let Unity import everything.
4. In the menu bar choose **Aldermere > Play living town**. This opens `Assets/Scenes/Land.unity` and presses Play. You can also open that scene and press Play yourself.
5. A dark curtain says the town is waking up. It lifts when the day of the people around you has been planned.

**To change the world:** select the object in `Land.unity` that has the `Carriage` component and change **Estate Seed** (default `1459`) before pressing Play. The same seed always starts the same world.

**To make a standalone build,** do this first. In this branch Unity's build list contains only `SampleScene`, so a build made now would not contain the game. Run **Aldermere > Add all land to the build list**, then open the Build Profiles window and check that `Land.unity` is the first scene. A standalone build has not been made or tested for this README.

### The three scenes

| Scene | What it is |
|---|---|
| `Assets/Scenes/Land.unity` | **The game.** The whole estate |
| `Assets/Scenes/Neighbourhood.unity` | An older, smaller scene with the twelve detailed residents only. Still useful for studying them. It has its own save |
| `Assets/Scenes/SampleScene.unity` | Unity's template scene |

---

## 3. Controls

Taken from `Hero.cs`, `FlyCamera.cs`, `TownHud.cs`, `JourneyHud.cs`, `Carriage.cs`, `EstateView.cs` and `Adventure.cs`.

| Key | What it does |
|---|---|
| `W A S D` or arrows | Walk |
| `Shift` / `Space` | Run / jump |
| Right mouse, wheel | Look around, zoom |
| `E` | Talk, or do what the prompt says |
| `G` | Give a meal to the person in front of you. In a flooded place outside the city, spend four hours draining a field |
| `B` / `R` | Buy a meal / read public records, at the right place |
| Left mouse | Strike. Hold for a heavy blow |
| `Q` | Dodge |
| `1` to `9` | The nine workings (magic) |
| `Z` (hold) | Calm a creature |
| `X` | Wake a legendary weapon. On a carriage: get off |
| `J` / `K` | Journal / pack |
| `C` | Ask for a carriage |
| `I` | Small record of the nearest person |
| `O` | Estate records |
| `T` | Move one hour forward. With the records open, `Y` moves one day |
| `N` | Name labels: the twelve, all, none |
| `Tab` | Hide the panels |
| `F` | Fly. `Q`/`E` go down and up, the wheel changes speed, `Shift` is faster |
| `M` | Go to the smithy, while in Aldermere |
| `H` | Collect or deliver a load of food (Millbrook to Aldermere) |
| `F5` / `F9` | Save / load |
| `F8` | Switch to a separate flood trial in Millbrook and back |

The panel at the top left has **Pause, Normal, 10x, 60x**. The panel at the bottom left ("Try something") is a set of experiments, such as locking the smithy or breaking the anvil. Each changes one physical fact and tells nobody how to react, so you can watch what the rules do with it.

---

## 4. Folder structure

### The repository

```text
RPG-game/
├── README.md            this file
├── game/
│   └── simulated/       THE UNITY PROJECT. Open this folder in Unity
├── trials/              console programs that run and test the rules without Unity
│   ├── Households/      the main test program for the current game
│   ├── Neighbourhood/   tests for the twelve detailed residents
│   ├── TwelveMinds/     older experiment: one shared way of deciding for twelve people
│   └── OldFord/         oldest experiment: a small supply chain with witnesses
├── research_notes/
│   └── Aldermere world design/   the design: world bible, magic, guilds, families, prices, maps, photos
├── reports/             written reports and result tables from long test runs
├── tools/
│   └── TownArt/         Python scripts for Blender that made an earlier set of town models
├── codex-work/          the art workshop: art direction, reference photos and staged building models
├── assets/              data of an earlier prototype: sprites, skills, seven sounds
└── project.forge        project file of that earlier prototype
```

`assets/` and `project.forge` belong to an earlier prototype, made before the Unity project in something called Forge. **The Unity game does not use them**, which is also why those seven sound files do not play in the game.

### The Unity project

```text
game/simulated/
├── TOWN.md                     the walkable city, talk, crafts, the wall
├── SETTLEMENTS.md              the other 199 places and how scenes load
├── NEXT_LIVING_SOCIETY.md      how everybody lives every hour, and recovery
├── PLAN_GAPS.md                what the design has that the game does not
├── PLANNING.md, ECONOMY_TRIAL.md, SCHOOL_AND_CARE.md, PHASE_ONE.md, PHASE_ONE_ESTATE.md
│                               notes from earlier stages, partly out of date
├── Checks/                     PhaseOne.cs, an early check
├── Packages/, ProjectSettings/ Unity's own settings
└── Assets/
    ├── Scenes/                 Land, Neighbourhood, SampleScene
    ├── Settings/               render pipeline settings
    ├── StreamingAssets/        THE DATA the rules read while the game runs
    │   ├── Town/               people, the city plan, goods, recipes, places
    │   └── Estate/             other settlements, ruins, creatures, roads
    │       └── walk/           200 walking maps (.bytes)
    └── Aldermere/
        ├── Estate.cs, Data/    the first eight-day trial of 16,000 people, kept for reference
        ├── Editor/             EstateWindow.cs, the window for that trial
        ├── Town/
        │   ├── Rules/          THE SIMULATION. 56 C# files, no Unity code
        │   ├── Scene/          the small Neighbourhood scene, and parts Land shares
        │   ├── Editor/         builds the Neighbourhood scene
        │   ├── Models/         333 building and prop prefabs
        │   └── Art/            materials and the panel theme
        └── Land/               THE GAME ON SCREEN. 42 scripts and 3 shaders
            ├── Data/           LandPaths.txt (places, roads, rivers) and rough heights
            ├── Pieces/         750 land scenes, Land_x_y.unity
            ├── Shapes/         750 terrain shapes, one for each piece
            ├── Settlements/    317 scenes: 199 settlements, the land around Aldermere, and 117 with bridges and ruin entrances
            ├── Story/          models for the story places
            ├── Resources/      lists, and simple shapes of every place for the far view
            └── Editor/         tools that build and bake the world
                └── City/       40 files that draw the city's buildings as code
```

### The simulation folder, file by file

Everything here is in `game/simulated/Assets/Aldermere/Town/Rules/`. Most large classes are `partial`, so one class is spread over several files by subject.

| Subject | Files | Main classes |
|---|---|---|
| **The twelve, and the town ward** | `World.cs` `Mind.cs` `Social.cs` `Space.cs` `Wrongs.cs` `Dreams.cs` `Model.cs` | `World`, `Person`, `Bond`, `Fact`, `Promise`, `Crime`, `Decision`, `Option` |
| **Their children and care** | `Homes.cs` `Care.cs` `SafetyNet.cs` `Schools.cs` `Patronage.cs` `Admissions.cs` | `World`, `Child`, `Life`, `Recollection` |
| **Everybody else** | `Region.cs` `Decisions.cs` `Careers.cs` `Trades.cs` `Politics.cs` `Consequences.cs` `Roads.cs` `Markets.cs` | `Region`, `Citizen`, `Council`, `Granary`, `Inquiry`, `Calling`, `Vacancy` |
| **Living every hour** | `Lives.cs` `Routine.cs` `StreetLife.cs` `Goods.cs` | `Lives`, `Routine`, `Routine.Stop`, `Routine.Sight` |
| **Talk** | `Talks.cs` `Speech.cs` `Smalltalk.cs` `Tales.cs` `TradeTalk.cs` `TwelveTalk.cs` | `Region.Converse`, `Speech`, `Topic`, `Tone` |
| **Houses and work** | `Housing.cs` `Flats.cs` `Crafts.cs` `Invention.cs` `Legacy.cs` `Planning.cs` | `House`, `BuildersYard`, `FlatPlan`, `Workshop`, `Creation`, `FloodPlan` |
| **Finding the way** | `TownPlan.cs` `Footpaths.cs` `WalkMap.cs` `Ramparts.cs` | same names |
| **The land and trade** | `LandSession.cs` `EstateMap.cs` `LandFreight.cs` `Convoys.cs` `Exchange.cs` `RoadRisk.cs` `Relief.cs` `CommunityResponse.cs` `RidePlan.cs` | `LandSession`, `Convoy`, `Tender`, `RidePlan` |
| **The player** | `Journey.cs` `Rescue.cs` `Board.cs` `Lore.cs` `Traveller.cs` | `Journey`, `Rescue`, `Posting`, `Lore`, `RuinPlan`, `Beast`, `Deed` |
| **Saving** | `Save.cs` | `World.WriteState`, `World.ReadState` |

### The screen folder, by subject

In `game/simulated/Assets/Aldermere/Land/`.

| Subject | Files |
|---|---|
| **The land and loading** | `LandWorld.cs` `LandMap.cs` `LandTile.cs` `FarPlaces.cs` `Settlement.cs` `Places.cs` |
| **People** | `LivingTown.cs` (shared with `Places.cs`, `Folk.cs`, `Conversations.cs`, `StreetLife.cs`, `Housework.cs`, `Doorsteps.cs`, `StreetEncounters.cs`, `Gatekeeping.cs`), `Crowd.cs`, `PersonRig.cs` |
| **The player** | `Hero.cs` `FlyCamera.cs` `Adventure.cs` `AdventurePlaces.cs` `Carriage.cs` `StorySpot.cs` `SealedWay.cs` |
| **Ruins and creatures** | `RuinRooms.cs` `Creature.cs` `CreatureMaker.cs` `Herd.cs` |
| **Houses** | `HouseMaker.cs` `HouseSkin.cs` `Fronts.cs` `TownKit.cs` `TownBuilding.cs` `EstateArt.cs` `Floors.cs` `Deck.cs` |
| **Ground cover and sky** | `Draped.cs` `DrapedField.cs` `DrapedStreets.cs` `DayCycle.cs`, and the shaders `DrapedPaint`, `Sky`, `WindowGlass` |
| **Panels** | `TownHud.cs` `JourneyHud.cs` `EstateView.cs` |

---

## 5. How the code is built up

```mermaid
flowchart TB
    CSV["CSV tables and walking maps<br/>StreamingAssets"]
    subgraph Rules["RULES: plain C#, no Unity"]
        LS["LandSession<br/>one running game"]
        W["World<br/>12 detailed people, 12 dependents"]
        R["Region<br/>the other 15,976 people"]
        L["Lives and Routine<br/>everybody's day"]
        F["Freight, raids, floods"]
        J["Journey<br/>the player's story"]
        LS --> W
        W --> R
        R --> L
        LS --> F
        LS --> J
    end
    subgraph Screen["SCREEN: Unity"]
        DC["DayCycle<br/>moves the clock"]
        LT["LivingTown<br/>draws people"]
        LW["LandWorld<br/>loads land and places"]
        AD["Adventure<br/>fights, ruins, talking"]
        HUD["TownHud and JourneyHud"]
    end
    T["trials/Households<br/>console tests"]
    CSV --> LS
    DC -->|"time passes"| LS
    LS -->|"read only"| LT
    AD <-->|"ask, then show the answer"| J
    LT --> HUD
    AD --> HUD
    LW --> LT
    T -->|"same source files"| LS
```

**The wall between the two halves is enforced.** `Aldermere.Town.Rules.asmdef` sets `noEngineReferences` to true, so the rules cannot compile if somebody uses a Unity type in them.

**Chance is repeatable.** There is no free-running random number in the rules. `Region.Roll(...)` and `World`'s own version mix the seed, a person's ID, the day and a number that stands for the reason into a hash. The same person on the same day gets the same answer, whatever order things are computed in. That is what makes saving, testing and planning on several processor cores safe.

**Who owns what**

| Class | Owns |
|---|---|
| `LandSession` | One running game: the world, the freight network, the player's journey and the exact time |
| `World` | The clock, the calendar, the coins and goods of the town ward, and the twelve |
| `Region` | All other residents, their families, councils, food stores, houses, news |
| `Lives` | Which moment of whose day happens next |
| `Routine` | The planned day of everybody in one settlement |
| `Journey` | What the player has, knows and has done |

---

## 6. The simulation

### 6.1 People

There are **two levels of detail**, and it helps to know this before reading any code.

| | The twelve | Everybody else |
|---|---|---|
| **Class** | `Person` | `Citizen` |
| **How many** | 12, plus 12 dependents (`Child`) | 15,976 |
| **Live in** | `World` | `Region` |
| **Decide** | Again and again, whenever they are free | Once at dawn for the day, plus a household plan |
| **Know** | Facts they have seen or been told, which may be old or wrong | People they have met, news they have heard, their own needs |
| **Code** | `Mind.cs`, `Social.cs`, `Space.cs` | `Decisions.cs`, `Routine.cs`, `Lives.cs` |

The twelve are Runa Pell (smith), Tenn Pell (smith), Isabel Carter (dispatch and trade), Cadel Tanner (haulage), Bryn White (cook), Afon Barrow (herding), Frida Fell (mining), Antony Key (trade), Denna Turner (guard), Jarl Grit (host at the inn), Emmet White (letters) and Martin March (weaving).

All 16,000 come from `StreamingAssets/Town/Residents.csv`: ID, location, household, age, name, tradition, role and parents. The 24 above replace their own rows, so nobody is counted twice. The IDs tell you where somebody is from. `V11-0089-1` is the first person of household 89 in village 11.

Every `Citizen` has a temper, loyalty, intelligence, experience and mastery, mostly on a scale up to 100, a political side, a job, health, hunger, food, coins, savings, debts, a partner, kin, a friend, a rival, a list of people they have met and a diary of their last 12 events. The traits come from the same repeatable rolls, so a person is always the same person.

### 6.2 Time and the main loop

The world starts at **06:00 on 10 Reaping, year 418**. `Land.unity` then runs it forward to 11:00 before you take over. A year has 365 days: 12 months of 30 days (Thaw, Rill, Bloom, Leaf, Hay, Sun, Reaping, Sheaf, Press, Smoke, Frost, Dark) and 5 Hearth Days.

| Where you are | One real second is | One full day takes |
|---|---|---|
| In a settlement | 6 game seconds | 4 real hours |
| In open country | 1 game second | 24 real hours |
| With 10x or 60x | 10 or 60 times that | |

People walk 12.5 m in a game minute, which looks like a natural 1.25 m per second at normal speed in town.

**One frame, from the clock to the picture:**

```mermaid
flowchart TD
    A["DayCycle.Update"] --> B["LandSession.AdvanceSeconds"]
    B --> C["AdvanceMicros: step to the next whole minute or event"]
    C --> D["World.Advance: AdvanceHomes"]
    D --> E{"Is it 06:00?"}
    E -->|yes| F["Region.Step: finish yesterday,<br/>run the day's bookkeeping,<br/>start planning today"]
    E -->|no| G["Needs, promises, care, school,<br/>choices of the twelve"]
    F --> G
    G --> H["Lives.Until: every moment<br/>of this minute happens"]
    H --> I["Carts arrive, the 10:00 market"]
    I --> K["YouTick: what is due<br/>in the player's story"]
    K --> M["LivingTown.Update reads the<br/>result and draws it"]
```

What runs how often:

| When | What | Where |
|---|---|---|
| Every game minute | Finish actions, new choices for idle people of the twelve, everybody's moments | `World.AdvanceHomes`, `Lives.Until` |
| Every 5 minutes | The twelve notice what is around them | `World.Notice` |
| Every 15 minutes | Hunger and rest of the twelve, deadlines, an audit of all goods and coins | `Needs`, `Deadlines`, `Audit` |
| Every hour | Care of the children | `CareHour` |
| 06:00 | The new day for the whole estate | `Region.Step` |
| 10:00 | The freight market | `LandSession.Exchange` |
| Every 30 days | Jobs and trades are looked over, each council votes | `LabourMarket`, `TradesMonth`, `CouncilDay` |
| Birthday | Ageing, and possibly graduation, retirement or death | `Region.Pass` |

`Region.Step()` is the heart of the day. It is one line: `Everyday?.Finish(); Routine.Still(Pass); Everyday?.Dawn();`. Yesterday is lived to its end, `Pass` does the bookkeeping while nobody is planning, and then the new day is planned.

`Pass` runs, in this order: floods and plans (`PlanDay`), illness, trials and council votes (`DistrictDay`), inventions (`WorkshopDay`), building (`HousingDay`), birthdays, weddings and births, journeys out (`SetOff`), then food, hunger, jobs and everybody's next errand (`Economy`).

### 6.3 A day in a life

At dawn every resident gets a **plan for the day**: a list of `Stop`s, each with a place, a start, an end, a posture (`Act`) and a purpose (`Aim`). `Routine.Make` builds it from who they are today:

- **Cannot work as usual:** in jail, ill (goes to the clinic), or hungry (looks for food or alms).
- **Children:** under 4 stay home, younger ones play, 10 to 17 go to school or learn a trade.
- **Adults:** chores, an errand, work, a midday meal, work again, some leisure, supper, home. The time and the place depend on the trade.
- **Guards:** some take the night watch. In Aldermere some climb the towers and walk the wall.
- **Retired people:** a slower day with friends, a bench or the temple.

Here is a real example, the day of one guard as printed by the `wall` test:

```text
06:00 at home                          16:45 reporting to the watch
06:48 keeping watch on the wall        18:19 praying at the temple
08:27 keeping watch on the wall        19:14 having supper
10:18 keeping watch on the wall        20:20 spending the evening at the inn
12:42 reporting to the watch           21:51 talking at a neighbour's door
13:52 keeping watch on the wall        22:46 spending the evening at the inn
16:03 on patrol                        00:29 at home
```

`Lives` then turns all those plans into a sorted **timeline of moments** for each settlement: somebody leaves, arrives, has breakfast, or has time for a word. As the clock moves, each moment *happens*, and only then does it count:

- A farmer's food comes in when the hours in the field have been worked.
- A shopper buys at the counter when the errand is done.
- A robbery needs a thief and a victim at the same open place at the same time. Whoever is standing there is the witness.
- Two people can only become friends if they have really met.

**This happens in all 200 settlements, near you or not.** Distance only changes what is drawn.

### 6.4 How people decide

**The twelve** (`World.Weigh` in `Mind.cs`). Whenever one of them is free, the code collects every option they know of: eat, sleep, keep a promise, earn a living, buy food, see a friend, care for a child, act on news, respond to a wrong, work towards a dream. Each option gets a score:

```text
score = urgency × chance of success / 100 − cost
cost  = (minutes on the road + minutes of work) / 5 + coins × what a coin is worth to them
what a coin is worth = 2 + 90 / (their coins + 6)
```

So a coin matters much more to somebody poor. Heavy work costs more when tired or hungry, and going out at night costs extra. The best option wins. The `Decision` keeps up to four rejected options, which is how the panel on screen can show *"Because… Instead of…"*.

They act on what they **believe**. A `Fact` can be out of date, second-hand or wrong. A `Crime` holds the truth and no person can read it. If a door turns out to be locked, they learn that and avoid it for a while.

**Everybody else** (`Consider` and `Route` in `Decisions.cs`). Each household member with a problem makes a small plan. The code describes the situation with five yes/no facts (money in hand, food in hand, safe, debts settled, skilled) and searches the 32 possible combinations for the cheapest chain of steps. Steps include carrying goods, taking out savings, buying food, asking a friend, asking for relief, looking for food in the forest, repaying a loan and learning from a mentor.

They take one step a day. A failed step is avoided for a week, and another way is found. From the `plans` test:

```text
day 1  Survive, via: ask friend, feed household        → failed: ask friend
day 2  Survive, via: petition for relief, feed household → completed petition for relief
day 3                                                   → completed feed household
day 4  Reduce debt, via: carry goods, repay loan        → completed carry goods
day 5                                                   → completed repay loan
```

Intelligence changes how well people judge numbers. In the same test, 141 estimates of 100 flooded plots were off by 28.2 on average at intelligence 20 and by 3.5 at intelligence 90.

### 6.5 Needs and health

- **The twelve** have fullness (0 to 200), rest (0 to 800) and company (0 to 100), which fall with time.
- **Citizens** have food at home, a hunger count and health from 0 to 100. From the fourth hungry day they lose health every day.
- **Illness and injury:** fever, wounds and work accidents. A healer on duty at the clinic helps more than rest alone. Worn-out clothes make more people ill in the cold.
- **Grief** lasts 90 days for close family. Talking about it with somebody kind makes it a day shorter.

### 6.6 Work, food and money

**Trades.** At the start there are 1,586 farmers, 916 herders, 725 weavers, 698 millers, 525 porters, 294 guards, 264 smiths and many more, as well as 4,884 pupils and 3,079 small children.

**Food** is real and finite (`Markets.cs`). Every settlement has a `Granary`. Crops grow over three periods of 90 days and are brought in at the end of each. Then comes a winter of 95 days. Herders bring in food all year, less in winter. Each place opens with about 55 days of food, and there is an estate reserve of 12 days. Prices rise when a place has less than a fortnight in store and rise more below three days.

**Crafts** (`Crafts.cs`). Wool becomes yarn, then cloth, then dyed cloth, then clothes. Iron becomes tools. Tools wear out after 38 to 77 days of work and are mended by a smith up to three times. Clothes last about 300 days. Every shirt on a washing line was washed by somebody in that house.

**Money** cannot appear or vanish. Coins move between people, councils, the school fund, the builders' fund and the foreign trade account. `World.Audit` stops the game with an error if the town's goods or coins do not add up, and the tests check the whole estate's total.

**Inventions** (`Invention.cs`, `Legacy.cs`). A master smith can attempt a blade, a warden a spell, a guard a fighting technique. They need high mastery, and blades and spells also need rare materials. Attempts can fail. A success gets a name ("Starwake of …"), an effect, and can be taught, lost and found again.

### 6.7 Homes and building

- Every family has an address in a real building (`Housing.cs`). Large houses are split into flats, one household to a floor where there is room.
- Houses wear out. Families save up, hire a crew of woodworkers, and the crew needs timber and stone from a builders' yard.
- Jobs are **new, clear, repair or extend**. A site goes through stages from a bare plot to a finished house, and you can walk past and see the stage it is at.
- The money for a job is held separately until the work is done.
- `Flats.cs` lays out the rooms, beds, stairs and tables of each flat as numbers. The picture, the people and the tests all read the same numbers, so nobody stands where a table is.

### 6.8 Families and growing up

- **Love and marriage:** people meet, become friends, are promised for 21 days and marry. Influential people from the two political sides can also marry as an alliance.
- **Children:** pregnancy takes 270 days. How often families have children depends on food, room and land.
- **Childhood:** young children play and are cared for. If a parent is away or dead, an older sibling, relative or neighbour can step in (`Care.cs`, `SafetyNet.cs`).
- **School:** there are ordinary lessons, and two colleges, one for magic (Mere) and one for the sword. A place costs 120 copper, or 180 for nobles, and a teacher can recommend that the fee is waived.
- **Work:** at 18 they take up a trade. At 70 they retire.
- **Death:** from 65 the chance grows with each birthday. Nobody lives past 105. People also die of hunger, fever, wounds, accidents, monsters and murder.

Nobody is spawned to replace the dead. The next generation has to be born.

### 6.9 Politics, crime and danger

- **Councils** (`Politics.cs`): every place has two sides, Watch and Commons. Each month they vote on spending for patrols or for healers.
- **Feuds:** rivalries can grow or be made up, mostly through talking.
- **Robbery** (`Roads.cs`): habitual thieves, hungry people and people in debt may rob. A victim with food to spare often simply gives some instead. To be caught there must be a witness *and* a free guard. Then the money goes back, with a small fine and three days in jail.
- **Murder** (`Consequences.cs`) is rare. With a witness it means a year in jail.
- **Expeditions:** some adults go out into the wild for a few days and may come back hurt, or not at all.

### 6.10 How society recovers

One rule stands above the rest here: **nobody and no food is ever added in secret** (`Trades.cs`).

When a place loses too many people of one trade, its council puts out a call. Learning a trade takes 80 to 150 days with a teacher in the same place, longer without one, and new hands are worse at first. Pupils step into empty places. Families move to where they are needed. Towns invite workers. When somebody great dies, up to three successors try to fill the gap, and sometimes a child who admired them grows into it years later.

Results recorded in `NEXT_LIVING_SOCIETY.md` from long tests (these runs were not repeated for this README):

| Disaster | What happened |
|---|---|
| Most farmers die | 14,236 people after one year, 16,459 after fifteen |
| A plague kills 40 in 100 | Down to 9,754, back to 15,862 after 27 years |
| Nine in ten die in one village | From 44 people to 210 by the twelfth year |
| Recovery switched off | The estate kept shrinking |

### 6.11 Movement and finding the way

1. **Streets.** `TownPlan` reads the street corners, links and buildings of a settlement and works out the shortest way between all corners once.
2. **Walking map.** `WalkMap` holds what is solid, in squares of 25 cm. It was stamped from the real models in the editor, one file for each settlement.
3. **Route.** `Footpaths` joins the two: along the streets, across open ground where that is shorter, around stalls and walls, to the exact doorstep.
4. **Position.** `Routine.See` answers "where is this person at 14:23?" directly from the plan. Nobody has to be moved step by step, so skipping an hour costs nothing extra.
5. **Passing each other.** Near you, `Footpaths.Choose` looks about 3.4 seconds ahead at everybody coming, picks one gap and keeps it. `LivingTown.Separate` then makes sure no two bodies overlap. People who do bump into each other apologise or grumble, depending on their temper.

Unity's NavMesh is not used.

### 6.12 How 16,000 people run at once

| Problem | Answer |
|---|---|
| Thinking for 16,000 people every frame | Citizens are planned once a day. During the day the game only walks along a sorted list of moments |
| Planning takes time | It runs in the background on half of the processor's cores. The place you are in is planned first |
| Several cores could give different results | People are worked out in groups of 48 at the same time, but places and seats are given out one by one in a fixed order. The result does not depend on the computer |
| Drawing thousands of people | At most **80** people within about 70 m get a full jointed body. Everybody else is drawn by `Crowd` as frozen poses in large batches, simpler again beyond 60 m |
| Changing between the two | Both stand in exactly the same spot, and people only appear or vanish through a door or where you are not looking |
| Loading a map this big | Land loads within 3 km, settlements within 1.5 km, and simple far versions of everything else are always there |
| Numbers get inaccurate far from the centre | When you are more than 3 km from the centre, the whole world slides back under you (`LandWorld.Slide`) |

**What it costs.** Planning a new day takes 15 to 25 seconds in the background according to `NEXT_LIVING_SOCIETY.md`. At normal speed you do not notice. At 10x and 60x the clock waits at dawn with a message until the plans are ready.

For long tests there is a shortcut. Without street plans, `WholeDay` runs each citizen's day in one step. One year for 16,000 people took **6.0 seconds** on the cloud machine used to check this README. The `lives` test compares both ways: after three days food and money stayed close, while chance meetings differed.

### 6.13 Saving and loading

`Save.cs` finds **every field of every rule class by itself** and writes it down, so a new rule cannot be forgotten. Fields marked `[Rebuilt]` are left out because they can be worked out again.

- A save starts with a description of its own structure. A save that only lacks newer fields still loads and those fields start empty. Any other difference is refused instead of guessed.
- It writes to a new file first and then replaces the old one, so a crash does not destroy your save.
- After loading, `Audit` checks that nothing is missing.
- Your own save is `land-v7.save`. A second file, `land-v7-checkpoint.save`, is written by the game before danger and is where you return after a fall. Both are in Unity's persistent data folder.
- The Neighbourhood scene uses `estate-v7.save`.

---

## 7. The dialogue system

**Nothing here is written by an AI service.** People talk because the rules decided that these two are talking now about this subject, and hand-written lines are picked to fit the facts.

The design notes in `reports/` mention a possible free-text option sent to an AI. **That was not built.**

### 7.1 The four steps

```mermaid
flowchart LR
    A["1. Who<br/>Lives.Chat"] --> B["2. About what<br/>Region.Converse"]
    B --> C["3. What comes of it<br/>Region.Settle"]
    C --> D["4. In which words<br/>Speech.Of"]
    D --> E["On screen<br/>Conversations.cs"]
```

**Step 1: who talks** (`Lives.Chat`). When somebody has a free moment, the code looks for somebody within 7 m who has one too. Friends and family count as nearer, and so do rivals. Both must stay for at least three more minutes. Nobody chats in a lesson or after midnight.

**Step 2: about what** (`Region.Converse` in `Talks.cs`). The code makes a list of everything that is **true** for these two and gives each subject a weight. One is drawn by weighted chance.

| Subject | Weight | Added when |
|---|---|---|
| Haggle | 170 | One is selling to the other |
| Quarrel | 150 | One is the other's rival |
| Grief | 70 or 40 | Somebody close died recently (70 to a friend or relative) |
| Hungry | 60 | One has no food |
| Parent, Children, Kid | 60 | A parent with a child, two children, or an adult with somebody else's child |
| Flood | 60 | The place is flooded |
| Fever, Wound | 45 | Ill or hurt |
| Wedding | 38 | Promised to somebody |
| Partner, Moved, Building, Elder | 34 | A couple, a new arrival, builders at home, an old person with a young one |
| Hero | 26 | People here have heard about something the player did |
| About | 26 | Gossip about somebody both may know |
| News | 22 | Something happened on the estate |
| Price | 5, or 30 | 30 when food is expensive across the estate |
| Day, Work, Season | 16, 15, 5 | Small talk between people of different homes |

This is most of the list, not all of it. `Topic` in `Talks.cs` has 41 subjects. A subject that these two have just discussed counts for a sixth, and one that either of them has just discussed for half.

**Step 3: what comes of it** (`Region.Settle`). Talking changes the world:

- **Hungry:** the other may hand over a meal.
- **Grief:** with a kind answer, mourning becomes one day shorter.
- **Quarrel:** the grudge falls by 5 or grows by 2. At zero they make peace.
- **Friends:** trust grows.
- **Craft:** a much better craftsman may teach something.
- **Anything else:** two easy-going people who keep meeting may become friends.

It also returns whether the talk went well, and that decides which lines are used.

**Step 4: the words** (`Speech.Of`). Only now are words needed, and only if somebody is there to hear them. `Speech` reads the facts of both lives and builds a greeting, the exchange and sometimes a goodbye.

- **Temper** changes the tone. Somebody with a temper above 68 says "You there." instead of "Good morning."
- **Closeness** changes the greeting, and family at home skips it.
- **Facts** go into the lines: names, prices, days until a wound heals, what the person really did today.
- **Every line has a tone** (`Tone`: ask, laugh, sad, angry, point, shrug, agree and so on). The body shows it with hands and head.
- **No repeats near you.** The game remembers lines you have just read and picks another (`Freshest` in `Tales.cs`).
- **Timing** comes from length: 1.15 seconds plus 0.05 for each letter.

Where the lines live:

| File | What is in it |
|---|---|
| `Speech.cs` | The main subjects, greetings, goodbyes, prices, news |
| `Smalltalk.cs` | Homes, tables, children, partners, work |
| `Tales.cs` | Stories about what somebody did today |
| `TradeTalk.cs` | Complaints and joys of each trade |
| `TwelveTalk.cs` | The twelve, and adults with their children |
| `Journey.cs` (`LandSession.News`) | What people tell the player |

Whole scenes are written in a short form. `A` and `B` are the speakers, the sign after it is the tone, and `/` starts the next line. `{a}`, `{b}`, `{p}` and `{place}` are filled in with names, the price and the settlement:

```text
"A.There's enough for seconds tonight./B!Say that again. Slowly./A!Seconds. Tonight. For you./B=I knew there was a reason I came home."
```

That is a real one from `Smalltalk.cs`, for a family at supper: plain, laugh, laugh, thank.

### 7.2 A real example, traced

These two talks happened in the simulation with seed 1459 after 200 days of history, on the same morning. They were recorded by adding a print statement to a copy of the code. They have the **same subject** and end **differently**, only because of who is listening.

**Talk 1: village of Barleycross, 06:53.** Jasper Granary, 42, a weaver, is in mourning. Edwin Barley, 42, is a miller.

1. **Who.** Both are at the same place with a free moment.
2. **About what.** The list for these two, with weights:

   | Grief | Day | Work | Season | Price | Danger | Council | News | Total |
   |---|---|---|---|---|---|---|---|---|
   | 40 | 16 | 15 | 5 | 5 | 16 | 5 | 22 | **124** |

   Grief counts 40 and not 70 because they are not close. The roll for these two at this minute gave **30**, which falls in the first 40. The subject is Grief, and Jasper leads.
3. **What comes of it.** Edwin's temper is 74. The rule in `Settle` only refuses comfort above 80 to somebody who is not close. So it goes well, and Jasper's mourning drops from 54 days left to 53.
4. **The words.** Jasper's temper is 19, so the greeting is polite. The talk went well, so the kind lines are used.

```text
Jasper: Hello, Edwin. Keeping well?                     (greets)
Jasper: I keep thinking I hear the door.                (sad)
Edwin:  I know. I'm so sorry, Jasper.                   (sad)
Jasper: Some days I manage. Today isn't one of them.    (plain)
Edwin:  It gets lighter. Not smaller, but lighter.      (agrees)
Jasper: Thank you. Truly.                               (thanks)
Jasper: Same time tomorrow?                             (greets)
```

**Talk 2: hamlet of Alder Green, 06:49.** Esther Lamb, 43, a herder, is in mourning. Beth Dell, 46, is a woodworker. Grief was 40 of a total of 140 and the roll was 30, so the subject is Grief again. But **Beth's temper is 88**. Above 80 and not close, so it goes badly, and Esther's mourning stays as long as it was.

```text
Esther: You there. Beth, isn't it?         (greets, curt: Esther's own temper is 88 too)
Esther: The house is so quiet now.         (sad)
Beth:   Well. Life doesn't wait.           (shrugs)
Esther: I'd rather you'd said nothing.     (angry)
```

### 7.3 How much talking there is

From the `talks 1 1 200` test, which lives one day after 200 days of history and reads every seventh talk:

- 35,519 talks read, 8,695 different lines, none broken.
- Most people talking at the same moment: 2,538, in the early evening.
- The longest line has 98 letters and the longest talk takes 26.8 seconds.

### 7.4 On screen

`Conversations.cs` shows what the rules already decided:

- The two step together, turn, gesture and nod.
- You can read speech bubbles within **13 m**, not through walls, with at most six at a time.
- Lines only count as "heard" at 3x speed or slower.
- People who know each other greet in passing. Others nearby look up when somebody speaks. Children stare at your red cloak.

### 7.5 The twelve, and talking to you

**The twelve** talk about what they are really doing: ordering, paying, confronting a thief, apologising, passing on news (`Speech.Between`). What they say comes from their facts and promises.

**When you press `E`:**

- Ordinary people answer with `Speech.ToTraveller`, from their own day, needs and news. Ask again and they say something else.
- **"What is the news?"** may lead to a creature, a ruin, or a story about yourself.
- **Your deeds travel as gossip.** About 45 in 100 times, where a wrong version of the story exists, you hear that one. A clerk will put a false story right for 2 copper.
- More choices depend on their trade: learn a skill, buy, sell, hand over a packet, return a find.
- Story people, such as Lord Ansel, Ysabet and Oren Vey, stand at `StorySpot`s and have their own written scenes in `AdventurePlaces.cs`.

---

## 8. The player's systems

The rules are in `Journey.cs`, `Rescue.cs`, `Board.cs` and `Lore.cs`. `Adventure.cs` and `AdventurePlaces.cs` turn keys and mouse into calls to them.

**You start with** 100 health, 60 mana, 6 focus, 80 stamina, 24 copper, a travel staff, half a brass token, a folded letter and two dressings. You get hungry and can eat, and you have to rest.

### The rescue under the bridge

- **17 clues** in `LandSession.Clues`. Before the water comes they lead to four things: that the surveyor went down there, which loft to look in, when it floods, and how the brake is set. Each of those can be learned in more than one way. Three more clues only open if you were too late.
- **The hoist** needs 30 minutes of work alone, or 22 with a helper.
- **The watch** can send two guards if you can tell them the place and the count. They need 67 minutes and must be free that day.
- **06:00 on 18 Reaping:** the water comes. At equal times the water wins.
- **After that** the game goes on. You can find out what happened, and the river dispute runs until the Bridge Fair on 18 Hay, when the town votes to repair, seal or charter the works, or agrees on nothing. Evidence you filed changes the vote.

### Fighting and magic

- **Light and heavy strikes, and a dodge,** all use stamina.
- **Creatures warn you first.** A red shape on the ground shows exactly where the blow will land. Most can be calmed by holding `Z` instead of killed.
- **Nine workings:** Lantern mote, Hearthspark, Sounding, Gale stroke, Reedbind, Turning guard, Iron echo, Timber brace and Stillwater. They need the right tool, and the stronger ones a charged ringstone.
- **18 practical skills,** such as Hushfelt (creatures notice you later). You learn them from people with a trade or from books.
- **Learning by doing:** a new situation gives 3 points, repetition sometimes gives 1, and there is a limit of 6 a day for each skill.
- **Falling:** in a settlement somebody may run to help you. Otherwise, or if nobody comes within 90 seconds, you go back to the last safe moment.

### Creatures

210 kinds come from `creatures.csv`, in grades F, E, D, C, B, A and S. Each has a warning sign, a way around a fight, a health value and a damage value by grade. `CreatureMaker.cs` builds simple bodies in nine shapes. To use your own model, put a prefab named after the ID (for example `M001`) in a `Resources/Creatures` folder.

### Ruins

216 ruins come from `ruins.csv`: 126 delves with 3 rooms, 72 vaults with 5 and 18 complexes with 8. `RuinPlan` decides the rooms, always the same for the same ruin, and `RuinRooms` builds them when you enter. Traps come from the risk in the table: water, fire, snares, beams or falling rocks. Each ruin holds one find. Across all of them there are 37 books, 18 artifacts and 9 legendary weapons. You can take a find, or copy it and leave it there. **D001** is special: the Old Ford underworks, with the Drowned Sexton.

### The guild

- Sign the book, then take notices from the board: remove a creature, carry a packet or survey a ruin.
- **The pay is real.** Each notice is paid in advance by named residents who have the coins. If nobody has the money, there is no notice.
- Other people take jobs too, and can fail.
- Grades go from F to S. The next one needs 0, 6, 18, 40, 80, 150 and 260 service and a test in the yard.

### Getting around

`C` calls a carriage to the city, a town or a village. Any ride takes **10 real seconds**, and every metre of road and every hour still passes. The carriage drives 6 km/h for 9 hours, then rests for 10. You can get off on the way.

---

## 9. The world on screen

- **Land** (`LandWorld.cs`): 750 pieces of 4 km. Detailed pieces load within 3 km and are dropped beyond 5.2 km. The rest is a rough mesh with four levels of detail.
- **Places** (`Settlement.cs`, `FarPlaces.cs`): each settlement is a small scene of its own. Until it loads, a simple shape stands there, so you never see an empty spot.
- **Houses** (`HouseMaker.cs`, `Fronts.cs`, `Doorsteps.cs`): a house is made from its kind, district, height and number, so neighbours differ. Rooms are built when you come within 26 m, and the people inside are really the ones who live there.
- **Bodies** (`PersonRig.cs`): simple figures with working elbows, knees, waist and neck. There are 32 looks. Trade and age decide the clothes.
- **Street life** (`StreetLife.cs`): chimney smoke at cooking hours in homes where somebody lives, and dogs, cats, pigeons and hens. The animals are scenery and the rules do not know them.
- **Day and night** (`DayCycle.cs`): sun, moon, sky, haze and lamps follow the game clock.
- **Gates** (`Gatekeeping.cs`): a guard checks your papers and takes 1 copper a day when you enter Aldermere.
- **Panels:** `TownHud` shows the clock, names, bubbles and a person's reasons. `JourneyHud` shows your bars, compass, conversations and the journal (Now, People, Changes, Tales, Skills, Pack).

**Everything is a placeholder you can swap.** Buildings are prefabs in `Town/Models`, and the models used for homes, carts and people during play are listed in the asset `Land/Resources/EstateArt`.

---

## 10. Roads, freight and disasters

Aldermere cannot feed itself. Roads form a tree with the city at the centre, so there is exactly one way between two places (`EstateMap.cs`).

- **Every day at 10:00** (`Convoys.cs`, `Exchange.cs`), places short of food ask for it, traders offer a price, and a driver sets off with up to 220 rations.
- **Drivers are real residents.** While they are on the road they are not at home.
- **Risk** (`RoadRisk.cs`): convoys can be raided and roads can close. Places can set up watches, and drivers may refuse a dangerous trip or refuse to leave a family that needs them.
- **Relief** (`Relief.cs`, `CommunityResponse.cs`): the reserve and neighbours send food to places in trouble.
- **Floods** (`Planning.cs`): once a year each place has a 6 in 100 chance of losing 30 in 100 of its fields. A leader estimates the damage, hires workers and drains the land. How well that goes depends on how good the estimate was.
- **You can take part:** `H` carries 12 rations from Millbrook to Aldermere. `F8` opens a separate flood in Millbrook where you can watch the response.

---

## 11. Data files

All in `game/simulated/Assets/StreamingAssets/`. They are plain CSV tables and you can open them in any spreadsheet.

**`Town/`**

| File | Rows | What it holds |
|---|---|---|
| `Residents.csv` | 16,000 | Everybody on the estate |
| `people.csv` | 12 | The twelve: coins, skills, character, belongings |
| `bonds.csv`, `ambitions.csv`, `priorities.csv`, `keys.csv` | 17, 12, 12, 10 | Their relationships, dreams, what they care about, and who has which key |
| `goods.csv`, `recipes.csv`, `things.csv`, `kinds.csv` | 11, 17, 61, 11 | What exists in the town ward and how it is made |
| `places.csv`, `paths.csv`, `outside.csv`, `calendar.csv` | 42, 47, 10, 4 | Places in the ward, paths, outside trade, regular events |
| `streets.csv`, `links.csv`, `buildings.csv` | 181, 235, 894 | The city plan |
| `stations.csv` | 546 | Where people stand, sit, work and pray inside buildings |
| `walls.csv` | 852 | Every piece of the city wall |

**`Estate/`**

| File | Rows | What it holds |
|---|---|---|
| `areas.csv` | 199 | The settlements outside Aldermere |
| `buildings.csv`, `streets.csv`, `links.csv`, `waters.csv` | 6,741, 5,500, 5,609, 148 | Their plans |
| `city.csv` | 66 | Extra plots and yards around the city |
| `creatures.csv`, `dens.csv` | 210, 508 | Kinds of creature, and where they live |
| `ruins.csv`, `entrances.csv` | 216, 216 | Ruins, and where their doors are |
| `walk/` | 200 files | What is solid in each settlement |

`streets.csv`, `links.csv`, `buildings.csv`, `stations.csv`, `walls.csv`, `dens.csv`, `entrances.csv` and the walking maps are **written by the editor tools**. Change the plan or the model and run the tool, rather than editing them by hand.

---

## 12. Editor tools

In Unity's **Aldermere** menu. Code in `Assets/Aldermere/Land/Editor/`.

| Menu | What it does |
|---|---|
| Play living town | Opens the game scene and presses Play |
| Land map | A map window. Click a square to open that 4 km piece for sculpting |
| Add all land to the build list | Needed once before a standalone build |
| Town > Rebuild Aldermere from its plan… | Draws the city again. **Replaces changes made by hand** |
| Town > Set the town on the ground again | After sculpting under the city |
| Town > Rebuild the people | Makes the 32 looks again |
| Town > Rebuild smoke, washing and animals / Put the story places in | Small things in the streets / the story objects |
| Settlements > Rebuild open settlements from their plan… | The same for other places. **Replaces changes made by hand** |
| Settlements > Set open settlements on the ground again | After sculpting under them |
| Settlements > Teach people the way around everything | Makes the walking maps again. Run it when you have moved buildings |
| Settlements > Refresh how every place looks from far away | Makes the far shapes again |
| Settlements > Choose again where creatures live | Writes `dens.csv` |
| Live estate | The window of the first trial |

**How a building is made.** The city's buildings are C# that draws with `Kit` (`TownKit.cs`), using 64 flat colours and no textures. Each file in `Editor/City/` also says where people stand, sit and work inside. `BuildTown` bakes that into prefabs and writes `stations.csv`, so a cook really stands at the stove that was drawn.

**The art workshop** in `codex-work/` is where those building files are drawn and reviewed outside Unity: `WORKSHOP.md` has the rules, `out/ART_DIRECTION.md` the style, `refs/` the photos and `jobs/` one folder for each set of buildings. Some jobs hold newer versions than the game uses. For example, `castle2`, `noble2` and `guilds2` contain files that are not in the game on this branch.

`tools/TownArt/` is an earlier way of making models, with Blender. Its output is in `Land/Resources/TownArt`, and the colours and the basic villager shapes are still taken from there.

---

## 13. Trials: how it was tested

Because the rules are plain C#, the tests compile the **same files** the game uses. They need the .NET 8 SDK and no Unity.

```bash
cd trials/Households
dotnet run -c Release -- journey
```

These were run on a copy of this branch while this file was written:

| Command | What it checks | Result |
|---|---|---|
| `bench 1459` | One year for 16,000 people | Passed, 6.0 s. 15,918 alive, 151 births, 233 deaths, 417 weddings, 176 robberies |
| `journey` | The player's story, guild, creatures, ruins, saving | 48 checks passed |
| `talks 1 1 200` | Talks are complete, varied and never broken | Passed |
| `saving 1459 25 12` | Save on day 25, then 12 more days are identical | Passed |
| `samelives 0` | Save, load, and everybody lives the exact same day | Passed |
| `lives` | Living hour by hour against a day in one step | Food and money stay close |
| `wall` | Guards climb every tower and walk the wall | Passed |
| `plans` | Household plans, floods, inventions | Finished without errors |
| `fair` | The vote at the Bridge Fair | 2 checks passed |
| `network` | Freight, the flood trial, 60 hours on the road | Finished without errors |
| `purpose` | Crafts, tools, washing, tolls | Passed |
| `feet` | People passing each other, and a busy street | Nearest pair 0.67 m apart |
| `walls` | 4.6 million looks for people inside walls in the city | 29 found |
| `doors C01` | Every doorstep in Aldermere | 4 blocked of 960 |
| `estate` | The estate under a food shortage | Passed |
| `check` | The older household checks | **Fails** at "no invented rescuer". `SETTLEMENTS.md` says why: the check expects a baby to go hungry, but neighbours now feed it |
| `houses` | Housing with made-up plots | **Fails** at "crew at work". Whether the rule or the check is wrong is not known yet |

Other commands are listed at the top of `Program.cs`. Useful ones are `shock farmers 77 15` (a disaster, then 15 years), `decade 1459 10` and `people`.

**The other three trials**

| Folder | What it is | Result |
|---|---|---|
| `trials/Neighbourhood` | The twelve: `dotnet run -c Release -- check` | 36 of 36 pass |
| `trials/TwelveMinds` | Older code of its own, **not used by the game**: `-- check .` | All passed |
| `trials/OldFord` | The oldest experiment, **not used by the game**: `-- --check` | All passed |

Movement, light and frame rate can only be judged in Unity. **The Unity editor was not run for this README**, so what happens on screen is described from the code and the project's own notes.

---

## 14. How it was achieved, step by step

The order is visible in the history of the branch, 30 December 2026 to 1 January 2027.

1. **Design first.** `research_notes/` fixed the world, the prices, the families and the map before the game was built.
2. **Twelve people, no graphics.** `trials/OldFord`, then `trials/TwelveMinds`: can a dozen people share one way of deciding and run a small economy without cheating?
3. **Into Unity, rules kept apart.** The Neighbourhood scene shows the twelve. The rules move to `Town/Rules`.
4. **Households.** Food at home, care of children, loss, school and neighbours.
5. **Births, deaths and generations,** then food stores, theft and witnesses.
6. **16,000 people.** First as one step a day, measured and audited, then with politics, trades, floods and inventions, tested over ten years with three different seeds (`reports/`).
7. **The land at true scale.** 120 × 100 km, roads, carriages, freight between settlements.
8. **The city.** Streets, routes, people who keep out of each other's way, furnished homes.
9. **Everybody lives every hour.** The daily step became a real day for all 16,000, everywhere, with a society that can recover.
10. **The walled city, conversations, crafts, the player's story,** and the current state.

**Five ideas made it possible:**

- Rules without Unity, so that years can be tested in seconds.
- Chance that can be repeated, so that every bug can be found again.
- Plan once, then look up the position, instead of moving 16,000 people in every frame.
- Nothing is created or destroyed in secret. Coins, food and people are counted.
- Distance changes the drawing and never the lives.

The project's own files record who did what. See `TOWN.md`.

---

## 15. On the way, not in this branch

> **None of this is in the code described above.** A newer build was pushed on 1 January 2027, while this README was being written, to the branch `claude/project-thread-fpxjfk`. It starts from the same commit and has not been merged into `game-now`. This list comes from its commit titles. That code was not checked for this README, and it still needs its first run in Unity.

- New fire, with flames, logs, sparks and smoke, and wooden floors of real boards
- Firewood that is fetched, chopped, stacked and burned, and doorsteps that get dirty and are swept
- Back alleys
- More detail in the taverns
- The new castle, noble houses and guild halls
- Market stalls, the statue, the old gate, and real animals, carts and a travelling carriage
- Twenty village buildings with real rooms, and 35 things for the countryside
- Crime with witnesses, questions and arrests, and a prison in the castle
- One menu entry that rebuilds the whole land
- A fix for how people lie in bed

When that branch becomes the current game, sections 4, 6.9, 9, 12, 13 and 16 need an update.

---

## 16. Planned, and known limits

**In the design, not in the game** (from `PLAN_GAPS.md`):

- The two great disasters, the Walking Weir and the Choir Below
- Bandits you can meet, bribe or surrender to. Residents are robbed, but you cannot meet a robber
- Studying at the academy as the player
- Companions and a choice of background
- Sound and music
- Controller support and difficulty settings
- Water in the rivers, trees and ground textures
- Levels with a master, riding, flying, fishing and boats
- Minute-by-minute thinking for everybody. Only the twelve have it
- The new building style outside Aldermere

**Limits and rough edges found while reading the code:**

- **Build list:** it only holds `SampleScene`. See [Open and run it](#2-open-and-run-it).
- **Grade S** asks for a deed that mentions the weir or the choir. Those two creatures are asleep until the Bridge Fair, more than 300 days in, and wake only after some results of the vote. So S cannot be reached before that.
- **Two tests fail:** `check` and `houses`. See [Trials](#13-trials-how-it-was-tested).
- **Some older notes are out of date.** They name earlier save files, different keys or a different number of full bodies (about 120, where the code and the scene say 80). `TOWN.md` says that older saves do not load, but `Save.cs` now loads saves that only lack newer fields. Trust the code.
- **Small slips in talks:**
  - A seven-year-old can tell a grieving adult of the same household to "come and eat with us tonight".
  - The guard who solves a robbery can also be its witness. People then say things like "Denna Bell recovered the money on Denna Bell's evidence", and in one test day that line was among the most repeated.
- **Placeholders:** people, creatures and many props are simple shapes.

---

## 17. Where a new developer should start

**In the first hour**

1. Run the game and press `N` twice to read names. Click somebody and read *why* they are doing what they do.
2. Press **Watch Runa make an order** in the test panel.
3. Run `dotnet run -c Release -- talks 1 1 200` in `trials/Households` and read what people say.

**Read in this order**

1. `LandSession.cs`: 59 lines, and the whole main loop.
2. `Region.cs`: `Step` and `Pass`.
3. `Lives.cs`: `Until` and `Happen`.
4. `Talks.cs`: short, and it shows how facts become behaviour.
5. `Mind.cs`: `Weigh` and `Add`.
6. `LivingTown.cs`: `Update`.

**Common changes**

| I want to… | Go to |
|---|---|
| Add lines for a subject | The matching `case` in `Speech.cs`, `Smalltalk.cs` or `Tales.cs` |
| Add a new subject | `Topic` and `Converse` in `Talks.cs`, then a `case` in `Speech.Compose` |
| Change what people do in a day | `Routine.Make` |
| Add a reason to act for the twelve | A new method called from `World.Weigh` in `Mind.cs` |
| Change prices or recipes of the ward | `StreamingAssets/Town/goods.csv` and `recipes.csv` |
| Add a creature or a ruin | `creatures.csv` or `ruins.csv`, then the creature tool |
| Replace a building | Its prefab in `Town/Models` |
| Change the city plan | `Land/Editor/TownLayout.cs`, then the rebuild, story, walking map and far view tools |
| Add something to the player's story | `Rescue.cs`, `Journey.cs`, and a `StorySpot` in the scene |

**Rules to keep**

- No Unity types in `Town/Rules`.
- Never use `System.Random` or the real clock in the rules. Use `Roll` with a new number for a new reason.
- Move coins and goods, never create them.
- Mark fields that can be worked out again with `[Rebuilt]`.
- After changing the rules, run `bench`, `journey`, `saving` and `talks`.

---

## 18. Glossary

| Word | Meaning |
|---|---|
| **Estate** | The whole 120 × 100 km map |
| **Area** | One settlement. `C01` is Aldermere, `T` a town, `V` a village, `H` a hamlet, `F` a farm, `O` an outpost |
| **Old Ford** | The part of Aldermere by the bridge, where the twelve live |
| **The twelve** | The residents who think minute by minute |
| **Ward, or quarter** | The small area around the smithy that the twelve use |
| **Stop** | One part of somebody's day |
| **Moment** | A point in the day when something happens |
| **Station** | A place to stand, sit or work inside a building |
| **Working** | A piece of magic |
| **Seed** | The number that decides how a world starts. The default is 1459 |
| **Reaping, Hay, …** | Months of the Aldermere calendar |
