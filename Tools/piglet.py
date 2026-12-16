"""A round pink riding piglet. +Y is forward, Z up, one metre per Blender unit."""
from math import sin, cos, pi
from mathutils import Vector, Matrix

def piglet(begin,finish,faces):
    # Each profile lists stations along Z, and the horizontal radii at that station.
    def surface(key,rings,n=28):
        points=[];polys=[]
        for j,(x,y,h,w,d) in enumerate(rings):
            for i in range(n):
                a=2*pi*i/n
                points.append((x+cos(a)*w,y+sin(a)*d,h))
                if j:
                    v=j*n+i;q=j*n+(i+1)%n
                    polys.append((v-n,q-n,q,v))
        last=n*(len(rings)-1)
        polys.extend([tuple(reversed(range(n))),tuple(range(last,last+n))])
        faces(points,polys,key)

    def oval(key,centre,dimensions,rotation=0,n=24):
        points=[];polys=[];r=Matrix.Rotation(rotation,3,'Z')
        bands=n//2
        for j in range(1,bands):
            t=pi*j/bands
            for i in range(n):
                a=2*pi*i/n
                points.append(Vector(centre)+r@Vector((dimensions[0]*cos(a)*sin(t),dimensions[1]*sin(a)*sin(t),dimensions[2]*cos(t))))
                if j>1:
                    u=j*n+i;v=j*n+(i+1)%n
                    polys.append((u-2*n,v-2*n,v-n,u-n))
        tip=len(points)
        for s in [1,-1]:points.append(Vector(centre)+Vector((0,0,s*dimensions[2])))
        k=(bands-2)*n
        for i in range(n):
            q=(i+1)%n
            polys.extend([(tip,q,i),(tip+1,k+i,k+q)])
        faces(points,polys,key)

    begin()
    # Slightly full cheeks taper into a low rump. Keep a broad saddle area between the ears and tail.
    profile=[(-.769,.601,.028,.041),(-.75,.608,.119,.14),(-.705,.625,.219,.233),
             (-.626,.639,.309,.322),(-.512,.645,.388,.381),(-.329,.633,.436,.403),
             (-.147,.605,.452,.406),(.036,.589,.459,.412),(.219,.597,.469,.432),
             (.371,.606,.469,.453),(.492,.604,.447,.442),(.61,.586,.394,.403),
             (.708,.548,.312,.337),(.776,.519,.214,.244),(.815,.483,.139,.16),(.834,.471,.029,.035)]
    points=[];polys=[];n=48
    for j,(d,h,w,r) in enumerate(profile):
        for i in range(n):
            a=i*2*pi/n
            points.append((w*cos(a)*(1-.092*sin(a)),d,h+r*sin(a)))
            if j:
                t=j*n+i;q=j*n+(i+1)%n
                polys.append((t-n,q-n,q,t))
    k=len(points)-n
    polys.extend([tuple(range(n)),tuple(range(k+n-1,k-1,-1))])
    faces(points,polys,'PigPink')
    # Plump strawberry nose, softly raised rim, two recessed oval nostrils.
    oval('RoseRim',(0,.802,.477),(.191,.112,.137),0,36)
    oval('PigNose',(0,.818,.479),(.18,.108,.126),0,36)
    for s in [-1,1]:
        oval('Nostril',(.068*s,.916,.483),(.024,.013,.053),-.18*s)
        oval('PigLight',(.064*s,.904,.535),(.012,.009,.012))
        # Curved eye rims and paired highlights remain visible in deep shade.
        normal=Vector((.53*s,.848,0))
        eye=Vector((.242*s,.734,.632))
        oval('EyeRim',eye-normal*.013,(.086,.047,.091),-.56*s)
        oval('BerryEye',eye,(.078,.046,.081),-.56*s,32)
        oval('Glint',eye+normal*.041+Vector((-.016,.01*s,.031)),(.022,.009,.023),-.56*s,16)
        oval('PigLight',eye+normal*.039+Vector((.022,-.012*s,-.025)),(.009,.007,.009),-.56*s,12)
        oval('BlushSpot',(.353*s,.648,.51),(.064,.019,.033),-.87*s)
        # The ears have a wide root and a second curved surface folded over it.
        surface('PigPink',[(s*.295,.431,.869,.104,.112),(s*.303,.438,.939,.127,.097),
                (s*.316,.453,1.02,.119,.078),(s*.367,.49,1.074,.078,.049),
                (s*.413,.504,1.092,.022,.021)],20)
        surface('InnerEar',[(s*.426,.574,.916,.022,.019),(s*.394,.567,.946,.067,.035),
                (s*.353,.546,1.01,.096,.045),(s*.365,.528,1.067,.068,.032),
                (s*.409,.511,1.094,.017,.019)],20)
    finish('PigBody',bevel=0)

    begin()
    surface('PigPink',[(0,.019,-.256,.092,.084),(0,.018,-.211,.105,.102),(0,0,-.122,.123,.132),
            (0,0,-.017,.127,.145),(0,0,.053,.114,.119),(0,0,.11,.058,.059)])
    surface('Hoof',[(0,.035,-.333,.058,.066),(0,.039,-.319,.091,.09),(0,.039,-.276,.102,.102),
            (0,.02,-.232,.101,.091),(0,.014,-.212,.081,.072)])
    finish('PigFoot',bevel=0)
    begin()
    # Sweep a thin tube through a tapered three-dimensional spiral.
    points=[];polys=[]
    def strand(t):
        a=t*2*pi*1.24-.4
        r=.028+.063*t
        return Vector((.018*sin(a),-.086-t*.101+r*cos(a),.049+r*sin(a)))*t
    for j in range(41):
        t=j/40
        p=strand(t)
        tangent=(strand(t+.002)-strand(t-.002)).normalized()
        left=tangent.cross(Vector((1,0,0))).normalized();right=tangent.cross(left)
        for i in range(10):
            a=2*pi*i/10
            points.append(p+(.027-.012*t)*(cos(a)*left+sin(a)*right))
            if j:
                v=j*10+i;q=j*10+(i+1)%10
                polys.append((v-10,q-10,q,v))
    polys.extend([tuple(reversed(range(10))),tuple(range(400,410))])
    faces(points,polys,'PigPink')
    oval('InnerEar',strand(1),(.019,.019,.019),0,12)
    finish('PigCurl',bevel=0)
