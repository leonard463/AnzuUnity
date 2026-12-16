// Local-only Unity import files. No game media goes into source control.
const fs=require('node:fs'),path=require('node:path');
const {Image,CanvasElement}=require('@napi-rs/canvas-win32-x64-msvc');
process.chdir(path.resolve(__dirname,'..'));
const raw='Local/raw/', out='Assets/Resources/Local/';
fs.mkdirSync(out,{recursive:true});
function read(name){
 return new Promise((resolve,reject)=>{
  let img=new Image();img.onload=()=>resolve(img);img.onerror=reject;img.src=fs.readFileSync(raw+name);
 });
}
function save(name,canvas){fs.writeFileSync(out+name+'.png',canvas.toBuffer('image/png'))}
async function importImages(){
 for(let f of fs.readdirSync(raw)){
  if(/\.(mp3|ogg|wav|png)$/i.test(f)&&!f.startsWith('White20D'))fs.copyFileSync(raw+f,out+f);
  if(!f.endsWith('.webp')||/port|sunlight|Pinafore|rough/.test(f))continue;
  let i=await read(f),c=new CanvasElement(i.width,i.height);
  c.getContext('2d').drawImage(i,0,0);save(f.split('.')[0],c);
 }
}
// Cylindrical projection of the source harbour at its original bearing.
async function panorama(night,coast){
 const w=4096,h=2048,sky=new CanvasElement(w,h),ctx=sky.getContext('2d');
 function pixels(i){
   const c=new CanvasElement(i.width,i.height),p=c.getContext('2d');p.drawImage(i,0,0);
   const d=p.getImageData(0,0,i.width,i.height).data;
   return (u,v,k)=>d[4*(Math.floor((1-v)*(i.height-1))*i.width+Math.floor(u*(i.width-1)))+k];
 }
 const city=pixels(await read(night?'portNight.jpg':'port.webp')),cloud=pixels(await read('sunlight.webp'));
 const img=ctx.createImageData(w,h);
 let seed=14781;
 const clamp=x=>Math.min(1,Math.max(0,x)),mix=(a,b,t)=>a+(b-a)*clamp(t);
 for(let x=0;x<w;x++){
   const angle=(.75-x/w)*2*Math.PI,theta=Math.atan2(Math.sin(angle),Math.cos(angle));
   const u=night?.5065+.27035*(theta-1.31):.54+.277*(theta-1.31);
   const a=u-.46,horizon=night?.60:.803-.49*a*a-.079*a;
   for(let y=0;y<h;y++){
     const e=(.5-y/h)*Math.PI,at=(x+y*w)*4;
     const v=horizon+(night?e*2.09:(e+.006)*1.08);
     const harbor=coast?0:clamp(Math.min((u-.005)*10,(.995-u)*10,(.13-e)*13,(e+.32)*6,night?Math.min(v,1-v)*7:1));
     seed=(Math.imul(1664525,seed)+1013904223)>>>0;
     const star=night&&e>.08&&seed/4294967296<.0012*Math.cos(e)?(82+seed%153)*clamp((1.57-e)*4):0;
     for(let k=0;k<3;k++){
       const sunlight=cloud((1.29+theta/6.283)%1,clamp(.59+Math.max(0,e)*.24),k);
       let skyTone=night?mix([54,71,112][k],[7,14,41][k],e*2)+star:
        mix([186,219,248][k],sunlight*[.73,.91,1.1][k],Math.min(.94,Math.max(0,e+.04)*4.4));
       if(!night)skyTone=mix(skyTone,[71,119,179][k],clamp((e-.94)*1.59)**1.65);
       if(e<0)skyTone=mix(skyTone,(night?[8,17,33]:[84,119,138])[k],-e*4);
       img.data[at+k]=harbor?mix(skyTone,city(u,clamp(v),k),harbor):skyTone;
     }
     img.data[at+3]=255;
   }
 }
 ctx.putImageData(img,0,0);
 save((coast?'Cape':'Harbor')+(night?'Night':'Day'),sky);
}
async function skyline(){
 const localPhoto=require('../Local/paths.json').bay;
 if(fs.existsSync(localPhoto))fs.copyFileSync(localPhoto,out+'BayDay.jpg');
 else {
   const img=await read('port.webp');
   const c=new CanvasElement(4096,1100);c.getContext('2d').drawImage(img,0,0);
   fs.writeFileSync(out+'BayDay.jpg',c.toBuffer('image/jpeg',98));
 }
 fs.copyFileSync(raw+'portNight.jpg',out+'BayNight.jpg');
}
function pavement(){
 const n=4096,c=new CanvasElement(n,n),p=c.getContext('2d'),img=p.createImageData(n,n);
 const frac=x=>x-Math.floor(x);
 for(let y=0;y<n;y++)for(let x=0;x<n;x++){
  const u=32*(x/n-.5),v=32*(.5-y/n),r=Math.hypot(u,v),lane=(r-3.94)/.397,row=Math.floor(lane);
  let a=(Math.atan2(v,u)/6.283185+.5)*Math.max(20,Math.floor((row*.397+4.14)*7.84))+(row%2)*.5,b=lane;
  if(r>=12.676){a=u*1.52+Math.floor(v*2.85)*.5;b=v*2.85}
  const seam=Math.min(frac(a),1-frac(a),frac(b),1-frac(b));
  const line=.45+.55*Math.min(1,Math.max(0,(seam-.006)*42));
  const speckle=frac(Math.sin(x*78.23+y*17.33)*29741);
  const gr=.79+.22*frac(Math.sin(Math.floor(a)*72+Math.floor(b)*72.6)*27391)+speckle*.085;
  const rgb=row===6||row===8||row===16?[76,76,75]:r<6.32||r>10.68?[184,134,105]:[203,195,182];
  let k=(y*n+x)*4;
  for(let ch=0;ch<3;ch++)img.data[k+ch]=rgb[ch]*gr*line*(r<4.09?.77:1);
  img.data[k+3]=255;
 }
 p.putImageData(img,0,0);save('StoneRings',c);
}
function glass(){
 const c=new CanvasElement(512,512),p=c.getContext('2d');
 p.fillStyle='#262d4a';p.fillRect(0,0,512,512);
 const colors=['#1f7999','#2278ba','#f7bc52','#73bfbd','#bddbe4','#3653a3','#549eb5'];
 for(let i=-9;i<25;i++)for(let j=-9;j<25;j++){
  p.beginPath();p.moveTo(i*32,j*48);p.lineTo(i*32+14,j*48+22);p.lineTo(i*32,j*48+44);p.lineTo(i*32-14,j*48+22);
  p.fillStyle=colors[Math.abs(i*39+j*j)%7];p.fill();
 }
 save('Stained',c);
}
function vertexLit(){
 const dir=path.join(path.dirname(require('../Local/paths.json').unity),'Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/');
 const lit=fs.readFileSync(dir+'Lit.shader','utf8').replace('Shader "HDRP/Lit"','Shader "Anzu/VertexLit"')
    .replaceAll('Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/LitData.hlsl','Assets/Resources/Local/AnzuLitData.hlsl');
 const code=fs.readFileSync(dir+'LitData.hlsl','utf8').replace('float alpha = GetSurfaceData(input, layerTexCoord, surfaceData, normalTS, bentNormalTS);',s=>s+'\n#if defined(VARYINGS_NEED_COLOR)\n    surfaceData.baseColor *= input.color.rgb;\n#endif\n');
 fs.writeFileSync(out+'AnzuLit.shader',lit);
 fs.writeFileSync(out+'AnzuLitData.hlsl',code);
}
async function main(){
 await skyline();
 if(process.argv.includes('bay'))return;
 if(!process.argv.includes('sky')){vertexLit();glass();await importImages();pavement();}
 for(const night of [false,true])for(const coast of [false,true])await panorama(night,coast);
 console.log('Prepared HDRP textures, cubemaps and local audio');
}
main().then(()=>process.exit(0)).catch(e=>{console.error(e);process.exit(1)});

