"""Takakura residence. X crosses the facade, depth runs towards the garden, height is Z."""
from math import sin, cos, pi, atan2, sqrt
from random import Random

def manor(begin,finish,box,tube,hoop,faces):
    rng=Random(9283)
    # Small differences in board thickness give exposed laps a real edge.
    thickness=Random(411)
    def b(k,x,z,y,w,d,h,*angle):
        inset=thickness.uniform
        box(k,x,z,y,w+inset(.0005,.004),d+inset(.0005,.004),h+inset(.0005,.004),*angle)
    H=4.32
    def ell(k,x,d,h,w,l,t,n=12):
        pts=[];polys=[]
        for a in range(1,6):
            for i in range(n):
                u=i*2*pi/n;v=a*pi/6
                pts.append((x+.5*w*cos(u)*sin(v),d+.5*l*sin(u)*sin(v),h+.5*t*cos(v)))
        for j in range(4):
            for i in range(n):
                a=j*n+i;c=j*n+(i+1)%n;polys.append((a,c,c+n,a+n))
        polys.extend([tuple(range(n)),tuple(range(5*n-1,4*n-1,-1))])
        faces(pts,polys,k)
    def post(k,x,z,a,c,r,n=10,top=None):
        tube(k,(x,z,a),(x,z,c),r,n,top)
    def panel(k,x,z,h,w,d,t):
        b(k,x,z,h,w,d,t)
    # Four-lobed casement as seen in Berrick Hall. Use four tangent arcs around a central sash.
    def clover(x,z,h,s,side=False):
        def at(u,v,d=0):
            return (x+d if side else x+u*s,z+u*s if side else z+d,h+v*s)
        p=[at(0,0)]
        for j in range(4):
            a=j*pi/2
            for i in range(13):
                t=pi*(i/12-.5)
                p.append(at((.39+.226*cos(t))*cos(a)-.225*sin(t)*sin(a),(.39+.226*cos(t))*sin(a)+.225*sin(t)*cos(a)))
            p.append(at(.39*(cos(a)-sin(a)),.39*(sin(a)+cos(a))))
        for j in range(1,len(p)):
            nxt=j%(len(p)-1)+1
            tube('Oak',p[j],p[nxt],.032,7)
        faces(p,[(0,j,1+j%(len(p)-1)) for j in range(1,len(p))],'DayGlass')
        for u in [-.314,-.109,.109,.314]:
            for j in [0,1]:
                end=.537 if abs(u)<.24 else .354
                tube('Pine',at(u if j else -end,-end if j else u,-.026 if not side else .026),
                    at(u if j else end,end if j else u,-.026 if not side else .026),.013,6)
    def sconce(x,z,y):
        b('Brass',x,z,y,.172,.089,.261)
        tube('Brass',(x,z,y),(x,z-.193,y),.034)
        post('Lamp',x,z-.192,y+.03,y+.31,.095,10,.082)
    def window(x,z,y,side=False,frame='Cream',curtain=None):
        def slat(a,h,w,t,depth=.096,offset=0,k=frame):
            b(k,x+(offset if side else a),z+(a if side else offset),y+h,depth if side else w,w if side else depth,t)
        for sign in (-1,1):
            slat(.81*sign,1.83,.106,2.12,.31)
            slat(0,1.83+sign*1.016,1.59,.106,.31)
        slat(0,1.83,.055,1.95);slat(0,1.77,1.52,.078)
        slat(0,2.42,1.52,.041);slat(0,1.333,1.52,.032)
        slat(0,.772,1.91,.09,.462);slat(0,2.967,1.94,.096,.383)
        slat(0,1.83,1.54,1.94,.012,0,'Pane')
        if not side and z<1:
            for sign in [-1,1]:
                slat(1.088*sign,1.829,.348,2.08,.097,-.222,'Pine')
                for j in range(21):slat(1.09*sign,.893+j*.094,.306,.024,.057,-.278,'SlateRib')
        if curtain:
            inside=(-1 if x>0 else 1) if side else (1 if z<1 else -1)
            slat(0,3.01,2.32,.066,.068,inside*.247,'Oak')
            for sign in [-1,1]:
                for i in range(7):
                    off=inside*(.224+.038*(i%2))
                    def point(a,h):
                        return (x+(off if side else a*sign),z+(a*sign if side else off),y+h)
                    tube(curtain,point(.62+.068*i,2.99),point(.819+.036*i,1.45),.056,7,.031)
                    tube(curtain,point(.819+.036*i,1.45),point(.693+.058*i,.62),.031,7,.048)
                slat(.927*sign,1.48,.295,.071,.118,inside*.257,'Brass')
    def edge(a,c,y,side,axis,k='Pearl',height=3.39,base=0):
        if c-a<.005:return
        def span(key,at,h,thick,offset=0):
            u=(a+c)/2
            b(key,axis+offset if side else u,u if side else axis+offset,y+at,c-a if not side else thick,thick if not side else c-a,h)
        cap=.72 if y==0 and base+height>3.32 else 0
        span(k,base+(height+cap)/2,height+cap,.203)
        if base==0:
            span('Walnut',.102,.2,.248);span('Oak',.22,.039,.261)
        if height+base>3.32:
            span('Cream',3.295+cap,.112,.263);span('Cream',3.368+cap,.077,.347)
    def doorframe(u,axis,y,side,w,k):
        def trim(a,h,ww,hh,depth=.272):
            b(k,axis if side else u+a,u+a if side else axis,y+h,depth if side else ww,ww if side else depth,hh)
        for sign in [-1,1]:
            trim(sign*w/2,1.183,.116,2.36)
            trim(sign*w/2,.177,.163,.35,.289)
        trim(0,2.382,w+.26,.135,.312)
        trim(0,2.48,w+.34,.061,.35)
    def wall(axis,start,end,y,side,openings,k='Pearl',ext=0):
        a=start
        for u,w,thing in sorted(openings)+[(end,0,'end')]:
            c=u-w/2
            edge(a,c,y,side,axis,k)
            if ext:
                # Painted weatherboards butt against the casings, including above and below the sashes.
                for j in range(19 if y else 23):
                    t=.085+.18*j
                    if c-a>.007:
                        b('Linen',axis+ext*.115 if side else (a+c)/2,(a+c)/2 if side else axis+ext*.115,
                           y+t,.045 if side else c-a,c-a if side else .045,.172)
            if not w:break
            if thing=='Small':
                edge(c,u+w/2,y,side,axis,'Pearl',.99)
                edge(c,u+w/2,y,side,axis,'Pearl',1.31,2.08)
            elif thing=='Door':
                edge(c,u+w/2,y,side,axis,k,1.02,2.37);doorframe(u,axis,y,side,w,'Oak')
            else:
                edge(c,u+w/2,y,side,axis,k,.78);edge(c,u+w/2,y,side,axis,k,.51,2.88)
                window(axis if side else u,u if side else axis,y,side,'Cream',thing or None)
            a=u+w/2
    def windows(centres,curtain=''):
        return [(v,1.65,curtain) for v in centres]

    # True wall openings, independent floors, a light well over the stairs and a door to the lawn.
    begin()
    b('Foundation',0,7,-.688,22.23,14.21,.922)
    b('Floor',0,7,-.116,22.13,14.1,.232)
    for x,z,w,d in [(0,1.48,22,2.96),(0,10.19,22,7.62),(-6.85,4.67,8.3,3.42),(7.18,4.67,7.64,3.42)]:
        b('Floor',x,z,H-.09,w,d,.18)
        b('Ceiling',x,z,H-.197,w,d,.03)
    b('Pearl',0,7,H+3.491,22.12,14.14,.208)
    for level in [0,1]:
        f=level*H;extra=.72 if not level else 0
        # Exterior walls carry real cased openings. Warm ivory clapboards, olive sash and cut stone.
        front=windows([-9.1,-6.95,-4.81],'Burgundy' if not level else 'Cream')
        front+=windows([6.66,9.28],'Sage' if not level else 'Lilac')
        front+=windows([-1.65,1.65]) if level else [(0,2.33,'Door')]
        wall(0,-11,11,f,False,front,'Pearl',-1)
        back=windows([-8.6,-5.75],'Burgundy' if level else '')+windows([1.52,3.94,7.24])+ (windows([9.46]) if level else [(10.044,1.09,'Small')])
        back+=windows([-1.32]) if level else [(-1.32,1.91,'Door')]
        wall(14,-11,11,f,False,back,'Pearl',1)
        if not level:
            b('DayGlass',-10.153,13.817,1.946,1.354,.055,1.888)
            for q in [-1,0,1]:b('Cream',-10.15+q*.678,13.767,1.92,.039,.061,1.945)
        wall(-11,.11,13.89,f,True,windows([1.69,4.18,6.54],'Burgundy' if not level else 'Cream')+windows([10.1,12.49]),'Pearl',-1)
        wall(11,.11,13.89,f,True,windows([1.72,4.17,6.57],'Lilac' if level else 'Sage')+(windows([10.31,12.54]) if level else []),'Blush' if level else 'Pearl',1)
        wall(-3.4,.11,13.89,f,True,[(2.02,1.75,'Door'),(10.71,1.63,'Door')])
        wall(5.1,.11,13.89,f,True,[(2,1.75,'Door'),(10.31,1.69,'Door')],'Blush' if level else 'Lagoon')
        wall(8,-10.89,-3.51,f,False,[] if level else [(-4.99,1.56,'Door')],'Cream' if level else 'Walnut')
        wall(8,5.21,10.89,f,False,[],'Blush' if level else 'Lagoon')
        # The upper corridor wraps the stairwell. A small library faces the rear garden.
        for s in [-1,1]:
            for d in [-.018,14.018]:
                b('Pine',s*11.06,d,f+1.705+extra/2,.24,.33,3.44+extra)
            for d in [0,14]:
                b('Pine',s*3.48,d+(-.139 if d==0 else .139),f+1.71+extra/2,.162,.126,3.42+extra)
        for z in [-.092,14.092]:b('Pine',0,z,f+3.496+extra,22.57,.39,.224)
        for x in [-11.09,11.09]:b('Pine',x,7,f+3.496+extra,.31,13.88,.224)
    finish('HouseShell',bevel=.005)

    begin()
    # Slate gables, eave returns, paired ridge vents, and the garden's octagonal turret.
    def roof(x,z,h,w,d,rise,cross=False):
        pitch=atan2(rise,w*.5);length=sqrt((w*.5)**2+rise**2)
        for s in [-1,1]:
            b('SlateRoof',x if cross else x+s*w*.25,z+s*w*.25 if cross else z,h+rise*.5,
              d if cross else length,length if cross else d,.198,(-s if cross else s)*pitch,'X' if cross else 'Y')
            for j in [-1,1]:
                b('Cream',x+j*d*.5 if cross else x+s*w*.25,z+s*w*.25 if cross else z+j*d*.5,h+rise*.5-.049,
                  .108 if cross else length,length if cross else .108,.185,(-s if cross else s)*pitch,'X' if cross else 'Y')
            for j in range(1,17):
                u=j/17
                b('SlateRib',x if cross else x+s*w*.5*u,z+s*w*.5*u if cross else z,h+rise*(1-u)+.118,
                  d if cross else .039,.039 if cross else d,.029)
        for j in [-1,1]:
            p=[]
            for edgepos in [d*.5-.55,d*.5-.72]:
                for a,t in [(-w*.47,0),(w*.47,0),(0,rise)]:
                    p.append((x+j*edgepos if cross else x+a,z+a if cross else z+j*edgepos,h+t))
            faces(p,[(0,1,2),(5,4,3),(0,3,4,1),(1,4,5,2),(2,5,3,0)],'Linen')
    roof(0,7,7.17,15.48,23.52,3.5,True);roof(-6.94,3.22,7.24,8.76,8.39,3.56)
    for i in range(-3,4):b('Pine',-6.94+i*.78,-.489,8.9-abs(i)*.31,.096,.132,3.22-abs(i)*.62)
    b('Pine',-6.94,-.49,7.45,8,.134,.162)
    for x in [-8.65,3.68]:
        b('Brick',x,6,10.39,.794,1.012,2.98);b('Foundation',x,6,11.92,.92,1.14,.18)
        for s in [-1,1]:post('Terracotta',x,6+.241*s,11.99,12.46,.16)
    for x in [-10.73,10.73]:
        for z in [-.315,14.315]:post('Pine',x,z,-.91,7.21,.063)
    def tower(x,z):
        for i in range(8):
            a=(i+.5)*pi/4
            def fac(k,dx,r,h,w,d,t):
                b(k,x+dx*cos(a)+r*sin(a),z+dx*sin(a)-r*cos(a),h,w,d,t,a,'Z')
            fac('Linen',0,1.846,8.35,1.541,.138,2.69)
            fac('Pine',-.748,1.935,8.39,.09,.114,2.7)
            fac('Glass',0,1.936,8.55,1.15,.069,1.48)
            for u in [-.591,0,.591]:fac('Pine',u,1.98,8.55,.062,.067,1.55)
            for h in [7.78,8.71,9.32]:fac('Cream',0,2.007,h,1.25,.092,.065)
            fac('Pine',0,1.95,9.62,1.74,.26,.18)
            tube('SlateRib',(x+2.337*sin(i*pi/4),z-2.337*cos(i*pi/4),9.73),(x,z,13.68),.044)
        post('SlateRoof',x,z,9.69,13.68,2.332,8,.105);post('Brass',x,z,13.59,14.48,.057)
        ell('Brass',x,z,13.86,.31,.31,.32)
    tower(7.52,1.48)
    finish('HouseTower')
    begin()
    # Open veranda and double leaves folded back into the surrounds.
    b('Foundation',0,-1.22,-.443,5.91,2.57,.885)
    for x in [-2.54,-1.48,1.48,2.54]:
        b('Pine',x,-2.15,1.54,.181,.182,3.08)
        for y in [.14,.38,2.82,3.02]:b('Cream',x,-2.15,y,.28,.281,.125)
    b('SlateRoof',0,-1.23,3.17,6.34,2.91,.17,.121)
    b('Pine',0,-2.635,2.99,6.37,.17,.194)
    for s in [-1,1]:
        b('Walnut',s*1.135,-.621,1.162,.097,1.047,2.31)
        for y in [.61,1.73]:
            for dz in [-.393,.393]:b('Oak',s*1.074,-.62+dz,y,.066,.058,.881)
            for dy in [-.438,.438]:b('Oak',s*1.074,-.62,y+dy,.066,.81,.055)
        ell('Brass',s*1.017,-1.023,1.08,.118,.131,.133)
    finish('HouseRoof')

    begin()
    # Twenty-four oak risers, carved railing and a turning landing. The walk surfaces follow the nosings.
    for i in range(4):
        h=(i+1)*.18;b('Walnut',-1.972,3.115+.33*i,h/2,1.373,.331,h)
        b('Oak',-1.972,3.091+.33*i,h-.022,1.391,.365,.048)
    b('Oak',-1.972,5.32,.358,1.373,2.104,.716)
    for i in range(20):
        h=.72+(i+1)*.18;u=-1.3+.233*i+.1165
        b('Walnut',u,5.36,h-.159,.234,1.893,.317)
        b('Oak',u-.014,5.36,h-.026,.254,1.937,.06)
    def rail(p,q,count):
        v=[q[i]-p[i] for i in range(3)]
        for dh,r in [(.078,.065),(.985,.062)]:
            tube('Oak',(p[0],p[1],p[2]+dh),(q[0],q[1],q[2]+dh),r,9)
        for i in range(count+1):
            x,z,h=[p[j]+v[j]*i/count for j in range(3)]
            if i in [0,count]:
                b('Walnut',x,z,h+.52,.172,.172,1.245)
                for t in [.092,.96,1.143]:b('Oak',x,z,h+t,.227,.227,.076)
                ell('Brass',x,z,h+1.225,.142,.142,.131)
            else:
                post('Walnut',x,z,h+.016,h+.95,.032,8)
                for t in [.22,.73]:post('Oak',x,z,h+t,h+t+.071,.048,8,.037)
    for x in [-2.626,-1.309]:rail((x,2.96,.15),(x,4.27,.77),6)
    rail((-1.297,4.47,.81),(3.35,4.47,4.333),27)
    # The newels carry a cap, a collar and recessed vertical flutes.
    for x in [-2.626,-1.309]:
        for z,h in [(2.96,.15),(4.27,.77)]:
            b('Oak',x,z,h+1.24,.221,.224,.115)
            b('Walnut',x,z,h+1.174,.262,.262,.045)
            for n in range(-2,3):
                b('Walnut',x+n*.027,z-.091,h+.575,.011,.012,.643)
        b('Walnut',x,3.616,.526,.139,1.502,.393,atan2(.627,1.32))
    for z in [4.44,6.26]:
        b('Walnut',1.03,z,2.443,6.021,.161,.275,-atan2(3.6,4.66),'Y')
        for i in [7,14]:
            u=-1.3+i*.233;h=.72+i*.18
            b('Walnut',u,z,h+.311,.127,.153,1.571)
            for y in [-.38,.956,1.124]:b('Oak',u,z,h+y,.174,.201,.083)
    # Enclosed spandrel and plaster wall behind the stair, including the sprung string and clerestory.
    # Continuous closed stringer, with wall panels below the flight.
    pts=[]
    for z in [4.481,4.538]:
        for a,h in [(-1.29,.02),(3.373,.02),(3.373,4.012),(-1.29,.478)]:pts.append((a,z,h))
    faces(pts,[(0,1,2,3),(4,7,6,5),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)],'Pearl')
    b('Walnut',1.039,4.439,.29,4.604,.132,.564)
    for i in range(20):
        x=-1.3+.233*i+.1165;h=.72+.18*i-.188
        b('Pearl',x,5.36,h*.5,.233,1.533,h)
    b('Pearl',.07,6.517,3.831,6.706,.178,7.693)
    b('Walnut',-1.652,6.394,.86,3.29,.129,1.729)
    for j in range(17):b('Oak',-3.19+.194*j,6.308,.832,.039,.039,1.602)
    b('Oak',-1.965,6.387,1.852,2.831,.126,.074)
    b('Oak',.715,6.384,2.715,3.205,.108,.088,-.659,'Y')
    b('Oak',2.67,6.379,3.643,1.248,.141,.081)
    b('DayGlass',2.147,6.397,4.811,1.866,.061,3.837)
    for x in [1.194,1.664,2.133,2.605,3.087]:b('Oak',x,6.338,4.811,.061,.09,3.934)
    for h in [2.897,3.664,4.473,5.27,6.05,6.74]:b('Oak',2.14,6.334,h,1.941,.086,.059)
    b('Pearl',-2.99,4.763,2.501,.103,3.559,5.01)
    b('Walnut',-2.919,4.72,.404,.083,3.549,.802)
    for j in range(8):b('Oak',-2.875,3.183+j*.416,.4,.041,.042,.78)
    # The paired swinging stained-glass doors fold against the left reveal.
    for z in [1.168,2.859]:
        b('Walnut',-3.005,z,.356,.757,.091,.687)
        for s in [-1,1]:b('Walnut',-3.009+s*.369,z,1.151,.082,.111,2.301)
        b('Walnut',-3.009,z,2.275,.713,.111,.085)
        b('DayGlass',-3.009,z,1.476,.667,.04,1.503)
        for i in range(16):
            a=i*pi/8;c=a+pi/8
            tube('Brass',(-3.01+.293*cos(a),z-.034,1.538+.626*sin(a)),(-3.01+.293*cos(c),z-.034,1.538+.626*sin(c)),.012,6)
        for j in [-1,1]:b('Sage',-3.009+j*.306,z-.041,1.481,.043,.026,1.447)
        ell('Rose',-3.01,z-.053,1.768,.142,.016,.29)
        b('Brass',-3.01,z-.042,1.363,.017,.019,.583)
    b('Oak',-3.205,3.052,2.338,.517,.156,.119)

    b('Oak',-2.54,4.671,4.024,.13,3.251,.083)
    b('Pearl',-2.642,4.839,4.871,.143,3.431,3.88)
    rail((-2.61,2.977,H),(.47,2.977,H),15)
    rail((.499,2.99,H),(3.27,2.99,H),12)
    rail((3.353,3.03,H),(3.353,4.321,H),5)
    finish('HouseStairs',bevel=.007)

    def pendant(x,z,f,k='Lamp',radius=.34,drop=1.04):
        post('Brass',x,z,f+3.33-drop,f+(3.404 if f else 4.124),.017)
        post('Brass',x,z,f+(3.307 if f else 4.038),f+(3.388 if f else 4.125),.109)
        y=f+3.4-drop
        post(k,x,z,y,y+.247,radius,16,radius*.55)
        post('Brass',x,z,y-.01,y+.016,radius+.007,16)
        ell('Lamp',x,z,y-.022,radius*1.5,radius*1.5,.08)
    def cabinet(x,z,y,w,d,h,key='Oak',drawers=3):
        b(key,x,z,y+h*.5,w,d,h)
        b(key,x,z,y+h,w+.086,d+.087,.065)
        for j in range(drawers):
            b(key,x,z-d/2-.031,y+(j+.5)*h/drawers,w-.098,.047,h/drawers-.028)
            for s in [-1,1]:ell('Brass',x+s*w*.22,z-d/2-.078,y+(j+.5)*h/drawers,.067,.071,.073)
    def chair(x,z,y,side=1,k='Burgundy'):
        for s in [-1,1]:
            for t in [-1,1]:
                b('Oak',x+s*.209,z+t*.22,y+.23,.06,.059,.46)
        b('Oak',x,z,y+.455,.563,.549,.095)
        b(k,x,z,y+.529,.552,.549,.084)
        b('Oak',x+.244*side,z,y+.793,.076,.559,.628,side*.097,'Y')
        b(k,x+.207*side,z,y+.83,.09,.46,.476,side*.097,'Y')
        for t in [-1,1]:ell('Brass',x+.28*side,z+.219*t,y+1.12,.05,.063,.054)
    def fireplace(x,z,y,k):
        b(k,x,z-.194,y+.619,2.053,.398,1.242)
        b('Iron',x,z-.402,y+.521,1.428,.068,1.015)
        b('Recess',x,z-.443,y+.383,1.16,.029,.752)
        for s in [-1,1]:
            b(k,x+s*.879,z-.415,y+.568,.224,.189,1.136)
            b('Brass',x+s*.687,z-.457,y+.513,.026,.09,.963)
        b(k,x,z-.25,y+1.236,2.254,.687,.139)
        b('Brass',x,z-.521,y+1.067,1.604,.055,.045)
        b('Foundation',x,z-.515,y+.044,2.108,.521,.076)
    def rug(x,z,y,w,d,k):
        b(k,x,z,y+.01,w,d,.019)
        for s in [-1,1]:
            for r in [.087,.129]:
                b('Flax',x+s*(w/2-r),z,y+.022,.018,d-.136,.005)
                b('Flax',x,z+s*(d/2-r),y+.022,w-.128,.018,.006)
    def lamp(x,z,f):
        post('Brass',x,z,f,f+.037,.136);post('Brass',x,z,f+.039,f+.446,.027)
        post('Lamp',x,z,f+.337,f+.592,.205,16,.127)
    def radiator(x,z,y,width=1.15):
        for j in range(14):
            u=x+width*(j/13-.5)
            b('Radiator',u,z,y+.392,.059,.182,.635)
            for h in [.197,.59]:b('Radiator',u,z,y+h,.114,.135,.068)
    def bouquet(x,z,y):
        ell('Bone',x,z,y+.125,.332,.349,.288)
        post('Bone',x,z,y+.19,y+.312,.082,12,.113)
        for j in range(23):
            a=j*2.401;r=.312*sqrt(j/23)
            u,v=x+r*cos(a),z+r*sin(a);t=y+.706-r*.81+rng.random()*.075
            tube('Leaf',(x,z,y+.261),(u,v,t),.01,5)
            ell(['Rose','Bone','Gold','Bone'][j%4],u,v,t,.138,.132,.124,8)
    def books(x,z,y,w):
        for m in range(int(w/.079)):
            v=rng.uniform(.185,.32)
            b(rng.choice(['Pine','Flax','Walnut','Burgundy','Teal','Terracotta','Sage','Bone']),x+m*.079,z,y+.5*v,.071,.196,v)
    def bed(x,z,y,key='Cream',sheet='Flax'):
        # Headboard is on the right in the view from the doorway.
        b(key,x,z,y+.288,2.14,1.38,.393)
        b('Bone',x,z,y+.489,2.096,1.34,.216)
        b(key,x+1.045,z,y+.61,.105,1.478,.973)
        b(key,x-1.07,z,y+.403,.095,1.45,.506)
        for s in [-1,1]:
            for a in [-1,1]:
                h=.842 if s<0 else 1.209
                post(key,x+1.059*s,z+.706*a,y,y+h,.063)
                ell('Brass',x+1.059*s,z+.706*a,y+h,.12,.115,.112)
        for j in range(11):b(key,x+1.099,z+(j-5)*.12,y+.84,.031,.099,.451)
        # A continuous tucked quilt, with two rounded sides and slight creasing at the foot.
        p=[];ix=[]
        for i in range(19):
            for j in range(17):
                a=i/18;u=(j-8)/8
                p.append((x-.997+1.513*a,z+.714*u,y+.696-.173*abs(u)**12+.006*sin(u*14+i*.33)+.008*cos(u*27-i*.81)))
                if i*j:
                    l=len(p)-1;ix.append((l-18,l-1,l,l-17))
        # Closed edge around the fabric keeps the bevel and normals off the visible cloth.
        edge=list(range(17))+[i*17+16 for i in range(1,19)]+list(range(321,305,-1))+[i*17 for i in range(17,0,-1)]
        offset=len(p)
        p+=[(p[j][0],p[j][1],y+.395) for j in edge]
        for j,a in enumerate(edge):
            c=(j+1)%len(edge)
            ix.append((a,edge[c],offset+c,offset+j))
        ix.append(tuple(reversed(range(offset,len(p)))))
        faces(p,ix,sheet)
        ell('Bone',x+.731,z,y+.651,.52,.966,.22)
        ell('Bone',x+.431,z,y+.699,.236,1.397,.121)
    def bunny(x,z,y,k):
        ell(k,x,z,y+.13,.21,.163,.26);ell(k,x,z,y+.33,.288,.234,.227)
        for s in [-1,1]:
            ell(k,x+.082*s,z,y+.51,.089,.088,.243)
            ell('Rose',x+.082*s,z-.039,y+.511,.049,.032,.175)
            ell('Recess',x+.051*s,z-.111,y+.352,.031,.025,.029)
            ell(k,x+.078*s,z-.075,y+.033,.11,.143,.093)
        ell('Rose',x,z-.095,y+.211,.168,.049,.079)
    def picture(x,z,y,w,h):
        b('Oak',x,z,y,w,.048,h)
        b('Flax',x,z-.032,y,w-.084,.031,h-.087)
        for i in range(5):ell(['Sage','Leaf','Gold'][i%3],x+(.243-.116*i)*w,z-.051,y+.084*sin(i),.115*w,.019,.236*h,7)

    begin()
    cabinet(1.438,4.088,0,.831,.638,.916,'Walnut')
    b('Oak',1.438,4.347,1.613,2.192,.125,1.592)
    b('Mirror',1.438,4.264,1.711,.762,.11,1.096)
    for i in range(17):
        b('Walnut',1.438+(i-8)*.151,4.262,2.369+.274*cos((i-8)*.27),.16,.187,.088)
    for s in [-1,1]:
        b('Oak',1.438+1.132*s,4.23,1.127,.206,.161,2.196)
        for i in range(4):
            post('Oak',1.438+1.12*s,4.086-.203*i,.086,.918,.038)
        b('Oak',1.438+1.12*s,3.87,.1,.175,.882,.15)
        b('Oak',1.438+1.12*s,3.87,.926,.174,.882,.079)
    # Real hall stand. A curved crest bridges the two vertical umbrella racks.
    for s in [-1,1]:
        for i in range(5):b('Walnut',1.438+s*(.661+.097*i),4.214,1.576,.037,.187,1.195)
        for y in [1.419,1.986]:
            tube('Brass',(1.438+.879*s,4.164,y),(1.438+.929*s,4.034,y+.094),.016)
            ell('Brass',1.438+.929*s,4.035,y+.102,.052,.051,.054)
    for i in range(26):
        def point(t):return (1.438+(t-13)*.085,4.196,2.319+.329*cos((t-13)*.195))
        tube('Oak',point(i),point(i+1),.041,10)
    for z in [3.314,3.566]:
        b('Walnut',1.438,z,.489,.755,.388,.951)
        b('Oak',1.438,z,.981,.828,.437,.066)
    ell('Brass',1.44,3.089,.762,.078,.067,.073)
    b('Oak',1.438,3.097,.43,.608,.092,.517)
    pendant(0,1.78,0,'Lamp',.203,.48);pendant(1,10.5,0);pendant(.18,5.23,H,'Amber',.431,1.74)
    rug(-.01,1.5,0,1.777,1.832,'Burgundy')
    finish('House005')

    begin()
    rug(-7.19,3.87,0,4.56,5.98,'Burgundy');fireplace(-7.22,7.88,0,'Walnut')
    for side in [-1,1]:
        xx=-7.205+3.613*side
        for a,c in ([(.107,1.03),(3.019,7.878)] if side>0 else [(.107,7.891)]):
            b('Walnut',xx,(a+c)/2,.38,.168,c-a,.731)
            for j in range(int((c-a)/.6)):b('Oak',xx-side*.089,a+.258+j*.6,.381,.052,.072,.745)
            b('Oak',xx,(a+c)/2,.733,.261,c-a,.069)
    b('Walnut',-7.161,7.714,2.33,7.321,.226,.137)
    b('Mirror',-7.21,7.443,1.641,1.644,.062,.573)
    b('Walnut',-7.21,7.563,1.987,2.267,.695,.089)
    for j in range(11):
        x=-10.61+j*.637
        if -5.83<x<-4.14:continue
        b('Oak',x,7.866,1.143,.065,.131,2.28)
    b('Oak',-7.23,7.832,2.342,7.39,.187,.142)
    b('Oak',-7.19,3.92,.809,1.58,4.124,.104)
    for s in [-1,1]:
        for v in [-1,1]:
            post('Walnut',-7.19+.647*s,3.92+1.86*v,.021,.81,.073,10,.117)
        for j in range(4):
            z=2.437+.989*j
            # Independently drawn chairs slide out for sitting and standing.
            post('Bone',-7.19+.536*s,z,.864,.879,.136,18,.15)
            post('Brass',-7.19+.319*s,z+.185,.866,.941,.042)
        chair(-7.19+s*.278,6.394,.026,s)
    b('Flax',-7.19,3.92,.869,1.016,1.127,.014)
    bouquet(-7.19,3.92,.875);pendant(-7.19,3.971,0,'Amber',.489,1.256)
    cabinet(-9.876,7.368,0,1.412,.687,1.97,'Walnut',2)
    finish('House006')
    begin();chair(0,0,0);finish('DiningChair')

    begin()
    # White enamel kitchen and separate blue tile washroom.
    # Corner kitchen, left sideboard, teal door, stainless fridge then a right-hand sink.
    cabinet(-10.109,13.393,0,1.474,.832,.858,'Enamel',2)
    b('Bone',-10.109,13.375,.914,1.504,.906,.1)
    b('Teal',-8.539,13.786,1.226,1.375,.194,2.447)
    for y in [.671,1.486,2.076]:b('Lagoon',-8.539,13.664,y,1.132,.055,.518 if y>.92 else .859)
    for x in [-9.252,-7.826]:b('Teal',x,13.708,1.253,.12,.261,2.479)
    b('Teal',-8.539,13.693,2.473,1.51,.261,.12)
    ell('Brass',-9.058,13.615,1.069,.126,.121,.124)
    b('Sage',-8.539,12.995,.009,1.297,.863,.024)
    # Turn the appliance wall towards the centre of the room.
    b('Wheat',-6.136,11.405,1.65,.143,4.94,3.3)
    b('Teal',-6.12,13.105,1.274,.226,1.448,2.523)
    b('Trim',-6.72,13.04,1.011,.971,1.163,2.019)
    for h,t in [(.44,.812),(1.446,1.153)]:
        b('Trim',-7.213,13.04,h,.071,1.162,t)
        b('Mirror',-7.276,13.04,h+t*.361,.096,.944,.042)
    for j in range(3):
        z=11.809-j*1.159
        b('Enamel',-6.596,z,.434,.802,1.146,.859)
        b('Bone',-6.67,z,.887,.991,1.16,.088)
        b('Enamel',-6.469,z,2.312,.538,1.144,.944)
        b('Trim',-7.029,z,.701,.059,.581,.054)
        b('Trim',-6.76,z,1.967,.047,.124,.039)
        for i in range(4):
            for r in range(4):b('Wheat',-6.241,z+(i-1.5)*.29,1.04+.223*r,.064,.286,.218)
    b('Iron',-6.769,11.232,.93,.589,1.136,.028)
    b('Mirror',-6.759,11.232,.941,.531,1.038,.017)
    post('Trim',-6.417,11.25,.968,1.36,.033)
    tube('Trim',(-6.417,11.25,1.36),(-6.761,11.25,1.36),.034)
    pendant(-8.55,11.3,0)
    finish('House007')
    # BG008. Two doors from a dry passage. A deep nine-light window faces the back garden.
    begin()
    wall(8.084,8.108,11.729,0,True,[(9.647,1.414,'Door')],'Pearl')
    wall(8.803,11.904,13.892,0,True,[(12.707,1.215,'Door')],'Pearl')
    wall(11.802,8.191,10.891,0,False,[],'Pearl')
    b('Mist',9.538,9.912,.014,2.725,3.614,.026)
    b('Mist',9.89,12.895,.014,1.998,1.986,.026)
    pendant(9.5,10.149,0,radius=.168,drop=.484)
    pendant(9.74,12.919,0,radius=.153,drop=.633)
    # Smooth grout under individual square tiles. Return around all four inside corners.
    for u,v,l,side in [(10.866,11.002,5.77,True),(9.901,13.866,1.988,False),(9.555,8.146,2.708,False),
                       (9.555,11.661,2.708,False),(9.899,11.941,1.988,False)]:
        count=round(l/.196)
        step=l/count
        grout=1.012 if v==13.866 else 1.69
        b('Grout',u,v,grout/2,.005 if side else l,l if side else .005,grout)
        for i in range(count):
            for j in range(8):
                t=step*(i+.5-count/2)
                if v==13.866 and abs(u+t-10.044)<.566 and j>=5:continue
                key=['Azure','BlueTile','Azure','Cobalt'][rng.randrange(4)]
                box(key,u if side else u+t,v+t if side else v,.119+j*.207,.019 if side else step-.007,step-.007 if side else .019,.2)
    # Glazed ceramic skirting, solid reveals and a recessed sash.
    for x in [10.044]:
        b('DayGlass',x,14.008,1.533,1.146,.021,1.086)
        for s in [-1,1]:
            b('Cream',x+s*.584,13.976,1.545,.087,.338,1.182)
            b('Cream',x,13.975,1.545+s*.558,1.112,.338,.073)
            b('Bone',x+s*.187,13.973,1.544,.039,.056,1.087)
            b('Bone',x,13.974,1.544+s*.171,1.103,.056,.034)
    for i in range(13):
        b('Cast',9.518+.078*i,13.688,.387,.064,.255,.633)
    for h in [.166,.609]:
        tube('Cast',(9.441,13.685,h),(10.551,13.685,h),.046)
    for x in [9.591,10.28]:post('Cast',x,13.699,.015,.298,.046)
    # Rounded porcelain, with an actual basin, rolled rim and drain.
    def porcelain(key,x,z,rings,power=1,open_middle=False,n=40):
        pts=[];polys=[]
        def curve(a):return (1 if a>=0 else -1)*abs(a)**power
        for j,(w,l,h) in enumerate(rings):
            for i in range(n):
                a=2*pi*i/n
                pts.append((x+w*curve(cos(a)),z+l*curve(sin(a)),h))
                if j:
                    v=j*n+i;q=j*n+(i+1)%n
                    polys.append((v-n,q-n,q,v))
        base=(len(rings)-1)*n
        if open_middle:
            for i in range(n):
                k=(i+1)%n;polys.append((base+i,base+k,k,i))
        else:polys.extend([tuple(reversed(range(n))),tuple(range(base,base+n))])
        faces(pts,polys,key)
    for i in range(3):
        b('Oak',8.532,11.523,.529+i*.676,.638,.313,.048)
        for j in range(3):b(['Sage','Flax','Bone'][j],8.533,11.518,.581+i*.676+.071*j,.489,.28,.071)
    tube('Chrome',(9.251,11.547,1.518),(10.479,11.547,1.518),.024)
    for x in [9.271,10.459]:tube('Chrome',(x,11.547,1.518),(x,11.694,1.518),.023)
    for i in range(2):
        b(['Cream','Sage'][i],9.642+i*.48,11.519,1.165,.419,.038,.719)
        b('Ice',9.642+i*.48,11.49,.868,.414,.023,.038)
    finish('House008',bevel=.008)
    begin()
    b('Bone',10.584,12.703,.374,.27,.316,.728)
    porcelain('Bone',10.503,12.703,[(.189,.274,.618),(.275,.385,.731),(.308,.421,.813),(.309,.42,.858),(.293,.411,.879),(.224,.349,.876),(.21,.337,.855),(.174,.292,.764),(.087,.163,.725)],.364)
    post('Trim',10.564,12.716,.72,.733,.04,20)
    for j in range(13):
        def tap(t):return (10.673+.1*cos(t*pi/13),12.7,.963+.131*sin(t*pi/13))
        tube('Chrome',tap(j),tap(j+1),.016,12)
    for j in [-1,0,1]:
        z=12.702+j*.144
        post('Chrome',10.767,z,.869,.965,.024,16)
        if j:
            for k in range(4):
                p=(10.764+.04*cos(k*pi*.5),z+.04*sin(k*pi*.5),.969)
                tube('Chrome',(10.764,z,.969),p,.011)
                ell('Chrome',*p,.029,.029,.029)
    # Nickel medicine cabinet, frosted mirror, glass tumblers and separate soap shelves.
    b('Cast',10.78,12.7,1.639,.128,.672,.994)
    b('Silver',10.707,12.7,1.736,.031,.586,.724)
    for s in [-1,1]:
        b('Trim',10.716,12.7+s*.326,1.642,.198,.042,1.026)
        for h in [1.155,1.336,2.121]:b('Trim',10.713,12.7,h,.198,.638,.034)
        post('Trim',10.676,12.412,1.744+s*.228,1.819+s*.228,.016)
    ell('Bone',10.648,12.99,1.756,.048,.033,.033)
    for z in [12.46,12.586]:
        post('Chrome',10.673,z,1.172,1.18,.037);post('Chrome',10.673,z,1.178,1.229,.007)
        post('Chrome',10.673,z,1.221,1.308,.017,14,.05)
    for z,h,w,l in [(12.167,1.42,.224,.357),(12.705,1.056,.163,.103)]:
        b('Trim',10.837,z,h,.066,w,l)
        b('Cast',10.798,z,h,.021,w-.039,l-.051)
        for j in [0,.42]:b('Trim',10.745,z,h-l*.45+j*l,.103,w-.027,.016)
    finish('HouseBasin',bevel=.008)
    begin()
    # Compact WC at the blind end. Model the bowl and seat as hollow sections and hinge only the lid.
    x=9.075
    b('Bone',x,13.714,.636,.472,.216,.5)
    b('Bone',x,13.709,.908,.494,.236,.051)
    post('Chrome',x,13.703,.936,.948,.039,18)
    porcelain('Bone',x,13.334,[(.151,.204,.025),(.168,.222,.059),(.125,.182,.19),(.158,.209,.242),(.203,.256,.341),(.204,.263,.409),(.159,.212,.409),(.133,.176,.327),(.074,.097,.213)],.924)
    porcelain('Bath',x,13.334,[(.102,.13,.244),(.105,.133,.25)])
    porcelain('Bone',x,13.33,[(.189,.246,.415),(.204,.257,.424),(.197,.251,.456),(.15,.195,.459),(.136,.19,.443),(.14,.185,.419)],.916,True)
    tube('Chrome',(x-.141,13.556,.474),(x+.14,13.556,.474),.018,14)
    for s in [-1,1]:post('Trim',x+.115*s,13.551,.392,.472,.02)
    tube('Chrome',(9.451,13.225,.689),(9.314,13.225,.689),.021)
    tube('Bone',(9.314,13.154,.691),(9.314,13.298,.691),.075,20)
    b('Bone',9.244,13.238,.62,.012,.128,.128)
    finish('HousePan',bevel=.009)
    begin()
    porcelain('Bone',0,-.22,[(.185,.238,-.014),(.204,.257,-.007),(.203,.251,.015),(.189,.235,.024),(.08,.094,.034)],.898)
    finish('HouseLid',bevel=0)
    begin()
    # Opaque porcelain and an opaque water disk. There is no change to the character's outfit.
    def ring(w,d,y,p):
        for j in range(48):
            a=j*pi/24
            def arc(t):return (1 if t>=0 else -1)*abs(t)**.711
            p.append((9.917+w*arc(cos(a)),10.951+d*arc(sin(a)),y))
    p=[];indices=[]
    for j,(w,d,h) in enumerate([(.561,1.021,.02),(.758,1.263,.731),(.745,1.24,.794),(.65,1.154,.794),(.635,1.131,.75),(.451,1.019,.167)]):
        ring(w,d,h,p)
        if j:
            for i in range(48):
                a=48*j+i;b2=48*j+(i+1)%48
                indices.append((a-48,b2-48,b2,a))
    indices+=[tuple(range(47,-1,-1)),tuple(range(240,288))]
    faces(p,indices,'Bone')
    p=[];ring(.64,1.144,.74,p)
    faces(p,[tuple(range(48))],'Bath')
    for side in [-1,1]:post('Trim',9.917+.184*side,12.151,.798,.911,.052)
    post('Mirror',9.917,12.151,.798,1.123,.035)
    tube('Mirror',(9.917,12.151,1.123),(9.917,11.893,1.123),.032)
    for i in range(36):
        a=i*2.399;r=rng.uniform(.824,.981)
        ell('Foam',9.917+.595*r*cos(a),10.951+1.07*r*sin(a),.747,.129,.139,rng.uniform(.066,.152),8)
    finish('HouseTub',bevel=0)

    begin()
    # Yuto's desk looks out over the garden. A complete wall of bound volumes.
    for z in [8.874,12.165,13.413]:
        b('Walnut',-3.586,z,1.523,.145,1.328,3.03)
        b('Oak',-3.832,z,.482,.431,1.31,.948)
        for j in range(6):b('Oak',-3.768,z,.968+.398*j,.511,1.343,.051)
        for j in range(5):
            for a in range(15):
                height=rng.uniform(.215,.349)
                b(rng.choice(['Sage','Cord','Bone','Walnut','Flax','Terracotta']),-3.85,z-.583+a*.082,1.003+j*.398+.5*height,.23,.073,height)
        b('Oak',-3.753,z+.652,1.545,.462,.043,3.014)
    b('Oak',-7.38,13.241,.763,2.241,.941,.098)
    for x in [-8.363,-6.376]:
        for d in [12.876,13.617]:b('Oak',x,d,.393,.089,.084,.765)
    b('Iron',-7.21,13.38,1.169,.864,.074,.489)
    b('Recess',-7.21,13.328,1.169,.814,.043,.425)
    post('Iron',-7.21,13.38,.79,1,.059)
    b('Iron',-7.21,12.997,.835,.648,.217,.029);lamp(-8.1,13.32,.817)
    chair(-7.262,12.246,0,1,'Iron')
    b('Walnut',-9.832,10.24,.277,1.586,2.405,.424)
    b('Flax',-9.832,10.236,.56,1.619,2.39,.27);ell('Bone',-9.832,11.073,.725,1.02,.538,.195)
    pendant(-7.3,11.68,0)
    finish('House002')

    begin()
    # Twins' beds, shared lamp, mantel and transom.
    fireplace(-8.24,7.892,0,'Oak')
    for z in [3.696,6.215]:bed(-4.74,z,0,'Brass','Petal')
    cabinet(-4.21,4.93,0,.876,.906,.61,'Flax',2);lamp(-4.209,4.948,.647)
    bunny(-8.65,7.617,1.309,'Sage');picture(-8.24,7.87,2.054,1.129,.76)
    b('Oak',-5.773,7.791,1.219,1.431,.239,2.432)
    b('Walnut',-5.773,7.649,1.219,1.203,.062,2.294)
    for y in [.62,1.79]:b('Oak',-5.773,7.603,y,1.071,.059,.967)
    b('Mirror',-5.773,7.819,2.673,1.295,.198,.394)
    b('Oak',-5.773,7.754,2.46,1.48,.294,.109)
    ell('Brass',-6.22,7.531,1.134,.093,.094,.098)
    pendant(-7.35,4.44,0)
    b('Oak',-7.178,7.764,2.82,7.239,.127,.071)
    for side in [-1,1]:b('Oak',-7.192+side*3.531,4.023,2.82,.105,7.848,.067)
    cabinet(-9.992,7.327,0,1.081,.75,.946)
    b('Mirror',-10.074,7.702,1.342,.81,.088,.711)
    post('Oak',-9.672,4.401,0,.731,.081)
    post('Bone',-9.672,4.401,.727,.817,.621,24)
    bouquet(-9.672,4.401,.83)
    for z in [3.31,5.51]:chair(-9.994,z,0,-1,'Flax')
    finish('House003')
    for pink in [False,True]:
        begin()
        key='Blush' if pink else 'Lagoon'
        # The front of the room has cased windows, the opposite wall has a high lattice.
        b(key,8.063,7.862,1.709,5.68,.055,3.335)
        b('Oak',8.069,7.792,.139,5.692,.121,.211)
        b('Cream',8.064,7.771,3.221,5.696,.153,.132)
        clover(7.841,7.775,2.09,1.044)
        for x in [7.11,10.161]:sconce(x,7.719,2.095)
        bed(9.214,5.815,0,'Oak' if pink else 'Cream','Mist' if pink else 'Ice')
        cabinet(9.857,7.267,0,.887,.737,.628,'Oak' if pink else 'Flax',2)
        lamp(9.857,7.313,.657)
        picture(9.191,7.72,2.283,.686,.804)
        radiator(7.714,7.487,0)
        if pink:
            cabinet(6.397,7.28,0,1.829,.753,.95)
            picture(6.384,7.753,2.121,1.676,.686)
            bunny(6.185,7.276,.998,'Flax');bunny(6.716,7.256,.998,'Rose')
        else:cabinet(6.323,7.318,0,1.58,.872,.728,'Cream',1)
        pendant(7.537,4.066,0,'Lamp',.387)
        finish('House034' if pink else 'House004')
    begin()
    for x in [-2.7,-.19,2.13]:
        b('Walnut',x,13.232,.072,1.918,.456,.118)
        for j in range(3):
            b('Oak',x,13.229,.199+j*.408,1.882,.371,.058)
            books(x-.845,13.245,.237+j*.408,1.691)
        for d in [-.905,.905]:b('Oak',x+d,13.228,.592,.082,.389,1.149)
        b('Oak',x,13.22,1.295,1.984,.452,.074)
    rug(1.1,10.188,0,3.42,2.375,'Sage')
    cabinet(8.173,13.363,0,4.13,.681,1.159)
    bouquet(7.932,13.279,1.204)
    b('Oak',8.37,10.959,.737,1.748,1.519,.106)
    for s in [-1,1]:
        for q in [-1,1]:post('Oak',8.37+s*.757,10.959+q*.638,0,.716,.065)
        chair(8.37+s*1.142,10.95,0,s,'Sage')
    pendant(8.42,10.88,0);pendant(.85,10.773,0)
    finish('HouseLibrary')

    # Gate and garden bench, drawn in house space.
    begin()
    # The right leaf is half open, its leading edge is higher than the hinge.
    for side in [-1,1]:
        def iron(u,y):
            return (side*(1.32-u*(.41 if side>0 else .079)),-12.91+u*(.911 if side>0 else .997),y)
        def line(a,h,c,t,r=.015):
            tube('Iron',iron(a,h),iron(c,t),r,8)
        for j in range(17):
            a=j*pi/32;d=(j+1)*pi/32
            if j<16:line(1.31*(1-cos(a)),.523+.781*sin(a),1.31*(1-cos(d)),.523+.781*sin(d),.041)
        for j in range(6):
            u=j*1.31/5;h=.523+.781*sqrt(max(0,1-(1-u/1.31)**2))
            line(u,-1.226,u,h,.041 if j in [0,5] else .022)
            if j==5:continue
            for k in [-1,1]:
                for y in [-.72,.159]:
                    for i in range(11):
                        def scroll(i):
                            a=1.55+i*.56;r=.111-.006*i
                            return u+.128+r*cos(a),y+k*(.141+r*sin(a))
                        line(*scroll(i),*scroll(i+1),.012)
                    line(u+.033,y+.14*k,u+.227,y-.175*k,.012)
        for y in [-1.211,-.351,.486]:line(0,y,1.31,y,.036)
    # Canted bay to the right of the front walk.
    for i,a in enumerate([-.749,0,.749]):
        u=7.951+1.496*sin(a);d=.485-1.511*cos(a)
        def facet(k,r,y,w,thickness,h):
            b(k,u+r*sin(a),d-r*cos(a),y,w,thickness,h,a,'Z')
        facet('Linen',0,1.644,1.271,.147,3.28)
        facet('Glass',.093,1.816,1.047,.069,1.927)
        for x in [-.546,0,.546]:b('Pine',u+x*cos(a)+.14*sin(a),d+x*sin(a)-.14*cos(a),1.82,.044,.048,2.035,a,'Z')
        for y in [.835,1.328,1.82,2.319,2.795]:facet('Cream',.157,y,1.156,.061,.042)
        facet('Cream',.064,3.219,1.445,.261,.102)
    post('SlateRoof',7.95,.48,3.275,3.788,1.852,8,.42)
    finish('HouseGate')
    # BG009. Mortise joints, upright back slats, tilted rails and thin open arm frames.
    begin()
    x=6.91;z=18.31;y=-.361
    for i in range(5):
        b('Bench',x,z-.199+.098*i,y+.424,1.682,.094,.042)
    for s in [-1,1]:
        a=x+s*.867
        for t in [-1,1]:
            rear=t==1
            h=1.031 if rear else .705
            b('Bench',a,z+.242*t+(.028 if rear else 0),y+h/2,.069,.074,h,-.074 if rear else 0)
            b('Wenge',a,z+.242*t,y+.021,.074,.078,.042)
            ell('Brass',a,z+.242*t-.039,y+.376,.018,.008,.018)
        b('Bench',a,z,y+.704,.071,.612,.046)
        b('Bench',a,z,y+.108,.066,.472,.065)
        b('Bench',a,z,y+.412,.065,.471,.048)
        b('Wenge',a,z-.017,y+.406,.049,.039,.582)
        b('Bench',x,z+s*.213,y+.367,1.684,.057,.076)
    for i in range(16):
        b('Bench' if i%5 else 'DarkOak',x-.779+.1038*i,z+.272,y+.729,.096,.041,.49,-.114)
    for h in [.481,.982]:b('Bench',x,z+.272+(h-.73)*.114,y+h,1.688,.064,.081,-.114)
    b('Wenge',x,z+.065,y+.121,1.691,.047,.061)
    finish('HouseBench',bevel=.005)

    # The old shade tree forks above head height with broad buttresses on the lawn.
    begin()
    x=6.117;z=19.76;y=-.366
    def limb(points,n=22):
        pts=[];polys=[]
        for j,(u,v,h,r) in enumerate(points):
            for i in range(n):
                a=2*pi*i/n
                radius=r*(1+.074*sin(5*a+.6*h)+.037*sin(9*a-.4*h)+.046*cos(3*a+.064*h))
                pts.append((x+u+radius*cos(a),z+v+.931*radius*sin(a),y+h))
                if j:
                    t=j*n+i;q=j*n+(i+1)%n
                    polys.append((t-n,q-n,q,t))
        end=(len(points)-1)*n
        polys.extend([tuple(reversed(range(n))),tuple(range(end,end+n))])
        faces(pts,polys,'Bole')
    limb([(0,0,-.16,.745),(0,0,.11,.639),(.024,.022,.56,.524),(.07,.042,1.2,.482),
          (.05,0,1.75,.46),(.069,.018,2.29,.437),(.114,.092,2.75,.463),(.162,.095,3.19,.327),
          (.348,.18,3.801,.264),(.294,.4,4.51,.197),(.61,.73,5.49,.116),(.57,.88,6.93,.054)],32)
    for i in range(11):
        a=i*2.4;r=rng.uniform(1.13,1.72)
        limb([(r*cos(a),r*sin(a),-.074,.043),(.957*cos(a),.957*sin(a),.053,.129),
              (.608*cos(a),.608*sin(a),.206,.169),(.46*cos(a),.46*sin(a),.518,.112),(.388*cos(a),.388*sin(a),.848,.066)],10)
    for i in range(9):
        a=i*2.41-.26;h=2.31+.19*i
        limb([(.116,.083,h,.251),(.464*cos(a)+.147,.481*sin(a),h+.31,.209),
              (1.022*cos(a)+.134,1.06*sin(a),h+.561,.152),(1.496*cos(a),1.563*sin(a),h+.724,.106),
              (2.27*cos(a+.141),2.024*sin(a+.141),h+1.15,.076),(2.839*cos(a+.089),2.637*sin(a+.089),h+2.231,.026)],14)
        for side in [-1,1]:
            tube('Bole',(x+1.49*cos(a),z+1.561*sin(a),y+h+.723),
                 (x+2.414*cos(a+.328*side),z+2.312*sin(a+.328*side),y+h+1.927),.084,10,.022)
    finish('HouseArbor',bevel=0)
    begin()
    # Perforated white balustrade and raised walk along the rear edge of the park.
    b('Path',0,26.91,y-.067,38.421,3.274,.222)
    b('Stone',-6.19,26.936,y+.131,24.62,2.803,.187)
    b('Stone',-6.19,27.086,y+.287,24.62,2.52,.139)
    for j in range(20):
        u=-18.05+1.794*j;h=y+(.35 if u<5.8 else .043)
        b('Stone',u,27.999,h+.527,.196,.229,1.094)
        b('Stone',u,27.999,h+1.089,.239,.25,.097)
        if j==19:continue
        for t in [-1,1]:
            b('Stone',u+.897+t*.52,28,h+.296,.582,.134,.556)
            for a in [-1,1]:
                b('Stone',u+.897+t*.14,28,h+.341+.148*a,.193,.134,.206)
        b('Stone',u+.899,28,h+.109,.481,.137,.183)
        b('Stone',u+.899,28,h+.544,.481,.137,.119)
        for k in range(14):
            t=(k+.5)/14;v=.958-.54*t*(1-t)
            b('Stone',u+.107+1.58*t,28,h+(v+.556)/2,.114,.137,v-.556)
            b('Stone',u+.107+1.58*t,28,h+v,.122,.185,.061,atan2(.54*(2*t-1),1.58),'Y')
    x=12.98;z=24.682
    for a,c,r,r2 in [(0,.161,.116,.108),(.157,1.027,.088,.069),(.999,3.665,.047,.036),(3.64,3.749,.074,.137)]:
        post('Pine',x,z,y+a,y+c,r,16,r2)
    post('DayGlass',x,z,y+3.758,y+4.14,.108,6,.218)
    for j in range(6):
        a=j*pi/3
        tube('Pine',(x+.115*cos(a),z+.115*sin(a),y+3.748),(x+.221*cos(a),z+.221*sin(a),y+4.145),.014)
    post('Pine',x,z,y+4.143,y+4.193,.272,16,.261)
    post('Pine',x,z,y+4.191,y+4.341,.224,16,.035)
    ell('Brass',x,z,y+4.353,.078,.078,.092)
    finish('HouseTerrace',bevel=.007)
    begin()
    # Foot wear in two irregular joined lobes and tufts along the fringes.
    grass=Random(120)
    for n,(x,z,a,c) in enumerate([(9.224,18.48,1.873,.562),(10.571,18.983,1.494,.791),(11.319,19.334,1.059,.532),(6.86,17.866,1.042,.239)]):
        pts=[(x,z,y+.014+.001*n)]
        for i in range(74):
            t=i*2*pi/74;rad=.941+.157*sin(t*3.4)+.068*cos(7*t)+grass.uniform(-.089,.106)
            pts.append((x+a*cos(t)*rad,z+c*sin(t)*rad,y+.014+.001*n))
        faces(pts,[(0,i+1,1+(i+1)%74) for i in range(74)],'Trail')
    for i in range(612):
        x=grass.uniform(-.2,16.1);z=grass.uniform(14.517,25.321)
        if (x-10.1)**2/5.47+(z-18.84)**2/.978<1 or abs(x-6.91)<1 and abs(z-18.31)<.645:continue
        for j in range(8):
            u=x+grass.uniform(-.11,.11);v=z+grass.uniform(-.107,.107);a=j*2.406;h=grass.uniform(.049,.162)
            faces([(u-.015*sin(a),v+.015*cos(a),y),(u+.015*sin(a),v-.015*cos(a),y),(u+.047*cos(a),v+.047*sin(a),y+h)],[(0,1,2)],'Shoot' if j%3 else 'Leaf')
    finish('HouseMeadow',bevel=0)
    # Boxwood around the gate. A rounded top with overlapping leaf sprays breaks up the silhouette.
    begin()
    hedge=Random(892)
    for side in [-1,1]:
        m=96
        for j in range(m):
            u=side*(2.11+17.28*j/m)
            top=1.108+.086*sin(u*.958)+.063*sin(3.54*u)+hedge.uniform(-.045,.045)
            for l in range(12):
                if l<7:
                    z=-12.634-.039*cos(u*3)+hedge.uniform(-.057,.038)
                    h=.11+l*.136+hedge.uniform(-.041,.041)
                else:
                    z=-12.533+.188*(l-7)
                    h=top-.114*(l==7)+hedge.uniform(-.041,.041)
                r=hedge.uniform(.171,.242)
                shade=['Boxwood','Laurel','Lime'][hedge.randrange(3)]
                # Outward tuft fronts use two faceted rings around a growing tip.
                points=[(u,z-r*.883,h+.023)]
                for i in range(6):
                    a=i*pi/3+.19
                    points.append((u+.824*r*cos(a),z-.17*r,h+.755*r*sin(a)))
                points.append((u,z+r*.638,h-.028))
                faces(points,[(0,1+i,1+(i+1)%6) for i in range(6)]+[(7,1+(i+1)%6,1+i) for i in range(6)],shade)
                for b2 in range(3):
                    x=u+hedge.uniform(-.081,.081)
                    d=z-r*.698;v=h+hedge.uniform(-.071,.1)
                    faces([(x-.047,d,v),(x+.009,d-.047,v+.073),(x+.04,d,v),(x,d+.014,v-.032)],[(0,1,2),(2,3,0)],'Shoot')
    finish('HouseHedge',bevel=0)
    # Ishikawacho. Local X points uphill, Y crosses the lane to the post office.
    begin()
    def facade(x,z,n,w,depth,style,sign):
        # Storeys with set back windows and a curved metal corner fascia.
        bottom=(x-1)*.129
        end=x+w*.5
        for floor in range(n):
            h=bottom+floor*2.91
            b(style,x,z+sign*depth*.5,h+1.45,w,depth,2.903)
            b('Concrete',x,z+sign*depth*.5,h-.043,w+.097,depth+.123,.19)
            for t in range(4):
                u=x+(t-1.5)*w/4
                b('Recess',u,z-sign*.053,h+1.71,1.7,.138,1.52)
                b('Glass',u,z-sign*.135,h+1.721,1.58,.073,1.436)
                for g in [-.795,0,.795]:b('Iron',u+g,z-sign*.186,h+1.72,.045,.055,1.473)
                b('Trim',u,z-sign*.178,h+.961,1.8,.364,.076)
                b('Trim',u,z-sign*.219,h+2.52,1.92,.508,.093)
            for t in range(2):
                d=z+sign*(1.651+3.24*t)
                b('Iron',x-w*.5-.058,d,h+1.596,.156,1.98,1.49)
                b('Glass',x-w*.5-.141,d,h+1.586,.119,1.886,1.386)
                b('Trim',x-w*.5-.221,d,h+1.621,.078,.049,1.492)
                b('Concrete',x-w*.5-.196,d,h+2.431,.508,2.282,.123)
                b(style,x-w*.5-.296,d+sign*.867,h+1.593,.231,.743,1.494)
        b('Concrete',x,z+sign*depth*.5,bottom+n*2.91,w+.486,depth+.47,.283)
        b('Concrete',x,z+sign*depth*.5,bottom-.91,w,depth,1.801)
        for off in [.441,w-.474]:post('Trim',x-w/2+off,z-sign*.318,bottom-1.194,bottom+n*2.91,.054)
    facade(4.793,4.31,3,9.41,7.2,'BlueTile',1)
    facade(14.187,-2.978,3,8.53,7.671,'Ivory',-1)
    # The down-slope corner of the post office.
    b('Iron',4.283,4.016,1.454,8.751,.437,2.97)
    for i in range(4):
        u=1.011+i*1.926
        b('Glass',u,3.774,1.58,1.847,.082,2.32)
        for y in [.576,2.59]:b('Trim',u,3.718,y,1.871,.084,.071)
        b('Trim',u+.916,3.726,1.581,.06,.083,2.362)
    b('Stone',4.388,3.717,3.253,8.686,.924,.921)
    for i in range(12):
        a=(i+.5)*pi/24
        b('Stone',.045-.921*cos(a),4.173-.921*sin(a),3.253,.151,.126,.931,a,'Z')
    b('Stone',-.883,7.415,3.253,.133,6.516,.934)
    for h in [3.19,3.461]:b('Vermilion',1.1,3.235,h,.851,.032,.089)
    b('Vermilion',1.1,3.235,3.03,.081,.032,.326)
    for t in range(3):
        x=4.1+t*1.509
        b('Trim',x,3.231,4.367,.069,1.522,.072)
        b('Iron',x,2.67,4.329,.214,.787,1.891)
        b(['Stone','Teal','Mist'][t],x-.123,2.67,4.329,.041,.728,1.766)
        for j in range(4):b('Gold' if t else 'Pine',x-.15,2.67,3.934+.281*j,.023,.281,.056)
    for j in range(2):
        b('Trim',2.47,3.433,.735+.696*j,.892,.489,.626)
        for i in range(8):b('Iron',2.446,3.182,.516+i*.059+.696*j,.69,.037,.022)
    for j in range(3):
        x=-.24+j*.598
        post('Iron',x,2.397,.104,1.091,.041)
        post('Vermilion',x,2.397,.894,.972,.045)
        ell('Bone',x,2.397,1.093,.081,.088,.098)
    for x,z,y in [(-.63,3.612,0),(2.32,2.236,.316),(11.6,2.293,1.461),(28.27,2.211,3.648),(-.06,-5.733,0)]:
        post('Concrete',x,z,y-.193,y+9.68,.137,14,.109)
        for h in [2.18,5.6,6.547,7.547,8.389]:post('Iron',x,z,y+h,y+h+.078,.147)
    # A narrow stepped frontage at the crest turns away from the access path to the park.
    for i in range(7):
        h=4.416+2.773*i
        b('Mist',38.33,13.771,h+1.356,11.514,13.229,2.79)
        for j in range(5):
            b('Glass',32.53,8.698+j*2.501,h+1.316,.121,1.841,1.972)
            b('Iron',32.436,8.698+j*2.501,h+1.321,.088,.055,2.032)
        b('Concrete',31.853,13.761,h+.106,1.621,13.8,.225)
        b('Mist',31.09,13.77,h+.666,.153,13.8,.967)
        b('Iron',31.068,13.77,h+1.157,.096,13.845,.099)
    finish('Ishikawa',bevel=.012)
    begin()
    # Raised parking panel, with a separate print face in Unity.
    b('Enamel',8.457,-5.37,2.399,.102,2.085,1.635)
    for z in [-6.319,-4.421]:post('Trim',8.482,z,.183,3.273,.036,16)
    # Boundary rail, posts and ticket machine.
    for i in range(14):post('Old',.69,-6.626+i*.277,.28,1.201,.023)
    for y in [.392,1.14]:tube('Old',(.69,-6.676,y),(.69,-3.001,y),.034)
    b('Stone',.71,-4.847,.172,.26,3.768,.331)
    b('Stone',8.762,-8.282,1.277,.672,.478,1.947)
    b('Iron',8.426,-8.275,1.622,.086,.356,.526)
    b('Gold',8.754,-8.281,2.228,.871,.646,.132)
    finish('Parking')
    # Compact parked cars. Separate wheel hubs, wheel arches, angled glass and seals.
    begin()
    outline=[(-1.888,.313),(-1.921,.777),(-1.723,.96),(-1.149,1.086),(-.603,1.581),(.913,1.567),(1.524,1.204),(1.676,.992),(1.696,.318)]
    p=[];ix=[]
    for s in [-1,1]:
        for z,h in outline:p.append((s*(.832-.14*max(0,h-1)),z,h))
    n=len(outline)
    for i in range(n):ix.append((i,(i+1)%n,(i+1)%n+n,i+n))
    ix.extend([tuple(range(n)),tuple(range(n,n*2))])
    faces(p,ix,'Enamel')
    for side in [-1,1]:
        for z in [-1.21,1.102]:
            tube('Recess',(.762*side,z,.331),(.888*side,z,.331),.33,20)
            tube('Trim',(.882*side,z,.331),(.9*side,z,.331),.21,16)
            tube('Iron',(.894*side,z,.331),(.92*side,z,.331),.067,8)
        for z in [-.356,.552]:
            b('Glass',.814*side,z,1.287,.039,.846,.429,-side*.146,'Y')
            b('Iron',.859*side,z+.192,.884,.087,.174,.043)
        b('Bone',side*.58,-1.876,.812,.429,.153,.163)
        b('Vermilion',side*.629,1.705,.881,.285,.045,.157)
        ell('Iron',side*.887,-.788,1.098,.271,.179,.146)
    b('Glass',0,-.89,1.351,1.461,.708,.063,.727)
    b('Recess',0,-1.933,.619,1.037,.041,.207)
    b('Bone',0,-1.96,.51,.456,.026,.169)
    finish('Compact',bevel=.019)
