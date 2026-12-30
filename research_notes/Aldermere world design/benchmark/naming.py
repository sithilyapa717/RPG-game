"""Attach names after constructing the kin graph. No random calls or syllable assembly."""
import csv
from pathlib import Path
from collections import defaultdict, Counter
from functools import lru_cache
ROOT=Path(__file__).resolve().parent.parent
@lru_cache(None)
def registry():
    names=defaultdict(list)
    with (ROOT/'names.csv').open(encoding='utf8') as f:
        for r in csv.DictReader(f):
            pool=names[r['tradition'],r['kind']]
            assert int(r['order'])==len(pool)+1 and r['name'] not in pool
            pool.append(r['name'])
    return names

def region(site):
    x,y=float(site['x_km']),float(site['y_km'])
    if y<=24: return 'Tor'
    if y>=78 and abs(x-60)<20: return 'Port'
    if x<32: return 'Wood'
    if site['kind']=='city': return 'Ford'
    if abs(x-60)<10 or site['id']=='V08': return 'Mere'
    return 'Fields'

def assign(people,rows):
    # A closed founding roster only. Persist names at birth in a live campaign.
    book=registry()
    origin={s['id']:region(s) for s in rows}
    byid={p['id']:p for p in people}
    used=Counter()
    households=defaultdict(set)
    def ranked(pool,counts):
        return min(pool,key=lambda n:counts[n])
    shares=defaultdict(Counter)
    for p in sorted(people,key=lambda a:(bool(a['parents']),-a['age'],a['id'])):
        s,h=p['site'],p['home']
        t=p.get('tradition',origin[s])
        if p.get('canon'):
            first,last=p['canon']
        else:
            if p['parents']:
                last=byid[p['parents'][0]]['surname']
            else:
                # Cohabiting adults can have different birth surnames.
                last=ranked(book[t,'house'],shares[s,t])
                shares[s,t][last]+=1
            candidates=book[t,'given']
            honor=[byid[i]['given'] for i in p.get('honor_ids',[]) if i in byid and 'given' in byid[i]]
            allowed=[n for n in honor+candidates if n not in households[h]]
            first=min(allowed,key=lambda n:(used[s,last,n],n not in honor,used[s,'',n]))
        p.update(given=first,surname=last,name=(first+' '+last).strip(),tradition=t)
        households[h].add(first)
        used[s,last,first]+=1
        used[s,'',first]+=1

if __name__=='__main__':
    import probe
    rows=probe.census()
    state=probe.generate(rows,1459)
    people=state['people']
    names={p['id']:p['name'] for p in people}
    assign(list(reversed(people)),rows)
    assert all(names[p['id']]==p['name'] for p in people)
    by_id={p['id']:p for p in people}
    for p in people:
        if p['parents']:
            assert p['surname']==by_id[p['parents'][0]]['surname']
    assert len({(p['home'],p['given']) for p in people})==len(people)
    print(len(people),'people',len(set(names.values())),'distinct full names',sum(map(len,registry().values())),'entries')
    with (ROOT/'benchmark'/'sample-roster.csv').open('w',newline='',encoding='utf8') as f:
        w=csv.writer(f);w.writerow(['id','location','household','age','name','tradition','role','parent1','parent2'])
        for p in people:w.writerow([p['id'],p['site'],p['home'],p['age'],p['name'],p['tradition'],p['role'],*(p['parents'] or ['',''])])
