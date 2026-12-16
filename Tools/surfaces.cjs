// HDRP mask channels: metallic, occlusion, detail coverage, smoothness.
const fs=require('node:fs'), path=require('node:path');
const {Image,CanvasElement}=require('@napi-rs/canvas-win32-x64-msvc');
process.chdir(path.resolve(__dirname,'..'));
const src='Local/raw/',out='Assets/Resources/Local/';
async function build(){
 for(const f of fs.readdirSync(src).filter(f=>f.endsWith('-arm.jpg'))){
  const key=f.slice(0,-8);
  for(const s of ['.jpg','-normal.jpg','-height.jpg'])fs.copyFileSync(src+key+s,out+key+s);
  const i=await new Promise((resolve,reject)=>{
   const img=new Image();img.onload=()=>resolve(img);img.onerror=reject;img.src=fs.readFileSync(src+f);
  });
  const c=new CanvasElement(i.width,i.height),ctx=c.getContext('2d');
  ctx.drawImage(i,0,0);
  const pixels=ctx.getImageData(0,0,i.width,i.height),data=pixels.data;
  for(let j=0;j<data.length;j+=4){
   const ao=data[j],rough=data[j+1],metal=data[j+2];
   data[j]=metal;data[j+1]=ao;data[j+2]=255;data[j+3]=Math.max(32,255-rough);
  }
  ctx.putImageData(pixels,0,0);
  fs.writeFileSync(out+key+'-mask.png',c.toBuffer('image/png'));console.log(key,i.width,i.height);
 }
}
build();
