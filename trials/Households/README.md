# Old Ford household trial

Run from this directory with the .NET 8 SDK.

    dotnet run -c Release -- check
    dotnet run -c Release -- 8

The second command prints a report for a chosen number of game days. The trial compiles the neighbourhood rules locally. Use AdvanceHomes for this experiment. It mirrors the neighbourhood event order, so changes to World.Advance need checking here too. Keep these saves separate from Unity and the original trial.

## Who lives here

The twelve decision makers keep their jobs, contracts, debts, travel and ambitions. Twelve additional dependents come from Residents.csv by parent ID and household. A young person already making decisions stays autonomous. The five households share food by household ID. Only parents in the active sample provide care. Dependents stay at the lodging, including for families away from their home village. Study, play and chores describe time use and produce no goods.

Each dependent starts with two prepared portions on the household shelf. The hungriest awake child eats first. A portion abstracts feeding and preparation even for an infant. Younger children can eat before bed. A shared table takes one personal and one shelf meal. An adult may take a shelf meal above the one-per-child reserve. A parent sees household needs immediately even while away. Food still has to travel home. Inbound deliveries count toward the target of two portions per child.

## Choices and evidence

Care and comfort in priorities.csv are trial assumptions on a 0–100 scale. A hungry parent normally protects one meal. At care 90 or above, a child below 20 fullness with an empty shelf can prompt a parent at 15–59 fullness to offer the last portion. Below 15 the parent protects it again. These are deliberately inspectable thresholds. The decision history retains other options. The test changes Cadel's priorities and hunger while holding the shortage constant.

Rest, water and food affect health. Poor health discourages heavy work. Water is freely available at home and the well. Health reaching zero has no death or incapacity rule yet. When basic needs permit, comfort and low wellbeing raise the value of an hour spent on a preferred activity. These are time costs with descriptive labels. Family time restores attention and wellbeing. Children do not independently seek help yet.

Seed 1459 over eight days produced 24 opening portions plus 180 supplied. Children ate 183, adults took one from the shelf and 20 remained. Sixteen meals together are included in the child total. Checks cover accounting, an unavailable caregiver, survival versus leisure, the last meal, shared parent links and identical save bytes after reloading and advancing in different increments.

## Future road encounters

The existing neighbourhood road risk still applies. A later trial should replace a random loss with an encounter involving a particular person. Track habitual predation separately from an immediate shortage or an approaching debt payment. Compare lawful work, asking relatives, credit, relief and renegotiation using what the person knows, travel time and deadlines. A hungry household alone should never designate a robber.

Test the same road and traveller with relief available, relief refused and a debt extension granted. Compare the person's choices, witnesses, actual transferred property and what reaches the household. A professional may continue after relief. A desperate person may abandon the plan. Log why and keep rumours separate from eyewitness facts.

## Residential trial update

The normal report now enables both schools. See the [childhood plan](../../research_notes/Aldermere%20world%20design/childhood.md) for rules and next milestones. The home-only assumptions and totals above describe the original regression scenario, still run by check. The report includes preferred school, terms, returns, progress and current residence. Run for five days to inspect boarding or seven for vacation. Save files from before the school fields were added have a different schema.
