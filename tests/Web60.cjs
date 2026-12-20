const fs=require("node:fs"),vm=require("node:vm"),assert=require("node:assert"),dir=process.argv[2];
const main={},pop={addEventListener(){}},doc={querySelector:s=>({"#main":main,"#pop":pop})[s],querySelectorAll:()=>[],addEventListener(){}};
const ctx=vm.createContext({document:doc,location:{hash:""},localStorage:{getItem:()=>null},scrollTo(){},addEventListener(){}});
const run=cmd=>vm.runInContext(cmd,ctx,{timeout:3000});
run(fs.readFileSync(dir+"/catalog.js","utf8"));run(fs.readFileSync(dir+"/bay.js","utf8"));
assert.ok(main.innerHTML.includes("0.6.1"));
assert.equal(run("species.length"),2400);
const ids=new Set();
for(let n=0;n<5;n++){run("waterView="+n+";draw()");assert.equal((main.innerHTML.match(/class="land"/g)||[]).length,6);}
for(let a=0;a<30;a++){
 ctx.location.hash="#water"+a;run('routeTo()');assert.equal(run("zone"),a);
 assert.ok(fs.existsSync(dir+"/media/pool"+a+".png"));
 if(a>8)assert.ok(fs.existsSync(dir+"/media/lake"+a+".png"));
 for(let page=0;page<4;page++){
  run("fishPage="+page+";draw()");
  assert.equal((main.innerHTML.match(/class="card"/g)||[]).length,20);
  for(const m of main.innerHTML.matchAll(/data-do="fish" data-n="([0-9]+)"/g))ids.add(+m[1]);
  assert.ok(main.innerHTML.includes("media/pool"+a+".png")&&!main.innerHTML.includes("undefined"));
 }
}
assert.equal(ids.size,2400);ctx.location.hash="#book";run("routeTo();fishQuery='#2400';draw()");assert.ok(main.innerHTML.includes("冷涡归墟龙鱼"));
run("zone=30;draw()");assert.equal((main.innerHTML.match(/class="card"/g)||[]).length,11);
for(const route of ["#plaza","#studio","#favorites","#home"]){ctx.location.hash=route;run("routeTo()");assert.ok(!main.innerHTML.includes("undefined"));}
console.log("PASS home, plaza, workshop, 120 atlas pages, 2400 unique entries, search and curios");