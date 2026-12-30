# The people at first bell

Apply the [six naming traditions](naming.md) after matching households and before writing opening records. Keep the traveler and Tavia distinct from the generated roster. Tavia is a visiting surveyor from Bellcourt.

## How do 16,000 residents belong to the estate before the traveler arrives?

### Takeaway

Generate an opening census once, organized around homes, obligations and routes. When the player opens a cottage door for the first time, the family inside already owns tools, owes rent and knows people the player has never met.

### Cited Findings

- A comparison in the [Journal of Artificial Societies and Social Simulation](https://www.jasss.org/16/4/12.html) describes building households from aggregate distributions when no representative household sample exists. Repeated attempts can stall when the remaining people cannot fill the remaining homes. The study tests combinations of characteristics as well as individual totals.
- [GeoPops](https://github.com/GeoPopsHub/geopops) separates person and household construction from assigning schools and workplaces. Its resulting networks distinguish home, work, school and collective living arrangements.
- [Tradesman's validation notes](https://aequilibrae.github.io/tradesman/synthetic_population.html) describe using household composition indicators for checks when independent validation data are scarce. The absence of an external benchmark matters for a fictional estate.

### Inferences

#### The census contract

The following are proposed game controls. Wednesday, 10 Reaping 418 at first bell is the census instant. Read the [settlement register](settlements.csv) by permanent ID. Each row owns a distinct resident quota. A hamlet sending its rents to a village does not contribute its people to that village's quota a second time.

| Residence | Places | People | Placement principle |
|---|---:|---:|---|
| Aldermere City | 1 | 4,800 | Start with the old crossing, then fill additional wards. Include lodgers, students and permanent residents of institutions. |
| Market towns | 2 | 3,000 | 1,500 each. Houses above workshops, carriers' yards, laborers and dependents. |
| Villages | 12 | 4,800 | Vary size with the register. Link holdings to fields, pasture, water and a market. |
| Hamlets | 38 | 2,280 | Average 60. Some lack permanent trades and have to send orders elsewhere. |
| Separate farmsteads | 140 | 840 | Six at each for the initial scenario. Include hired hands and relatives living in. |
| Outposts | 7 | 280 | Forty each. Count permanent quarters separately from relieved crews visiting on rotation. |
| **Total** | **200** | **16,000** | **One usual residence per living resident.** |

Separate residence, current location, tenancy and who shares a cooking pot. A farm worker sleeping beside a city granary still owes rent at home. An incoming player, outsiders, deceased ancestors, people who permanently departed and unborn children do not count. Seasonal visitors can occupy real beds. After first bell let head counts change.

#### Assembly order

1. **Reserve canon first.** From the [Bible](bible.md) and every companion chapter, build an alias index with one durable ID per named person. Resolve living resident, living outsider, deceased, disputed historical identity and fictional story figure before subtracting quotas. Preserve the Vey succession, Fen and her mother's work, Voss's debt, Kit's apprenticeship, the named craft workers, Linn's escrow and the two children in the [family fixture](family-fixture.json). Reserve related homes, tools, credentials, course years and money too. A name repeated in another document is a candidate match, never enough by itself. Stop on a contradictory canon assignment. Historical singers can disagree about Orra without creating a second resident.
2. **Lay out opportunities.** Give each dwelling a capacity, tenure, condition, water route and rent. Group quarters have beds and named supervisors. Map work sites to actual resources, funded shifts and appropriate entries in the [service register](services.csv). Choose buildings from a small kit. A home can be assigned a parcel and entrance before any mesh exists. Reject a settlement with too few sleeping places or no feasible water supply.
3. **Choose household shapes.** Try single tenants, siblings, partners, elders sharing with adult children, a surviving parent, apprentices boarding with a master, a farm crew and collective quarters. Subtract protected members first. Build a table of reachable remaining totals from allowed occupancy choices for each unfilled dwelling, including vacancy. At each choice draw only from options that leave an attainable remainder. Weight by local housing, available holdings and trade. A farmstead with six residents need not have six relatives. Reserve guest beds separately.
4. **Allocate life stages across the estate.** As one stress scenario try 30% under 15, 60% aged 15–59 and 10% aged 60 or more. That is 4,800, 9,600 and 1,600 respectively. These are adjustable checks, never worker quotas. Allow a distant outpost to skew older and a newly leased village to have many young families. Draw actual birth dates consistent with kin, service and studies. Never force every settlement to match the estate average.
5. **Make pedigrees and care.** Assign plausible older contributors, partners, siblings and guardians across dwellings. Place adult siblings in different towns when a recorded marriage, inheritance or apprenticeship explains the move. Require a plausible overlap in the parents' histories. Retain dead or distant contributors as compact ancestor records. Use founders where the recorded genealogy ends. Reject ancestry cycles, conflicting birth dates and impossible co-presence. Every dependent needs a real care arrangement, including during workers' absences. Follow [family rules](families.md) for private ancestry, public recognition, support and belief.
6. **Resolve individuals.** Generate inherited features from oldest to youngest. Persist the eight channels, then apply age, grooming, injuries, clothing actually owned and work gear actually issued. A scarce garment cannot be drawn from an empty shop. Separate personal preferences, temperament, practiced skills, physical capacity, ambitions and current emotion. A uniform comes from employment. A harsh supervisor can explain a grudge. Neither face nor ancestry dictates honesty or magical ability.
7. **Repair locally.** If a choice blocks the next household, swap compatible unprotected roles, reopen nearby choices and retry. Begin with a bound of 32 local repairs per failed group. On exhaustion return the settlement, constraint, candidate IDs and unmet slots. Soften a preferred age distribution before changing a bed limit. Never silently erase a family or fabricate a worker to complete a seed.

#### Example of a 56-person hamlet

At Willow's Rest (H01) reserve ten occupied homes with 6, 5, 7, 5, 6, 5, 8, 4, 5 and 5 people. In the six-person orchard house live the leaseholder, his widowed sister, her two dependents, their father and a paid live-in pruner. Two more siblings live in the city. One apprentices at a forge and can receive a request for a replacement hook. The other has no connection to the smith. A letter needs a carrier and an address. The orchard household still has six residents.

### Gaps

There is no representative census of Valdoria. A plausible population must still pass food, housing, work, kinship and travel checks. Fixed farm and outpost occupancies are opening conveniences. Test more variation once service coverage is known.

## How does each person have a life at the start?

### Takeaway

Construct a dated past that explains the opening snapshot. Run short operational checks on a copy and preserve the resulting validated campaign as a save, with no language-model calls during generation.

### Cited Findings

- [Synthea's module framework](https://synthetichealth.github.io/synthea/) illustrates constructing a history by moving between states over a simulated lifetime. Its people are simulated independently. Aldermere needs a shared record for encounters involving multiple people.
- [GeoPops](https://github.com/GeoPopsHub/geopops) uses enrollment and journey-to-work information to connect people to institutions. For Aldermere, playable routes and available staff must supply those constraints.

### Inferences

#### Give work a reason and a place

Match scarce qualifications first. For each funded shift filter by availability, travel both ways, care duties, training, legal access and tools. Rank feasible matches by take-home pay after travel, interest, familiarity, ties to the employer and preference for staying near home. Use seeded tie breaks. Let a worker refuse an offer. Where several jobs need the same person, try moving an earlier flexible assignment before declaring a vacancy. A two-day walk cannot support a daily commute. Reserve temporary lodging and journey time for a seasonal posting. The estate's route table gives links to hubs. Calculate an actual path between home and destination.

Check labor in **hours**. One healer on two rolls cannot cover two night emergencies at once. A trained person can care for a relative unpaid. Record that time. A service can be shared, seasonal, unstaffed or provided by another town. A permanent vacancy should have consequences. Opening shortages can be intentional, but a missing essential supplier needs a fallback with a funded journey or a recorded crisis.

#### Build a past without inventing duplicate lives

Choose a sequence of dated milestones consistent with the final assignments. Plan backwards from requirements, then validate in ascending date order. A new graduate needs an available teacher, class seat, paid shifts and examination before employment. A senior worker may have trained before a school existed under an older custom. Each event has participants, a location, date, prerequisites, resulting changes and observers. Link the same apprenticeship record to both the master and trainee. Keep lasting events and aggregate uneventful years. A person need not remember every life event. Seed friendships, rivalries and debts from actual overlapping circumstances. Preserve quiet lives.

For Fen reserve her 415 endowed seat, twelve placements, school result, later contract and Wednesday duty. Her mother taught her Wring. An overlapping work history can explain whom she trusts in the laundry. Hearing the steward's words on opening day remains conditional. For Voss, a 180-silver balance is one creditor's claim and one debtor's obligation. An opening snapshot that already contains the loan balance must never post the original loan proceeds again.

**Canonical campaign.** Anchor the census at first bell. Reconstruct opening positions, prior departures, current tasks, remaining household stock, unpaid wages and last night's sleep. Use trial replays on copies to check schedules. Do not advance a finished 16,000-person snapshot by ten years and claim the same population still exists.

**Optional simulated prehistory.** Set an earlier census and run births, deaths, permanent immigration, departures and moves as ordinary events. Reconcile each settlement as start + births + arrivals − deaths − departures = end. Internal moves cancel estate-wide. Record a death once, close work and support, distribute property through the court and retain the pedigree. New settlers need a reason to move, a route, lodging and origins. Validate opening totals and canon only after the run. If exact counts are mandatory and this trial misses, discard the trial and use the anchored method. Never fill a shortfall with anonymous last-minute arrivals. A free-history mode may release the exact counts and named opening scene by explicit scenario choice.

#### Replay contract

Persist world seed, generator version, rules and asset manifest versions, stable entity IDs, historical events and pending work. Use separate keyed draws for settlement, dwelling, person, trait, event and retry. Keep labels independent of display names and processing order. Persist the resolved snapshot. New versions migrate saves instead of regenerating people's lives. Rendering a new district only reads existing facts.

| Before shipping an opening seed | Evidence required |
|---|---|
| Counts | 200 residence rows reconcile to 16,000 unique living residents. No double-counted travelers. Each named role resolves once. |
| Household integrity | Every bed and care assignment fits. Every dependent has support. No pedigree cycle. Seed 1459 still gives Jo and Ada hair scores 0 and 5 in the fixture. |
| Livelihood | Compare housing cost against actual earnings and transfers, and report households with shortfalls. Identify which shifts go uncovered at harvest, who supplies isolated sites and how long stock lasts. |
| History | School capacity by cohort, account balances, event participants, legal dates and roads all reconcile. No memory of an event after death or before birth except a later retelling with a source. |
| Variability | Run 30 proposed test seeds. Report rejection reasons and compare household size by settlement, care hours by occupation, apprenticeship by wealth, route time by trade and isolated residents. Review a sample of biographies. |
| Determinism | Repeat one seed with a different worker count and shuffled loading order. Compare canonical sorted facts. A cosmetic asset addition must leave kin, money and work unchanged. |
| Feasibility | Measure generation time, save size, load time, peak memory and worst busy market ticks separately. Include travel disruption, long histories and combat. Distinguish a record-count benchmark from a full campaign test. |

### Gaps

This is a design specification. The selected population controls, repair limit, profile distributions and prehistory policy still need implementation and profiling. None of the research sources establish a frame rate for this game.
