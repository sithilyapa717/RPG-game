# Aldermere in motion

**3D target.** Use Unity 6000.6.12f1 for the [first playable trial](campaign.md). Keep combat, item custody, journal evidence and save rollback consistent with that chapter. The Forge files are 2D references. Other engine citations below illustrate general techniques.

Extend the replay suite with [academy shifts and material changes](academy.md), [guild settlement and relief assignments](guilds.md) and [memory across generations](legends.md). Use the same person ID for learner, employee, witness and member. Reserve each time interval once. A signed payment records who received money. It does not automatically tell a listener who did the work.

Resolve [wand casts and charged parries](magic.md) locally. Include the closed-pass trial and the three competing orders at Three Nails in the offline test suite.

## How can 16,000 people live on one clock?

### Takeaway

Keep one durable identity per resident, one calendar and one authority for movement and inventory. Spend rendering effort where the player looks and decision effort where something changes. All numbers below are proposed experiments unless derived explicitly.

### Cited Findings

- The ODD research protocol asks modelers to specify state, scale, order of execution and update timing. [Grimm et al., 2020](https://www.jasss.org/23/2/7.html)
- Physics and presentation can operate on separate clocks. Rendering can interpolate between physics samples. [Godot physics interpolation](https://docs.godotengine.org/en/stable/tutorials/physics/interpolation/physics_interpolation_introduction.html)
- Local collision avoidance can make a poor choice around a navigational obstacle. Route finding and neighbor avoidance need separate tests. [Godot 4.0 navigation example](https://docs.godotengine.org/en/4.0/tutorials/navigation/navigation_using_agent_avoidance.html)
- The working population, harvest and needs assumptions come from [society](society.md). The 15-minute fallback, event ordering and belief model come from [families](families.md).

### Inferences

**Time.** At 06:00 on 10 Reaping 418 the [calendar](travel.md) advances six estate seconds per real second in settlements and one in open country. Four hours of ordinary play in a settlement cover a day. At 60 contact ticks per real second, store each tick as a tenth of an estate second. Keep active parry windows in real action seconds. Ordinary walking at 1.25 scenic metres per real second matches 4 regional kilometres per estate hour on compressed road segments. A planned journey may accelerate to 60×, or trial 600× for a longer wait. These are absolute rates. Jump between dated events without empty physics frames, stop before a new threat or choice and return to 6×. Pause for typing and any submitted Other response. Closed games do not advance.

**Work.** Assign a wake event, actual supplies, relationships, appointments, skills, a workplace and feasible alternatives. The [smith’s day](daily-life.md) develops through meals, purchases, refusals, witnesses, work orders and interrupted production. Records of missed events matter as much as attendance. Store timers for thresholds such as hunger or fatigue and recalculate when the underlying rate changes. An incoming customer or an alarm triggers an immediate decision. Index by room and path. A sleeping person need not reconsider a closed market. For a fallback stress test only, stagger 16,000 reviews across 900 estate seconds. That is 1,536,000 checks daily, about 107, 1,067 or 10,667 per real second at 6×, 60× or 600×. At six alternatives per review those rates require 640, 6,400 or 64,000 evaluations per real second before interruptions. Record queue backlog and slow the requested advance when necessary. Never discard an obligation.

**Movement.** Store a destination, road edge, distance along it, time of last update, speed, route version and next crossing. Give doors, stairways and workstations capacity. Calculate offscreen encounters from overlapping travel intervals, including meetings between crossings. A bridge closure invalidates affected routes immediately. Recompute from each traveler's actual side. Workers arriving late lose production time. For remote farms, charge freight and time on named routes even when scenery is compressed. Distinguish an outside shipment that has only been promised from one that actually arrived.

**Camera.** Try a pitched orbit around the traveler, free pan, continuous zoom, roof cutaways and a recenter control. Fade walls for legibility without changing collision or sight. A detached camera must respect player knowledge. A separate developer view can inspect private encounters. Render the [modular bodies](families.md) at projected size. Activate detailed encounters around an interaction or impending conflict regardless of the camera. Keep a participant active through pursuit or surrender. Return exact positions and unresolved obligations to routine travel. Zooming cannot move someone, expose a secret or cancel a blow.

### Gaps

How often will people miss work at Old Ford? How far can a crowd see through occupied stalls? A measured street layout and playtests must determine doorway capacity, witness sight lines, day pacing and appropriate camera limits.

## What happens when a player acts?

### Takeaway

Resolve movement, speech, violence, transfers and consequences locally. Only an explicit submission through **Other** may invoke AI. All normal options, NPC interactions, replies, journals, songs and background simulation use local rules and authored lines. Read the [offline conversation contract](dialogue.md).

### Cited Findings

- The current [Forge project](../../project.forge) points to a [single-player scene](../../assets/scenes/main.json). Its [dash](../../assets/skills/dash.json) and [nova](../../assets/skills/mage_nova.json) describe frame intervals, effects and sounds. These are references for timing and feedback. They do not measure 3D performance.
- [The service register](services.csv) supplies workers, shortages and service checks. [Household research](families.md) distinguishes a witness's knowledge from private state.

### Inferences

**A market morning.** On 10 Reaping, let a traveler buy one bottle at a test price of 18 silver. Move 216 copper from the buyer to the seller and transfer a single serialized bottle. Its batch lists advertised strength 80 and measured strength 46 in fictional game units. Buying reveals the claim. An inspection may reveal the discrepancy. Neither proves the seller knew. A retained sample, apprentice testimony or earlier complaint could change the case. If the bottle was consumed, the buyer can still seek witnesses or another sample from that batch.

**Words.** The local buttons “Request half back” and “Report the sale” can be used independently. Typing “Ask the seller to refund half and tell the guild what happened” through Other proposes the same two actions. Resolve the visible seller and receipt, calculate 108 copper, then ask. The seller may refuse. Any refund requires funds and a new ledger entry. A guild report needs actual speech, a messenger or a journey. Record the traveler's allegation even if false. Send only the submitted text, the available intents and the minimum player-visible context needed to resolve them. Show the proposed action before committing it. Reject unknown verbs or stale targets without changing state. Offer a direct action menu if parsing fails. Record accepted commands once with a unique request ID and state version. Never let a delayed answer spend the same money twice or invent a conviction.

**Steel.** Draw, wind up, sweep through a bounded arc, recover. Debit stamina at commitment. Sample a swept volume between ticks to catch a moving target, check reach and obstructions, then parry, armor and injury. Track struck IDs per attack window. A blocked blow can still frighten a witness. Resolve simultaneous contacts against the same pre-contact state before removing anyone. Use these rules for residents too. Route a wounded seller to aid, allocate a bed only if free, notify scheduled customers through a closed door or message, and account for missed work. Permit surrender, withdrawal, rescue and lawful defense.

**Evidence.** At the east steps of Old Ford, a porter sees the second blow. A maid behind a shutter hears shouting. Neither can independently establish who started the fight. Record observation time, modality, subject description, confidence and original source. Later retellings share the source ID. A watchman 90 walkable metres away, moving at a trial 3 scenic metres per real second, needs at least 30 real seconds (three estate minutes) after receiving a report. A blocked bridge may add minutes. Immediate protection and a later verdict are separate decisions. If no one reports the incident, injuries still exist. A later inquiry can discover evidence. No universal reputation penalty should fire at contact.

### Gaps

Weapon timing, crowd panic, willingness to testify and treatment outcomes need balancing. Test whether keyboard-only controls let a player trade, complain, flee, surrender and seek care with the language model disabled.

## What should Phase One prove on the proposed Unity target?

### Takeaway

Run the same small scripted inputs against a headless simulation and a low-poly street scene. Establish the cost of the busiest moment and the ability to reproduce its consequences before investing in a city of unique assets.

### Cited Findings

- SQLite describes how a transaction can commit as a single unit, including its assumptions about storage and crash recovery. [SQLite atomic commit](https://www.sqlite.org/atomiccommit.html)
- The family design provides [replay vectors for seed 1459](family-fixture.json). The [food ledger](society.md) provides an isolated harvest shock calculation.

### Inferences

**Save contract.** Keep stable IDs, seed and random stream counters, schema and rules versions, tick, counters for event IDs, pending tasks, route progress, reservations, family records, knowledge sources and open legal cases. Commit snapshot and event watermark together. Store subsequent committed changes with causes and participants. Restore once per event ID. Record resolved contacts for playback across different physics implementations. Do not assume floating-point replays match across platforms. Keep births, transfers of title, injuries, rulings and relationships after daily summaries replace routine traces.

| Repeatable trial | Acceptance check |
|---|---|
| Run seed 1459 for seven days with 16,000 residents at 200 sites. Repeat with different camera paths, headless and offline. | Equal ordered civic outcomes under identical accepted commands and contact records. Confirm Jo and Ada's inheritance vectors. No hidden knowledge appears in dialogue. |
| Interrupt a save during refund, then reload twice. | Either old balances or both updated balances. One bottle, one buyer, no duplicate payment. No missing scheduled report. |
| Close Old Ford during a crossing. Send two patients to one free bed. | No teleport, duplicate reservation or simultaneous shift elsewhere. Record who waited, who treated them and which delivery was late. |
| Force all six beds occupied, remove one laundry shift, then restore it. | No seventh bed. Identify what failed for lack of linen separately from lack of space. Record who provides substitute care. |
| Run the isolated annual grain balance, then lower the harvest by 25%. | Before rounding, 3,346.11 t normal, 2,509.5825 t stressed. Against 2,920 t demand, drawing a full 240 t reserve leaves a 170.4175 t shortfall. No duplicated seed deduction or reserve sale. |
| Replay the steps fight with clear sight, then a shutter, then no observers. | Same injury for the same physical hit. Different testimony. Rumor copies do not multiply eyewitnesses. No guard arrives before receiving notice and traveling. |

**Additional world tests.** Use the [Three Nails order](daily-life.md) to compare the same arrival and failed sword negotiation at 6×, 60× and a requested 600×. Reopen after the deposit. The shield remains in custody, the refusal leaves no reservation and the payment is counted once. Compare a five-cart [harvest](trade.md) with the same season after a ferry closure. Inspect which reports travel to the player. Test a voluntary wait across Tavia’s [rescue deadline](campaign.md) with no campaign objective pinned. Confirm the outcome persists and an unwitnessed event leaves the player's journal alone.

**Measured baseline.** The [Python probe](benchmark.md) runs six transitions per person per day. Its 96,000 transitions are 1/16 of the count in the fallback stress test and do much simpler work. Generate the [full census](population.md) in a separate preparation pass and test three workloads independently. First exercise routine shifts. Then enable fallback decisions. Finally ring a flood alarm at shift change. Compare queue depth, oldest pending event and elapsed wall time for the same interval with the camera near the bridge and in another settlement.

**Unity acceptance test.** Use the same street, 16,000 records, 20, 80 and 200 visible figures, eight active fighters and a market closing bell. Test one minute warm-up and five minutes recorded, three runs each, on the intended minimum machine in a release build at 1080p. Profile CPU simulation, animation, skinning, path requests, physics, GPU time, peak memory, save stalls, input delay and pending events separately. Report median, 95th and 99th percentile frame times. A provisional target is 16.7 ms at the 95th percentile for 60 FPS, with 33.3 ms as a separately evaluated 30 FPS fallback. Test accelerated days separately. Compare how readily each candidate can show a decision trace, reuse one rig and run unattended. No engine or hardware has passed these tests yet.

### Gaps

Minimum hardware, graphics quality, memory limits, acceptable save latency and target fast-forward speed remain open. The figures above are test conditions and requested measurements. There is no running 3D benchmark in Phase Zero.
