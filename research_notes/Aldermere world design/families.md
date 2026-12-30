# Aldermere households, appearance and private knowledge

## How can children resemble relatives while remaining individuals?

### Takeaway

Give the family three histories. One records ancestry, another records who raised whom and who has legal standing, and the third records what each resident believes. The player sees only what they can discover.

### Cited Findings

- The ordinary autosomal case gives an individual one allele from each parent at a locus. [National Human Genome Research Institute, Allele](https://www.genome.gov/genetics-glossary/Allele)
- Multiple contributors affect eye pigmentation. The schoolbook single dominant/recessive rule fails even for some families with two blue-eyed parents. [MedlinePlus Genetics, eye colour](https://medlineplus.gov/genetics/understanding/traits/eyecolor/)
- Hair pigmentation can change through childhood and later life. Growth reflects both inherited influences and circumstances such as nutrition. [MedlinePlus Genetics, hair](https://medlineplus.gov/genetics/understanding/traits/haircolor/) and [height](https://medlineplus.gov/genetics/understanding/traits/height/)

### Inferences

**Proposed art algorithm.** The following scores are fictional controls for artists. They cannot establish any real person's ancestry. At world creation generate grandparents first, including minimal records for dead or absent relatives. Derive their descendants chronologically. Enforce unique permanent IDs, no descent cycles, plausible dates and a close-kin check before pairing. A person can live with relatives, fosterers, an employer or an unrelated household. Never manufacture a romance solely to explain an appearance.

| Record | Persist | Access |
|---|---|---|
| Birth | Child, two genetic contributor IDs, birth date, inherited pairs and format version | Private simulation, developer audit |
| Care | Carer, dependent, household, start/end, maintenance and actual care hours | Participants and witnesses to specific acts |
| Recognition | Acknowledged parents, witnesses, document, court decisions, heirs | People who have seen or learned the record |
| Visible appearance | Age, growth, inherited controls, haircut, greying, scars, disguise and clothing | What a particular observer can perceive |
| Belief | Holder, proposition, confidence, source event, source chain, date, doubts, correction | Holder and anyone they tell |

For each of eight independent drawing controls use four slots of two binary values each. Give founders a pair per slot drawn from the world seed and their permanent ID. Start with equal odds for the art test. For descendants select one value per slot from each contributor and persist the eight values in pairs. No mutation is necessary. Sum each channel to obtain 0–8. Keep intermediate values even if the current mesh only shows three alternatives. This first pass omits real genetic linkage, dominance and interactions.

| Channel ID | Readout | Presentation over time |
|---|---|---|
| hair | 0 flax, 1–2 honey, 3–5 chestnut, 6–7 brown, 8 near-black | Apply age tint after retrieval |
| curl | Straight to tightly curled | Select compatible mesh silhouette, haircut chosen separately |
| jaw | Tapered to broad | Adjust lower face at portrait distance |
| brow | Soft to angular | Keep expression independent |
| nose | Short to long profile | Small bounded displacement |
| iris | Light to deep pigment | Portrait swatch only |
| skin | Graduated palette | Keep lighting and weather tint separate |
| stature | Short to tall adult target | Age curve and bounded growth history, never change ancestry |

Do not derive behavior, ability, class or legitimacy from these values. Children learn accents, manners, beliefs and skills through their carers, teachers, neighbors and experiences. Preserve independent temperament variation.

**Replay case.** [Machine-readable vectors](family-fixture.json) use seed 1459, deliberately selected to illustrate an extreme result. The fixture assigns both parents Eda and Martin pairs [0,1] throughout. This is possible if both had a flax-haired parent passing 0 and a dark-haired parent passing 1 at every hair slot. Eda and Martin each score 4. Their son Jo scores **0**, like his grandparents. His sister Ada scores **5**. No concealed relationship is present. Under independent fair picks from these particular pairs, all eight zero picks have probability 1/256. This is arithmetic for the fixture alone.

Generate the SHA-256 digest of the exact UTF-8 text `v1|1459|Jo|hair` with no newline. For bytes 0 through 7 use the low bit as the index of the selected parental value. Alternate Eda and Martin, advancing to the next slot after each pair. For Jo the prefix is `98b860da946412c2`, eight even bytes. Replace only child ID or channel ID for other draws. Use reserved stable IDs, never editable names, in the game. Store old pairs on save upgrades. Use distinct keys for appearance, clothing, decisions and weather so a new hat variant cannot change a birth.

| Expected score | Hair | Jaw | Curl |
|---|---:|---:|---:|
| Eda | 4 | 4 | 4 |
| Martin | 4 | 4 | 4 |
| Jo | 0 | 6 | 3 |
| Ada | 5 | 2 | 4 |

**Regression cases.** A future child of Jo and a partner with four [1,1] hair pairs must score 4. Changing Jo's acknowledged father leaves the vector unchanged. Changing the genetic contributor to one with four [1,1] hair pairs forces Jo to receive at least four ones. Substitute a renamed ID only in the display layer and require byte-identical results. Reordering births, saving mid-season and reloading with different camera settings must preserve all vectors.

### Gaps

No data here determines a medieval distribution of appearance or family conflict. Test palette range and repeated faces across many seeds before assigning founder weights. Keep the hidden genealogy optional in developer views and remove it from dialogue prompts.

## What can a small 3D art kit support?

### Takeaway

Start with one shared skeleton convention. Spend the first art effort on gait, head silhouette, work clothes and tools. Add facial detail for close inspection only.

### Cited Findings

- Unity supports deforming meshes through bones and weighted blend shapes. Its LOD Group can use the fraction of screen height occupied by the projected object. [Skinned Mesh Renderer](https://docs.unity3d.com/6000.0/Documentation/Manual/class-SkinnedMeshRenderer.html) and [LOD Group](https://docs.unity3d.com/6000.0/Documentation/Manual/class-LODGroup.html)

### Inferences

**Prototype kit, engine independent.** Author one adult mesh and one child proportion variant using compatible joint names and tested clothing fits. Use a wrapped bundle prop for carried infants. Make a head with three bounded facial adjustments, six hair outlines, three headwear shapes, two tunic lengths, two lower garments, apron, cloak, two boots and six hand props. Keep dyes in one swatch sheet. A sleeve patch can identify a household or employer. Garments belong to inventory, so a stolen cloak changes a witness description. A hood masks hair, an apron masks the waist and closed boots replace feet to prevent clipping. Match tool sockets to carrying hands. Test carrying a basket, sweeping, sleeping, running, bending and guarding a doorway before multiplying outfits.

| Projected height, trial | What stays visible | Starting triangle budget per clothed figure |
|---|---|---:|
| Above 18% | Face controls, layered hair, hands, tool and clothing | 3,000 |
| 6–18% | Hair outline, clothing, tool and gait | 1,200 |
| Under 6% in view | Simple body, head, dominant colors, carried load | 350 |
| Out of view | Simulation record, route and arrival time | 0 drawn |

Use transition hysteresis around boundaries. Cache common outfits and reuse pooled views. At maximum zoom-out prefer a consistent crowd silhouette over detailed fingers. Compare a parent and two siblings at gate, street and portrait distances. Ask testers to identify a worker after a hat change. Distinguishability at street distance matters more than the theoretical outfit count. NPC perception must use world visibility, lighting and concealment independently of the player's camera.

### Gaps

These are proposed test budgets. No hardware profile, engine commitment, finished models, measured frame rate or crowd benchmark yet exists in this research.

## When can a resemblance become a family crisis?

### Takeaway

An onlooker may misunderstand an ordinary inherited feature. The interesting question is who believes the story, who profits from it, and who risks correcting it.

### Cited Findings

- Two modern experiments examined how sharing reputational information could affect the speaker's own trustworthiness in others' eyes. This is a reason to model the messenger's reputation, with no historical rate implied. [Why do people gossip?](https://pubmed.ncbi.nlm.nih.gov/36239240/)
- Utility-based game decisions can weight outcomes by estimated likelihood and personal value. [Game AI Pro, An Introduction to Utility Theory](https://www.gameaipro.com/GameAIPro/GameAIPro_Chapter09_An_Introduction_to_Utility_Theory.pdf)
- The ODD protocol emphasizes documenting agent state, scheduling, mechanisms and reproducibility. [Grimm et al., 2020](https://www.jasss.org/23/2/7.html)

### Inferences

**A playable household.** Martin works the river landing. Eda dyes cloth. His brother owes rent and stands to benefit if the household loses a disputed tenancy. Jo takes off his cap to run through the rain. A neighbor remarks on his pale hair. Most days that is the end of it.

1. Record the neighbor's observation only if they had a clear view. Martin's brother may later add an accusation to divert attention from his debt. These are separate statements with separate sources. Only a person who heard the accusation can repeat it. Five retellings from one root count once as testimony, though embarrassment may increase.
2. Martin may ignore it, remember his own father, ask Eda, seek an older relative or withdraw. A recent argument, unreliable information or repeated public humiliation could magnify distress. A memory of his father's appearance could relieve it. An absent relative leaves uncertainty. Appearance alone cannot change court standing or identify a parent.
3. Let each adult seek help or leave independently. A temporary stay with kin changes sleeping places, childcare shifts, meals and workshop availability. A settlement can restore contact while leaving a friendship damaged. A private reconciliation does not magically reach everyone who heard a rumor.
4. A petition may lead to negotiated support, separation or a fictional decree dissolving the marriage if local law permits. Keep rights to maintenance, guardianship, property, remarriage and inheritance as separate rulings. Preserve prior obligations until explicitly amended. Do not label a fantasy dissolution rule as a historical English default.
5. Rare violence must arise through the ordinary conflict system. A rumor never schedules a killing. Require a separate escalating encounter between adults, an actual decision to use force and the same injury resolution used in player combat. Permit retreat, bystander intervention, aid and arrest. A death creates a vacancy, dependents in need of care and a possible homicide inquiry. A court must establish responsibility and intent before recording murder.

**Player freedom.** At the landing a traveler may offer a witness account, deliver a message, pay for a mediator, call the watch, sell a false story or walk away. Choose authored speech directly, or submit **Other** for a proposed recipient and claim under the [dialogue rules](dialogue.md). The engine checks proximity, language, witnesses, cost and the listener's response. A lie can be spoken without rewriting the past. Dialogue can use only the speaker's accessible memories.

**Aging in place.** Apply [life stages and burial](lifetimes.md) to the same saved person. A worn tool, apprenticeship, injury, inherited house and grave can all point to that one ID. At death cancel future shifts, transfer open obligations to review and preserve the memories held by other people. Check a family's [grave access](burial.csv) before scheduling a procession.

**Routine and decision loop for 16,000 estate residents.** Queue dated events in order of simulation time, phase, actor ID and event ID. Apply due changes, deliver observations, score feasible alternatives using the actor's current beliefs, reserve resources, commit results and emit follow-up events. Resolve conflicting claims on a bed or workbench by urgency, waiting time and a stable tie-break. Use work shifts as defaults. Interrupt on a blocked route, family emergency or credible alarm. For the [daily-life stress trial](daily-life.md), a scheduled 15-minute fallback review for 16,000 agents gives 1,536,000 reviews per simulated day before interruptions. Stagger them. Use room and street membership to select witnesses. Track known relationships sparsely. Advance travel along the same road graph offscreen and keep appointments subject to travel time.

For each eligible action sum perceived outcome probabilities times personal benefits and losses, then subtract effort, moral cost and disruption of existing commitments. Example trial scores for a clinic seller in arbitrary units follow. Honest trade earns 8. Fraud yields 18 minus 4 guilt and a perceived 40-point loss if detected. At 10% perceived detection, fraud scores 10. When an apprentice arrives and perceived detection rises to 30%, fraud scores 2. Record the apprentice's actual observations independently. Once a batch is sold, move real coins and inventory and retain the batch ID. A later complaint needs a path to an inspector. A seller may change course after learning of a conviction.

**Validation plan.** Run paired seeds with the neighbor present and absent, the grandfather remembered and forgotten, the couple living together and apart. Require zero evidence from hidden state, no duplicated testimony and no automatic relationship change from phenotype. Log exposures, accusations, reconciliations, relocations, petitions, assaults, deaths and verdicts as distinct counts per 1,000 household-years. Compare a century of aggregate household exposure across many runs before tuning rare outcomes. Check that increasing simulation tick frequency does not multiply opportunities for an accusation. Check that zoom, scene loading and language-model availability never change offscreen events. Preserve a short decision trace showing what alternatives were considered and why the selected one won.

### Gaps

Historical rates of suspicion, private reconciliation and unreported violence cannot be inferred from these sources. No numerical target for family violence is justified. Trial scores, thresholds, household names and disputes are game design choices. The fixture checks arithmetic only. Population stability, conflict rates and performance require an implemented simulation.
