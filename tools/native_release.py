"""Free public GitHub release transport for native iPhone build inputs/results.

Apple credentials are never used here. The CI output is unsigned and is signed
locally on the user's Windows PC when installing it on their own iPhone.
"""
import argparse
import hashlib
import http.client
import json
import subprocess
import urllib.error
import urllib.parse
import urllib.request
import zipfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
REPO='Adesmith001/bazooka-boy'

def credentials():
    result=subprocess.run(['git','credential','fill'],input='protocol=https\nhost=github.com\n\n',text=True,capture_output=True,check=True)
    return dict(line.split('=',1) for line in result.stdout.splitlines() if '=' in line)['password']

TOKEN=credentials()
def api(method,path,data=None):
    request=urllib.request.Request('https://api.github.com'+path,data=json.dumps(data).encode() if data is not None else None,
        headers={'Authorization':'Bearer '+TOKEN,'Accept':'application/vnd.github+json','X-GitHub-Api-Version':'2022-11-28'},method=method)
    try:
        with urllib.request.urlopen(request,timeout=60) as response:return response.status,json.load(response)
    except urllib.error.HTTPError as error:return error.code,json.load(error)

def upload(release,path):
    url=urllib.parse.urlparse(release['upload_url'].split('{')[0]+'?name='+urllib.parse.quote(path.name))
    assert url.hostname=='uploads.github.com'
    connection=http.client.HTTPSConnection(url.hostname,timeout=600)
    with path.open('rb') as stream:
        connection.request('POST',url.path+'?'+url.query,body=stream,headers={'Authorization':'Bearer '+TOKEN,'Content-Type':'application/zip','Content-Length':str(path.stat().st_size),'User-Agent':'BlastPuzzle-native-build'})
        response=connection.getresponse();result=json.loads(response.read())
    assert response.status==201,(response.status,result.get('message'))
    return result

parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('action',choices=('prepare','status','download'))
parser.add_argument('--source',type=Path,default=ROOT/'UnityGame/Builds/iOS')
args=parser.parse_args()
status,repo=api('GET','/repos/'+REPO)
assert status==200 and repo.get('private') is False,'Only the existing public repository is supported for free CI'
if args.action=='prepare':
    source=args.source.resolve()
    assert (source/'Unity-iPhone.xcodeproj/project.pbxproj').exists(),'Export the native Xcode project first'
    archive=ROOT/'build/BlastPuzzle-iOS-project.zip';archive.parent.mkdir(exist_ok=True)
    with zipfile.ZipFile(str(archive),'w',zipfile.ZIP_DEFLATED,compresslevel=6) as package:
        for path in sorted(source.rglob('*')):
            if path.is_file():package.write(str(path),path.relative_to(source).as_posix())
    assert archive.stat().st_size<2*1024**3,'Export exceeds the release-asset limit'
    sha=hashlib.sha256(archive.read_bytes()).hexdigest()
    head=subprocess.check_output(['git','rev-parse','HEAD'],cwd=ROOT,text=True).strip()
    tag='native-ios-'+head[:8]+'-'+sha[:8]
    status,release=api('POST','/repos/'+REPO+'/releases',dict(tag_name=tag,target_commitish=head,name='Blast Puzzle native iPhone test build',prerelease=True,body='Native Unity iPhone build. The unsigned IPA is compiled by a standard free macOS runner and installed locally with the owner’s free Apple account. No Apple credentials are uploaded.'))
    assert status==201,(status,release.get('message'))
    asset=upload(release,archive)
    manifest=dict(tag=tag,url=asset['browser_download_url'],sha256=sha,levels=500)
    (ROOT/'native-build/input.json').write_text(json.dumps(manifest,indent=2)+'\n')
    print('Published native export:',tag,'bytes:',archive.stat().st_size)
    print('Commit/push native-build/input.json to start the free macOS build.')
else:
    manifest=json.loads((ROOT/'native-build/input.json').read_text())
    status,release=api('GET','/repos/'+REPO+'/releases/tags/'+manifest['tag'])
    assert status==200,(status,release.get('message'))
    assets={asset['name']:asset for asset in release['assets']}
    print('Release:',release['html_url'])
    print('Assets:',{name:asset['size'] for name,asset in assets.items()})
    if args.action=='status':
        status,runs=api('GET','/repos/'+REPO+'/actions/runs?branch=feature/unity-port&per_page=5')
        assert status==200,(status,runs.get('message'))
        for run in runs.get('workflow_runs',[]):print('Run:',run['id'],run['status'],run['conclusion'],run['html_url'])
    else:
        assert 'BlastPuzzle-unsigned.ipa' in assets,'Native compiler has not published the IPA yet'
        target=Path.home()/'Downloads/BlastPuzzle-unsigned.ipa'
        asset=assets['BlastPuzzle-unsigned.ipa']
        size=asset['size'];url=asset['browser_download_url']
        # Release assets support ranges; parallel transfers avoid one slow CDN stream.
        def chunk(index):
            start=size*index//8;end=size*(index+1)//8-1
            request=urllib.request.Request(url,headers={'Range':'bytes=%d-%d'%(start,end)})
            with urllib.request.urlopen(request,timeout=180) as response:
                assert response.status==206 and response.headers.get('Content-Range')=='bytes %d-%d/%d'%(start,end,size),'Unexpected range response'
                data=response.read()
            assert len(data)==end-start+1,'Incomplete IPA chunk'
            return data
        with ThreadPoolExecutor(max_workers=8) as pool:data=b''.join(pool.map(chunk,range(8)))
        with urllib.request.urlopen(assets['BlastPuzzle-unsigned.ipa.sha256']['browser_download_url'],timeout=30) as response:expected=response.read().decode().split()[0]
        assert hashlib.sha256(data).hexdigest()==expected,'IPA checksum mismatch'
        temporary=target.with_suffix('.ipa.part');temporary.write_bytes(data);temporary.replace(target)
        print('Downloaded verified native IPA:',target)
