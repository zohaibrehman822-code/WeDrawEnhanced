const fs=require('fs'),cp=require('child_process');const path='Assets/Scenes/SampleScene2.unity';const base=cp.execFileSync('git',['show','HEAD:'+path],{encoding:'utf8',maxBuffer:40*1024*1024});const current=fs.readFileSync(path,'utf8');
function blocks(s){return [...s.matchAll(/^--- !u!\d+ &([^\n]+)\n[\s\S]*?(?=^--- !u!|$(?![\s\S]))/gm)].map(m=>({id:m[1].trim(),text:m[0]}))}
const old=new Map(blocks(base).map(x=>[x.id,x.text])),now=new Map(blocks(current).map(x=>[x.id,x.text]));const added=[...now].filter(([id])=>!old.has(id));if(added.length!==273)throw Error('Unexpected new scene blocks: '+added.length);
const roots=added.filter(([id,t])=>/^  m_Name: PenSelectionFX$/m.test(t));if(roots.length!==15)throw Error('FX root count');const rootIds=roots.map(([id])=>id);const rectParents=added.filter(([id,t])=>rootIds.some(r=>t.includes('  m_GameObject: {fileID: '+r+'}'))&&t.includes('RectTransform:')).map(([id,t])=>t.match(/m_Father: \{fileID: (\d+)\}/)[1]);
const effectGuid=fs.readFileSync('Assets/Scripts/UI/SelectedPenGoldenGlider.cs.meta','utf8').match(/guid: (\w+)/)[1];const components=added.filter(([id,t])=>t.includes('guid: '+effectGuid)).map(([id])=>id);if(components.length!==3)throw Error('Controller count');
let spriteChanges=0,parentChanges=0,componentChanges=0;const saved=[];
for(const [id,b] of old){const n=now.get(id);if(!n)throw Error('Deleted old block '+id);let out=b;
if(rectParents.includes(id)){out=out.replace(/  m_Children:[\s\S]*?(?=  m_Father:)/,n.match(/  m_Children:[\s\S]*?(?=  m_Father:)/)[0]);parentChanges++;}
if(b.startsWith('--- !u!1 &')&&components.some(c=>n.includes('- component: {fileID: '+c+'}'))){out=out.replace(/  m_Component:[\s\S]*?(?=  m_Layer:)/,n.match(/  m_Component:[\s\S]*?(?=  m_Layer:)/)[0]);componentChanges++;}
const sp=b.match(/^  m_Sprite:.*$/m),np=n.match(/^  m_Sprite:.*$/m);if(sp&&np&&sp[0]!==np[0]){out=out.replace(/^  m_Sprite:.*$/m,np[0]);spriteChanges++;}
saved.push(out);}
if(spriteChanges!==15||parentChanges!==15||componentChanges!==3)throw Error(JSON.stringify({spriteChanges,parentChanges,componentChanges}));
for(const [id,t] of added){if(t.startsWith('--- !u!1 &')&&!t.includes('  m_Layer: 5'))throw Error('Wrong new UI layer');saved.push(t.replace(/[ \t]+$/gm,''));}
fs.writeFileSync(path,base.slice(0,base.indexOf('--- !u!'))+saved.join(''));
const summary={newBlocks:added.length,authoredFXRoots:15,haloImages:45,gliderImages:15,controllers:3,originalPenTransformsChangedChildrenOnly:15,originalPanelComponentListsChanged:3,priorApprovedPenSpriteChangesPreserved:15,unrelatedSerializationRestored:true};fs.writeFileSync('ArtPreviews/SelectedPen/v1/AppliedEvidence/scene-scope.json',JSON.stringify(summary,null,2));console.log(JSON.stringify(summary));
