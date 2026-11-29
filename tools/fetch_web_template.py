"""Fetch only the free web release template from Godot's official archive.

Avoid downloading the complete 1.2 GB archive. Python standard library only.
"""
import io
import os
from pathlib import Path
import urllib.request
import zipfile

URL = 'https://godot-releases.nbg1.your-objectstorage.com/4.7.2-stable/Godot_v4.7.2-stable_export_templates.tpz'

class RemoteZip(io.RawIOBase):
    def __init__(self, url):
        self.url = url
        request = urllib.request.Request(url, method='HEAD')
        with urllib.request.urlopen(request, timeout=30) as response:
            self.length = int(response.headers['Content-Length'])
        self.position = 0

    def seek(self, offset, whence=0):
        self.position = offset if whence == 0 else self.position + offset if whence == 1 else self.length + offset
        return self.position

    def tell(self):
        return self.position

    def read(self, size=-1):
        size = self.length-self.position if size < 0 else min(size, self.length-self.position)
        if size <= 0:
            return b''
        request = urllib.request.Request(self.url, headers={'Range': 'bytes=%d-%d' % (self.position,self.position+size-1)})
        with urllib.request.urlopen(request, timeout=90) as response:
            if response.status != 206:
                raise RuntimeError('Server did not honor the range request; full archive download avoided')
            data = response.read()
        self.position += len(data)
        return data

directory = Path(os.environ['APPDATA'])/'Godot/export_templates/4.7.2.stable'
directory.mkdir(parents=True, exist_ok=True)
with zipfile.ZipFile(RemoteZip(URL)) as archive:
    for item in archive.infolist():
        if item.filename.endswith(('web_nothreads_release.zip', 'web_nothreads_debug.zip', 'version.txt')):
            target = directory/Path(item.filename).name
            if target.exists():
                continue
            target.write_bytes(archive.read(item))
            print('Installed', target.name, target.stat().st_size, 'bytes')
