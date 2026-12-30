# The neighbourhood (Phase 1C)

The same twelve people, now living in a physical place. The rules and data live once, inside the Unity project. This folder only tests them quickly.

- Rules: `game/simulated/Assets/Aldermere/Town/Rules/`
- Data tables: `game/simulated/Assets/StreamingAssets/Town/`
- Scene: `game/simulated/Assets/Scenes/Neighbourhood.unity` (rebuild it from the menu **Aldermere > Rebuild the neighbourhood scene**)

## Running it

    dotnet run -c Release -- 60              a town report after 60 days
    dotnet run -c Release -- 60 log 200      the first 200 events
    dotnet run -c Release -- 9 Runa 3        every choice Runa made in 3 days, with what she turned down
    dotnet run -c Release -- check           every check
    dotnet run -c Release -- check door      one group: survive save goals theft door anvil merchant road objects order

## What the rules know

- **Objects** have abilities (heat, shape, bind, cook, sleep, sit, store, trade...), an owner, a number of users and a broken state. No rule looks at what an object is called.
- **Places** have doors, locks and keys. **Roads** can close, and people only learn that by reaching the barrier or hearing about it.
- **Goods** are in a pocket or in a chest. Only what is within reach can be used, sold or stolen.
- **Work** goes through steps. A tool is heated, shaped and fitted, each at a free object.
- **Theft** is recorded once as the truth, which nobody can read. People need a witness, a confession or a guess, and a guess can be wrong.
- **Long-term goals** are own, save, learn, befriend and repute.
- **Saving** stores every field found in the rules, so a new rule cannot be left out. A save from a different version of the rules is refused.

## Adding an object in Unity

Put any model in the scene, add the `Interactable` component, give it a unique id and list what it can do. Residents will use it.

## Known limits

- No player, fighting, threats, illness or death yet.
- People choose their next action. They do not plan a whole day.
- Two people can pass through each other. Objects are not obstacles.
- Rebuilding the scene from the menu replaces models placed by hand.
- Prices, personalities, friendships, honesty and goals are first guesses in the tables.
