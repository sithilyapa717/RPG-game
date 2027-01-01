from pathlib import Path
import math,csv
p=Path('fixes/Assets/Aldermere/Land/Editor/TownLayout.cs')
s=Path('audit/PreSpacing.txt').read_text(encoding='utf-8-sig')
vals={}
for r in list(csv.reader(open('shape/after.csv')))[1:]:
 m=r[1]
 if m.startswith(('Row','Yard','Passage')):continue
 if m.startswith('SmallHome'):m='SmallHome'
 vals[m]=[math.ceil(float(x)*100)/100 for x in r[-4:]]
cases=[]
for m,vs in vals.items():
 if m=='Pasture':vs=[14.25,14.25,12.25,12.25]
 cases.append(f'                        case "{m}": l={vs[0]}; r={vs[1]}; b={vs[2]}; f={vs[3]}; break;')
fix=Path('audit/Spacing.txt').read_text(encoding='utf-8-sig').replace("BOUNDS","\n".join(cases)).replace("sealed class Run","internal sealed class Run")
s=s[:s.index("        /// A side")]+fix+s[s.index("        public sealed class Lot"):]
s=s.replace("public int Ends = 3;","public int Ends = 3; internal Run Group;").replace('Homes(); Ends();','passages.Clear(); Homes();').replace('Yards(); Wall();','Separate(); Yards(); Wall();')
s=s.replace('Stall(-52, -25.5f','Stall(-52, -24.5f')
s=s.replace('if (way != null) { float off','''put.Group = before?.Group ?? way?.Group ?? new Run();
                        if (way != null) { before=way; float off''').replace('Piece("PassageArch", a[0] + du * m + nu * off, a[1] + dv * m + nv * off, face, 1);','''passages.Add(new Lot { Id="arch:"+passages.Count, Model="PassageArch", Group=put.Group, U=a[0]+du*m+nu*off, V=a[1]+dv*m+nv*off, Face=face, Hx=1.5f, Hz=5 });''')
s=s.replace('before.Ends &= side > 0 ? ~1 : ~2; put.Ends &= side > 0 ? ~2 : ~1;', 'before.Ends &= side > 0 ? ~2 : ~1; put.Ends &= side > 0 ? ~1 : ~2;')
p.write_text(s)
