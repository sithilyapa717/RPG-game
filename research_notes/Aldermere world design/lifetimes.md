# From a first footprint to a name on a stone

## What changes between birth and old age?

### Takeaway

Keep one resident ID from birth through the last surviving record. Clothing, physical capacity, home, obligations and reputation can change on different days.

### Cited Findings

[Deborah Youngs on age and life expectancy](https://www.cambridge.org/core/books/abs/lifecycle-in-western-europe-c1300c1500/age-and-life-expectancy/C88A1CD1D8C7CB1D6920FE0D930582F1) distinguishes chronological age from individual capacity and the social significance of age boundaries. Her discussion cautions against reading medieval age categories as population statistics. The curves and thresholds below are fictional art and game rules.

### Inferences

#### Every birthday is a continuity test

| Life stage, sample years | Physical presentation | Daily obligations and transitions |
|---|---|---|
| Birth through 2 | Swaddled and carried pose, then seated and short walking poses. Large head and short reach. | A caregiver needs time for food, rest and travel. Birth creates a household member, named or awaiting a name, with a recorded caretaker. A delivery assistant must attend physically to become a witness. |
| 3–6 | Change head-to-body ratio, gait, face fullness and grip. | Assign supervised local activity. Reserve supervision time and a meal portion. A caregiver missing work changes a real shift. |
| 7–12 | Growth affects sleeves, stride, reach and stool use. | Letters, play, safe chores and subjects learned from an actual teacher. A grandparent's story can outlive its teller. |
| 13–17 | Interpolate toward inherited adult proportions and voice. Refit tools and clothes. | Supervised practice, study and family duties. Independent dangerous contracts stay unavailable. |
| 18 onward | Settle into adult proportions while preserving inherited features, scars, body condition and habitual stance. | Civil majority in the game at 18. Access to work still depends on skill, licenses, equipment and available time. A formerly dependent resident can remain a carer. |
| Later adulthood and old age | Individual variation in greying, hair density, skin detail, posture and walking aids. Refit clothing after major body changes. | Reassess individual capabilities. An aging smith may teach, appraise or forge. An expert with a painful wrist can delegate heavy blows and remain the shop owner. |

Use a date of birth on the 365-day calendar. Sample the figure by elapsed days on loading a scene. For a first human art test, interpolate standing height through 0.52, 0.70, 0.89 and 1.00 of saved adult height at ages 3, 8, 14 and 20. Adjust limb lengths, shoulders, head ratio and step animation together. Preserve heel contact and move hand sockets with the rig. Infant and carried poses use a distinct mesh and collision arrangement. A birthday cannot instantly enlarge the hit volume mid-swing. Queue a pose-safe boundary. Never reroll [family features](families.md). Save hairstyle, injury and owned garments independently. A small coat can be let out or passed down. The seamstress needs cloth and time.

For initial testing apply the same childhood calendar to all three lineages. Start cosmetic later-life sampling around 50 for humans, 70 for dwarves and 95 for elves. These are artistic anchors. They confer no automatic penalty or guaranteed years. Keep birth dates, portrait, body state and portrait date. A portrait painted in youth can look different from its owner today. A long-lived witness to an earlier flood can have a faulty memory.

#### Health and continuity

Read the [capability record](skills.md) for powers. Track current health, stamina, mana and focus separately from wounds, fatigue, degrees of hunger, care needs and equipment fit. Recompute the effective maximum at consequential changes and cap remaining reserves. Spending a year idle cannot grant expertise. Annual review can change a resident's goals or expected workload. Record the reason, for example an heir ready to take over, a competing offer or an injury. A household cannot sell its forge twice when both owners retire.

For long simulations, store yearly background loss probabilities by age band and lineage in a versioned scenario table. Translate an annual probability p to a daily conditional chance of 1 − (1 − p)^(1/365). Use the same person and date key in ordinary time and accelerated travel. The table represents background frailty only. Count starvation, accidents, combat and explicit unresolved conditions through their own events. Do not count those losses again as background mortality. Deduplicate all lethal events with one irreversible death transition per person per timeline. A committed death at an earlier tick cancels future productive tasks, never rewrites earlier transactions.

**A scale check.** Four active real hours per ordinary day means 1,460 real hours for a single unskipped year. A player's first few sessions will show age diversity through the opening census. Long-term aging needs elapsed years. Offer optional waits with an advance warning listing known deadlines, unfulfilled orders and dependents lacking care. Stop at meaningful interruptions under the [travel rules](travel.md). A separate designer-only decades test can skip presentation and use the same events. Check that Jo grows into a coat, later gives it away and still recognizes the original maker. Do not secretly compress aging in the background.

### Gaps

Annual probabilities, birth spacing, mixed-family appearance and retirement timing need decades of sensitivity tests. Do not infer survival rates from the population benchmark. Its simple age allocation exists to exercise inheritance. A player character's defeat follows the [campaign checkpoint rules](campaign.md). Continuing as an heir remains an open design choice.

## Where do the dead go?

### Takeaway

All twelve villages have their own grounds. [The burial register](burial.csv) maps the 200 census addresses to 17 custodial registers. Each deceased person's actual resting place can diverge from the assigned one.

### Cited Findings

The [Oxford archive study of Rothwell and other charnel houses](https://ora.ox.ac.uk/objects/uuid%3A8b66ed1a-46ac-42a3-a1e5-00c6c205f6ee/files/r0z708w456#page=9) describes the preservation of remains, prayer and endowments in particular religious institutions. This is no warrant to give every village an identical building. [Research on memorial membership](https://www.cambridge.org/core/journals/journal-of-british-studies/article/remembering-the-dead-postmortem-guild-membership-in-late-medieval-england/F3A66D38AE5A1C0696AE0EAC82332EEE) shows how a name and communal duties could continue after death.

### Inferences

#### A ground belongs to a place

The capital keeps one book for the existing temple yard and the ward terraces. Each market town keeps one. The twelve villages each supply one. Willow's Rest and Rill Hospice supply the final two. Each address row states the ground's custodian, terrain rationale and road distance to its host via [registered road legs](settlements.csv). Zero means local within a settlement. Add the walk to the gate, burial path and return trip. Do not charge each head in a household for a separate carriage if the party shares one.

**A full village example.** At Willow's Rest the ten tenants have 56 people and the three separately counted nearby farms have 18. All 74 share Willow Knoll. Start a test with thirty plots, twenty-four occupied and six free. At four remaining unreserved plots the keeper calls the tenants. A nearby forest clearing requires permission from the holder, boundary witnesses, a route accessible to bearers and ground clear of springs, flood paths and existing claims. Deduct land from woodland use. Budget four clearing shifts and two fencing shifts at 12 copper each plus 18 for posts. At 90 copper total, nine contributing households can each pay ten if the tenth needs relief. If contributions fail, ask the court for an easement to Larkwell's Two Elms or delay opening. A funeral cannot simply erase a farm or move a boundary.

Use the same sequence for a new settlement without a yard. Petition, inspect, agree rights, pay, clear and record the first grave. If the nearest path is closed and the community has no new ground yet, appoint a temporary local custodian under a witnessed emergency grant. Record the exact location and any later reinterment. Do not repeatedly open new yards for the same closure. A full plot stays occupied until a recorded, authorized transfer or a separately agreed reuse. A private vault needs a custodian and funds.

#### A death leaves several kinds of evidence

1. **Actual death.** Record date, location, circumstances and recoverability. Close future tasks. A remote employer may still expect the worker until a messenger arrives or the shift is missed. A missing traveler has no confirmed death on the public roll without evidence.
2. **Discovery.** Name the finder, inventory and witnesses. Hold release for an inquest when required. Track personal belongings, goods held in trust, rented equipment and outstanding commissions separately. A recovered shield in a smith's shop belongs to its customer.
3. **Household response.** Notify known contacts. Reassign care, suspend contested disposal of assets and reserve temporary shelter under the 387 household rule. A named heir may be two days away. Work, debts, tools and leases require separate decisions.
4. **Burial.** Respect known wishes, permissions, family access, distance and unclaimed-person rules. Reserve the plot, cloth, sexton, bearers and time together. If the family cannot pay, a guild, neighbors or temple may sponsor an ordinary marker. Civic provision covers an otherwise unclaimed grave and records the shortfall. A lost body gets a memorial entry without consuming an occupied grave.
5. **Remembrance.** Record ground, subdivision, plot ID, public name or protected mark, inscription, custodians, plot state and visitors. The living decide whether to attend, tend, neglect or repair it. Preserve kin references and unresolved claims even if a wooden marker rots. Never let a secret name appear in a public journal merely because an internal person ID is known.

**Time and consequences.** From Eel Cut, Reed Crown is 23.2 km by the proposed road. At 4 km per estate hour a loaded cart takes 5 hours 48 minutes one way before local movement. With seven moving hours per day, attending and returning costs at least two travel days. A caregiver may attend only the nearby memorial. A late letter produces grief without physical attendance. If Tavia dies unrecovered, maintain a missing-person lead until evidence arrives. Her private designer deadline must never appear on a gravestone the player has yet to find.

**Verification.** Run a flood cutting the route, a family requesting another ground, two concurrent claims on the last plot, a protected identity, a body never recovered, and a save between release and burial. Require one disposition history, no duplicated possessions, exactly one active occupied plot per interred person, no orphaned dependents, and no work payments for missed shifts unless an explicit benefit covers them.

### Gaps

Plot reserves beyond the worked example, surveyed soil and path conditions, emergency funding and local customs need playtests. A custodial register is an assignment for research. It does not establish that a physical cemetery has been built.
