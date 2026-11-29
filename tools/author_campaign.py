"""Offline campaign authoring. Final definitions and accepted solutions are stored.

Use --count for incremental batches. Re-running discards tuning after the original
ten levels, so this tool refuses replacement unless --overwrite is explicit.
"""
import argparse
import copy
import json
import math
import random
from pathlib import Path
from check_campaign import signature,support_errors,overlap_errors

ROOT=Path(__file__).resolve().parents[1]
TARGET=ROOT/'UnityGame/Assets/Resources/levels.json'
BASE=ROOT/'data/unity-checkpoint.json'
FAMILIES=[
    ('ARC SCHOOL','sand','Rise above each ledge.'),
    ('SAND STEPS','sand','Work upward through the terraces.'),
    ('FUSE LINE','barrels','One barrel can start a chain.'),
    ('TIMBER WORKS','timber','Break the timber or go over it.'),
    ('ROOF RUN','roof','The roof is part of the puzzle.'),
    ('SLAB YARD','slabs','Supported sand can fall.'),
    ('ROCK GARDEN','rocks','A rock is more than cover.'),
    ('SAND PASS','shield','Find a path over the cover.'),
    ('ISLAND HOP','islands','Mind the gaps between islands.'),
    ('REVERSE RANGE','reverse','Read the heights from the other side.'),
    ('HIGH WIRES','slabs','Choose which support to remove.'),
    ('BARREL STAIRS','barrels','Follow the fuse up the steps.'),
    ('STONE GALLERY','stone','Go over the stone cover.'),
    ('ARCH WORKS','arches','Every arch has a weak spot.'),
    ('ROCK RIDGE','rocks','Use height to move the heavy pieces.'),
    ('SPLIT SAND','split','Cut a slab or break its supports.'),
    ('THREE FRONTS','three','Three groups. Three rockets.'),
    ('HIGH WINDOWS','windows','Arc over the narrow barriers.'),
    ('OVERHANG','overhang','An upper blast can reach below.'),
    ('HIGH LAUNCH','launch','Use your height and watch the ground.'),
    ('SAND COLUMNS','columns','A narrow column carries a wide load.'),
    ('TWIN DECKS','decks','Clear both raised decks.'),
    ('HILL COUNTRY','hills','Heights change the useful angles.'),
    ('DEMOLITION','mixed','Combine stone, timber and explosives.'),
    ('MASTER PLANS','finale','Plan every blast before you release.'),
]

def point(x,y):return dict(x=round(x,3),y=round(y,3))
def rect(x,y,w,h):return dict(x=round(x,3),y=round(y,3),width=round(w,3),height=round(h,3))
def shot_angle(origin,target,high=False):
    dx=target['x']-origin['x'];dy=origin['y']-target['y'];v2=680**2;g=320
    root=math.sqrt(max(0,v2*v2-g*(g*dx*dx+2*dy*v2)))
    elevation=math.atan2(v2+(root if high else -root),g*abs(dx))
    return round(elevation if dx>=0 else math.pi-elevation,7)

