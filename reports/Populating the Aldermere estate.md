# How Aldermere wakes with 16,000 residents

Open the [deterministic naming rules](../research_notes/Aldermere%20world%20design/naming.md) or inspect the [sample roster](../research_notes/Aldermere%20world%20design/benchmark/sample-roster.csv).

**Keep the 16,000-person target.** On this Windows machine, a small offline program generated 16,000 residents across 200 locations in a median 0.78 seconds. A day of six simple routine changes per resident took a median 0.18 seconds. Saving and reloading midway through the week reproduced the uninterrupted result. The [test](../research_notes/Aldermere%20world%20design/benchmark.md) establishes a useful baseline for persistent records, inherited traits and basic scheduling. The complete social simulation, 3D crowd, navigation and combat still need measured trials.

## A census fixes where people belong

At first bell on 10 Reaping 418, count each permanent resident once at their usual home. The [world Bible](../research_notes/Aldermere%20world%20design/bible.md) places the incoming traveler outside that count. The [settlement register](../research_notes/Aldermere%20world%20design/settlements.csv) gives 4,800 people to Aldermere City, including 1,200 around Old Ford. Ironhold and Southport together hold 3,000. Twelve villages hold 4,800, 38 hamlets hold 2,280, 140 independent farmsteads hold 840 and seven outposts hold 280.

The [estate map](../research_notes/Aldermere%20world%20design/estate.svg) shows why place matters. Willow's Rest is 52 road kilometres from Market Cross. At the proposed [travel rates](../research_notes/Aldermere%20world%20design/atlas.md), a tenant spends thirteen moving hours on the journey. Anyone hired there for a city harvest shift needs lodging. Historical evidence for seasonal quarters and dispersed settlement makes this a useful design option ([Historic England](https://historicengland.org.uk/images-books/publications/iha-medieval-settlements/heag210-medieval-settlements/#page=4)). The distances and populations are fictional.

## Generate the household before drawing the face

Start by reserving the named cast and their obligations. Then lay out housing, land, water, tools and funded work. The [population generator specification](../research_notes/Aldermere%20world%20design/population.md) allows a seeded choice only among arrangements that leave room for everyone still to place. Research on building households from aggregate counts describes why the final unmatched people can stall a generator ([JASSS](https://www.jasss.org/16/4/12.html)). At Willow's Rest, the generator must fit **56 people into ten specific households**. A paid pruner can share an orchard cottage with five relatives of one another. Living together gives them a common workday without inventing kinship.

Build pedigrees in birth order, retaining absent ancestors when their traits or inheritance matter. Each person receives eight saved appearance controls, with one contribution from each biological parent at each slot. Age, scars, haircuts, available clothes and work tools give the [low-poly character](../research_notes/Aldermere%20world%20design/families.md) a changing appearance. Replacing a hair mesh must leave siblings and their finances untouched. Separate random draws by permanent ID and purpose. Save the resulting people and pending events. Opening a door years later retrieves whoever lives there now.

## A dated past gives the first shift meaning

The [GeoPops project](https://github.com/GeoPopsHub/geopops) distinguishes homes, schools and workplaces. In Aldermere, also check journeys, care duties, wages and qualifications before filling a shift. Work backwards from an opening job to the events needed to earn it, then replay those events in date order. Fen learned Wring from her mother, occupied the endowed academy place in 415, completed twelve placements and earned the White Key. A school register and a personal memory can reference the same graduation. Her overhearing a conversation today remains open.

Use the [food and labor balance](../research_notes/Aldermere%20world%20design/society.md) to catch attractive but impossible assignments. The trial harvest needs 400 extra workers for twelve days. Hiring dock crews can leave nobody available to unload emergency grain. A seed that leaves a job vacant should explain the shortage. A seed that spends one worker's day twice must fail validation. After first bell, births, migration and deaths can move the population away from 16,000.

## A week of routines sets the baseline

The [full workday](../research_notes/Aldermere%20world%20design/daily-life.md) follows attempted meals, actual visitors, refusals, deposits and promised work. Six phase changes belong only to the original timing probe. Test the same decisions under the [four-hour day](../research_notes/Aldermere%20world%20design/travel.md) and during carriage travel.

The [Python program](../research_notes/Aldermere%20world%20design/benchmark/probe.py) used the actual settlement totals and deliberately simplified household groups. Seed 1459 produced 4,222 groups and 7,963 children with inherited traits. Those are test fixtures. The program does not yet enforce the ten holdings at Willow's Rest or generate Fen's biography. It processes the next scheduled event in stable order, a common approach to repeatable simulation ([SimPy](https://simpy.readthedocs.io/en/stable/topical_guides/time_and_scheduling.html)).

| Recorded test | Result |
|---|---:|
| Creation, median of three runs | 784.050 ms |
| 96,000 transitions per day, median of 21 days | 175.624 ms |
| Slowest day | 254.392 ms |
| Peak traced Python allocations in separate generation and one-day pass | 35.175 MiB |
| Temporary JSON save | 7,667,348 bytes |
| Write and reload, one check | 152.064 ms and 234.273 ms |

The [raw results](../research_notes/Aldermere%20world%20design/benchmark/results.json) show identical initial and final states across three week-long runs and a changed state for a different seed. The memory measurement covers traced Python allocations during one pass. It excludes process startup, save spikes and graphics ([Python memory tracing](https://docs.python.org/3.12/library/tracemalloc.html#tracemalloc.get_traced_memory)). The [full stress test](../research_notes/Aldermere%20world%20design/simulation.md) calls for 1,536,000 potential reviews per day at fifteen-minute intervals. Each review can involve several decisions, so multiplying the baseline by sixteen would give a misleading forecast.

## Conclusion

The next useful test is a delayed grain convoy at harvest. Move a crew from Southport to the fields, close a crossing and save while the cargo waits. After reloading, check which workers are away, who was paid, whether the grain arrived and how the people on the other bank learned of the delay. Run the same case through accelerated travel and a busy market fight. That will reveal how much work the game can sustain while the player is watching.
