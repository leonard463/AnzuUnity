// Import the Poly Haven glTF meshes without a runtime package.
// A spatial grid merges twig and trunk detail. Thin the leaf clusters as whole sprays.
const fs=require('fs'), path=require('path');
const {Image,CanvasElement}=require('@napi-rs/canvas-win32-x64-msvc');
process.chdir(path.resolve(__dirname,'..'));
const raw='Local/raw/',out='Assets/Resources/Local/';
const doc=JSON.parse(fs.readFileSync(raw+'world.json'));
doc.meshes=doc.meshes.filter(m=>m.zone!=='Sapling'&&m.zone!=='Fern');
function read(f){
 return new Promise((resolve,reject)=>{const img=new Image();img.onload=()=>resolve(img);img.onerror=reject;img.src=fs.readFileSync(raw+f)});
}
async function plant(id,zone){
 const g=JSON.parse(fs.readFileSync(raw+id+'.gltf'));
 const bytes=fs.readFileSync(raw+id+'.bin');
 function attr(n){
  const a=g.accessors[n],b=g.bufferViews[a.bufferView];
  const A=({5126:Float32Array,5125:Uint32Array,5123:Uint16Array})[a.componentType];
  return new A(bytes.buffer,bytes.byteOffset+(b.byteOffset||0)+(a.byteOffset||0),a.count*({VEC2:2,VEC3:3,SCALAR:1})[a.type]);
 }
 for(const part of g.meshes[0].primitives){
  const name=g.materials[part.material].name;
  const leaf=!!g.materials[part.material].alphaMode;
  const a=part.attributes,p=attr(a.POSITION),n=attr(a.NORMAL),uv=attr(a.TEXCOORD_0),idx=attr(part.indices);
  const v=[],tri=[],count=p.length/3,lookup=new Int32Array(count);
  function add(i,x,y,z){
   lookup[i]=v.length/11;
   v.push(x,y,-z,n[i*3],n[i*3+1],-n[i*3+2],uv[i*2],1-uv[i*2+1],1,1,1);
  }
  if(!leaf){
   const grid=new Map(),scale=name.includes('trunk')?19:9;
   for(let i=0;i<count;i++){
    const x=p[3*i],y=p[3*i+1],z=p[3*i+2];
    const k=Math.floor(x*scale)*1e6+Math.floor(y*scale)*1000+Math.floor(z*scale);
    if(grid.has(k)){lookup[i]=grid.get(k);continue;}
    add(i,x,y,z);grid.set(k,lookup[i]);
   }
  }else if(zone==='Sapling'){
   const links=new Int32Array(count);for(let i=0;i<count;i++)links[i]=i;
   function find(i){while(links[i]!==i){links[i]=links[links[i]];i=links[i]}return i}
   for(let j=0;j<idx.length;j+=3){
    const r=find(idx[j]);links[find(idx[j+1])]=r;links[find(idx[j+2])]=r;
   }
   const centers=new Map();
   for(let i=0;i<count;i++){
    const r=find(i);
    if(((r*2654435761)>>>0)%13){lookup[i]=-1;continue;}
    if(!centers.has(r))centers.set(r,[0,0,0,0]);
    let c=centers.get(r);for(let k=0;k<3;k++)c[k]+=p[3*i+k];c[3]++;
   }
   for(let i=0;i<count;i++)if(lookup[i]>=0){
    const c=centers.get(find(i));
    const coord=k=>p[3*i+k]*2.25-1.25*c[k]/c[3];
    add(i,coord(0),coord(1),coord(2));
   }
  }else for(let i=0;i<count;i++)add(i,p[3*i]+.51,p[3*i+1],p[3*i+2]);
  for(let i=0;i<idx.length;i+=3){
    const x=lookup[idx[i]],y=lookup[idx[i+1]],z=lookup[idx[i+2]];
    if(x>=0&&x!==y&&x!==z&&y!==z)tri.push(x,z,y);
  }
  fs.writeFileSync(raw+name+'.v',new Uint8Array(new Float32Array(v).buffer));
  fs.writeFileSync(raw+name+'.i',new Uint8Array(new Int32Array(tri).buffer));
  const c=new CanvasElement(1024,1024),ctx=c.getContext('2d');
  ctx.drawImage(await read(name+'_diff_1k.jpg'),0,0);
  if(leaf){
    const tex=ctx.getImageData(0,0,1024,1024);
    ctx.drawImage(await read(id+'-alpha.png'),0,0);
    const alpha=ctx.getImageData(0,0,1024,1024);
    for(let i=0;i<tex.data.length;i+=4)tex.data[i+3]=alpha.data[i];
    ctx.putImageData(tex,0,0);
  }
  fs.writeFileSync(out+name+'.png',c.toBuffer('image/png'));
  doc.meshes.push({zone,kind:name,hex:'ffffff',file:name,tex:name,gloss:.2,cut:leaf?.32:0,count:v.length/11,indices:tri.length});
  console.log(name,tri.length/3,'triangles');
 }
}
async function main(){
 fs.copyFileSync(raw+'starmap_2020_8k_gal.exr',out+'MilkyWay.exr');
 for(const k of ['seaside_rock','gravel_concrete_03','japanese_cedar_planks','white_plaster_02','tree_bark_03','leafy_grass','wood_table_001','red_brick']){
   for(const ext of ['.jpg','-normal.jpg'])fs.copyFileSync(raw+k+ext,out+k+ext);
 }
 await plant('jacaranda_tree','Sapling');await plant('shrub_04','Fern');
 fs.writeFileSync(raw+'world.json',JSON.stringify(doc,null,1));
}
main().then(()=>process.exit(0)).catch(e=>{console.error(e);process.exit(1)});

