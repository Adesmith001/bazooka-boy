// Browser integration checks for the actual exported Unity player.
const {chromium}=require('playwright');
const fs=require('node:fs');
(async()=>{
  const browser=await chromium.launch({headless:true,executablePath:process.env.CHROMIUM_PATH||undefined,args:['--use-angle=swiftshader','--enable-unsafe-swiftshader']});
  const context=await browser.newContext({viewport:{width:390,height:844},deviceScaleFactor:1,isMobile:true,hasTouch:true});
  const page=await context.newPage();page.setDefaultTimeout(180000);
  const errors=[];page.on('pageerror',e=>errors.push(e.message));page.on('console',m=>{if(m.type()==='error')errors.push(m.text())});
  try{
    const base=process.env.GAME_URL||'http://127.0.0.1:8766/';
    await page.goto(new URL('index.html?unity=500',base).href,{waitUntil:'domcontentloaded',timeout:180000});
    await page.waitForFunction(()=>window.__blastState?.total===500);
    await page.waitForFunction(()=>document.documentElement.dataset.offlineReady==='true');
    await page.screenshot({path:'docs/unity-phone.png'});
    const bounds=await page.locator('#canvas').boundingBox(),unit=Math.min(bounds.width/540,bounds.height/960);
    const point=(x,y)=>({x:bounds.x+(bounds.width-540*unit)/2+x*unit,y:bounds.y+(bounds.height-960*unit)/2+y*unit});
    const cdp=await context.newCDPSession(page);
    async function start(p){await cdp.send('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[p]});await page.waitForTimeout(100)}
    async function end(){await cdp.send('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]});await page.waitForTimeout(100)}
    async function tap(x,y){await start(point(x,y));await end()}
    await start(point(311,573));
    await cdp.send('Input.dispatchTouchEvent',{type:'touchMove',touchPoints:[point(331,573)]});
    await page.waitForTimeout(150);await end();
    await page.waitForFunction(()=>window.__blastState.shots===2&&!window.__blastState.aiming);
    await page.screenshot({path:'docs/unity-phone-touch.png'});
    await tap(52,57);await page.waitForFunction(()=>window.__blastState.shots===3&&window.__blastState.state==='playing');
    await tap(65,208);await page.waitForFunction(()=>window.__blastState.paused);
    for(let chapter=1;chapter<25;chapter++)await tap(405,650);
    await page.screenshot({path:'docs/unity-chapter25.png'});
    await tap(420,580);await page.waitForFunction(()=>window.__blastState.level===500&&!window.__blastState.paused);
    await page.waitForTimeout(1000);await page.screenshot({path:'docs/unity-level500.png'});
    const finalLevel=JSON.parse(fs.readFileSync('UnityGame/Assets/Resources/levels.json','utf8')).levels[499];
    for(const shot of finalLevel.solutions){
      const state=await page.evaluate(()=>window.__blastState);
      if(state.state==='won')break;
      const tx=state.playerX*100+Math.cos(shot.angle)*300,ty=-state.playerY*100-Math.sin(shot.angle)*300;
      await start(point(tx-20,ty));
      await cdp.send('Input.dispatchTouchEvent',{type:'touchMove',touchPoints:[point(tx,ty)]});
      await page.waitForTimeout(150);await end();await page.waitForTimeout(shot.wait*1000);
    }
    await page.waitForFunction(()=>window.__blastState.state==='won');
    await page.waitForTimeout(1600);await page.screenshot({path:'docs/unity-campaign-clear.png'});
    await page.reload({waitUntil:'domcontentloaded'});await page.waitForFunction(()=>window.__blastState?.level===500);
    await page.waitForFunction(()=>document.documentElement.dataset.offlineReady==='true');
    const manifest=await page.evaluate(async()=>(await fetch('index.manifest.json')).json());
    if(manifest.display!=='standalone'||manifest.orientation!=='portrait')throw Error('Home Screen manifest is not portrait/standalone');
    const release=await page.evaluate(async()=>(await fetch('release.json')).json());
    const cached=await page.evaluate(async name=>{const cache=await caches.open(name);return(await cache.keys()).map(r=>new URL(r.url).pathname)},release.cache);
    if(!cached.some(p=>p.endsWith('.wasm.unityweb'))||!cached.some(p=>p.endsWith('.data.unityweb')))throw Error('Engine and game data must be cached');
    await context.setOffline(true);await page.reload({waitUntil:'domcontentloaded'});
    await page.waitForFunction(()=>window.__blastState?.level===500&&window.__blastState.total===500);
    await page.screenshot({path:'docs/unity-phone-offline.png'});
    if(errors.length)throw Error(errors.join('\n'));
    fs.writeFileSync('docs/unity-web-test.json',JSON.stringify({browser:await browser.version(),viewport:'390x844',build:release.build,levels:500,touchSpendsAmmo:true,chapter25Selection:true,campaignClearThroughTouch:true,resumedLevel:500,offlineReload:true,safariDeviceVerified:false,errors},null,2)+'\n');
    console.log('PASS: Unity 500-level web player, real touch shooting, chapter 25, resume, Home Screen metadata and offline reload');
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)});