def candidate(index,nonce=0):
    chapter=index//20;stage=index%20;title,style,hint=FAMILIES[chapter]
    rng=random.Random(71129+index*619+nonce*7919)
    floor=rng.randrange(756,811,6)
    level=dict(id=f'L{index+1:04}',chapter=chapter+1,family=style,
               name=f'{title} {stage+1:02}',hint=hint,shots=3,player=point(rng.randrange(64,94),floor-25),
               terrain=[],slabs=[],blocks=[],enemies=[],barrels=[],boulders=[],solutions=[],authoringTargets=[])
    def terrain(x,y,w,h):
        if h>0:level['terrain'].append(rect(x,y,w,h))
    def block(x,y,w,h,material='wood'):
        if h>0:level['blocks'].append(dict(rect(x,y,w,h),material=material))
    islands=style in ('islands','decks')
    terrain(0,floor+(90 if islands else 0),540,960-floor-(90 if islands else 0))
    if islands:terrain(0,floor,160,90)
    if style=='launch':
        terrain(0,floor-135,168,135)
        level['player']=point(140,floor-160)
    groups=3 if style in ('three','finale') or (chapter>6 and stage%5==4) else 2
    centres=([rng.randrange(247,271),rng.randrange(353,374),rng.randrange(460,482)] if groups==3
             else [rng.randrange(266,309),rng.randrange(437,479)])
    # Broad steps make low arcs clear earlier platforms. Reverse-height and cover
    # chapters deliberately offer higher arcs and different target orders.
    for group,cx in enumerate(centres):
        height=85+group*57+rng.randrange(0,48)
        if style in ('reverse','hills'):height=220-group*55+rng.randrange(-12,25)
        if style=='launch':height=40+group*40+rng.randrange(0,40)
        top=floor-height
        width=rng.randrange(80,105,4)
        kind=style
        if style in ('mixed','finale'):
            kind=('barrels','slabs','roof','rocks','columns','timber')[(stage+group*2)%6]
        if style=='decks':kind=('timber','slabs')[group%2]
        rock=kind in ('rocks','split') and groups==2
        barrel=kind in ('barrels','overhang','arches')
        pair=(stage+group)%3!=0 or rock or barrel
        if groups==3 and pair:width=96
        if rock or barrel:width=132 if groups==2 else 100
        if groups==3:width=min(width,84)
        cx=min(cx,536-width/2)
        if style=='decks':terrain(cx-width/2-3,floor,width+6,90)
        if kind in ('slabs','split','timber','arches','decks','overhang'):
            cap=30 if kind!='timber' else 20
            if kind=='timber' or kind=='arches':block(cx,top+cap/2,width,cap,'stone' if stage%2 else 'wood')
            else:level['slabs'].append(rect(cx,top+cap/2,width,cap))
            # Two load-bearing feet prevent the unsupported starting collapse
            # observed in the single-post checkpoint layout.
            for side in (-1,1):block(cx+side*width*.32,(floor+top+cap)/2,20+(stage%3)*2,floor-top-cap)
        elif kind=='columns':
            terrain(cx-28,top+30,56,floor-top-30)
            level['slabs'].append(rect(cx,top+15,min(width+16,84) if groups==3 else width+16,30))
        else:
            terrain(cx-width/2,top,width,floor-top+(90 if islands else 0))
        offset=43 if rock else (34 if barrel else (24 if pair else 0))
        if groups==3 and kind in ('shield','windows'):offset=18
        if pair:
            level['enemies'] += [point(cx-offset,top-25),point(cx+offset,top-25)]
        else:level['enemies'].append(point(cx,top-25))
        if barrel:level['barrels'].append(point(cx,top-21))
        if rock:
            radius=22+(stage%3)*2
            level['boulders'].append(dict(point(cx,top-radius),radius=radius))
        if kind in ('roof','stone'):
            roof_y=top-94-rng.randrange(0,20)
            block(cx,roof_y,width,16,'stone' if kind=='stone' else 'wood')
            for side in (-1,1):
                block(cx+side*(width/2-6),(top+roof_y+8)/2,12,top-roof_y-8)
            # Keep figures clear of the roof posts.
            for enemy in level['enemies'][-(2 if pair else 1):]:enemy['x']=cx+(-1 if enemy['x']<cx else 1)*min(offset,width/2-24)
        if kind in ('shield','windows'):
            wall_x=cx-width/2-(2 if groups==3 else 20)
            wall_h=74+(stage%5)*12
            terrain(wall_x-9,top-wall_h,18,wall_h+floor-top)
        if kind=='arches' and height<150 and groups==2:
            # An exposed lower target makes the barrel's wider blast useful.
            level['enemies'].append(point(cx,floor-25))
        if style=='hills' and group==0:
            terrain(165,floor-40,42,40)
        target=point(cx,top-(21 if barrel else (22+(stage%3)*2 if rock else 25)))
        level['authoringTargets'].append(target)
    if style=='three' and stage%2:
        # Separate shooting terraces rather than one continuous floor.
        level['terrain'][0]=rect(0,floor+50,540,960-floor-50)
        terrain(0,floor,160,50)
        for cx in centres:terrain(cx-46,floor,92,50)
    mirror=(style=='reverse') or (chapter>2 and stage%4==2)
    if mirror:
        level['player']['x']=540-level['player']['x']
        for area in level['terrain']:area['x']=540-area['x']-area['width']
        for key in ('slabs','blocks','enemies','barrels','boulders','authoringTargets'):
            for item in level[key]:item['x']=540-item['x']
    high=style in ('roof','stone','windows','shield','reverse','hills')
    level['solutions']=[dict(angle=shot_angle(level['player'],p,high and i>0),wait=6.0) for i,p in enumerate(level['authoringTargets'])]
    return level

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--count',type=int,default=500)
    parser.add_argument('--overwrite',action='store_true')
    args=parser.parse_args()
    assert 10<=args.count<=500
    current=json.loads(TARGET.read_text())['levels']
    if len(current)>10 and not args.overwrite:parser.error('Use --overwrite to discard generated/tuned campaign content')
    if not BASE.exists():BASE.write_text(json.dumps(dict(levels=current[:10]),indent=2)+'\n')
    levels=copy.deepcopy(json.loads(BASE.read_text())['levels'])
    for i,level in enumerate(levels):level.update(id=f'L{i+1:04}',chapter=1,family='checkpoint')
    seen={min(signature(l),signature(l,True)) for l in levels}
    for index in range(10,args.count):
        for nonce in range(100):
            level=candidate(index,nonce)
            sig=min(signature(level),signature(level,True))
            if sig not in seen and not support_errors(level) and not overlap_errors(level):break
        else:raise RuntimeError(f'Could not author a distinct layout {index+1}')
        seen.add(sig);levels.append(level)
    TARGET.write_bytes((json.dumps(dict(levels=levels),indent=2)+'\n').encode('utf-8'))
    print(f'Authored {len(levels)} stored candidate layouts; native replay verification still required.')

if __name__=='__main__':main()
