"""Original Final Day low-poly assets. Run in Blender through Blender Lab MCP.
Creates its own scene and exports; it never deletes the user's existing scene.
Coordinates in modelling helpers use Unity conventions: metres, Y up, Z forward.
"""
import bpy
import json
import math
from pathlib import Path
from mathutils import Vector

ROOT=Path(__file__).resolve().parents[1]
EXPORT=ROOT/'Assets/FinalDay/Art/BlenderModels'
SOURCE=ROOT/'SourceArt'
EXPORT.mkdir(parents=True,exist_ok=True)
scene=bpy.data.scenes.new('FinalDay Art Pack v02')
bpy.context.window.scene=scene
scene.unit_settings.system='METRIC'
scene.unit_settings.scale_length=1
palette={
 'wood':(.39,.26,.16), 'metal':(.33,.40,.43), 'dark':(.11,.15,.16),
 'cream':(.92,.88,.72), 'medical':(.75,.19,.16), 'orange':(.95,.56,.20),
 'skin':(.68,.48,.33), 'jacket':(.23,.43,.45), 'pants':(.20,.25,.29),
 'zombie':(.49,.59,.36), 'mutant':(.62,.69,.29), 'blood':(.42,.14,.12),
 'safe':(.58,.76,.38), 'trim':(.33,.42,.39), 'roof':(.25,.31,.32),
 'bark':(.28,.22,.15), 'leaf':(.20,.34,.26)
}
mats={}
for name,rgb in palette.items():
 m=bpy.data.materials.new('FD_'+name)
 m.diffuse_color=(*rgb,1)
 m.use_nodes=True
 bs=m.node_tree.nodes.get('Principled BSDF')
 bs.inputs['Base Color'].default_value=(*rgb,1)
 bs.inputs['Roughness'].default_value=.73
 mats[name]=m

def xyz(v): return (v[0],-v[2],v[1])
def empty(name,parent=None,pos=(0,0,0)):
 o=bpy.data.objects.new(name,None); scene.collection.objects.link(o)
 o.empty_display_type='PLAIN_AXES'; o.empty_display_size=.06
 o.parent=parent; o.location=xyz(pos)
 return o

def finish(o,name,parent,pos,size,material,bevel=0):
 o.name=name; o.parent=parent; o.location=xyz(pos)
 o.scale=(size[0],size[2],size[1])
 o.data.materials.append(mats[material])
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 if bevel:
  mod=o.modifiers.new('Small edge bevel','BEVEL'); mod.width=bevel; mod.segments=1
  bpy.ops.object.modifier_apply(modifier=mod.name)
 for face in o.data.polygons: face.use_smooth=False
 return o

def box(parent,name,pos,size,material,bevel=.012):
 bpy.ops.mesh.primitive_cube_add(size=1)
 return finish(bpy.context.object,name,parent,pos,size,material,bevel)

def ico(parent,name,pos,size,material):
 bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.5)
 return finish(bpy.context.object,name,parent,pos,size,material)

def cylinder(parent,name,pos,radius,height,material):
 bpy.ops.mesh.primitive_cylinder_add(vertices=10,radius=radius,depth=height)
 return finish(bpy.context.object,name,parent,pos,(1,1,1),material)

def torso(parent,name,pos,width,height,depth,material):
 # Three eight-sided rings form a tapered waist, chest and shoulders.
 verts=[]
 corners=[(-.5,-.3),(-.3,-.5),(.3,-.5),(.5,-.3),(.5,.3),(.3,.5),(-.3,.5),(-.5,.3)]
 for y,sx,sz in [(-height*.5,.76,.82),(height*.18,1,1),(height*.5,.89,.87)]:
  verts.extend(xyz((x*width*sx,y,z*depth*sz)) for x,z in corners)
 faces=[tuple(reversed(range(8))),tuple(range(16,24))]
 for ring in range(2):
  for i in range(8):
   a=ring*8+i; b=ring*8+(i+1)%8; faces.append((a,b,b+8,a+8))
 mesh=bpy.data.meshes.new(name); mesh.from_pydata(verts,[],faces); mesh.update()
 o=bpy.data.objects.new(name,mesh); scene.collection.objects.link(o)
 o.parent=parent; o.location=xyz(pos); mesh.materials.append(mats[material])
 # Recalculate outward normals on the mesh, including the ring end caps.
 import bmesh
 bm=bmesh.new(); bm.from_mesh(mesh); bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces)); bm.to_mesh(mesh); bm.free()
 return o

