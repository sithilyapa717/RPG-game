"""Compare the conservative oriented bounds of every pair after CSV rounding."""
import math, csv, sys, collections
class Box:
    def __init__(self,row,plot=False):
        self.id,self.model,*values=row
        x,z,self.face,hx,hz,ends,l,r,b,f=map(float,values)
        a=math.radians(self.face)
        c,s=math.cos(a),math.sin(a)
        self.axis=((c,-s),(s,c))
        self.hx=hx
        self.hz=hz
        self.pos=(x,z)
        self.ends=int(ends)
        if plot:l=r=hx;b=f=hz
        self.pad=l-hx,r-hx,b-hz,f-hz
        self.center=(x+(r-l)*c/2+(f-b)*s/2,z-(r-l)*s/2+(f-b)*c/2)
        self.rad=((l+r)/2,(b+f)/2)
        self.radius=math.hypot(*self.rad)
    def span(self,x,z):
        (a,b),(c,d)=self.axis
        return self.rad[0]*abs(a*x+b*z)+self.rad[1]*abs(c*x+d*z)
    def joined(self,o):
        if not (self.model.startswith('Row') and o.model.startswith('Row')) or self.face!=o.face:return False
        x,z=o.pos[0]-self.pos[0],o.pos[1]-self.pos[1]
        (a,b),(c,d)=self.axis
        side=x*a+z*b
        return abs(abs(side)-self.hx-o.hx)<.002 and abs(x*c+z*d+o.hz-self.hz)<.002
    def overlap(self,o):
        dx,dz=self.center[0]-o.center[0],self.center[1]-o.center[1]
        if dx*dx+dz*dz > (self.radius+o.radius+3)**2:return -100
        return min(self.span(x,z)+o.span(x,z)-abs(dx*x+dz*z) for x,z in self.axis+o.axis)
def audit(path):
    rows=list(csv.reader(open(path,encoding='utf-8-sig')))[1:]
    boxes=[Box(r) for r in rows]
    plots=[Box(r,True) for r in rows]
    worst=collections.defaultdict(lambda:[0.,0.,0.,0.,0.])
    found=[]
    joined=0
    for i,a in enumerate(boxes):
        if a.model.startswith("Row"):
            data=worst[a.model[3]]
            for j,val in enumerate(a.pad):
                slot=4 if j<2 and not a.ends&(1<<j) else j
                data[slot]=max(data[slot],round(val,5))
        for k in range(i):
            b=boxes[k]; d=a.overlap(b)
            if d<-.002:continue
            join=a.joined(b)
            joined+=join
            if d>.002:
                found.append((a.id,b.id,a.model,b.model,round(plots[i].overlap(plots[k]),4),round(d,4),int(join)))
    print(path,len(boxes),'sites,',joined,'joined pairs,',len(found),'positive projections')
    for key,vals in sorted(worst.items()):print(key,*vals)
    with open(path+'.pairs.csv','w',newline='') as w:
        out=csv.writer(w)
        out.writerow(['a','b','modelA','modelB','ground','envelope','party'])
        out.writerows(found)
    singles=[row for row in found if row[-1]==0]
    print('nonparty',len(singles),'party',len(found)-len(singles))
    for row in sorted(singles,key=lambda v:-v[-2])[:24]:print(*row)
    print('302',[r for r in found if 'house:302' in r])
    return len(found)
if __name__=='__main__':sys.exit(int(bool(audit(sys.argv[1]))))
