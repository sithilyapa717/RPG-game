# Aldermere / first simulation trial

In Unity, use **Aldermere → Live estate** in Edit mode. The window runs independently of SampleScene. Run or pause, switch between 6× (the normal four-hour day), 60× and 600×, or advance by an hour or a day. Restart rewinds only this trial. The clock stops after eight estate days. This is a designer view with spoilers.

* **Workshop** starts at 06:00. From restart, press +1 hour twice. The sword negotiation fails and the shield deposit moves into custody. Add three days to see the passed inspection and another hour for collection. The ledger balances 24 copper into 18 for the shop and 6 left with the carrier. The unassisted branch leaves the deck open and records discharge at the cutoff.
* **Residents** searches by ID, partial name or occupation. Find next cycles through namesakes. Runa selects the adult smith. Each person retains six recent entries. Watch their hunger, coins, work and local contacts.
* **Field guide** lists all 210 threat pools. **Prices** lists five opening quotes. These are data tables, not an interactive battle or vendor.

## Scope

Assets/Aldermere/Estate.cs has no Unity dependency. It consumes a fixed nine-column roster without quoted commas. Data/Residents.csv is a copy of the generated Phase Zero sample. It contains placeholder households and employment, not the full authored cast. The inspector uses the Unity Editor assembly. Data imports are snapshots, not a live sync of the design files. Editing code through Pipeline causes normal Unity recompilation. The window reconstructs elapsed minutes on domain reload. There is no campaign save, player controller or playable 3D world yet.

Residents check needs on staggered half hours. Household food and money, a trial reserve of five community meals per resident at each site, shift payments and market contacts are simplified. Shop food and employer funds are external assumptions. Market conversations count meetings between residents present together, without dialogue content. The smith's week is a scheduled case with conditional reservations and settlement, not general bargaining AI. Carrier and shop ledgers are isolated. The campaign assumes no player intervention. No machine-learning service is called.

## Reproduce

Inside the running project, use Unity CLI to execute the standalone checks in Checks/PhaseOne.cs using the Pipeline script evaluator. It constructs separate worlds, never advances the user's live window, verifies family links, refuses an unfunded sword, tests missing rivets, checks deposit and collection, verifies deadline order and compares split advances with one uninterrupted run. In the measured eight-day case the totals were 318,945 meals, 972 missed opportunities and 29,206 local contacts. These are fixture outputs, not economic predictions. The existing SampleScene and project packages are unchanged.

From the project root run: 

unity command script eval --file Checks/PhaseOne.cs --format json

