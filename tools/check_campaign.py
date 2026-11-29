"""Check authored Unity campaign structure; native replays establish solvability."""
import json
import math
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def placements(level):
    bodies=[]
    for key in ('terrain','slabs','blocks','enemies','barrels','boulders'):
        for item in level[key]:
            x,y=item['x'],item['y']
            if key=='terrain':x+=item['width']/2;y+=item['height']/2
            w,h=(18,50) if key=='enemies' else (26,42) if key=='barrels' else (item['radius']*2,)*2 if key=='boulders' else (item['width'],item['height'])
            bodies.append((key,x,y,w,h,item.get('radius',0)))
    bodies.append(('player',level['player']['x'],level['player']['y'],18,50,0))
    return bodies

def support_errors(level):
    bodies=placements(level);errors=[]
    for key,x,y,w,h,r in bodies:
        if key=='terrain':continue
        supported=any(abs(y+h/2-(oy-oh/2))<=2 and min(x+w/2,ox+ow/2)-max(x-w/2,ox-ow/2)>2
                      for other,ox,oy,ow,oh,orr in bodies if oy>y and other!='boulders')
        if not supported:errors.append((key,x,y,'not resting on a support'))
    return errors

def overlap_errors(level):
    bodies=placements(level);errors=[]
    for i,a in enumerate(bodies):
        ak,ax,ay,aw,ah,ar=a
        for b in bodies[i+1:]:
            bk,bx,by,bw,bh,br=b
            if ak==bk=='terrain':continue
            if ar and br:overlap=math.hypot(ax-bx,ay-by)<ar+br-2
            elif ar or br:
                if br:ax0,ay0,r,x,y,w,h=bx,by,br,ax,ay,aw,ah
                else:ax0,ay0,r,x,y,w,h=ax,ay,ar,bx,by,bw,bh
                overlap=math.hypot(max(abs(ax0-x)-w/2,0),max(abs(ay0-y)-h/2,0))<r-2
            else:overlap=min(ax+aw/2,bx+bw/2)-max(ax-aw/2,bx-bw/2)>2 and min(ay+ah/2,by+bh/2)-max(ay-ah/2,by-bh/2)>2
            if overlap:errors.append((a[:3],b[:3]))
    return errors

def signature(level, mirrored=False):
    # Ignore names, solutions and cosmetic data. Coarse geometry also catches
    # candidates distinguished only by a few pixels or by reflection.
    def x(value):
        value = 540-value if mirrored else value
        return round(value/15)
    def point(p):
        return x(p['x']),round(p['y']/15)
    result = [point(level['player'])]
    for key in ('terrain','slabs','blocks','enemies','barrels','boulders'):
        items=[]
        for item in level[key]:
            cx=item['x']+item.get('width',0)/2 if key=='terrain' else item['x']
            items.append((x(cx),round(item['y']/15),round(item.get('width',0)/15),round(item.get('height',0)/15),round(item.get('radius',0)/5),item.get('material','')))
        result.append(tuple(sorted(items)))
    return tuple(result)

def check():
    levels=json.loads((ROOT/'UnityGame/Assets/Resources/levels.json').read_text())['levels']
    assert len(levels)==500, f'Expected 500 authored layouts, found {len(levels)}'
    assert len({l['name'] for l in levels})==500,'Names must be unique'
    assert len({l['id'] for l in levels})==500,'Stable IDs must be unique'
    assert Counter(l['chapter'] for l in levels)==Counter({i:20 for i in range(1,26)}),'Each chapter needs twenty levels'
    signatures=set()
    for index,level in enumerate(levels,1):
        assert level['chapter']==(index-1)//20+1
        assert 1<=len(level['solutions'])<=level['shots']<=3,(index,'Ammo/solution count')
        assert level['enemies'],(index,'Missing enemies')
        assert not support_errors(level),(index,support_errors(level))
        assert not overlap_errors(level),(index,overlap_errors(level))
        for shot in level['solutions']:
            assert math.isfinite(shot['angle']) and 0<shot['wait']<=12
        for key in ('terrain','slabs','blocks','enemies','barrels','boulders'):
            for item in level[key]:
                assert all(not isinstance(v,(int,float)) or math.isfinite(v) for v in item.values()),(index,'Non-finite value')
                assert 0<=item['x']<=540 and 0<item['y']<=960,(index,key,item)
                assert all(item.get(k,1)>0 for k in ('width','height','radius'))
        canonical=min(signature(level),signature(level,True))
        assert canonical not in signatures,(index,'Duplicate or mirror-only layout')
        signatures.add(canonical)
    print('PASS: 500 stored layouts, 25 chapters, stable IDs, ammo/data bounds and distinct coarse geometry')
    return levels

if __name__=='__main__':
    check()
