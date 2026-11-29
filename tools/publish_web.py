"""Publish an already-built and tested web export using existing Git credentials.

Public GitHub Pages only. Does not create accounts, paid resources or workflows.
"""
import argparse
import json
from pathlib import Path
import subprocess
import urllib.error
import urllib.request

REPO = 'Adesmith001/bazooka-boy'
ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT/'build/web'

def git(*args, cwd=ROOT):
    return subprocess.check_output(['git',*args], cwd=cwd, text=True).strip()

def api(method, path, data=None):
    credentials = subprocess.run(['git','credential','fill'],input='protocol=https\nhost=github.com\n\n',text=True,capture_output=True,check=True)
    fields = dict(line.split('=',1) for line in credentials.stdout.splitlines() if '=' in line)
    request = urllib.request.Request('https://api.github.com'+path,
        data=json.dumps(data).encode() if data is not None else None,
        headers={'Authorization':'Bearer '+fields['password'],'Accept':'application/vnd.github+json','X-GitHub-Api-Version':'2022-11-28'},method=method)
    try:
        with urllib.request.urlopen(request,timeout=30) as response:
            return response.status,json.load(response)
    except urllib.error.HTTPError as error:
        return error.code,json.load(error)

parser = argparse.ArgumentParser()
parser.add_argument('--publish',action='store_true')
arguments = parser.parse_args()
status, repository = api('GET','/repos/'+REPO)
if status != 200 or repository.get('private',True):
    raise SystemExit('Only an accessible PUBLIC repository is permitted for this free deployment')
status, pages = api('GET','/repos/'+REPO+'/pages')
print('Pages status:',status,'source:',pages.get('source'))
if not arguments.publish:
    if status == 200:
        code,build = api('GET','/repos/'+REPO+'/pages/builds/latest')
        print('Latest deployment:',code,{key:build.get(key) for key in ('status','commit','error')})
    raise SystemExit(0)
if status == 200 and pages.get('source',{}).get('branch') != 'gh-pages':
    raise SystemExit('Existing Pages source differs; refusing to replace it')
if not (OUTPUT/'index.html').exists() or not (OUTPUT/'index.wasm').exists():
    raise SystemExit('Build the web export before publishing')
(OUTPUT/'.nojekyll').touch()
if not (OUTPUT/'.git').exists():
    git('init','-b','gh-pages',cwd=OUTPUT)
    git('remote','add','origin','https://github.com/'+REPO+'.git',cwd=OUTPUT)
allowed = {'.html','.js','.json','.png','.wasm','.pck'}
for item in OUTPUT.iterdir():
    if item.suffix in allowed or item.name=='.nojekyll':
        git('add','--',item.name,cwd=OUTPUT)
if git('diff','--cached','--name-only',cwd=OUTPUT):
    git('commit','-m','deploy: ten-level offline phone playtest',cwd=OUTPUT)
git('push','-u','origin','gh-pages',cwd=OUTPUT)
if status == 404:
    status,pages = api('POST','/repos/'+REPO+'/pages',{'build_type':'legacy','source':{'branch':'gh-pages','path':'/'}})
    if status == 409:
        status,pages = api('GET','/repos/'+REPO+'/pages')
        if status == 200 and pages.get('source',{}).get('branch') != 'gh-pages':
            raise SystemExit('Pages was enabled with another source; refusing to replace it')
    if status not in (200,201):
        raise SystemExit('Pages setup failed: %d %s' % (status,pages.get('message')))
print('Published branch:',git('rev-parse','HEAD',cwd=OUTPUT))
print('Play URL:',pages.get('html_url','https://adesmith001.github.io/bazooka-boy/')+'index.html')
