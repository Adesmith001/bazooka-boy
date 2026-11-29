"""Convert the authored checkpoint layouts to Unity JsonUtility-compatible DTOs."""
import json
import argparse
from pathlib import Path

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--overwrite',action='store_true',help='Discard Unity-authored layout/solution tuning and convert again')
args = parser.parse_args()
target = root/'UnityGame/Assets/Resources/levels.json'
if target.exists() and not args.overwrite:
    parser.error('Unity levels already exist. Edit that JSON directly; --overwrite discards Unity tuning.')
source = json.loads((root/'data/levels.json').read_text(encoding='utf-8'))
point = lambda p: dict(x=p[0],y=p[1])
levels = []
for level in source:
    out = {key:level[key] for key in ('name','hint','shots')}
    out['player'] = point(level['player'])
    out['terrain'] = [dict(x=r[0],y=r[1],width=r[2],height=r[3]) for r in level['terrain']]
    out['slabs'] = [dict(x=r[0],y=r[1],width=r[2],height=r[3]) for r in level.get('slabs',[])]
    out['blocks'] = [dict(x=r[0],y=r[1],width=r[2],height=r[3],material=r[4]) for r in level['blocks']]
    out['enemies'] = [point(p) for p in level['enemies']]
    out['barrels'] = [point(p) for p in level['barrels']]
    out['boulders'] = [dict(x=r[0],y=r[1],radius=r[2]) for r in level.get('boulders',[])]
    out['solutions'] = [dict(angle=-s['angle'],wait=s['wait']) for s in level['solutions']]
    levels.append(out)
target.parent.mkdir(parents=True,exist_ok=True)
target.write_text(json.dumps(dict(levels=levels),indent=2)+'\n',encoding='utf-8')
print('Converted',len(levels),'original layouts; shot angles need Unity physics verification.')
