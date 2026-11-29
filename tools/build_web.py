"""Build the single-threaded phone PWA with a complete offline resource cache."""
import argparse
import json
from pathlib import Path
import re
import subprocess

parser = argparse.ArgumentParser()
parser.add_argument('--godot',default='godot')
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
output = root/'build/web'
output.mkdir(parents=True,exist_ok=True)
(output.parent/'.gdignore').touch()
subprocess.run([args.godot,'--headless','--path',str(root),'--editor','--import','--quit'],check=True)
subprocess.run([args.godot,'--headless','--path',str(root),'--export-release','iPhone Web',str(output/'index.html')],check=True)
worker = output/'index.service.worker.js'
source = worker.read_text(encoding='utf-8')
match = re.search(r'const CACHED_FILES = (\[.*?\]);',source)
if not match:
    raise SystemExit('Unexpected service worker format; offline cache was not patched')
files = json.loads(match.group(1))
files += [item.name for item in output.iterdir() if (item.suffix in {'.png','.json'}) and item.name not in files]
source = source[:match.start(1)]+json.dumps(files)+source[match.end(1):]
worker.write_text(source,encoding='utf-8')
version = re.search(r"const CACHE_VERSION = '([^']+)';",source).group(1)
cache_name = 'Blast Puzzle-sw-cache-'+version
html = output/'index.html'
page = html.read_text(encoding='utf-8')
helper = '''<script>
async function prepareOffline() {
  await navigator.serviceWorker.ready;
  const cache = await caches.open(%s);
  await Promise.all(['index.wasm','index.pck'].map(async file => {
    if (!(await cache.match(file))) await cache.add(file);
  }));
  document.documentElement.dataset.offlineReady = 'true';
}
</script>''' % json.dumps(cache_name)
page = page.replace('</head>',helper+'\n</head>')
marker = "setStatusMode('hidden');"
if marker not in page:
    raise SystemExit('Unexpected HTML shell; offline warm-up was not installed')
page = page.replace(marker,marker+'\n prepareOffline().catch(console.warn);')
html.write_text(page,encoding='utf-8')
(output/'.nojekyll').touch()
print('Built offline phone package:',output)
