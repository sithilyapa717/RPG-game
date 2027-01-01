#!/usr/bin/env python3
"""Moves village benches that stand in front of a house door to the nearest free place. clear_doors.py <Estate folder> [write]"""
import csv, math, sys
from collections import defaultdict
folder = sys.argv[1]; write = len(sys.argv) > 2
lines = open(folder + '/buildings.csv', newline='').read().split('\n'); head = lines[0].split(',')
nodes = {(r['area'], r['id']): (float(r['east']), float(r['north'])) for r in csv.DictReader(open(folder + '/streets.csv'))}
links = defaultdict(list)
for r in csv.DictReader(open(folder + '/links.csv')):
    if (r['area'], r['from']) in nodes and (r['area'], r['to']) in nodes: links[r['area']].append((nodes[r['area'], r['from']], nodes[r['area'], r['to']], float(r['width']) / 2))
areas = defaultdict(list)
for i, l in enumerate(lines[1:], 1):
    if l.strip(): v = l.rstrip('\r').split(','); areas[v[0]].append(dict(line=i, id=v[1], role=v[3], e=float(v[5]), n=float(v[6]), t=math.radians(float(v[7])), hx=float(v[8]), hz=float(v[9])))
def local(s, e, n): de, dn = e - s['e'], n - s['n']; f = (math.sin(s['t']), math.cos(s['t'])); return de * f[1] - dn * f[0], de * f[0] + dn * f[1]
def at(s, x, z): f = (math.sin(s['t']), math.cos(s['t'])); return s['e'] + f[1] * x + f[0] * z, s['n'] - f[0] * x + f[1] * z
def outline(s, grow): return [at(s, x * (s['hx'] + grow), z * (s['hz'] + grow)) for x in (-1, -.5, 0, .5, 1) for z in (-1, 0, 1)]
DOORS = {'home', 'barn', 'store', 'temple', 'tavern', 'smith', 'lodge', 'clinic', 'cook', 'school', 'hall', 'office', 'mill', 'court', 'alms', 'carpenter', 'weaver', 'stall'}
OPEN = {'field', 'pasture', 'green', 'ground', 'lot', 'gate'}
def door(s, b):  # does the bench stand within the way out of this house?
    for k in range(3, 29): 
        p = at(s, 0, s['hz'] + k * .1); x, z = local(b, *p)
        if abs(x) < b['hx'] + .65 and abs(z) < b['hz'] + .65: return True
    return False
def far(a, b, p): dx, dy = b[0] - a[0], b[1] - a[1]; q = dx * dx + dy * dy; t = 0 if q == 0 else max(0, min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / q)); return math.hypot(a[0] + dx * t - p[0], a[1] + dy * t - p[1])
moved = left = 0
for area, sites in areas.items():
    for b in [s for s in sites if s['role'] == 'bench']:
        if not any(s['role'] in DOORS and door(s, b) for s in sites): continue
        best = None; old = b['e'], b['n'], b['t']
        for r in [x * .25 for x in range(1, 49)]:
            for step in range(24):
                a = step * math.pi / 12; 
                for turn in (0, math.pi / 2, math.pi, -math.pi / 2):
                    b['e'], b['n'], b['t'] = old[0] + math.sin(a) * r, old[1] + math.cos(a) * r, old[2] + turn
                    if any(s['role'] in DOORS and door(s, b) for s in sites): continue
                    near = [s for s in sites if s is not b and s['role'] not in OPEN and math.hypot(s['e'] - b['e'], s['n'] - b['n']) < 30]
                    pts = outline(b, .35) + [at(b, x, z) for x in (-.5, .5) for z in (.9, 1.5)]  # whoever sits down there needs room in front
                    if any(abs(x) < s['hx'] + .45 and abs(z) < s['hz'] + .45 for s in near for x, z in (local(s, *p) for p in pts)): continue
                    if any(abs(x) < b['hx'] + .8 and abs(z) < b['hz'] + 1.2 for s in near if s['role'] in ('well', 'bench', 'stall') for x, z in (local(b, *p) for p in outline(s, 0))): continue
                    if any(far(l[0], l[1], p) < l[2] - .2 for l in links[area] for p in outline(b, 0)): continue
                    best = r, b['e'], b['n'], b['t']; break
                if best: break
            if best: break
        if not best: b['e'], b['n'], b['t'] = old; left += 1; print('no place', area, b['id']); continue
        _, b['e'], b['n'], b['t'] = best; moved += 1; v = lines[b['line']].rstrip('\r').split(','); v[5], v[6], v[7] = f"{b['e']:.3f}".rstrip('0').rstrip('.'), f"{b['n']:.3f}".rstrip('0').rstrip('.'), f"{(math.degrees(b['t']) + 180) % 360 - 180:.3f}".rstrip('0').rstrip('.'); lines[b['line']] = ','.join(v) + ('\r' if lines[b['line']].endswith('\r') else ''); print(area, b['id'], f"{best[0]:.2f} m")
print(moved, 'benches moved,', left, 'left')
if write: open(folder + '/buildings.csv', 'w', newline='').write('\n'.join(lines))
