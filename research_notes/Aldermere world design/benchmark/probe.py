"""Aldermere load probe. Run python benchmark/probe.py from the notes folder."""
from pathlib import Path
from collections import Counter
import csv, gc, hashlib, heapq, json, platform, random, statistics, tempfile, time, tracemalloc

HERE = Path(__file__).resolve().parent
CSV = HERE.parent / "settlements.csv"
SEED = 1459
TRAITS = ("hair","curl","jaw","brow","nose","iris","skin","stature")
ROLES = {
    "city": ("trader","smith","porter","clerk","domestic","weaver","guard","cook"),
    "town": ("miller","merchant","carter","miner","porter","farrier","innkeeper"),
    "village": ("farmer","farmer","herder","miller","weaver"),
    "hamlet": ("farmer","herder","farmer","woodworker"),
    "farm": ("farmer","herder"),
    "outpost": ("watch","courier","warden","cook"),
}
PHASES = ("breakfast","shift","meal","shift","household","sleep")
LENGTH = (60,240,60,240,360,480)
DAY = sum(LENGTH)
import naming

def digest(s):
    return hashlib.sha256(s.encode()).digest()

def traits(seed, uid, parents):
    result = {}
    for channel in TRAITS:
        bits = digest(f"v1|{seed}|{uid}|{channel}")
        if not parents:
            pairs = [n & 1 for n in bits[:8]]
        else:
            pairs = [parents[j%2]["pairs"][channel][(j//2)*2+(bits[j]&1)]
                     for j in range(8)]
        result[channel] = pairs
    return result

def census():
    with CSV.open(encoding="utf-8-sig",newline="") as f:
        rows = list(csv.DictReader(f))
    totals = Counter()
    for row in rows:
        totals[row["kind"]] += int(row["population"])
    assert len({r["id"] for r in rows}) == len(rows) == 200
    assert totals == {"city":4800,"town":3000,"village":4800,"hamlet":2280,
                      "farm":840,"outpost":280}, totals
    return sorted(rows,key=lambda r:r["id"])

def generate(rows, seed):
    people, queue = [], []
    for site in rows:
        code, kind = site["id"], site["kind"]
        rng = random.Random(f"{seed}|{code}|homes")
        count, seq = int(site["population"]), 0
        while count:
            size = 6 if kind == "farm" else min(count, rng.choice((1,2,3,4,4,5,5,6)))
            seq += 1
            home = f"{code}-{seq:04d}"
            family = size >= 3 and kind != "outpost"
            household = []
            base = rng.randint(35,44)
            birthdays = sorted(rng.sample(range(18),size-2),reverse=True) if family else []
            for i in range(size):
                uid = f"{home}-{i+1}"
                parents = household[:2] if family and i >= 2 else []
                age = birthdays[i-2] if parents else base+rng.randrange(4) if family else rng.randint(18,78)
                role = ("dependent" if age < 7 else "learner" if age < 18 else
                        "retired" if age >= 68 else rng.choice(ROLES[kind]))
                p = dict(id=uid,home=home,site=code,age=age,role=role,
                         parents=[a["id"] for a in parents],pairs=traits(seed,uid,parents),
                         patience=rng.randint(1,100),focus=rng.randrange(7),phase="sleep",
                         work_minutes=0,at=home)
                household.append(p)
                queue.append([rng.randint(300,420),len(people),0])
                people.append(p)
            count -= size
    naming.assign(people,rows)
    heapq.heapify(queue)
    return dict(format=1,seed=seed,minute=0,people=people,queue=queue)

def advance(state, stop):
    people, heap = state["people"],state["queue"]
    assert stop >= state["minute"]
    count = 0
    while heap and heap[0][0] < stop:
        when,idx,k = heapq.heappop(heap)
        p = people[idx]
        # Credit the previous shift only when the next phase begins.
        if k in (2,4) and p["role"] not in ("learner","dependent","retired"):
            p["work_minutes"] += LENGTH[k-1]
        p["phase"] = PHASES[k]
        if k in (1,3) and p["role"] not in ("dependent","retired"):
            p["at"] = p["site"] + "/" + p["role"]
            p["focus"] = max(0,p["focus"]-1)
        else:
            p["at"] = p["home"]
            p["focus"] = min(6,p["focus"]+1)
        heapq.heappush(heap,[when+LENGTH[k],idx,(k+1)%len(PHASES)])
        count += 1
    state["minute"] = stop
    return count

def encode(state):
    return json.dumps(state,separators=(",",":"),sort_keys=True).encode()

def verify(state):
    by_id = {p["id"]:p for p in state["people"]}
    n = len(by_id)
    assert n == len(state["people"]) == len(state["queue"]) == 16000
    assert sorted(q[1] for q in state["queue"]) == list(range(n))
    for p in by_id.values():
        if p["parents"]:
            for i,uid in enumerate(p["parents"]):
                parent = by_id[uid]
                assert parent["home"] == p["home"] and parent["age"]-p["age"] >= 18
                for c in TRAITS:
                    for j in range(0,8,2):
                        assert p["pairs"][c][j+i] in parent["pairs"][c][j:j+2]
    return dict(people=n,homes=len({p["home"] for p in by_id.values()}),
                inherited=sum(bool(p["parents"]) for p in by_id.values()))

def timed(fn,*args):
    start=time.perf_counter_ns()
    value=fn(*args)
    return value, round((time.perf_counter_ns()-start)/1e6,3)

def trial(rows):
    gc.collect()
    s,gen = timed(generate,rows,SEED)
    initial = hashlib.sha256(encode(s)).hexdigest()
    stats=verify(s)
    times=[]
    for d in range(7):
        events,ms=timed(advance,s,(d+1)*DAY)
        assert events==6*len(s["people"])
        times.append(ms)
    return dict(generate_ms=gen,day_ms=times,events_per_day=events,initial=initial,
                final=hashlib.sha256(encode(s)).hexdigest(),**stats)

def checkpoint(rows,expected):
    s=generate(rows,SEED)
    advance(s,3*DAY+710)
    with tempfile.TemporaryDirectory(dir=HERE) as tmp:
        path=Path(tmp)/"save.json"
        written,write_ms=timed(lambda:path.write_bytes(encode(s)))
        del s
        loaded,load_ms=timed(lambda:json.loads(path.read_bytes()))
    advance(loaded,7*DAY)
    assert hashlib.sha256(encode(loaded)).hexdigest() == expected
    return dict(bytes=written,write_ms=write_ms,load_ms=load_ms,resume_matches=True)

def memory(rows):
    gc.collect()
    tracemalloc.start()
    s=generate(rows,SEED)
    advance(s,DAY)
    current,peak=tracemalloc.get_traced_memory()
    tracemalloc.stop()
    return dict(live_MiB=round(current/2**20,3),peak_MiB=round(peak/2**20,3))

def main():
    if not __debug__:
        raise RuntimeError("Run without -O to keep verification enabled")
    rows=census()
    trials=[trial(rows) for _ in range(3)]
    assert len({(t["initial"],t["final"]) for t in trials})==1
    first=trials[0]
    alternate=generate(rows,SEED+1)
    alternate["seed"]=SEED  # Do not count metadata alone as a different population.
    assert hashlib.sha256(encode(alternate)).hexdigest()!=first["initial"]
    del alternate
    days=[ms for t in trials for ms in t["day_ms"]]
    report=dict(seed=SEED,python=platform.python_version(),platform=platform.system(),
                cpu=platform.machine(),calendar="7 days per trial",trials=trials,
                median_generate_ms=statistics.median(t["generate_ms"] for t in trials),
                median_day_ms=statistics.median(days),worst_day_ms=max(days),
                checkpoint=checkpoint(rows,first["final"]),memory=memory(rows),
                same_seed_repeated=True,different_seed_changes_state=True,
                census_hash=hashlib.sha256(CSV.read_bytes()).hexdigest())
    (HERE/"results.json").write_text(json.dumps(report,indent=2)+"\n",encoding="utf-8")
    print(json.dumps({k:v for k,v in report.items() if k!="trials"},indent=2))
    print(first)

if __name__=="__main__":
    main()
