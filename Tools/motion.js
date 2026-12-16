// Sample the HTML's procedural animation on its own bind skeleton.
const clipList=[],shapes=Object.keys(face.morph);
let emotion={};
expr=s=>emotion=s;
px=FX+8.64;py=FY-2.36;turn=az=0;groundLevel=0;
const quat=q=>[-q.x,-q.z,-q.y,q.w];
function bake(name,seconds,update){
 const frames=Math.round(seconds*24),values=[];
 first=true;dt=seconds/frames;
 for(let i=0;i<frames;i++){
   const f=i/frames;
   t=f*seconds+7.14;phase=f*TAU;pushPhase=phase;
   pose=-1;perch=null;cape.climb=null;cape.active=false;moods.selected=0;
   groundSit=sitProgress=wariza=air=flipping=gait=running=hop=squat=seat=recline=exercise=aimBlend=slide.blend=posture=0;
   walks.praying=walks.reading=walks.seatedRead=false;heartToy.scene=null;
   update(f);animate();
   values.push(root.position.z,...quat(pivot.quaternion),...tripletForMotion(bone['グルーブ'].position));
   for(const b of rig)values.push(...quat(b.quaternion));
   for(const k of shapes)values.push(emotion[k]||0);
 }
 if(!values.every(Number.isFinite))throw Error(name);
 const file='anim'+clipList.length;
 write(file,new Uint8Array(new Float32Array(values).buffer));
 clipList.push({name,file,seconds,frames});
}
function tripletForMotion(p){return [p.x,p.z,p.y]}
bake('idle',3.57,()=>{});
bake('walk',TAU/8.85,()=>gait=1);
bake('run',TAU/13.76,()=>running=gait=1);
bake('crouch',1.8,()=>squat=1);
bake('crawl',.93,()=>gait=squat=1);
bake('jump',.74,()=>air=1);
bake('flip',.69,()=>air=flipping=1);
bake('hop',.54,()=>air=hop=squat=1);
bake('slide',.7,f=>{slide.blend=1;slide.age=f*.7});
bake('push',1.76,()=>exercise=1);
bake('aim',1.5,()=>aimBlend=1);
for(let i=0;i<=10;i++)bake('pose'+i,i===10?.97:3.57,()=>{
  pose=i;posture=1;if(i===7)groundSit=sitProgress=1;jacks.start=7.14;
});
for(let i=4;i<=9;i++)bake('mood'+i,3.57,()=>moods.selected=i);
function sit(){seat=1;perch={stage:'sit',drew:true,age:1}}
bake('sit',1.785,sit);
bake('hug',4.78,f=>{sit();perch.welcome=true;perch.age=f*4.78});
bake('plush',9.6,f=>{sit();perch.toyAt=t-f*9.6});
bake('lie',3.57,()=>{recline=1;perch={wall:true,flat:true}});
bake('pray',2,()=>walks.praying=true);
bake('read',3.57,()=>walks.reading=true);
bake('grass',3.57,()=>{wariza=groundSit=sitProgress=1;walks.reading=walks.seatedRead=true});
bake('ladder',.93,()=>{cape.active=true;cape.climb={stride:phase,weight:1}});
bake('place',1.5,()=>{heartToy.scene={look:1,down:0,grip:1,raise:1,q:0,hold:V(0,-.32,1.61)}});
write('clips.json',JSON.stringify({clips:clipList}));
log(clipList.length,'clips');