def actor(name,kind):
 root=empty(name); zombie=kind!='survivor'; mutant=kind=='mutant'
 skin='mutant' if mutant else 'zombie' if zombie else 'skin'
 shirt='blood' if mutant else 'bark' if zombie else 'jacket'
 torso(root,'Fitted torso',(0,1.13,0),.59,.59,.39,shirt)
 torso(root,'Hips',(0,.77,0),.45,.20,.32,'pants')
 cylinder(root,'Neck',(0,1.46,0),.095,.16,skin)
 head=empty('Head',root,(0,1.63,.015))
 ico(head,'Skull',(0,0,0),(.34,.39,.32),skin)
 box(head,'Jaw',(0,-.10,.037),(.25,.12,.22),skin,.025)
 box(head,'Nose',(0,-.015,.16),(.07,.09,.075),skin,.015)
 for side in (-1,1):
  ico(head,'Ear',(side*.175,-.018,0),(.065,.13,.07),skin)
  box(head,'Brow',(side*.075,.071,.151),(.12,.035,.037),'dark',.006)
  box(head,'Eye socket',(side*.075,.025,.165),(.078,.045,.023),'dark',.005)
  box(head,'Eye',(side*.075,.025,.180),(.043,.025,.013),'orange' if zombie else 'cream',.002)
 box(head,'Mouth',(0,-.091,.157),(.125,.034,.018),'blood' if zombie else 'dark',.003)
 if zombie:
  for x in [-.038,0,.038]: box(head,'Tooth',(x,-.087,.172),(.024,.024,.012),'cream',.002)
  box(root,'Torn chest',(0,1.17,.205),(.23,.25,.018),skin,.005)
  for i in range(3): box(root,'Rib detail',(0,1.11+i*.06,.22),(.19,.021,.017),'cream',.003)
  box(root,'Torn pocket',(.19,1.14,.20),(.13,.15,.04),shirt)
 else:
  ico(head,'Cap crown',(0,.13,-.015),(.37,.20,.34),'trim')
  box(head,'Cap brim',(0,.12,.20),(.37,.035,.24),'trim',.014)
  for side in (-1,1):
   box(root,'Chest pocket',(side*.16,1.18,.197),(.18,.16,.055),'trim')
   box(root,'Backpack strap',(side*.17,1.17,-.22),(.065,.46,.055),'dark')
   box(root,'Vest strap',(side*.20,1.18,.205),(.045,.43,.03),'dark',.005)
  box(root,'Backpack',(0,1.14,-.29),(.43,.48,.21),'wood',.045)
  box(root,'Backpack flap',(0,1.37,-.31),(.46,.10,.24),'bark',.018)
  box(root,'Backpack pocket',(0,.99,-.413),(.29,.16,.05),'trim')
  for x in [-.12,.12]: box(root,'Backpack buckle',(x,1.20,-.415),(.05,.075,.027),'metal',.006)
  cylinder(root,'Water flask',(.31,1,-.27),.065,.26,'metal')
 box(root,'Utility belt',(0,.79,0),(.48,.08,.35),'dark',.01)
 box(root,'Belt buckle',(0,.79,.19),(.085,.065,.035),'metal',.005)
 for side,suffix in [(-1,'L'),(1,'R')]:
  leg=empty('Leg_'+suffix,root,(side*.145,.78,0))
  torso(leg,'Thigh',(0,-.20,0),.23,.39,.27,'pants')
  ico(leg,'Knee',(0,-.395,.025),(.205,.18,.235),'dark')
  torso(leg,'Shin',(0,-.56,-.01),.19,.32,.21,'pants')
  box(leg,'Boot',(0,-.725,.06),(.23,.15,.37),'dark',.032)
  box(leg,'Boot sole',(0,-.785,.065),(.24,.04,.38),'bark',.008)
  box(leg,'Boot tongue',(0,-.65,.13),(.12,.16,.045),'metal' if not zombie else 'blood',.005)
  arm=empty('Arm_'+suffix,root,(side*.325,1.36,0))
  ico(arm,'Shoulder',(0,-.035,0),(.27,.27,.30),shirt)
  torso(arm,'Upper arm',(side*.025,-.17,0),.20,.26,.22,shirt)
  ico(arm,'Elbow',(side*.04,-.31,.01),(.17,.17,.19),skin)
  torso(arm,'Forearm',(side*.055,-.44,.02),.18,.25,.19,skin if zombie else 'jacket')
  box(arm,'Wrist wrap',(side*.06,-.565,.02),(.17,.065,.17),'blood' if zombie else 'dark',.007)
  box(arm,'Hand',(side*.06,-.64,.045),(.17,.15,.17),skin if zombie else 'dark',.025)
  ico(arm,'Thumb',(side*.14,-.62,.09),(.07,.11,.09),skin)
  if zombie: box(arm,'Torn sleeve',(side*.02,-.27,.005),(.22,.06,.24),'blood',.008)
 if mutant:
  ico(root,'Shoulder growth',(-.37,1.42,-.01),(.61,.62,.53),'mutant')
  for i,(x,y,z) in enumerate([(-.55,1.56,.08),(-.27,1.67,.04),(-.47,1.28,.22),(-.31,1.51,-.22)]):
   ico(root,'Growth pustule',(x,y,z),(.17,.16,.15),'orange' if i%2 else 'blood')
  arm=next(o for o in root.children if o.name.startswith('Arm_L'))
  ico(arm,'Heavy forearm',(-.05,-.43,0),(.36,.40,.34),'mutant')
  for i in range(3):
   cone=cylinder(root,'Bone spike',(-.42+i*.14,1.72-i*.02,-.02),.035,.23,'cream')
   cone.rotation_euler[1]=(-.35+i*.28)
 return root

