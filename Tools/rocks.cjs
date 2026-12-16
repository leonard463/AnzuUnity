// Convert Poly Haven's single-primitive shore surveys to the project's static vertex layout.
const fs=require('node:fs'),path=require('node:path');
const {MeshoptSimplifier:reduce}=require('meshoptimizer');
process.chdir(path.resolve(__dirname,'..'));
async function convert(){
  await reduce.ready;
  const meshes=[];
  for(const id of ['coastal_cliff_01','coastal_cliff_02','coast_rocks_05']){
    const g=JSON.parse(fs.readFileSync('Local/raw/'+id+'.gltf'));
    const bytes=fs.readFileSync('Local/raw/'+id+'.bin');
    function read(index){
      const a=g.accessors[index],view=g.bufferViews[a.bufferView];
      const ArrayType={5126:Float32Array,5123:Uint16Array,5125:Uint32Array}[a.componentType];
      return new ArrayType(bytes.buffer,bytes.byteOffset+(view.byteOffset||0)+(a.byteOffset||0),
                           a.count*({VEC2:2,VEC3:3,SCALAR:1})[a.type]);
    }
    const p=g.meshes[0].primitives[0],tri=new Uint32Array(read(p.indices));
    const xyz=read(p.attributes.POSITION),n=read(p.attributes.NORMAL),uv=read(p.attributes.TEXCOORD_0);
    for(const lod of [0,1]){
      const target=id.startsWith('coastal')?[27000,5000]:[4900,750];
      const [ix]=reduce.simplifyWithAttributes(tri,xyz,3,uv,2,[.14,.14],null,target[lod]*3,.08,['Prune']);
      const [remap,count]=reduce.compactMesh(ix);
      const v=new Float32Array(11*count);
      for(let i=0;i<remap.length;i++){
        const j=remap[i];
        if(j>=count)continue;
        v.set([xyz[3*i],xyz[3*i+1],-xyz[3*i+2],n[3*i],n[3*i+1],-n[3*i+2],uv[2*i],1-uv[2*i+1],1,1,1],j*11);
      }
      for(let i=0;i<ix.length;i+=3)[ix[i+1],ix[i+2]]=[ix[i+2],ix[i+1]];
      const file=id+'-lod'+lod;
      fs.writeFileSync('Local/raw/'+file+'.v',v);
      fs.writeFileSync('Local/raw/'+file+'.i',ix);
      meshes.push({file,kind:id,count,indices:ix.length});
      console.log(file,tri.length/3,'->',ix.length/3);
    }
  }
  fs.writeFileSync('Local/raw/shore.json',JSON.stringify({meshes}));
}
convert();
