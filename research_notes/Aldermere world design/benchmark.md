# Can Aldermere keep 16,000 individual records?

The current run includes [dictionary naming](naming.md). The separate memory pass starts after loading the dictionary. Timings supersede the earlier syllable-based trial.

## What ran on this machine?

### Takeaway

**Yes for persistent records, inherited appearance and lightweight routines.** Three local runs each finished seven simulated days with the same opening and closing states. Rendering and the cost of a fully interactive society remain open questions. [Recorded measurements](benchmark/results.json)

### Cited Findings

- The [Python 3.12.10 probe](benchmark/probe.py) reads the [200 settlement populations](settlements.csv). Seed 1459 produced 16,000 unique IDs, 4,222 synthetic household groups and 7,963 children with links to two generated parents. It verified each inherited value against a corresponding parental pair in each of the [eight drawing channels](families.md). [Results](benchmark/results.json)
- Per [SimPy's scheduling guide](https://simpy.readthedocs.io/en/stable/topical_guides/time_and_scheduling.html), a priority queue can process the earliest event first, including a deterministic tie-break for simultaneous events. The probe uses the Python standard library and breaks ties by the resident's position in a stable array. No SimPy installation is needed. [Source](benchmark/probe.py)
- Timings use [perf_counter_ns](https://docs.python.org/3.12/library/time.html#time.perf_counter_ns) for elapsed wall time. A separate pass uses [tracemalloc](https://docs.python.org/3.12/library/tracemalloc.html#tracemalloc.get_traced_memory) for traced allocations during generation and one simulated day.

| Measured operation on Windows x64 | [Observed result](benchmark/results.json) |
|---|---:|
| Generate people and event queue, median of three | 784.050 ms |
| One day of 96,000 routine transitions, median of 21 | 175.624 ms |
| Slowest of those days | 254.392 ms |
| Live / peak traced Python allocations, separate pass | 31.523 / 35.175 MiB |
| Temporary uncompressed JSON file | 7,667,348 bytes |
| Single encode + write / read + decode | 152.064 / 234.273 ms |

### Inferences

The probe gives each resident one pending event. Breakfast, activity, lunch, activity, household time and sleep change a logical location, work minutes or focus. A learner's shift stands in for instruction. No character actually navigates between those points. Each day repeats the same pattern with a seeded wake time. Timings exclude validation and serialization from the generation and daily measurements.

Run from this chapter's folder with **python benchmark/probe.py**. It replaces the local results JSON and uses a temporary save in the benchmark folder. For a close comparison use the same Python version and census file. The probe compares three initial and three final digests, checks a different seed after normalizing the seed label, then saves at 11:50 on day four and reloads to finish day seven. A differing final digest stops the run. Identical elapsed times are unnecessary. [Probe](benchmark/probe.py)

### Gaps

The [generator inside the probe](benchmark/probe.py) uses convenient test groups for load, **not canonical households**. H01 preserves all 56 residents of Willow's Rest but ignores the ten tenant holdings in the [estate register](settlements.csv). The production generator must assign those ten explicitly. The trial makes every non-outpost group of three or more a two-parent family with all other members under 18. That deliberately exercises inheritance heavily. The age mix, names, job counts and housing counts are unsuitable as historical estimates. Roster IDs are stable on replay of the same inputs. A real campaign must persist IDs independently of any subsequent relocation or changed household.

## What needs testing before production?

### Takeaway

Treat 16,000 as a feasible headless test target. A weekly replay of simple routines cannot establish a 3D frame rate. [Simulation goals](simulation.md)

### Cited Findings

- [The code](benchmark/probe.py) stores household links and symbolic positions. It omits full relationship histories, capacities, contested tasks, markets, navigation, route closures, pathfinding, combat, AI calls and graphics.
- The [memory trace](benchmark/results.json) covers Python allocations after loading the census. It excludes interpreter startup, full process working set, save/load peaks and GPU memory. The file test uses ordinary local I/O without a forced durable flush.

### Inferences

Keep the headless replay as a baseline. Add real occupancy and job assignments, route reservations and local relationships before measuring individual 3D residents. Compare the same seed at ordinary speed, fast travel and a synchronized flood alarm. Track maximum queue backlog, memory after a month of accumulating history, missed deadlines and the slowest frame bursts during market combat. Repeat the save check while a road is closed and a commission is disputed. Budget each change against the previous run.

### Gaps

The [full simulation trials](simulation.md) still require a game host, a target device, a chosen camera load and proper behavior models. A light resident record and a visible fighting character have different costs. Keep those measurements separate.
