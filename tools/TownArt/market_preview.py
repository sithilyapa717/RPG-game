"""Offline layout check from the street mode export, using the packed kit."""
from pathlib import Path
import csv, math, bpy
from mathutils import Vector
root=Path(__file__).resolve().parent
scene=bpy.context.scene
mats=[bpy.data.materials[n] for n in ('Palette','PaletteBlue','PaletteGold','PaletteRed')]
originals={o.name:o for o in scene.objects if o.type=='MESH'}
for o in originals.values(): o.hide_render=True
def place(name,x,y,yaw,shade,scale=1):
    ob=originals[name].copy()
    scene.collection.objects.link(ob)
    ob.hide_render=False
    ob.location=(x,y,0)
    ob.scale=(scale,)*3
    ob.rotation_euler.z=math.radians(yaw)
    ob.material_slots[0].link='OBJECT'
    ob.material_slots[0].material=mats[shade]
for row in range(4):
    for col in range(6):
        x,z=col*16-40,row*16-24
        if abs(x)==abs(z)==8: continue
        kind='Forge' if (x,z)==(-24,8) else 'Inn' if (x,z)==(8,24) else 'House' if (row*5+col)%3==0 else 'Cottage'
        place(kind,x,z,0 if z>0 else 180,(row*5+col*3)%4)
place('Well',6,6,0,0)
for x,z,yaw,shade in [(-7,6,0,3),(-7,11,0,2),(7,-6,180,1),(-7,-6,180,0),(11,10,-90,2)]:
    place('Stall',x,z,yaw,shade)
with (root/'Street.csv').open(encoding='utf-8-sig') as source:
    rows=sorted(csv.DictReader(source),key=lambda r:float(r['x'])**2+(float(r['z'])+21)**2)
for i,r in enumerate(rows[:96]):
    place(['Villager','VillagerB','VillagerC'][int(r['model'])],float(r['x']),float(r['z']),i*137,int(r['palette']),float(r['scale']))
def plane(name,color):
    mat=bpy.data.materials.new(name)
    mat.use_nodes=True
    mat.node_tree.nodes.get("Principled BSDF").inputs["Base Color"].default_value=(*color,1)
    return mat
def floor(mat,x,y,w,h,z):
    bpy.ops.mesh.primitive_plane_add(size=1,location=(x,y,z))
    obj=bpy.context.object
    obj.scale=(w,h,1)
    obj.data.materials.append(mat)
grass=plane('Meadow',(.16,.245,.098))
path=plane('Road',(.41,.29,.17))
floor(grass,0,0,300,300,-.04)
for x in range(-48,49,16): floor(path,x,0,4 if x else 6,76,-.03)
for y in range(-32,33,16): floor(path,0,y,108,4 if y else 6,-.02)
floor(path,0,0,28,28,-.01)
cam=scene.camera
cam.location=(13,-31,22)
cam.rotation_euler=(Vector((0,0,1))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=48
scene.render.resolution_x=1440
scene.render.resolution_y=880
scene.render.filepath=str(root/'Market.png')
bpy.ops.render.render(write_still=True)
