# Aldermere (Old Ford), the walkable town

Open `Assets/Scenes/Land.unity` and press Play, or use **Aldermere > Play living town**.

- **Plan:** `StreamingAssets/Town/streets.csv`, `links.csv` and `buildings.csv` hold every corner, street and building. The rules and the scene read the same files.
- **Models:** every placeholder is a prefab in `Assets/Aldermere/Town/Models`. Change a prefab to change it all over town. They are drawn in code by `Land/Editor/TownModels.cs`.
- **Rebuild:** **Aldermere > Town > Rebuild Aldermere from its plan** replaces the town and its placeholder prefabs, including hand changes to them.
- **After sculpting:** **Aldermere > Town > Set the town on the ground again** moves buildings and streets to the new height.
- **The twelve and their children** stand exactly where `World` says they are.
- **Ordinary residents** (936 in 247 households) follow `Rules/Routine.cs`. It turns their simulated state and the decisions in their diary into a day of walking, work and errands. It never changes the simulation.
- **Checks:** `dotnet run -c Release -- network` in `trials/Households` tests addresses, streets and daily movement.
