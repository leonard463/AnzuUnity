// Only the loose UI images, their layout and four system sounds.
const fs = require("node:fs");
const path = require("node:path");
const source = path.resolve(process.argv[2] || require('../Local/paths.json').art);
const out = path.resolve(__dirname,"../Assets/Resources/Local/Clover");
fs.mkdirSync(out,{recursive:true});
const sheets = {
  title: /^(title_logo|bg_[1-4]|start|continue|load|extra|config|exit)$/,
  quickmenu: /^(base|q_save|q_load|save|load|backlog|config|title|exit|tab)$/,
  backlog: /^(base|pageup|pagedown|slider|action|jump|uframe|dframe)$/,
  dialog: /^(window|yes|no)$/,
  window: /^window$/,
  qlpopup: /^base$/,
  config: /^(uframe|dframe|back|tab_game|tab_sound|slider)$/,
  extra_bgm: /^bg$/,
  extra_cg: /^(bg|uframe|page\d+|item\d+)$/,
  save: /^(bg|uframe|page\d+|data\d|data_q)$/,
  load: /^(bg|uframe)$/
};
const rows = [];
const textures = new Map();
function copyPNG(file,id) {
  const bytes = fs.readFileSync(path.join(source,file+".png"));
  const hash = require("node:crypto").createHash("sha256").update(bytes).digest("hex");
  if(!textures.has(hash)){
    textures.set(hash,id);
    fs.writeFileSync(path.join(out,id+".png"),bytes);
  }
  return {file:textures.get(hash), w:bytes.readUInt32BE(16),h:bytes.readUInt32BE(20)};
}
for(const [sheet,include] of Object.entries(sheets)){
  const csv = fs.readFileSync(path.join(source,"uipsd",sheet+".csv"),"utf8");
  for(const line of csv.trim().split(/\r?\n/)){
    const [tag,key,name,x,y,w,h,state] = line.split(",");
    if(!include.test(key))continue;
    let id = sheet+"_"+key;
    if(tag==="type"){
      rows.push({id,x:+x,y:+y,w:+w,h:+h});
      continue;
    }
    if(tag!=="file" || name.includes(";nosave") || name.includes("%copy") ||
       ["thum","mask","disabled"].includes(state))continue;
    id += "_"+(state||"base");
    rows.push({id,x:+x,y:+y,...copyPNG("uipsd/"+name,id)});
  }
}
rows.push({id:"leaf",x:0,y:0,...copyPNG("main/icon_page","leaf")});
fs.writeFileSync(path.join(out,"layout.json"),JSON.stringify({rows}));
for(const cue of ["over","main","sub","conf"])
  fs.copyFileSync(path.join(source,"sound/sysse/sysse_"+cue+".ogg"),path.join(out,cue+".ogg"));
console.log("Clover UI:",rows.length,"layout entries,",textures.size,"unique PNGs, 4 system sounds");
