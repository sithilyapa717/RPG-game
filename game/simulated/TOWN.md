# Aldermere (Old Ford), the walkable town

Open `Assets/Scenes/Land.unity` and press Play, or use **Aldermere > Play living town**.

- **Plan:** `StreamingAssets/Town/streets.csv`, `links.csv` and `buildings.csv` hold every corner, street and building. The rules and the scene read the same files.
- **Models:** every placeholder is a prefab in `Assets/Aldermere/Town/Models`. Change a prefab to change it all over town. They are drawn in code by `Land/Editor/TownModels.cs`.
- **Rebuild:** **Aldermere > Town > Rebuild Aldermere from its plan** replaces the town and its placeholder prefabs, including hand changes to them.
- **After sculpting:** **Aldermere > Town > Set the town on the ground again** moves buildings and streets to the new height.
- **The twelve and their children** stand exactly where `World` says they are.
- **Ordinary residents** start with 4,785 city records in 1,259 households. Households share the existing housing stock. Daily schedules use street links, front doors, roadside stops, rotating shifts, health, hunger and caregiving. Residents travelling on estate freight are removed from the local crowd until they return.
- **Visibility** uses nearby animated people and batched outdoor figures on instancing-capable hardware. Residents behind closed walls are normally hidden. The other settlements still use approximate home, work and midday positions. The 24 detailed household characters keep their own simulation and appear only once.
- **Interaction** uses E to talk and G to give a meal nearby. A recipient can eat, store food, share with a hungry child or decline. A refused gift stays in your inventory. Select a pedestrian and choose Follow to watch. Use M to return to the smithy and T for an hour.
- **Checks** from trials/Households include `dotnet run -c Release -- feet` for the opening day's routes and meals, and `dotnet run -c Release -- network` for the roster, daily schedules and freight. The feet check flags outdoor stops of five or more minutes within 28% of a street's width from its centerline. Moving samples compare positions 0.01 game minutes apart. These are rule checks. Rig steering, terrain contact, rendering and frame timing need a Play Mode check.
