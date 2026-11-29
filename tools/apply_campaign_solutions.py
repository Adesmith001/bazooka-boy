"""Apply native-authored aiming inputs to the same campaign source, atomically."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('reports',nargs='+',type=Path)
args=parser.parse_args()
path=ROOT/'UnityGame/Assets/Resources/levels.json'
source_hash=hashlib.sha256(path.read_bytes()).hexdigest()
data=json.loads(path.read_text());applied=set()
for report_path in args.reports:
    report=json.loads(report_path.read_text())
    assert report['sourceSha256']==source_hash,'Report describes a different campaign source'
    for result in report['results']:
        if not result['passed']:continue
        level=data['levels'][result['level']-1]
        assert level['id']==result['id'],'Stable level IDs do not match'
        assert 1<=len(result['solutions'])<=level['shots']
        level['solutions']=result['solutions'];applied.add(result['level'])
path.write_bytes((json.dumps(data,indent=2)+'\n').encode('utf-8'))
print('Stored native-authored solutions for',len(applied),'levels. Replay the resulting JSON before release.')