roots=[actor('FD_Survivor','survivor'),actor('FD_Infected','infected'),actor('FD_Mutant','mutant')]

root=empty('FD_Medkit'); roots.append(root)
box(root,'Case',(0,0,0),(.52,.30,.32),'cream',.035)
box(root,'Lid',(0,.145,0),(.53,.055,.33),'medical',.015)
for x in [-.14,.14]:
 box(root,'Metal clasp',(x,.015,.169),(.055,.095,.025),'metal',.004)
 box(root,'Handle base',(x,.20,0),(.045,.07,.05),'dark',.008)
box(root,'Carry handle',(0,.235,0),(.31,.045,.05),'dark',.012)
box(root,'Medical symbol horizontal',(0,.02,-.172),(.19,.055,.015),'medical',.003)
box(root,'Medical symbol vertical',(0,.02,-.173),(.055,.19,.016),'medical',.003)
for x in [-.23,.23]:
 for z in [-.13,.13]: box(root,'Corner protector',(x,-.10,z),(.075,.09,.075),'dark',.01)

root=empty('FD_Radio'); roots.append(root)
box(root,'Shockproof enclosure',(0,0,0),(.49,.34,.23),'orange',.035)
box(root,'Front face',(0,0,.124),(.44,.29,.025),'bark',.012)
box(root,'Speaker',(-.10,0,.145),(.20,.24,.025),'dark')
for i in range(6): box(root,'Speaker slat',(-.10,-.095+i*.038,.162),(.18,.012,.014),'metal',.003)
box(root,'Display',(.135,.065,.148),(.15,.085,.023),'safe',.008)
for x in [.10,.18]: ico(root,'Tuning dial',(x,-.070,.163),(.065,.065,.04),'cream')
cylinder(root,'Antenna',(.18,.36,-.04),.012,.48,'metal')
for x in [-.13,.13]: box(root,'Handle upright',(x,.22,0),(.035,.10,.045),'dark',.006)
box(root,'Top handle',(0,.265,0),(.28,.035,.045),'dark',.006)

root=empty('FD_SupplyCrate'); roots.append(root)
box(root,'Crate body',(0,0,0),(.9,.55,.65),'wood',.02)
for y in [-.21,-.035,.14]:
 for z in [-.334,.334]: box(root,'Wood plank',(0,y,z),(.86,.15,.026),'bark',.005)
for x in [-.35,.35]:
 for z in [-.354,.354]: box(root,'Steel band',(x,0,z),(.045,.61,.025),'metal',.004)
box(root,'Lid',(0,.29,0),(.94,.055,.69),'wood')
box(root,'Latch',(0,.035,.372),(.11,.15,.035),'dark',.006)
for x in [-.455,.455]: box(root,'Carry recess',(x,.07,0),(.025,.10,.25),'dark',.004)

root=empty('FD_AmmoBox'); roots.append(root)
box(root,'Ammo tin',(0,0,0),(.38,.23,.25),'trim',.018)
box(root,'Tin lid',(0,.12,0),(.40,.035,.27),'metal',.008)
box(root,'Orange label',(0,0,.13),(.20,.13,.012),'orange',.004)
for x in [-.10,0,.10]:
 cylinder(root,'Visible cartridge',(x,.17,0),.018,.10,'cream')

root=empty('FD_Workbench'); roots.append(root)
box(root,'Worktop',(0,.91,0),(1.8,.12,.8),'wood',.025)
for x in [-.72,.72]:
 for z in [-.28,.28]: box(root,'Leg',(x,.44,z),(.10,.88,.10),'metal')
box(root,'Lower shelf',(0,.20,0),(1.5,.065,.58),'bark')
box(root,'Tool board',(0,1.20,-.35),(1.70,.47,.05),'trim')
box(root,'Repair mat',(-.20,.98,.04),(.65,.025,.46),'dark',.004)
box(root,'Vise base',(.59,1.01,.08),(.28,.10,.22),'metal')
for x in [.48,.70]: box(root,'Vise jaw',(x,1.11,.08),(.05,.18,.24),'metal',.005)
for x in [-.6,-.3,0,.3]:
 box(root,'Hanging tool',(x,1.20,-.30),(.04,.26,.04),'metal',.003)
 box(root,'Tool grip',(x,1.14,-.30),(.07,.13,.055),'orange',.005)

