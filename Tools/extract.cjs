// Run the scene builders without a browser.
const fs = require('node:fs'), vm = require('node:vm'), zlib = require('node:zlib');
const {CanvasElement, GlobalFonts} = require('@napi-rs/canvas-win32-x64-msvc');
const path = require('node:path');
process.chdir(path.resolve(__dirname,'..'));
const paths = require('../Local/paths.json');
const input = paths.scene;
const out = 'Local/raw/';
fs.mkdirSync(out,{recursive:true});
const html = fs.readFileSync(input,'utf8');
const scripts=html.split('<script>').map(s=>s.split('</script>')[0]);
const elem = {getAttribute:()=>'',addEventListener(){},querySelectorAll:()=>[],querySelector:()=>elem,style:{},classList:{add(){},toggle(){},remove(){}},setAttribute(){}};
const ctx=vm.createContext({
  ignoredProp: paths.prop,
  console, innerWidth:1600,innerHeight:900,location:{search:''},devicePixelRatio:1,
  localStorage:{getItem:()=>null}, URLSearchParams,
  window:{addEventListener(){}}, document:{body:elem,getElementById:()=>elem,querySelectorAll:()=>[],
  createElement:key=>key==='canvas'?new CanvasElement(256,256):elem},
  unzip:s=>Uint8Array.from(zlib.gunzipSync(Buffer.from(s,'base64'))).buffer,
  write:(k,b)=>fs.writeFileSync(out+k,b), log:console.log
});
function run(src,filename){return vm.runInContext(src,ctx,{filename,displayErrors:false})}
try{
  GlobalFonts.registerFromPath(path.join(process.env.SystemRoot,'Fonts','msyh.ttc'),'Yu Mincho');
  run(scripts[2],'three');
  run(scripts[3],'database');
  // Reserve the rear walk beside the brick hall before growing the branches.
  // Garden coordinates use -X, -Z relative to the fountain. Keep the original ring of cherries.
  const stage=scripts[4].split('boot().catch')[0]
    .replace('function tallTree(x,y,h,r,hero=false){',
      '$& if(x>2 && x<31 && y>16 && y<23.85) y=24.1+(y-16)*.67;')
    .replace('function shrub(x,y,s){',
      '$& if(x>2 && x<31 && y>15.7 && y<23+1.22*s) y=23+1.16*s+(y-15.7)*.39;');
  run(stage,'scene');
  run(String.raw`
    buf=unzip(payload);
    for (const name of Object.keys(files)) {textures[name]=new T.Texture();textures[name].name=name}
    scene=new T.Scene(); mirrorRT={texture:new T.Texture()};camera=new T.PerspectiveCamera();
    buildStage();initCharacter();makeExtras();initParkEvents();initCrossing();initCape();
    log('V',data.edition,scene.children.length,cape.scene.children.length,rig.length, Object.keys(face.morph));
    animate();
  `,'prepare');
  for(const file of process.argv.slice(2))run(fs.readFileSync('Tools/'+file+'.js','utf8'),file);
  if(process.argv.includes('content')){
    const save=(k,url)=>fs.writeFileSync(out+k,Buffer.from(url.split(',')[1],'base64'));
    const db=run('({files,voiceFiles,eventFiles,capeTrack,nightFile})','images');
    for(const [k,url] of Object.entries(db.files))save(k+'.'+url.split(';')[0].split('/')[1],url);
    for(const [k,url] of Object.entries(db.voiceFiles))save(k+'.wav',url);
    save('portNight.jpg',db.nightFile);
    save('cape.mp3',db.capeTrack);
    save('park.ogg',html.match(/<audio id="bgm"[^>]+src="([^"]+)"/)[1]);
    save('poster.png',html.match(/<img[^>]*src="(data:image\/png;base64,[^"]+)"/)[1]);
    db.eventFiles.cg.forEach((u,i)=>save('cg'+i+'.png',u));
    db.eventFiles.fortune?.forEach((u,i)=>save('wish'+i+'.png',u));
    console.log(Object.keys(db.eventFiles),Object.keys(db.files));
  }
  process.exit(0);
}catch(e){ console.error(e.stack.split('\n').filter(l=>l.length<500).slice(0,14).join('\n'));process.exit(1) }

