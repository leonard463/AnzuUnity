// Bake world-space instances into material batches. Source Z up becomes Unity Y up.
const meta={lights:parkLight.lamps.map(v=>triplet(v.point)),friend:triplet(wallFriend.position),
    pictures:eventFiles.cg.length,wishes:eventFiles.delays,parts:[],bones:[],shapes:[],meshes:[]};
function triplet(p){return [p.x,p.z,p.y]}
function point(a){return {x:a[0],y:a[1],z:a[2]}}
meta.friend=point(meta.friend);meta.lights=meta.lights.map(point);
const canvases=new Map();
function mapped(m){
 if(!m.map)return '';
 if(m.map.name)return m.map.name;
 if(!canvases.has(m.map)){
   const k='art'+canvases.size;
   canvases.set(m.map,k);write(k+'.png',m.map.image.toBuffer('image/png'));
 }
 return canvases.get(m.map);
}
function collect(graph,zone){
 graph.updateMatrixWorld(true);
 const batches=new Map();
 graph.traverseVisible(o=>{
   if(!o.isMesh||o.isSkinnedMesh||o===petalCloud||o===skidCloud||o===shadow||o===scatter||o===park.gust||o.count===0)return;
   const m=o.material,g=o.geometry;
   if(m.isShaderMaterial && o!==waterSurface && g.parameters?.width!==1540 && g.type!=='CircleGeometry')return;
   if(m.transparent && m.opacity<.8 && !m.isShaderMaterial)return;
   let area=zone;
   for(let cur=o;cur;cur=cur.parent)if(cur===cape.hinge)area='Door';
   const key=area+m.uuid;
   if(!batches.has(key))batches.set(key,{area,m,objects:[]});
   batches.get(key).objects.push(o);
 });
 for(const {area,m,objects} of batches.values()){
   const first=objects[0],geo=first.geometry;
   const color=m.color?.getHexString()||'ffffff',tex=mapped(m);
   let kind=color;
   const deck=statics.indexOf(first);
   if(deck>=0)kind='deck'+data.scene[deck].m;
   else if(first===waterSurface)kind='pool';
   else if(m.isShaderMaterial)kind=geo.type==='CircleGeometry'?'gate':'sea';
   else if(m.onBeforeCompile.toString().includes('glassP'))kind='glass';
   else if(m.customProgramCacheKey().includes('float lane='))kind='plaza';
   else if(tex)kind=tex;
   let vc=m.vertexColors||objects.some(o=>o.instanceColor);
   const solid=area!=='Book'&&area!=='Toy'&&area!=='Bird'&&area!=='Pop'&&
     !m.transparent&&!m.alphaTest&&!m.isShaderMaterial&&!['deck2','465b36','325e39','fff8df','ffb941','edffff','afffff','fff9de'].includes(kind)
     &&!first.name.includes(ignoredProp)&&!(area==='Cape'&&geo.attributes.position.count>200000);
   const info={zone:area,kind,hex:color,tex,vc:!!vc,solid:!!solid,cut:m.alphaTest||0,
       gloss:1-(m.roughness??.75),metal:m.metalness||0,glow:m.isMeshBasicMaterial};
   const count=objects.reduce((n,o)=>n+(o.count??1)*o.geometry.attributes.position.count,0);
   const indices=objects.reduce((n,o)=>n+(o.count??1)*(o.geometry.index?.count||o.geometry.attributes.position.count),0);
   const v=new Float32Array(count*11),idx=new Int32Array(indices);
   let n=0,j=0;
   const p=V(),normal=V(),col=new T.Color(),ci=new T.Color(),mat=new T.Matrix4(),nm=new T.Matrix3();
   for (const o of objects){
     const g=o.geometry;
     if(!g.attributes.normal)g.computeVertexNormals();
     const {position,uv,normal:no,color:cc}=g.attributes;
     for(let i=0;i<(o.count??1);i++){
       if(o.isInstancedMesh){o.getMatrixAt(i,mat);mat.premultiply(o.matrixWorld)}
       else mat.copy(o.matrixWorld);
       if(area==='Door')mat.premultiply(cape.hinge.matrixWorld.clone().invert());
       nm.getNormalMatrix(mat);
       if(o.instanceColor)o.getColorAt(i,ci);else ci.setRGB(1,1,1);
       const base=n;
       for(let k=0;k<position.count;k++,n++){
         p.fromBufferAttribute(position,k).applyMatrix4(mat);normal.fromBufferAttribute(no,k).applyNormalMatrix(nm);
         col.copy(ci);if(cc&&m.vertexColors)col.multiply(new T.Color().fromBufferAttribute(cc,k));
         let u=uv?.getX(k)||0,w=uv?.getY(k)||0;
         if(!tex){
           const ax=abs(normal.x),ay=abs(normal.y),az=abs(normal.z);
           u=ax>ay&&ax>az?p.y:p.x;w=az>ax&&az>ay?p.y:p.z;
           if(kind==='plaza'){u=(p.x-FX)/32+.5;w=(p.y-FY)/32+.5}
           if(kind==='pool'||kind==='sea'){u=p.x*.31;w=p.y*.31}
           if(kind==='gate'){u=uv.getX(k);w=uv.getY(k)}
         }
         v.set([p.x,p.z,p.y,normal.x,normal.z,normal.y,u,w,col.r,col.g,col.b],n*11);
       }
       const flip=mat.determinant()>0;
       for(let k=0;k<(g.index?.count||position.count);k+=3){
         idx[j++]=base+(g.index?g.index.getX(k):k);
         const a=k+(flip?2:1),b=k+(flip?1:2);
         idx[j++]=base+(g.index?g.index.getX(a):a);
         idx[j++]=base+(g.index?g.index.getX(b):b);
       }
     }
   }
   const file='m'+meta.meshes.length;
   write(file+'.v',new Uint8Array(v.buffer));write(file+'.i',new Uint8Array(idx.buffer));
   meta.meshes.push({...info,file,count,indices});
 }
}
collect(scene,'Park');collect(cape.scene,'Cape');
function prop(obj,zone){
 obj.removeFromParent();obj.visible=true;obj.position.set(0,0,0);
 obj.quaternion.identity();obj.scale.setScalar(1);collect(obj,zone);
}
prop(makePlush(),'Toy');prop(flock[0].gull,'Bird');prop(toy,'Pop');
walks.reading=true;storyTime();walks.reading=false;prop(walks.book,'Book');
meta.bones=data.bones.map(([name,parent],i)=>({name,parent,pos:point(triplet(rig[i].start))}));
for(const [i,o] of data.parts.entries()){
 const tag=o.t,g=hero.children.filter(o=>o.isSkinnedMesh)[i].geometry;
 const {position,normal,uv,skinIndex,skinWeight,tone,slot}=g.attributes;
 const school=tag>=21;
 const tex=school?(tag===26?'shose_BC':'fuku'):({1:'body',2:'atri_face_BC',3:'hair_f',4:'hair_b',16:'hair_f',17:'atri_face_BC'})[tag]||'';
 const count=position.count,v=new Float32Array(count*19),indices=[];
 for(let k=0;k<count;k++){
  const pc=V().fromBufferAttribute(position,k),nc=V().fromBufferAttribute(normal,k);
  const c=tone?V().fromBufferAttribute(tone,k):V(1,1,1);
  const ids=new T.Vector4().fromBufferAttribute(skinIndex,k),weights=new T.Vector4().fromBufferAttribute(skinWeight,k);
  weights.divideScalar(weights.manhattanLength()||1);
  v.set([...triplet(pc),...triplet(nc),uv.getX(k),uv.getY(k),...c.toArray(),...ids.toArray(),...weights.toArray()],k*19);
 }
 const file='part'+i;
 write(file+'.v',new Uint8Array(v.buffer));
 // Body masks follow the two costumes. Keep eyes and face on a shared morph mesh.
 for(const mode of tag===1?[0,1]:[-1]){
  indices.length=0;
  for(let k=0;k<g.index.count;k+=3){
   const a=g.index.getX(k),b=g.index.getX(k+1),c=g.index.getX(k+2);
   if(tag===1||tag===21){
    const z=(position.getZ(a)+position.getZ(b)+position.getZ(c))/3;
    const x=abs((position.getX(a)+position.getX(b)+position.getX(c))/3);
    if(tag===21?z<1.19&&x<.113:mode===1?z<.665||(z>.83&&z<1.294&&x<.419):z<.86||(z<1.279&&x<.414)) continue;
   }
   indices.push(a,c,b);
  }
  const indexFile=file+'_'+mode+'.i';
  write(indexFile,new Uint8Array(new Int32Array(indices).buffer));
  meta.parts.push({tag,file,indexFile,tex,count,indices:indices.length,vc:!!tone,
       mode:tag===1?mode:o.shared||[2,3,4,16,17].includes(tag)?-1:school?1:0});
 }
}
for(const [name,delta] of Object.entries(face.morph)){
 write('shape'+meta.shapes.length,new Uint8Array(delta.buffer));meta.shapes.push(name);
}
write('world.json',JSON.stringify(meta,null,1));
log(meta.meshes.length,'batches',meta.meshes.reduce((a,o)=>a+o.indices/3,0),'triangles',meta.parts.length,'body meshes',meta.friend);
