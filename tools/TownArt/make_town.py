"""Original Aldermere town kit. Rebuild with Blender 5.3 in background mode."""
from pathlib import Path
from math import cos, sin, pi, ceil, tau, radians, atan
import random, struct, zlib, uuid, sys
import bpy
from mathutils import Vector, Matrix

src=Path(__file__).resolve().parent
out=src.parents[1]/'game/simulated/Assets/Aldermere/Land/Resources/TownArt'
out.mkdir(exist_ok=True,parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.unit_settings.scale_length=1
random.seed(807)

# Each swatch provides a flat local colour. Only clothing, awnings and tiles vary across atlases.
palette=dict(
    soot='322934', iron='495362', steel='8d9cab', silver='c5d1cf', brass='d59742', gilt='ffcc69',
    walnut='51302a', post='68432c', oak='95613a', pine='bd8952', wood='dba66e', plank='a77144',
    granite='5a5960', stone='807b78', cobble='a49b8c', mortar='c3b6a1', chalk='eee3c9', bone='f8edda',
    daub='e8c999', sand='d1a66b', clay='b46746', brick='8e5040', soil='493434', coal='28232a',
    glass='ffcd75', light='fff2a7', dark='3d5362', water='41979e', foam='93dad5', flame='ff5b1f',
    leaf='688148', grass='a3b64d', herb='426b50', apple='ca4333', berry='8b3e53', squash='e78329',
    skin='d89467', warm='bd714c', deep='925238', hair='4d2c24', flax='d59b52', rust='8f4026',
    boot='503931', hide='7d4a2c', belt='57372a', blush='ca7358', linen='e4d1ad', ink='252039',
    tile='427782', tile2='599899', tile3='315763', ridge='96cbc3', cloth='347373', trim='64aba3', shade='274f55')
variants={'Palette':'427782 599899 315763 96cbc3 347373 64aba3 274f55',
          'PaletteRed':'a74737 c45a36 7a3734 e48b53 b1423c de7244 7e3138',
          'PaletteGold':'a76c39 cb8d42 754733 e4bd65 c08828 ebb849 865134',
          'PaletteBlue':'425378 5e729a 303e5c 889cb6 455786 8496c0 303a63'}
def meta(file,fields):
    key=uuid.uuid5(uuid.NAMESPACE_URL,'aldermere/town-art/'+file.name).hex
    file.with_suffix(file.suffix+'.meta').write_text('fileFormatVersion: 2\nguid: '+key+'\n'+fields,encoding='utf8')
def png_chunk(tag,data):
    return struct.pack('>I',len(data))+tag+data+struct.pack('>I',zlib.crc32(tag+data))
for name,line in variants.items():
    rgb=palette.copy()
    rgb.update(zip(list(palette)[-7:],line.split()))
    cells=[bytes.fromhex(h) for h in rgb.values()]+[b'\0\0\0']*9
    rows=b''.join(b'\0'+b''.join(c*16 for c in cells[r*8:r*8+8]) for r in reversed(range(8)) for i in range(16))
    blob=b'\x89PNG\r\n\x1a\n'+png_chunk(b'IHDR',struct.pack('>2I5B',128,128,8,2,0,0,0))+png_chunk(b'IDAT',zlib.compress(rows))+png_chunk(b'IEND',b'')
    file=out/(name+'.png')
    file.write_bytes(blob)
    meta(file,'''TextureImporter:
  serializedVersion: 11
  mipmaps:
    enableMipMap: 0
    sRGBTexture: 1
  textureSettings:
    serializedVersion: 2
    filterMode: 0
    wrapU: 1
    wrapV: 1
  textureType: 0
  textureShape: 1
''')

# Geometry in Blender metres. Front of a shop is along -Y, local +Z in Unity.
vertices=[]; polygons=[]; swatches=[]
objects={}
def emit(points,faces,c):
    offset=len(vertices)
    vertices.extend(points)
    polygons.extend(tuple(k+offset for k in f) for f in faces)
    swatches.extend([list(palette).index(c)]*len(faces))
def box(p,d,c,R=None):
    R=R if R is not None else Matrix.Identity(3)
    corners=[Vector(p)+R@Vector((x*d[0]*.5,y*d[1]*.5,z*d[2]*.5)) for z in (-1,1) for x,y in ((-1,-1),(1,-1),(1,1),(-1,1))]
    emit(corners,[(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],c)
def beam(a,b,t,c,w=None):
    a,b=Vector(a),Vector(b)
    axis=b-a
    box((a+b)*.5,(t,w or t,axis.length),c,axis.to_track_quat('Z','Y').to_matrix())
def tube(a,b,r,c,n=8,end=None):
    a,b=Vector(a),Vector(b)
    R=(b-a).to_track_quat('Z','Y').to_matrix()
    pts=[p+R@Vector((radius*cos(tau*i/n),radius*sin(tau*i/n),0)) for p,radius in [(a,r),(b,r if end is None else end)] for i in range(n)]
    emit(pts,[tuple(reversed(range(n))),tuple(range(n,n*2))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)],c)
def lathe(x,y,levels,c,n=8):
    pts=[(x+rx*cos(tau*(i+.5)/n),y+ry*sin(tau*(i+.5)/n),z) for z,rx,ry in levels for i in range(n)]
    m=len(pts)-n
    faces=[tuple(reversed(range(n))),tuple(range(m,m+n))]
    faces.extend((j+i,j+(i+1)%n,j+n+(i+1)%n,j+n+i) for j in range(0,m,n) for i in range(n))
    emit(pts,faces,c)
def roundel(x,y,z,r,c,n=7):
    lathe(x,y,[(z+r*h,r*s,r*s) for h,s in [(-.9,.45),(-.35,1),(.35,1),(.9,.45)]],c,n)
def save(name,maxx,maxy):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(vertices,[],polygons)
    assert not mesh.validate() and len(mesh.polygons)==len(swatches),name
    uv=mesh.uv_layers.new(name='PaletteUV')
    for face,idx in zip(mesh.polygons,swatches):
        for i,j in enumerate(face.loop_indices):
            angle=tau*i/len(face.loop_indices)
            uv.data[j].uv=((idx%8+.5+.21*cos(angle))/8,(idx//8+.5+.21*sin(angle))/8)
    mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    assert all(abs(v.co.x)<=maxx*.5+.01 and abs(v.co.y)<=maxy*.5+.01 for v in mesh.vertices),(name,obj.dimensions[:])
    assert all(p.area>1e-9 for p in mesh.polygons)
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    bpy.context.view_layer.objects.active=obj
    file=out/(name+'.fbx')
    bpy.ops.export_scene.fbx(filepath=str(file),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',
        apply_scale_options='FBX_SCALE_UNITS',bake_space_transform=True,bake_anim=False,use_triangles=True,add_leaf_bones=False)
    meta(file,'''ModelImporter:
  serializedVersion: 21100
  materials:
    materialImportMode: 0
  meshes:
    globalScale: 1
    useFileUnits: 1
    useFileScale: 1
    addColliders: 0
    weldVertices: 1
    importCameras: 0
    importLights: 0
    fileIdsGeneration: 2
  tangentSpace:
    normalImportMode: 0
    tangentImportMode: 3
  importAnimation: 0
  animationType: 0
''')
    print(name,tuple(round(v,3) for v in obj.dimensions),len(mesh.loop_triangles),'triangles')
    objects[name]=obj
    vertices.clear(); polygons.clear(); swatches.clear()
def barrel(x,y,z=0,s=1):
    lathe(x,y,[(z+s*h,s*r,s*r) for h,r in [(0,.28),(.4,.33),(.8,.28)]],'oak',10)
    for h,r in [(.1,.31),(.69,.31),(.4,.34)]:
        tube((x,y,z+s*h),(x,y,z+s*(h+.05)),r*s,'iron',10)
    tube((x,y,z+s*.799),(x,y,z+s*.81),.26*s,'pine',10)
def lantern(x,y,z):
    box((x,y,z),(.19,.22,.32),'light')
    for s in (-1,1):
        box((x,y,z+s*.16),(.24,.26,.06),'iron')
        box((x+s*.08,y-.11,z),(.025,.02,.32),'brass')
    tube((x,y,z+.18),(x,y,z+.31),.16,'iron',4,.04)
    tube((x,y,z+.29),(x,y,z+.45),.024,'iron')
def flowers(x,y,z):
    box((x,y,z),(.95,.24,.2),'pine')
    for i in range(7):
        px=x+(i-3)*.125
        pz=z+.15+random.random()*.09
        roundel(px,y,pz,.106,'leaf' if i%2 else 'grass',5)
        if i%2==0: roundel(px,y-.05,pz+.09,.075,'apple' if i%4 else 'bone',5)

def door(x,y):
    box((x,y,.17),(1.62,.82,.3),'stone')
    box((x,y-.04,1.28),(1.35,.19,2.26),'walnut')
    for i in range(6):
        box((x+(i-2.5)*.17,y-.15,1.31),(.161,.085,1.99),'oak' if i%2 else 'plank')
    for z in (.54,1.88):
        box((x,y-.214,z),(1.06,.052,.103),'iron')
        for side in (-1,1): roundel(x+side*.4,y-.26,z,.044,'brass',5)
    roundel(x+.33,y-.245,1.15,.078,'gilt')
    box((x,y-.12,2.43),(1.55,.26,.17),'post')
    box((x-.85,y-.19,2.42),(.09,.49,.1),'walnut')
    lantern(x-.85,y-.39,1.94)
def window(x,y,z,planter=False):
    box((x,y,z),(.94,.14,1.19),'walnut')
    box((x,y-.08,z),(.77,.07,1.04),'glass')
    box((x,y-.14,z),(.07,.08,1.12),'post')
    box((x,y-.14,z+.08),(.85,.08,.065),'post')
    box((x,y-.08,z-.65),(1.21,.34,.13),'pine')
    for s in (-1,1):
        box((x+.585*s,y-.06,z),(.235,.135,1.11),'cloth')
        for h in (-.39,.39): box((x+.585*s,y-.13,z+h),(.25,.06,.07),'brass')
    if planter: flowers(x,y-.23,z-.57)
def roof(x,y,w,d,eave,peak):
    # A plaster gable with end timbers and alternating courses of fired tiles.
    pts=[(x+dx,y+dy,z) for dy in (-d,d) for dx,z in ((-w,eave),(w,eave),(0,peak))]
    emit(pts,[(0,1,2),(5,4,3),(0,3,4,1),(1,4,5,2),(2,5,3,0)],'daub')
    for sy in (-1,1):
        py=y+sy*(d+.055)
        box((x,py,(eave+peak)*.5),(.15,.17,peak-eave),'post')
        for s in (-1,1):
            beam((x+s*w,py,eave),(x,py,peak),.18,'walnut')
            beam((x+s*w*.69,py,eave),(x,py,eave+(peak-eave)*.46),.13,'post')
    slope=(peak-eave)/w
    tiles=ceil((w+.33)/.45)
    for s in (-1,1):
        R=Matrix.Rotation(s*atan(slope),3,'Y')
        for n in range(tiles):
            dx=(w+.32)/tiles*(n+.5)
            length=(w+.32)/tiles*(1+slope*slope)**.5
            box((x+dx*s,y,peak+.125-dx*slope),(length+.045,2*d+.76,.16),'tile' if n%2 else 'tile2',R)
            box((x+(dx+(w+.32)/tiles*.47)*s,y,peak+.125-(dx+(w+.32)/tiles*.47)*slope),(.07,2*d+.8,.19),'tile3',R)
        for sy in (-1,1):
            py=y+(d+.4)*sy
            beam((x,py,peak+.11),(x+s*(w+.38),py,eave-.38*slope+.11),.18,'walnut')
        box((x+s*(w+.3),y,eave-.35*slope),(0.17,2*d+.88,.22),'post')
    tube((x,y-d-.49,peak+.18),(x,y+d+.49,peak+.18),.173,'tile3')
    for s in (-1,1): roundel(x,y+s*(d+.46),peak+.18,.174,'brass')
def base(x,y,w,d,levels=1,frontdoor=0,flue=True):
    eave=3*levels+.3
    box((x,y,.075),(2*w+.16,2*d+.16,1.05),'granite')
    box((x,y,eave*.5+.18),(2*w,2*d,eave-.36),'daub')
    for i in range(ceil(w*2)):
        width=w*2/ceil(w*2)
        box((x-w+(i+.5)*width,y-d-.09,.28),(width-.03,.14,.48),random.choice(['stone','cobble','stone']))
    for i in range(levels+1):
        box((x,y,3*i+.59 if i==0 else 3*i+.2),(2*w+.22,2*d+.21,.18),'post')
    for s in (-1,1):
        for t in (-1,1): box((x+s*w,y+t*d,eave*.5),(.22,.23,eave),'walnut')
        for k in range(levels):
            low=.61+k*3
            for u in (-1,1):
                beam((x+s*w,y+u*d,low+.4),(x+s*w,y+u*d*.52,low+2.5),.15,'post')
            box((x+s*w,y,low+1.24),(.18,.2,2.46),'post')
            for u in (-1,1):
                py=y+u*d*.49
                box((x+s*(w+.05),py,low+1.12),(.14,.96,1.14),'post')
                box((x+s*(w+.12),py,low+1.12),(.06,.77,.93),'dark')
                for dz in (-.22,.21):
                    box((x+s*(w+.16),py,low+1.12+dz),(.05,.79,.07),'oak')
    front=y-d
    for s in (-1,1):
        px=x+frontdoor+s*.98
        box((px,front,eave*.5),(.14,.17,eave),'walnut')
        for k in range(levels):
            beam((x+s*(w-.06),front,2.36+k*3),(x+s*(w-.85),front,3.15+k*3),.14,'post')
    door(x+frontdoor,front)
    for k in range(levels):
        for s in (-1,1):
            if abs(w*.65*s-frontdoor)>1.37 or k:
                window(x+w*.65*s,front,1.7+k*3,(k==0 and s>0) or (k>0 and s<0))
        if k: window(x,front,1.7+k*3)
    peak=eave+w*.77
    roof(x,y,w,d,eave,peak)
    if flue:
        px,py=x+w*.56,y+d*.33
        box((px,py,peak-.74),(.64,.65,2.8),'brick')
        for i in range(4): box((px,py,peak+.48-i*.37),(.69,.72,.115),'stone')
        box((px,py,peak+.74),(.83,.84,.22),'cobble')
        box((px,py,peak+.866),(.55,.53,.055),'soot')
def awning(x,y,width,depth,z,c='cloth'):
    strips=9
    a=width/strips
    for i in range(strips):
        px=x+(i-(strips-1)*.5)*a
        shade=c if i%2==0 else 'linen'
        box((px,y-depth*.5,z-.19),(a+.004,(depth*depth+.4**2)**.5,.07),shade,Matrix.Rotation(atan(.4/depth),3,'X'))
        box((px,y-depth,z-.5),(a-.01,.06,.25),shade)
        emit([(px-a*.49,y-depth-.032,z-.625),(px,y-depth-.032,z-.75),(px+a*.49,y-depth-.032,z-.625)],[(0,1,2)],shade)
    for s in (-1,1):
        box((x+s*(width*.5-.12),y-depth+.1,(z-.42)*.5),(.13,.14,z-.42),'post')
def hanging(x,y,z,symbol):
    box((x,y,z),(.12,.92,.14),'walnut')
    box((x,y-.36,z-.7),(.95,.18,.93),'brass')
    box((x,y-.465,z-.7),(.82,.05,.8),'shade')
    for s in (-1,1): box((x+s*.26,y-.36,z-.13),(.042,.05,.35),'iron')
    if symbol=='inn':
        box((x-.07,y-.515,z-.72),(.34,.05,.43),'gilt')
        box((x+.16,y-.515,z-.72),(.13,.04,.23),'gilt')
        for i in range(3): roundel(x-.17+i*.14,y-.53,z-.49,.09,'bone',5)
    else:
        beam((x-.21,y-.515,z-.99),(x+.13,y-.515,z-.49),.076,'pine')
        box((x+.085,y-.54,z-.58),(.4,.063,.155),'silver',Matrix.Rotation(.61,3,'Y'))
base(0,.18,2.72,2.53)
barrel(-2.22,-2.93,s=.87)
save('Cottage',7,7)
base(0,.24,3.2,2.84,2)
awning(0,-2.61,2.39,1.07,3.04)
barrel(-2,-3.34)
barrel(-2.6,-3.42,s=.78)
save('House',8,8)
base(0,.45,4.63,3.62,2)
awning(0,-3.24,4.15,1.45,3.13)
hanging(3.85,-3.7,3.09,'inn')
for px in (-3.5,-2.8,2.63):
    barrel(px,-4.19,s=random.uniform(.81,1.07))
box((0,-3.76,.105),(3.7,1.23,.21),'stone')
for s in (-1,1):
    for z in (4.12,5.61): box((s*3.67,-3.34,z),(.55,.06,.11),'brass')
    box((s*3.67,-3.3,4.9),(.51,.08,1.52),'cloth')
    box((s*3.67,-3.37,4.92),(.25,.05,.25),'gilt',Matrix.Rotation(pi*.25,3,'Y'))
save('Inn',11,10)

base(-1.94,.45,2.47,2.84)
# Open-sided forge, hooded brick hearth, canopy, anvil, hammer and water trough
box((2.44,.33,-.1),(4.49,6.42,.41),'granite')
for side in (-1,1):
    for i in (1.23,4.35):
        box((i,side*2.53,1.55),(.22,.22,3.1),'post')
    beam((4.28,side*2.53,2.4),(3.25,side*2.53,3.2),.16,'walnut')
for i in range(8):
    box((.71+i*.54,.13,3.83-i*.109),(.59,6.32,.17),'tile' if i%2 else 'tile3',Matrix.Rotation(.19,3,'Y'))
box((2.45,1.6,1.1),(2.18,1.25,2.15),'brick')
box((2.45,.91,1.19),(1.57,.15,1.35),'soot')
box((2.45,.69,.64),(2.05,.81,.39),'stone')
for i in range(9):
    px=1.86+.15*i
    tube((px,.66,.84),(px+.02,.67,1.02+random.random()*.57),.105,'flame',5,.02)
    tube((px,.53,.84),(px,.53,1.1+random.random()*.19),.068,'glass',5,.019)
lathe(2.45,1.6,[(2.09,1.49,.92),(2.92,.74,.62),(5.72,.74,.62)],'granite',6)
for h in (4.55,5.47,5.69): tube((2.45,1.6,h),(2.45,1.6,h+.14),.78,'stone',6)
tube((2.61,-1.81,.12),(2.61,-1.81,.79),.38,'oak')
for h in (.28,.68): tube((2.61,-1.81,h),(2.61,-1.81,h+.07),.401,'iron')
box((2.61,-1.81,.84),(.67,.51,.13),'iron')
box((2.61,-1.81,1.02),(.34,.37,.26),'steel')
box((2.61,-1.81,1.18),(.88,.41,.14),'iron')
tube((3,-1.81,1.18),(3.45,-1.81,1.24),.105,'iron',6,.01)
box((2.5,-1.81,1.34),(.15,.37,.18),'steel')
tube((2.51,-1.81,1.34),(2.94,-1.81,1.29),.039,'oak')
barrel(4.13,-.73,s=1.1)
barrel(4.12,.02,s=.89)
hanging(.84,-3,3.2,'forge')
save('Forge',10,9)
awning(0,1.28,3.82,2.53,2.78)
for x in (-1.77,1.77):
    box((x,1.21,1.39),(.14,.15,2.78),'oak')
box((0,-.58,.49),(3.35,1.02,.94),'post')
for i in range(14):
    box(((i-6.5)*.232,-1.1,.5),(.22,.06,.85),'pine' if i%3 else 'plank')
for i in (-1,0,1):
    x=i*1.08
    box((x,-.58,.99),(1.06,1.03,.19),'pine')
    box((x,-.58,1.085),(.99,.89,.05),'soil')
    for j in range(4):
        for k in range(3):
            roundel(x+(j-1.5)*.217,-.58+(k-1)*.226,1.223+random.uniform(-.028,.035),.132,['squash','apple','grass'][i],6)
barrel(1.15,.76,s=.9)
lantern(-1.54,-1.24,1.89)
save('Stall',4,3)
for row in range(3):
    for i in range(12):
        a=(i+row*.5)*tau/12
        box((.89*cos(a),.89*sin(a),.13+.27*row),(.34,.466,.254),random.choice(['stone','cobble','mortar']),Matrix.Rotation(a,3,'Z'))
tube((0,0,.26),(0,0,.56),.775,'water',16)
for side in (-1,1):
    x=1.16*side
    box((x,0,1.19),(.176,.22,2.38),'post')
    beam((x,0,1.92),(x-side*.57,0,2.55),.104,'oak')
    box((.64*side,0,2.73),(1.62,2.32,.14),'tile',Matrix.Rotation(side*.49,3,'Y'))
    for sy in (-1,1): beam((0,sy*1.16,3.081),(1.364*side,sy*1.16,2.34),.119,'walnut')
tube((-1.36,0,1.71),(1.36,0,1.71),.098,'oak')
for i in range(9): tube((-.21+.047*i,0,1.71),(-.17+.047*i,0,1.71),.139,'pine')
tube((0,-.11,1.71),(0,-.11,.97),.026,'pine')
barrel(0,-.11,.88,s=.48)
box((1.34,0,1.55),(.07,.09,.41),'iron')
tube((1.32,0,1.37),(1.49,0,1.37),.05,'oak')
save('Well',3,3)

def villager(style):
    skin=['skin','warm','deep'][style]
    hair=['hair','rust','flax'][style]
    # Boots, leggings, tapered bodice, belt pouch, cuffs and cape.
    for sign in (-1,1):
        x=sign*.105
        tube((x,0,.18),(x,0,.88),.081,'dark',6,.108)
        box((x,-.044,.073),(.165,.267,.146),'boot')
        tube((x,0,.09),(x,0,.35),.091,'boot',6,.098)
        tube((x,0,.32),(x,0,.368),.104,'hide',6)
    lathe(0,0,[(.29 if style==1 else .695,.279 if style==1 else .237,.192),(.92,.177,.135),(1.198,.219,.147),(1.303,.183,.12)],'cloth')
    lathe(0,0,[(.89,.211,.166),(.98,.205,.159)],'belt')
    box((0,-.154,.94),(.114,.042,.071),'brass')
    box((-.151,-.115,.88),(.127,.082,.144),'hide')
    if style==2: box((0,-.146,1.115),(.247,.037,.278),'hide')
    if style==1: box((0,-.177,.65),(.255,.045,.43),'linen',Matrix.Rotation(-.095,3,'X'))
    for sign in (-1,1):
        a=(.2*sign,0,1.245); b=(.263*sign,.012,1.02); c=(.269*sign,-.072,.856)
        tube(a,b,.094,'trim',6,.077)
        tube(b,c,.074,'linen',6,.062)
        tube(c,(.269*sign,-.092,.819),.073,'hide',6)
        roundel(.269*sign,-.103,.766,.068,skin,6)
    tube((0,0,1.24),(0,0,1.46),.108,skin)
    lathe(0,0,[(1.237,.232,.17),(1.314,.181,.148),(1.342,.122,.119)],'shade')
    roundel(.088,-.145,1.271,.035,'gilt',5)
    lathe(0,0,[(1.355,.1,.094),(1.437,.169,.159),(1.614,.17,.159),(1.672,.121,.11)],skin)
    lathe(0,0,[(1.591,.184,.176),(1.69,.172,.158),(1.745,.085,.08)],hair)
    box((0,.119,1.509),(.244,.103,.233),hair)
    for sign in (-1,1):
        box((sign*.065,-.151,1.515),(.03,.017,.042),'ink')
        box((sign*.067,-.15,1.565),(.054,.017,.018),hair)
        roundel(sign*.158,.015,1.472,.034,skin,5)
        box((sign*.144,.007,1.556),(.049,.178,.157),hair)
    box((0,-.161,1.467),(.038,.036,.05),skin)
    box((0,-.142,1.417),(.061,.021,.015),'boot')
    if style==0:
        tube((0,0,1.628),(0,0,1.678),.232,'shade',10)
        tube((0,0,1.671),(0,0,1.75),.186,'cloth',10,.104)
        tube((0,0,1.662),(0,0,1.69),.195,'brass',10)
    if style==1:
        for sign in (-1,1): tube((sign*.154,.09,1.56),(sign*.176,.106,1.15),.065,hair,6,.039)
        tube((0,0,1.623),(0,0,1.654),.187,'trim')
    if style==2:
        lathe(0,-.062,[(1.263,.055,.086),(1.402,.151,.131),(1.449,.158,.122)],hair)
        box((0,-.186,1.412),(.08,.023,.019),'boot')
for style,name in enumerate(['Villager','VillagerB','VillagerC']):
    villager(style)
    save(name,.7,.5)

# Load exported files, compare dimensions and check UVs before producing a contact sheet.
for name,original in objects.items():
    before=set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(out/(name+'.fbx')),use_anim=False)
    imported=list(set(bpy.data.objects)-before)
    assert len(imported)==1
    obj=imported[0]
    bpy.context.view_layer.update()
    p=[obj.matrix_world@Vector(v) for v in obj.bound_box]
    extents=[max(v[k] for v in p)-min(v[k] for v in p) for k in range(3)]
    assert all(abs(a-b)<.002 for a,b in zip(extents,original.dimensions)),(name,extents,original.dimensions[:])
    uvs=obj.data.uv_layers.active
    assert uvs and len(uvs.data)>0 and all(0<x<1 for pair in uvs.data for x in pair.uv)
    bpy.data.objects.remove(obj,do_unlink=True)
print('FBX round-trip OK, scales and UVs preserved.')
if '--preview' in sys.argv:
    mats=[]
    for name in variants:
        mat=bpy.data.materials.new(name)
        mat.use_nodes=True
        img=bpy.data.images.load(str(out/(name+'.png')))
        img.pack()
        tex=mat.node_tree.nodes.new('ShaderNodeTexImage')
        tex.image=img
        bsdf=mat.node_tree.nodes.get('Principled BSDF')
        bsdf.inputs['Roughness'].default_value=.93
        mat.node_tree.links.new(tex.outputs['Color'],bsdf.inputs['Base Color'])
        mats.append(mat)
    # Place the models on a stage for the report. Villagers enlarged for clarity.
    positions={'Forge':(-10,6,0,1),'Inn':(2,7,1,1),'House':(12,6,3,1),
               'Cottage':(-10,-7,2,1),'Well':(-3.5,-7,0,1.45),'Stall':(2.9,-7,1,1.5),
               'Villager':(8,-5,0,2.6),'VillagerB':(10.5,-5,3,2.6),'VillagerC':(13,-5,2,2.6)}
    for name,o in objects.items():
        x,y,m,s=positions[name]
        o.data.materials.append(mats[m])
        o.location=(x,y,0)
        o.scale=(s,s,s)
        o.rotation_euler[2]=.41 if x<0 else -.36
    bpy.ops.mesh.primitive_plane_add(size=300,location=(0,0,-.01))
    ground=bpy.data.materials.new('Stage')
    ground.diffuse_color=(.45,.48,.37,1)
    bpy.context.object.data.materials.append(ground)
    bpy.ops.object.camera_add(location=(0,-52,26))
    camera=bpy.context.object
    camera.data.type='ORTHO'
    camera.data.ortho_scale=39
    camera.rotation_euler=(Vector((0,0,4.2))-camera.location).to_track_quat('-Z','Y').to_euler()
    scene.camera=camera
    bpy.ops.object.light_add(type='SUN',location=(0,-10,22))
    sun=bpy.context.object
    sun.data.energy=2.6
    sun.rotation_euler=(radians(49),radians(-19),radians(-5))
    sun.data.angle=radians(8)
    scene.world=bpy.data.worlds.new('Soft sky')
    scene.world.color=(.9,.93,1.04)
    scene.view_settings.view_transform='AgX'
    scene.view_settings.look='AgX - Medium High Contrast'
    scene.render.engine='CYCLES'
    scene.cycles.samples=10
    scene.cycles.max_bounces=3
    scene.cycles.use_denoising=True
    scene.render.resolution_x=1360
    scene.render.resolution_y=800
    scene.render.resolution_percentage=100
    scene.render.filepath=str(src/'TownPreview.png')
    # Save on request. Source meshes keep the metre-scale coordinates used in FBX.
    if '--blend' in sys.argv:
        bpy.context.preferences.filepaths.save_version=0
        bpy.ops.wm.save_as_mainfile(filepath=str(src/'TownKit.blend'),compress=True)
    bpy.ops.render.render(write_still=True)
