"""Publish the verified Unity PWA to this public repository's existing Pages branch."""
import argparse
import json
import shutil
import subprocess
import urllib.error
import urllib.request
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
REPO='Adesmith001/bazooka-boy'
SOURCE=ROOT/'UnityGame/Builds/Web'
DEPLOY=(ROOT/'build/unity-pages').resolve()

def git(*args,cwd=DEPLOY):
    return subprocess.check_output(['git',*args],cwd=cwd,text=True).strip()

def api(method,path,data=None):
    result=subprocess.run(['git','credential','fill'],input='protocol=https\nhost=github.com\n\n',text=True,capture_output=True,check=True)
    fields=dict(line.split('=',1) for line in result.stdout.splitlines() if '=' in line)
    request=urllib.request.Request('https://api.github.com'+path,data=json.dumps(data).encode() if data is not None else None,
        headers={'Authorization':'Bearer '+fields['password'],'Accept':'application/vnd.github+json','X-GitHub-Api-Version':'2022-11-28'},method=method)
    try:
        with urllib.request.urlopen(request,timeout=30) as response:return response.status,json.load(response)
    except urllib.error.HTTPError as error:return error.code,json.load(error)

def child(root,relative):
    target=(root/relative).resolve()
    if root.resolve() not in target.parents:raise ValueError('Path escapes the deployment directory: '+relative)
    return target

parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--publish',action='store_true')
args=parser.parse_args()
release=json.loads((SOURCE/'release.json').read_text(encoding='utf-8'))
web_test=json.loads((ROOT/'docs/unity-web-test.json').read_text(encoding='utf-8'))
assert release['levels']==500 and web_test['build']==release['build'] and web_test['offlineReload'] and not web_test['errors'],'Run the matching web integration checks first'
status,repository=api('GET','/repos/'+REPO)
assert status==200 and not repository.get('private',True),'Only the existing PUBLIC repository is supported for free hosting'
status,pages=api('GET','/repos/'+REPO+'/pages')
assert status in (200,404),(status,pages.get('message'))
if status==200:assert pages.get('source',{}).get('branch')=='gh-pages','Existing Pages uses a different source'
print('Verified public/free deployment target:',REPO,'build:',release['build'])
if not args.publish:raise SystemExit(0)
assert ROOT in DEPLOY.parents,'Deployment checkout must stay inside this workspace'
if not DEPLOY.exists():
    subprocess.run(['git','clone','--branch','gh-pages','--single-branch','--depth','1','https://github.com/'+REPO+'.git',str(DEPLOY)],check=True)
else:
    assert git('remote','get-url','origin')=='https://github.com/'+REPO+'.git','Unexpected deployment remote'
    assert not git('status','--porcelain'),'Deployment checkout contains changes'
    git('pull','--ff-only','origin','gh-pages')
files=set(release['files'])|{'index.service.worker.js','.nojekyll'}
for relative in git('ls-files','-z').split('\0'):
    if relative and relative not in files:
        target=child(DEPLOY,relative)
        if target.is_file():target.unlink()
for relative in sorted(files):
    source=child(SOURCE,relative);target=child(DEPLOY,relative)
    assert source.is_file(),relative
    target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
git('add','--all')
if git('diff','--cached','--name-only'):git('commit','-m','deploy: 500-level ad-free Unity phone game')
git('push','origin','HEAD:gh-pages')
if status==404:
    status,pages=api('POST','/repos/'+REPO+'/pages',dict(build_type='legacy',source=dict(branch='gh-pages',path='/')))
    assert status in (200,201),(status,pages.get('message'))
print('Published commit:',git('rev-parse','HEAD'))
print('iPhone URL: https://adesmith001.github.io/bazooka-boy/index.html?unity=500')
