"""Metre-scale Yamate modular library. Run in a disposable Blender background session."""
import bpy, bmesh, math, sys, os, json
from pathlib import Path
from mathutils import Vector, Matrix
from math import pi, sin, cos
root=Path(__file__).resolve().parents[1]
dest=root/'Assets/Generated/Kit'
dest.mkdir(exist_ok=True,parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.unit_settings.scale_length=1
lib={}
results={}
def mat(key):
    if key not in lib: lib[key]=bpy.data.materials.new('M_'+key)
    return lib[key]

# One mesh per variant and detail level, with material slots for the HDRP palette.
def begin():
    global vs,fs,ms,keys
    vs=[];fs=[];ms=[];keys=[]
def faces(points,tri,key):
    if key not in keys: keys.append(key)
    offset=len(vs)
    vs.extend(points)
    fs.extend(tuple(offset+j for j in f) for f in tri)
    ms.extend([keys.index(key)]*len(tri))
def box(k,x,y,z,a,b,c,angle=0,axis='X'):
    # Millimetre reveals between overlapping painted trims.
    if k in ('Trim','Sill','Iron','Eave','Lamp','Concrete','Enamel'):
        p0=len(vs)*.73205080757
        a+=.004*cos(p0);b+=.004*sin(p0);c+=.003*sin(p0*1.23)
    R=Matrix.Rotation(angle,3,axis)
    p=Vector((x,y,z))
    pts=[p+R@Vector((u*a*.5,v*b*.5,w*c*.5)) for w in [-1,1] for v in [-1,1] for u in [-1,1]]
    faces(pts,[(0,2,3,1),(4,5,7,6),(0,1,5,4),(1,3,7,5),(3,2,6,7),(2,0,4,6)],k)
def tube(k,a,b,r,n=10,r2=None):
    a=Vector(a);b=Vector(b)
    rot=(b-a).to_track_quat('Z','Y')
    pt=[p+rot@Vector((radius*cos(i*2*pi/n),radius*sin(i*2*pi/n),0)) for p,radius in [(a,r),(b,r2 or r)] for i in range(n)]
    rings=[tuple(reversed(range(n))),tuple(range(n,2*n))]
    for i in range(n): rings.append((i,(i+1)%n,n+(i+1)%n,n+i))
    faces(pt,rings,k)
def hoop(k,x,y,z,r,wire,n=24):
    pts=[];ix=[]
    for i in range(n):
        a=2*pi*i/n
        for j in range(6):
            b=2*pi*j/6; d=r+wire*cos(b)
            pts.append((x+d*cos(a),y+wire*sin(b),z+d*sin(a)))
            u=i*6+j;v=i*6+(j+1)%6
            ix.append((u,v,(v+6)%(6*n),(u+6)%(6*n)))
    faces(pts,ix,k)
def finish(name,lod=0,bevel=.012):
    name='SM_'+name+'_L'+str(lod)
    me=bpy.data.meshes.new(name)
    me.from_pydata(vs,[],fs);me.update()
    for k in keys:me.materials.append(mat(k))
    for p,m in zip(me.polygons,ms):p.material_index=m
    bm=bmesh.new();bm.from_mesh(me)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    for e in bm.edges:e.smooth=False
    if lod<=1 and bevel:
        edges=[e for e in bm.edges if e.calc_face_angle(0)>.6 and e.calc_length()>.08 and
               min(a.calc_length() for q in e.verts for a in q.link_edges)>.049]
        if edges:
            bmesh.ops.bevel(bm,geom=edges,offset=bevel*(1 if lod==0 else .7),segments=2 if lod==0 else 1,
                            affect='EDGES',profile=.5,clamp_overlap=True)
    bmesh.ops.triangulate(bm,faces=[f for f in bm.faces if len(f.verts)>4])
    bm.to_mesh(me);bm.free();me.update()
    uv=me.uv_layers.new(name='UVMap')
    for f in me.polygons:
        axis=max(range(3),key=lambda j:abs(f.normal[j]))
        for j in f.loop_indices:
            p=me.vertices[me.loops[j].vertex_index].co
            uv.data[j].uv=((p.y if axis==0 else p.x)*.5,(p.y if axis==2 else p.z)*.5)
    ob=bpy.data.objects.new(name,me);scene.collection.objects.link(ob)
    if name.startswith("SM_Pig"):
        for p in me.polygons:p.use_smooth=True
        for e in me.edges:e.use_edge_sharp=False
    elif lod<2:
        for p in me.polygons:p.use_smooth=True
        for e in me.edges:e.use_edge_sharp=True
        mod=ob.modifiers.new('Area weighted normals','WEIGHTED_NORMAL');mod.keep_sharp=True
    me.calc_loop_triangles();bpy.context.view_layer.update()
    results[name]={'triangles':len(me.loop_triangles),'materials':len(keys),'metres':[round(v,3) for v in ob.dimensions]}
    return ob

def opening(x,z,w,h,door=False):
    base=z-h/2; frame='Trim'
    if L<2:
        # Recess, jamb, drip cap, two sashes. The back wall is 33 cm behind the pane.
        box('Recess',x,-D+.21,z,w+.04,.035,h+.03)
        for s in [-1,1]:
            box(frame,x+s*(w/2-.039),-D-.015,z,.08,.22,h)
            box(frame,x,-D-.023,z+s*(h/2-.039),w-.16,.21,.08)
        box('Sill',x,-D-.078,base-.032,w+.21,.31,.086)
        if not door:
            box(frame,x,-D-.052,z,.044,.064,h-.13)
            if L==0:
                box('Trim',x,-D-.039,z+.19,w-.12,.048,.032)
                box('Sill',x,-D-.107,z+h*.5+.08,w+.26,.32,.065)
                for s in (-1,1):box('Shade',x+s*w*.33,-D+.138,z,w*.18,.128,h-.08)
        else:
            tube('Brass',(x+.28,-D-.11,base+.82),(x+.28,-D-.11,base+1.27),.021)
            for v in [.82,1.27]:tube('Brass',(x+.28,-D-.11,base+v),(x+.28,-D+.05,base+v),.016)
            box('Glass',x,-D+.009,z+.26,w*.59,.035,h*.46)
    box('Cedar' if door else 'Glass',x,-D+.041 if L<2 else -D-.013,z,w-.102,.043,h-.09)

def rail(x,y,z,w):
    box('Iron',x,y,z+1.02,w,.05,.059)
    box('Iron',x,y,z+.13,w,.043,.054)
    for s in [-1,1]:box('Iron',x+s*(w*.5-.06),y,z+.06,.064,.077,.245)
    count=round(w/(.16 if L==0 else .45))
    for i in range(count+1):
        box('Iron',x-w/2+w*i/count,y,z+.574,.021,.018,.858)
def ac(x,y,z):
    box('Enamel',x,y,z,.81,.33,.54)
    tube('Recess',(x-.104,y-.193,z),(x-.104,y-.157,z),.208,20)
    if L==0:
        for i in range(-4,5):box('Trim',x-.104,y-.196,z+i*.039,.408,.056,.009)
        for i in range(3):box('Iron',x+.263,y-.181,z-.07+i*.065,.108,.018,.02)
        for s in [-1,1]:box('Iron',x+s*.32,y,z-.297,.073,.49,.066)
def home(kind,lod):
    global L,D
    L=lod
    begin()
    W,D,n=[(4.18,3.62,2),(4.79,3.98,2),(4.49,3.48,2),(5.62,4.11,3),(4.4,3.89,2),(5.55,3.9,4)][kind]
    pitched=kind in (0,1,4); H=n*2.94+.24
    wall=['Ivory','Ochre','Plaster','Brick','Mist','Ivory'][kind]
    box('Concrete',0,0,-.19,W*2+.13,D*2+.16,.83)
    for s in [-1,1]:
        box(wall,s*(W-.119),.018,H/2+.09,.238,D*2-.03,H-.17)
    box(wall,0,D-.13,H/2+.09,2*W-.48,.26,H-.17)
    box('Recess',0,-D+.39,H/2+.09,2*W-.48,.18,H-.17)
    cols=4 if kind in (3,5) else 3
    pad=.24; bay=2*(W-pad)/cols
    for j in range(n):
        base=.24+j*2.94
        if L<3:box('Sill',0,0,base+.01,2*W+.089,2*D+.076,.12)
        for i in range(cols):
            door=j==0 and i==(1 if kind in (0,3) else 0)
            x=-W+pad+(i+.5)*bay;shop=kind==2 and j==0
            w=1.18 if door else bay*(.92 if shop else .67)
            h=2.22 if door or shop else 1.52 if kind!=4 else 1.84
            bottom=.055 if door else .27 if shop else .83
            if L<=1:
                side=(bay-w)/2
                for d in [-1,1]:box(wall,x+d*(w+side)*.5,-D+.139,base+1.47,side,.268,2.938)
                box(wall,x,-D+.139,base+bottom*.5,w,.268,bottom-.007)
                box(wall,x,-D+.139,base+(2.94+bottom+h)*.5,w,.268,2.94-bottom-h)
            else:
                box(wall,x,-D+.139,base+1.47,bay,.268,2.94)
            opening(x,base+bottom+h*.5,w,h,door)
            if door and L<3:
                box('Concrete',x,-D-.28,.119,w+.68,.74,.238)
                box('Eave',x,-D-.52,base+2.43,w+.57,1.1,.095)
                if L<2:box('Lamp',x+.82,-D-.093,base+1.8,.143,.224,.32)
            if j and kind in (1,3,5) and (kind!=1 or i==2) and L<3:
                box('Sill',x,-D-.516,base+.21,bay-.02,1.1,.185)
                if L<2:
                    rail(x,-D-1,base+.29,bay-.072)
                    for t in [-1,1]:box('Iron',x+t*(bay/2-.083),-D-.53,base+1.31,.042,.941,.042)
                else:box('Iron',x,-D-1,base+.765,bay-.025,.06,1.0)
                if i==0 and L==0:ac(x-.4,-D-.34,base+.63)
        if L<3:
            for s in [-1,1]:
                for yy in [-D*.47,D*.42]:
                    box('Trim',s*(W+.023),yy,base+1.5,.065,1.59,1.44)
                    box('Glass',s*(W+.055),yy,base+1.5,.034,1.47,1.33)
                    if L<2:box('Sill',s*(W+.101),yy,base+.77,.21,1.69,.07)
            for i in range(cols):
                box('Glass',-W+pad+(i+.5)*bay,D+.015,base+1.6,1.54,.062,1.26)
    if pitched:
        angle=.38 if kind!=4 else .51;rise=math.tan(angle)*D
        for s in [-1,1]:
            box('Tile' if kind!=1 else 'Slate',0,s*D/2,H+rise/2,2*W+1.04+s*.015,(D+.91)/cos(angle),.17,-s*angle)
            x=s*(W-.12)
            a=[(x+dx,y,z) for dx in [-.117,.117] for y,z in [(-D,H-.09),(D,H-.09),(0,H+rise)]]
            faces(a,[(0,2,1),(3,4,5),(0,1,4,3),(1,2,5,4),(2,0,3,5)],wall)
            if L<2:tube('Iron',(-W-.37,s*(D+.41),H-.256),(W+.37,s*(D+.41),H-.256),.068,10)
        box('Eave',0,0,H+rise+.106,2*W+1.18,.237,.127)
        if L<2:
            box('Brick',W*.54,.66,H+rise+.32,.51,.63,1.79)
            box('Sill',W*.54,.66,H+rise+1.24,.62,.75,.18)
    else:
        box('Concrete',0,0,H+.09,2*W+.17,2*D+.16,.25)
        for s in [-1,1]:
            box('Sill',0,s*D,H+.42,2*W+.17,.13,.51)
            box('Sill',s*W,0,H+.42,.13,2*D,.51)
        box(wall,W*.42,1,H+1.19,2.31,3.12,2.02)
        box('Eave',W*.42,1,H+2.22,2.58,3.3,.106)
        if L<2:
            ac(-1,-1,H+.51);ac(-2,-1,H+.51)
            tube('Enamel',(-2.63,1,H+.18),(-2.63,1,H+1.81),.76,20)
    if L<2:
        for s in [-1,1]:
            tube('Trim',(s*(W-.15),-D-.09,.08),(s*(W-.15),-D-.09,H-.21),.052)
            for j in range(n):box('Iron',s*(W-.15),-D-.09,1.11+2.94*j,.144,.15,.045)
        if kind in (3,5):
            for j in range(n-1):
                z=.29+j*2.94
                for xx in [W+.15,W+1.12]:
                    box('Iron',xx,-.135,z+1.32,.088,5.92,.167,.538)
                for i in range(17):
                    box('Iron',W+.69,-2.52+i*.29,z+i*.173,1.26,.312,.064)
                    if i%2==0:tube('Iron',(W+1.24,-2.52+i*.29,z+i*.173),(W+1.24,-2.52+i*.29,z+i*.173+1),.021,6)
                tube('Iron',(W+1.24,-2.52,z+1),(W+1.24,2.14,z+3.78),.031,8)
                box('Iron',W+.651,2.78,z+2.89,1.343,1.23,.14)
        if kind==4:
            rail(0,-D-1.08,.27,2*W)
            for s in [-1,1]:tube('Sill',(s*(W-.23),-D-.97,.26),(s*(W-.23),-D-.97,2.94),.118,16)
            box('Slate',0,-D-.55,3,2*W+1.07,1.58,.12,.1)
    if kind==2 and L<3:
        box('Teal',0,-D-.74,2.63,2*W+.28,1.63,.109,.29)
        box('Teal',0,-D-1.5,2.27,2*W+.27,.119,.38)
        if not L:
            for i in range(17):box('Enamel',-W+.11+i*.54,-D-1.567,2.27,.07,.038,.36)
    finish(['Villa','HillHome','Cafe','Mansion','Veranda','Court'][kind],L)

for typ in range(6):
    for level in range(4):home(typ,level)
begin()
box('Vermilion',0,0,.94,1.06,.79,1.83)
box('Recess',0,-.41,1.25,.944,.067,.99)
for j in range(3):
    box('Lamp',0,-.455,.985+.294*j,.937,.037,.063)
    for i in range(8):
        x=-.389+i*.11
        tube(['Gold','Teal','Vermilion','Enamel'][(i+j*3)%4],(x,-.459,1.027+j*.294),(x,-.459,1.231+j*.294),.038)
        tube('Enamel',(x,-.459,1.22+j*.294),(x,-.459,1.25+j*.294),.03)
box('Recess',0,-.418,.284,.771,.064,.234)
box('Iron',.251,-.421,.659,.295,.07,.301)
box('Lamp',.251,-.465,.69,.178,.02,.059)
finish('Vending',bevel=.009)
begin()
for x in [-.558,.558]:
    hoop('Iron',x,0,.325,.314,.025)
    hoop('Trim',x,0,.325,.279,.009)
    for i in range(10):
        a=pi*i/10
        tube('Trim',(x-.268*cos(a),0,.325-.268*sin(a)),(x+.268*cos(a),0,.325+.268*sin(a)),.004,5)
a=(-.558,0,.325);b=(-.20,0,.77);c=(.41,0,.778);d=(-.082,0,.293)
for u,v in [(a,b),(a,d),(d,b),(d,c),(b,c),(c,(.558,0,.325)),(c,(.36,0,1.02))]:tube('Teal',u,v,.023)
box('Cedar',-.2,0,.804,.24,.151,.055)
tube('Iron',(.36,-.289,1.02),(.36,.289,1.02),.017)
box('Iron',.549,0,.82,.276,.312,.18)
finish('Bike',bevel=.005)
begin()
tube('Vermilion',(0,0,0),(0,0,3.42),.051)
tube('Vermilion',(0,-.031,3.02),(0,-.15,3.02),.411,32)
tube('Mirror',(0,-.149,3.02),(0,-.209,3.02),.374,32,.34)
finish('RoadMirror')
begin()
tube('Iron',(0,0,0),(0,0,2.51),.041)
tube('Teal',(0,-.023,2.29),(0,-.11,2.29),.286,32)
tube('Enamel',(0,-.112,2.29),(0,-.13,2.29),.249,32)
box('Vermilion',0,-.141,2.29,.431,.025,.071)
box('Enamel',0,-.065,1.37,.391,.084,.919)
for i in range(9):box('Teal',0,-.112,1.69-i*.077,.331,.02,.015)
finish('Stop')
begin()
tube('Ochre',(0,0,.023),(0,0,.44),.183,16,.267)
tube('Brick',(0,0,.391),(0,0,.49),.298,16)
tube('Recess',(0,0,.481),(0,0,.5),.245,14)
for i in range(18):
    a=i*2.4;r=.18+.19*sin(i*.715)**2
    tube('Leaf',(0,0,.456+i*.0012),(r*cos(a),r*sin(a),.61+.31*cos(i*1.47)**2),.058,6,.007)
finish('Planter')
begin()
for j in range(3):
    a=2*pi*j/3
    tube('Concrete',(0,0,.76),(cos(a)*1.42,sin(a)*1.42,.454),.548,10,.29)
tube('Concrete',(0,0,.63),(0,0,2.24),.56,10,.29)
finish('Tetrapod',bevel=.049)
begin()
tube('Concrete',(0,0,0),(0,0,9.43),.212,14,.134)
for z in [7.71,8.82]:
    box('Iron',0,0,z,.13,2.23,.096)
    for t in [-.94,0,.94]:
        tube('Enamel',(0,t,z+.04),(0,t,z+.31),.067,10)
tube('Iron',(0,0,5.74),(0,-1.37,6.31),.052)
tube('Iron',(0,0,6.31),(0,-1.62,6.32),.052)
box('Iron',0,-1.48,6.32,.33,.81,.15)
box('Lamp',0,-1.48,6.219,.29,.72,.071)
tube('Trim',(.346,0,6.8),(.346,0,7.63),.235)
finish('Utility')
begin()
for x in [-2,2]:
    box('Iron',x,.545,1.3,.092,.093,2.6)
    box('Iron',x,.023,2.428,.088,1.48,.076)
box('Teal',0,0,2.588,4.59,1.77,.16,-.053)
box('Glass',0,.564,1.36,3.93,.064,2.04)
box('Cedar',0,.22,.46,3.81,.419,.078)
for x in [-1.72,0,1.72]:box('Iron',x,.22,.22,.1,.34,.44)
finish('Shelter')
begin()
tube('Iron',(0,0,.005),(0,0,.024),.33,32)
for j in range(-4,5):
    for i in range(-4,5):
        if i*i+j*j<=17:box('Trim',.065*i,.065*j,.028,.042,.014,.009,.38,'Z')
finish('Drain',bevel=0)
begin()
box('Concrete',0,0,.065,.51,.511,.13)
tube('Iron',(0,0,.12),(0,0,1.55),.094)
tube('Iron',(0,0,1.465),(0,0,1.563),.204,16)
tube('Lamp',(0,0,1.556),(0,0,1.985),.146,12)
tube('Iron',(0,0,1.981),(0,0,2.176),.242,16,.028)
finish('GardenLamp')
# The park side of Yamate-dori. Turned iron posts and shorter reflective verge markers.
for name,k,r,h in [('ParkPost','ParkIron',.056,.782),('Marker','Cast',.039,.703)]:
    begin()
    tube(k,(0,0,0),(0,0,.028),r*1.34,24)
    tube(k,(0,0,.025),(0,0,h),r,24,r*.97)
    tube(k,(0,0,h-.018),(0,0,h+.004),r*1.09,24)
    tube('Cast',(0,0,h+.004),(0,0,h+.018),r,24,r*.71)
    if name=='Marker':
        for s in (-1,1):
            tube('StopRed',(0,s*r*.78,h-.06),(0,s*r*1.09,h-.06),.034,20)
    finish(name,bevel=0)
from random import Random
hedge=Random(713)
begin()
# 2 m of clipped hedge. Vary the outline and grow sprays along the shoulders and top.
box('Boxwood',0,0,.391,2.005,.789,.796)
for i in range(19):
    x=-.96+i*.107
    for j in range(17):
        a=pi*j/16
        y=.426*cos(a); h=.372+.501*sin(a)
        if j in (0,16):h=.148
        r=hedge.uniform(.117,.213)
        center=Vector((x+hedge.uniform(-.025,.025),y,h+hedge.uniform(-.048,.048)))
        normal=Vector((0,cos(a),sin(a)))
        side=Vector((0,-sin(a),cos(a)))
        points=[center+normal*r*.81,center-normal*r*.61]
        for q in range(7):
            theta=2*pi*q/7+hedge.uniform(-.19,.19)
            points.append(center+r*(Vector((cos(theta)*.82,0,0))+side*sin(theta)))
        faces(points,[(j,u+2,(u+1)%7+2) for u in range(7) for j in [0,1]],hedge.choice(['Laurel','Boxwood','Lime']))
finish('ClippedHedge',bevel=0)
# Compact Japanese horizontal signal heads. Local -Y faces approaching traffic.
for key,lit in [('SignalMain',0),('SignalSide',2)]:
    begin()
    tube('Trim',(0,0,0),(0,0,5.29),.087,16,.057)
    tube('Iron',(0,0,0),(0,0,.362),.131,16,.11)
    tube('Trim',(0,0,5.044),(-2.433,0,5.044),.042,12)
    tube('Trim',(0,0,4.381),(-.985,0,5.019),.029,10)
    for u in [-1.232,-2.343]:tube('Trim',(u,0,5.035),(u,0,4.554),.029)
    box('Eave',-1.795,-.139,4.674,1.52,.239,.59)
    box('Iron',-1.795,-.274,4.674,1.451,.047,.531)
    for i in range(3):
        x=-1.323-.47*i
        tube('Cast',(x,-.294,4.674),(x,-.341,4.674),.215,28)
        tube(('Go' if i==0 else 'StopRed') if i==lit else 'Recess',(x,-.342,4.674),(x,-.363,4.674),.17,24)
        box('Iron',x,-.419,4.881,.407,.215,.034,-.064)
    box('Iron',0,-.097,1.043,.167,.109,.362)
    tube('Gold',(0,-.156,1.12),(0,-.19,1.12),.043,12)
    finish(key,bevel=.016)
sys.path.insert(0,str(root/'Tools'))
from piglet import piglet
piglet(begin,finish,faces)
from takakura import manor
manor(begin,finish,box,tube,hoop,faces)
bpy.context.view_layer.update()
check=Path(json.loads((root/'Local/paths.json').read_text(encoding='utf-8'))['qa'])
if check.exists():
    sys.path.insert(0,str(check))
    import qa_check
    for ob in scene.objects:
        q=qa_check.run(objects=[ob.name],profile='game',tol=.018,eps=.0002)
        results[ob.name]['errors']=q['errors'];results[ob.name]['warnings']=q['warnings']
    print('QA',sum(len(s['errors']) for s in results.values()),sum(len(s['warnings']) for s in results.values()))
output=root/'Local/YamateKit.blend'
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(output))
file=dest/'Yamate.fbx'
assert bpy.ops.export_scene.fbx(filepath=str(file),use_selection=False,object_types={'MESH'},
    apply_scale_options='FBX_SCALE_ALL',use_space_transform=True,bake_space_transform=True,
    axis_forward='-Z',axis_up='Y',mesh_smooth_type='FACE',use_triangles=True,add_leaf_bones=False,
    bake_anim=False,embed_textures=False,path_mode='AUTO')=={'FINISHED'}
bpy.ops.wm.read_factory_settings(use_empty=True)
assert bpy.ops.import_scene.fbx(filepath=str(file))=={'FINISHED'}
bpy.context.view_layer.update()
for ob in bpy.context.scene.objects:
    original=results[ob.name]
    pts=[ob.matrix_world@Vector(v) for v in ob.bound_box]
    size=Vector([max(p[j] for p in pts)-min(p[j] for p in pts) for j in range(3)])
    assert (Vector(original['metres'])-size).length<.012,(ob.name,original['metres'],size)
assert len(bpy.context.scene.objects)==len(results)
(root/'Local/kit.json').write_text(json.dumps(results,indent=1,ensure_ascii=False),'utf8')
print('KIT',len(results),'triangles',sum(o['triangles'] for o in results.values()),'bytes',file.stat().st_size)
