# Old Ford household trial

For current prices, regional livelihoods and long tests see [the economy trial](../../game/simulated/ECONOMY_TRIAL.md). The optional court scenario explicitly funds three pupils for comparative purposes. Ordinary runs use the real household purses.

For the current Unity integration, benchmarks and limits see [the estate trial](../../game/simulated/PHASE_ONE_ESTATE.md). Rules now live in Assets/Aldermere/Town/Rules. Social contact now includes caregiver introductions and older siblings asking acquaintances for help. An older sibling can vouch for the household. The figures below describe earlier baseline runs. The current home regression finished with 178 supplied and 19 left, with no adult shelf meals.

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

## Patronage and examination trial

Run dotnet run -c Release -- 6 court for the contested Mere term. This temporary scenario moves Walter to Mere and treats him as a noble ward of the Crown. His permanent family record is unchanged. Without court the normal trial uses open tutoring. Run check for matched cohorts with both policies off and on.

Each campus offers one hour at 16:00 each teaching day. Days one and four allow Crown nominations, days two and five favour noble pupils, and days three and six stay open. Unclaimed slots go to the strongest eligible pupil, breaking ties by fewer invitations then ID. Invitations accumulate across terms. A skipped place wastes the tutor hour. Displacements count only changes from the open choice. At vacation each campus ranks cumulative specialty times three plus learned intelligence, sharing equal places. Zero rank means no result yet. This is a score proxy for a practical exam.

Future institutional problems should have named decision makers. For example, a house might offer winter kitchen supplies for an extra place. Record the promised goods, governor vote, affected pupil and witnesses. A refusal only causes shortages if the kitchens actually run low. Allow teachers to appeal to the founding deed and families to complain. Keep published honours separate from demonstrated ability if officials later intervene in grading. These negotiations and the political consequences are planned.

## Phase One — care and loss

Run dotnet run -c Release -- 4 loss for the Turner case. The ordinary run leaves the parents present. Run dotnet run -c Release -- check for comparison cases and replay checks.

Denna and Martin are absent from the opening roster of active workers. Their identities and belongings remain recorded. Their children know the parents are overdue. Only the guild report at hour 48 confirms the deaths. This is a controlled opening scenario. It does not simulate a lethal expedition, an inheritance or a messenger travelling through the town.

Children keep 24 dated experiences plus longer lasting distress and trust by person. Hunger, uncertainty and bad news increase distress. Attention, familiar care and regular food support recovery. Distress affects study and the priority of spending time together. A guardian's earned trust affects school participation. Family visits build trust at most once per six hours. The infant's record represents experienced care and loss, without assuming an adult understanding of the report.

Each daytime hour the trial considers awake local adults who are free of arrears, reasonably fed and healthy, have room under a four-dependent trial limit and enough shelf or spare meal stock. A prior bond with either parent or both children's trust can qualify a candidate. Care and generosity affect willingness. Siblings move together with their remaining household food. Their guardian assumes provisioning, attention and school payment duties. Their original parent links remain intact. A placement is immediate and persists for the trial.

Without a qualified adult the children keep using their remaining prepared portions. Older children show help seeking and younger ones wait. The comparison test explicitly supplies a trusted contact after two days to check delayed placement. It does not generate that contact through a conversation. The next step is to replace automatic matching with witnessed requests, refusals, kin searches, actual handovers and emergency beds. Other gaps include reunion, reassessment of an unsafe placement, placement of boarders, and mortality. The trial save schema has changed.
