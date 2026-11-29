"""Author the seven additional checkpoint layouts and store their shot replays.

Run once from the repository root. Final layouts are committed as JSON.
"""
import json
import math
from pathlib import Path

path = Path('data/levels.json')
levels = json.loads(path.read_text(encoding='utf-8'))[:3]

def level(name, hint, terrain, blocks, enemies, barrels=(), slabs=(), rocks=(), player=(79,735)):
    return dict(name=name, hint=hint, shots=3, player=player, terrain=terrain,
                blocks=blocks, enemies=enemies, barrels=barrels, slabs=slabs, boulders=rocks)

levels += [
    level('FROM THE OTHER SIDE', 'Same launcher. A different angle.',
          [[0,760,540,200],[0,640,150,120],[160,700,65,60]],
          [], [[80,615],[192,675]], player=(466,735)),
    level('MAKE AN OPENING', 'Blast a path through the sand.',
          [[0,760,540,200],[235,635,40,125]], [], [[365,735],[470,735]]),
    level('HEAVY HITTER', 'Rocks keep moving after the blast.',
          [[0,760,540,200]], [[340,705,22,110,'wood'],[340,635,140,30,'stone']],
          [[435,735],[490,735]], rocks=[[340,592,28]]),
    level('BARREL BRIDGE', 'A chain reaction across the gap.',
          [[0,760,200,200],[200,850,165,110],[365,760,175,200]],
          [[55,705,20,110,'wood'],[175,705,20,110,'wood'],[115,645,160,30,'wood']],
          [[65,605],[165,605]], barrels=[[115,609]], player=(466,735)),
    level('SPLIT DECISION', 'Cut the slab. Watch both halves.',
          [[0,760,540,200]], [[340,720,24,80,'wood']], [[285,595],[395,595]],
          slabs=[[340,650,190,60]], rocks=[[340,592,28]]),
    level('HIGH GROUND', 'Go over the cover. Then clear below.',
          [[0,760,540,200],[0,690,260,70]], [[175,655,24,70,'wood']],
          [[130,555],[217,555],[300,735]], slabs=[[175,600,180,40]],
          rocks=[[175,552,28]], player=(466,735)),
    level('THE WHOLE CHAIN', 'Height, cover, barrels. Make it count.',
          [[0,850,540,110],[0,780,200,70],[245,630,75,220],[400,785,140,65]],
          [[35,720,18,120,'wood'],[155,720,18,120,'wood'],[95,645,160,30,'wood'],
           [425,720,20,130,'wood'],[505,720,20,130,'wood'],[465,640,110,30,'wood']],
          [[55,590],[135,590],[205,825]], barrels=[[95,609]],
          rocks=[[285,602,28]], player=(466,600)),
]

targets = [
    [(370,585,False),(458,535,False)],
    [(285,700,False),(466,650,True),(240,700,False)],
    [(370,503,False),(493,545,False),(520,629,True)],
    [(80,615,False),(192,675,False)],
    [(250,690,False),(365,735,True),(470,735,True)],
    [(340,700,False),(435,735,True),(490,735,True)],
    [(115,609,False),(65,605,True),(165,605,False)],
    [(340,650,False),(285,700,False),(395,700,True)],
    [(175,600,False),(300,735,False),(130,690,True)],
    [(95,609,True),(205,825,True),(135,735,False)],
]

def angle(origin, target):
    dx = target[0]-origin[0]
    dy = origin[1]-target[1]
    v2 = 680**2
    root = math.sqrt(v2*v2-320*(320*dx*dx+2*dy*v2))
    elevation = math.atan((v2+(root if target[2] else -root))/(320*abs(dx)))
    return -elevation if dx > 0 else -math.pi+elevation

for i, item in enumerate(levels):
    item.setdefault('player', [79,735])
    item['solutions'] = [dict(angle=round(angle(item['player'],target),7), wait=6.0) for target in targets[i]]
    item['camera'] = dict(center=[270,480], height=960)
path.write_text(json.dumps(levels, indent=2)+'\n', encoding='utf-8')
