# When trees come: how felling plugs into the firewood

Today every log comes from the wood stores. The rules are in `Town/Rules/Hearths.cs`.

One place has to change: `Region.Felled(area, wanted)`. At dawn each wood store asks it for the logs it is short of. It answers how many really arrived. Now it answers "all of them".

1. **Stands of trees.** Give every settlement a list of stands: where, how many grown trees, how many saplings. Keep it in `Region` as a dictionary by settlement. The save finds new fields by itself.
2. **Felling.** Woodworkers already have "splitting logs at the wood store" in `Routine.cs` (`case "woodworker"`). Add a turn that goes to a stand with `Act.Chop` and an `Aim` of its own, and take one tree away in `Lives.Happen` when the stop ends. One grown tree gives six logs.
3. **Hauling.** A carter brings the logs: the stop after it ends at the store with `Goods.Log`, and only then does `BuildersYard.Logs` go up. `Felled` then returns 0, because the store is filled by hands.
4. **Regrowth, at least twice as fast as real.** A real spruce needs about 60 years. Use at most 30 game years from sapling to grown, and plant two saplings for each tree felled. Better still, tie it to use: the estate burns 1,000 to 1,500 logs a day, about 200 trees, so 30 years of regrowth need some two million trees. Without many more stands, use 120 days from sapling to a tree that may be felled (about 24,000 trees on the whole estate), and show the growth in three sizes.
5. **When a stand is empty** nobody fells there. The store runs low, `Region.Cold` counts the homes without a fire, and that is the number to watch in `trials/Households hearths`.

Timber for building (`BuildersYard.Timber`) is a separate stock and can come from the same trees: two beams or six logs.
