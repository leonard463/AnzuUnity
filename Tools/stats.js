for (let target of [scene,cape.scene]){
 target.updateMatrixWorld(true);
 let mats=new Map(),total=0;
 target.traverseVisible(o=>{
 if(!o.isMesh||o.isSkinnedMesh)return;
 const m=o.material, g=o.geometry, count=(o.count||1)*g.attributes.position.count;
 let info=mats.get(m)||[m.color?.getHexString()||'shader',m.map?.name||m.map?.image?.width||'',g.type.slice(0,-8),m.vertexColors||false,0,0];
 info[4]+=count;info[5]+=o.count||1;total+=count;mats.set(m,info);
 if(m.isShaderMaterial)log('shader',count,Object.keys(m.uniforms),g.type);
 });log('total',total);log([...mats.values()].map(row=>row.join(' ')).join('\n'));
}
log('gate',cape.gate,cape.floor,cape.height,shore.sea,shore.x(91),shore.level(91),cape.hinge.getWorldPosition(V()),chapel.trunk,parkLight.lamps.map(l=>l.point),Object.keys(eventFiles));
