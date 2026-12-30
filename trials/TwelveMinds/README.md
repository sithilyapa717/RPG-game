# Twelve minds

The same twelve residents as [the Old Ford trial](../OldFord/README.md), with one shared way of deciding. No rule names a resident. Skills, temperament, belongings, beliefs and relationships come from the tables in `Data`.

Run from this folder:

- `dotnet run -c Release -- 60` prints a sixty-day summary.
- `dotnet run -c Release -- 6 Isabel 3 case 7` prints every choice Isabel made for three days in situation 7, with the choices that lost and their scores.
- `dotnet run -c Release -- compare` runs the same delivery trouble in ten situations. [Saved output](comparison.txt).
- `dotnet run -c Release -- check .` runs the tests.

## How a person decides

Whenever someone is free they list everything they could do: eat, sleep, keep a promise, earn, stock the larder, mend gear, see a friend, help, or pass on news. Every choice gets a score from urgency, chance of success, time, coins (worth more to a poor person), temper and relationships. The best one wins.

- **Getting an item:** make it, buy it, buy on credit, ask a friend, order it, import it, or ask who has it. Missing ingredients are solved the same way.
- **A dangerous delivery:** carry a sound or patched shield, borrow one, hire an escort, hire a carrier, go alone, or ask for more time.
- **The other person decides too.** They can refuse because of their own needs, work, workload, trust, favours owed or lack of materials. A failed offer is not repeated until time passes or news changes it.
- **Relationships run one way each.** Trust, warmth and favours change through kept or late promises, help, arguments and gossip. One event counts once however often it is retold.
- **Beliefs can be old or wrong.** People know what they saw or were told, and by whom.

## Invented for this trial

Homes, ages and shared children come from the resident roster. Runa teaching Tenn comes from the design notes. Temperaments, the other relationships in `bonds.csv`, prices, recipes, travel times and robbery odds are test values, not canon. Opening stock and coins differ from the Old Ford trial.

## Limits

- Everyday life is forgiving. In ordinary runs nobody goes hungry and no promise is broken. The shortage case does hurt, but starvation has no illness or death yet.
- People choose the next action, not a whole week.
- Outside customers and food imports are simple daily limits. Household members outside the twelve are not simulated.
- Prices follow scarcity and friendship. There is no back-and-forth haggling.
- Each person considers all eleven others. Before a larger town, limit that to people they know or can reach.
- There is no save file, player or 3D scene. The four rule files compile with Unity's compiler but are not in the Unity project.
