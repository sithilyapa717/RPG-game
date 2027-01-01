# Aldermere (Old Ford), the walkable town

Open `Assets/Scenes/Land.unity` and press Play, or use **Aldermere > Play living town**.

- **What it is:** a walled river city built from the photographs and town maps in `research_notes/City references`. Curved streets, joined rows of houses with kitchen gardens behind them, and districts you can tell apart by their roofs: the castle hill and the blue-roofed upper town in the west, the market and the temple in the middle, craftsmen in the south, warehouses along the bank, and the east bank across the bridge.
- **How it was made:** Codex did the art direction and drew the buildings as code (`Land/Editor/City`). The city plan, the insides of the homes, the simulation and the tests were done by Claude.
- **Plan:** `Land/Editor/TownLayout.cs` draws the plan. `StreamingAssets/Town/streets.csv`, `links.csv`, `buildings.csv` and `stations.csv` hold every corner, street, building and place to stand. The rules and the scene read the same files.
- **Models:** each building is a prefab in `Assets/Aldermere/Town/Models`. Change a prefab to change it wherever it stands.
- **Rebuild:** **Aldermere > Town > Rebuild Aldermere from its plan** replaces the city and its prefabs, including changes you made to them by hand.
- **After sculpting:** **Aldermere > Town > Set the town on the ground again** moves buildings and streets to the new height.
- **The great buildings are open.** Guild hall, temple, academy, town hall, clinic, baths, inns, smithies and the castle have real rooms with the people who are there at that hour. Lamps and hearths burn when you step under a roof.
- **Homes:** the front is drawn when you come near (`Land/Fronts.cs`) and every flat behind it opens, floor by floor, with a staircase. A front is made from the house's kind, district, height and its own number, so neighbours differ. Farther away a simple shape of the same size stands there.
- **Night:** street lamps and windows light up between 18:00 and 6:45.
- **People in the street** (`Footpaths.Choose`): everybody ahead is weighed together about three seconds before they meet, and one gap is chosen and kept. In `trials/Households`, `feet` tests pairs at every angle and a crowded street.
- **What they carry** is what they are delivering: sacks, baskets, timber, bread, cloth, ore, buckets and more (`Goods.cs`).
- **At the own door** smiths and menders work at a small bench and spinners at a wheel. Hens are kept behind the barns of farms and hamlets, never in the streets.
- **Checks:** in `trials/Households`, `feet`, `network`, `walls`, `indoors`, `leaps` and `doors C01` look at routes, walls, doors and rooms. Movement, light and speed need a look in Play.

## Work leaves something behind
- **Smiths and weavers** (`Town/Rules/Crafts.cs`): iron and fleeces come in with the carts. Wool becomes yarn, cloth, dyed cloth and clothes, iron becomes tools. What hangs in a shop or a tool shed was made by somebody and is sold to somebody.
- **Tools wear out** after 38 to 77 days of work. The owner takes a broken one to a smith and works slower until it is mended. After three repairs it is replaced.
- **Washing:** every household washes each 5 to 8 days. Somebody draws water, washes at a tub by the door, hangs it from the upper window or on a rack, and takes it in later. No washing hangs without that.
- **At the gates** guards check papers. Carters and merchants pay 1 copper, and so does the player on entering, once a day. On leaving they only wave you through.

## The city wall
- Every tower (`Land/Editor/City/CivicTowers.cs`) is hollow: a door on the town side, a round stair, a lookout, and openings onto the wall walk.
- `Town/Rules/Ramparts.cs` sends guards up. They climb, walk to the next tower and back, look out and come down, by day and by night. `Households wall` checks all of it.
- The wall itself is too thin for rooms. Rooms inside thick walls are an idea for the bigger cities.

## Speed and looks from afar
- About 80 people near you have full bodies, the others are drawn as simpler ones that stand in exactly the same place, simpler again beyond 60 m. Everybody keeps living either way.
- What is outside the view or hidden behind houses is not drawn. A house gets its rooms when you are within 26 m, and `WindowGlass.shader` turns its panes from lit to clear while you walk up, so the swap does not show.
- The colour number of window glass is also used for trousers. `Kit.Cloth` must be set while people are built, or their legs turn to glass.
- After rebuilding the city, run the story props, the walking map and the far view again.

## People talk and move like people

- **Who talks, and about what, is decided by the rules** (`Town/Rules/Talks.cs`), for all 16,000 people, near or far. The topic comes from what is true for those two: a death, a debt, a wedding, a quarrel, prices, work, children, news from another village.
- **Talks have consequences.** Food can be shared, grief eases, quarrels grow or end, trust changes, a craft tip helps.
- **The words are written by hand and picked to fit** (`Speech.cs`, `Smalltalk.cs`, `TradeTalk.cs`; the twelve in `TwelveTalk.cs`). No AI service is used, the game stays offline.
- **On screen** (`Land/Conversations.cs`): people step together, face each other, gesture, listen, greet in passing. You can read what is said within about 13 metres, at up to 3x speed.
- **Bodies** (`Land/PersonRig.cs`): elbows, knees, own habits. 32 looks; trade and age decide the clothes. Rebuild with **Aldermere > Town > Rebuild the people**.
- **Street life** (`Land/StreetLife.cs`): chimney smoke at cooking hours, washing, dogs, cats, pigeons, and hens behind farm barns. The animals are scenery, the rules do not know them.
- **Check:** in `trials/Households`, `dotnet run -c Release -- talks 1 1 200` lives one day after 200 days of history, reads the talks and prints one of each kind.
- Saves are now `land-v7`. Older ones do not load.
