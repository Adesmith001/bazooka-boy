"""Package an already exported, native-verified Unity build as an offline PWA."""
import hashlib
import json
import shutil
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'UnityGame/Builds/Web'
BUILD=OUT/'Build'
report=json.loads((ROOT/'docs/campaign-validation.json').read_text())
source=ROOT/'UnityGame/Assets/Resources/levels.json'
source_hash=hashlib.sha256(source.read_bytes()).hexdigest()
assert report['status']=='passed' and report['passed']==500 and report['failed']==0,'All 500 native replays must pass before packaging'
assert report['sourceSha256']==source_hash,'Native validation does not match the current campaign JSON'
rules=b''.join(p.name.encode()+b'\0'+p.read_text(encoding='utf-8').encode()+b'\0' for p in sorted((ROOT/'UnityGame/Assets/Scripts').glob('*.cs')) if not p.name.endswith('Replay.cs'))
assert report['rulesSha256']==hashlib.sha256(rules).hexdigest(),'Native validation does not match current gameplay code'
resources=sorted(p for p in BUILD.rglob('*') if p.is_file())
assert resources,'Export the Unity web build first'
def choose(suffixes):
    found=[p.relative_to(OUT).as_posix() for p in resources if any(p.name.endswith(s) for s in suffixes)]
    assert len(found)==1,(suffixes,found)
    return found[0]
config=dict(dataUrl=choose(('.data','.data.unityweb')),frameworkUrl=choose(('.framework.js','.framework.js.unityweb')),
            codeUrl=choose(('.wasm','.wasm.unityweb')),streamingAssetsUrl='StreamingAssets',companyName='Adesmith',productName='Blast Puzzle',productVersion='1.0.0')
loader=choose(('.loader.js',))
for name in ('app-icon180.png','app-icon512.png'):shutil.copyfile(ROOT/'web'/name,OUT/name)
manifest=dict(id='blast-puzzle-unity',name='Blast Puzzle',short_name='Blast Puzzle',start_url='index.html?unity=500',scope='./',
              display='standalone',orientation='portrait',background_color='#49aff6',theme_color='#49aff6',
              icons=[dict(src='app-icon512.png',sizes='512x512',type='image/png',purpose='any')])
(OUT/'index.manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
fingerprint=hashlib.sha256((ROOT/'web/phone.html').read_bytes()+Path(__file__).read_bytes()+b''.join(hashlib.sha256(p.read_bytes()).digest() for p in resources)).hexdigest()[:16]
files=['index.html','index.manifest.json','app-icon180.png','app-icon512.png','release.json']+[p.relative_to(OUT).as_posix() for p in resources]
release=dict(engine='Unity',levels=500,sourceSha256=source_hash,build=fingerprint,cache='BlastPuzzleUnity-'+fingerprint,files=files,loader=loader,config=config)
(OUT/'release.json').write_text(json.dumps(release,indent=2)+'\n')
(OUT/'index.html').write_text((ROOT/'web/phone.html').read_text(encoding='utf-8').replace('__RELEASE__',json.dumps(release)),encoding='utf-8')
worker='''const CACHE=__CACHE__,FILES=__FILES__;
self.addEventListener('install',event=>event.waitUntil(caches.open(CACHE).then(cache=>cache.addAll(FILES)).then(()=>self.skipWaiting())));
self.addEventListener('activate',event=>event.waitUntil(caches.keys().then(keys=>Promise.all(keys.filter(key=>(key.startsWith('BlastPuzzleUnity-')||key.startsWith('Blast Puzzle-sw-cache-'))&&key!==CACHE).map(key=>caches.delete(key)))).then(()=>self.clients.claim())));
self.addEventListener('fetch',event=>{
  if(event.request.method!=='GET'||new URL(event.request.url).origin!==self.location.origin)return;
  event.respondWith(caches.open(CACHE).then(async cache=>{
    const cached=await cache.match(event.request.mode==='navigate'?'index.html':event.request);
    return cached||fetch(event.request);
  }));
});
'''
(OUT/'index.service.worker.js').write_text(worker.replace('__CACHE__',json.dumps(release['cache'])).replace('__FILES__',json.dumps(files)))
(OUT/'.nojekyll').touch()
print('Prepared Unity phone package:',fingerprint,'500 native-verified levels')