root=empty('FD_Pistol'); roots.append(root)
box(root,'Slide',(0,.015,.11),(.09,.10,.31),'metal',.015)
box(root,'Barrel end',(0,.009,.272),(.055,.055,.022),'dark',.01)
box(root,'Grip',(0,-.10,.005),(.075,.18,.105),'dark',.013)
box(root,'Frame',(0,-.042,.10),(.075,.045,.25),'dark',.007)
box(root,'Trigger guard',(0,-.105,.10),(.07,.025,.12),'metal',.004)
box(root,'Guard front',(0,-.075,.15),(.07,.07,.025),'metal',.004)
box(root,'Sight',(0,.078,.22),(.018,.025,.022),'orange',.003)
box(root,'Gloved hand',(0,-.15,-.015),(.12,.13,.16),'dark',.025)
torso(root,'Sleeve',(.025,-.215,-.16),.16,.16,.26,'jacket')

def family(root): return [root]+list(root.children_recursive)
manifest=[]
for root in roots:
 # Combine geometry per articulation pivot to keep renderer count manageable.
 for parent in [root]+[o for o in root.children_recursive if o.type=='EMPTY']:
  meshes=[o for o in parent.children if o.type=='MESH']
  if len(meshes)<2: continue
  bpy.ops.object.select_all(action='DESELECT')
  for o in meshes: o.select_set(True)
  bpy.context.view_layer.objects.active=meshes[0]
  bpy.ops.object.join()
 bpy.ops.object.select_all(action='DESELECT')
 for o in family(root): o.select_set(True)
 bpy.context.view_layer.objects.active=root
 bpy.context.view_layer.update()
 triangles=0
 for o in family(root):
  if o.type=='MESH': o.data.calc_loop_triangles(); triangles+=len(o.data.loop_triangles)
 bpy.ops.export_scene.fbx(filepath=str(EXPORT/(root.name+'.fbx')),use_selection=True,
  object_types={'EMPTY','MESH'},axis_forward='-Z',axis_up='Y',global_scale=1,
  apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',use_space_transform=True,
  bake_space_transform=False,bake_anim=False,add_leaf_bones=False,mesh_smooth_type='FACE')
 manifest.append({'name':root.name,'triangles':triangles,'renderers':sum(o.type=='MESH' for o in family(root))})

# A presentation scene is saved alongside the unscaled, origin-centred exports.
for root,pos in zip(roots,[(-2.4,0,1.5),(0,0,1.5),(2.4,0,1.5),(-2.8,.22,-.7),(-1.5,.25,-.7),(-.15,.30,-.7),(1.2,.16,-.7),(2.7,0,-1),(-2.7,.35,-2.1)]):
 root.location=xyz(pos)
 if root.name=='FD_Mutant': root.scale=(1.2,1.2,1.2)
 for o in family(root): o.select_set(False)

box(None,'Gallery floor',(0,-.10,0),(10,.12,8),'dark',.02)
world=bpy.data.worlds.new('FinalDay studio world'); scene.world=world; world.use_nodes=True
world.node_tree.nodes['Background'].inputs[0].default_value=(.13,.17,.19,1)
world.node_tree.nodes['Background'].inputs[1].default_value=.5
for name,loc,power,size,color in [('Key',(-4,-6,8),1800,7,(1,.88,.71)),('Fill',(5,-2,5),1000,5,(.65,.82,1)),('Rim',(0,5,7),2000,5,(.84,1,.76))]:
 data=bpy.data.lights.new(name,'AREA'); data.energy=power; data.shape='DISK'; data.size=size; data.color=color
 o=bpy.data.objects.new(name,data); scene.collection.objects.link(o); o.location=loc
 o.rotation_euler=(Vector((0,0,1))-o.location).to_track_quat('-Z','Y').to_euler()
camera=bpy.data.objects.new('Art pack camera',bpy.data.cameras.new('Art pack camera'))
scene.collection.objects.link(camera); camera.location=(7,-12,8)
camera.rotation_euler=(Vector((0,-.2,1))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.type='ORTHO'; camera.data.ortho_scale=9.4; scene.camera=camera
scene.render.engine='BLENDER_EEVEE'
scene.render.resolution_x=1920; scene.render.resolution_y=1080; scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.filepath=str(SOURCE/'FinalDay_ArtPack_v02.png')
scene.view_settings.view_transform='AgX'
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/'FinalDay_ArtPack_v02.blend'),copy=True)
(SOURCE/'ArtPackManifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
result={'scene':scene.name,'source':str(SOURCE/'FinalDay_ArtPack_v02.blend'),'assets':manifest,'preview':scene.render.filepath}
