"""Check native iPhone packages before local signing (no Apple credentials)."""
import argparse
import plistlib
import struct
import zipfile
from pathlib import Path


def slices(data):
    if data[:4] == b'\xca\xfe\xba\xbe':
        count = struct.unpack_from('>I', data, 4)[0]
        for index in range(count):
            _, _, offset, size, _ = struct.unpack_from('>5I', data, 8 + index * 20)
            yield data[offset:offset + size]
    elif data[:4] == b'\xcf\xfa\xed\xfe':
        yield data


def dependencies(data):
    for binary in slices(data):
        assert binary[:4] == b'\xcf\xfa\xed\xfe', 'Unsupported Mach-O slice'
        count = struct.unpack_from('<I', binary, 16)[0]
        offset = 32
        for _ in range(count):
            command, size = struct.unpack_from('<II', binary, offset)
            assert size >= 8 and offset + size <= len(binary), 'Invalid Mach-O command'
            if command in (0xc, 0x80000018, 0x8000001f, 0x80000023):
                start = struct.unpack_from('<I', binary, offset + 8)[0]
                yield binary[offset + start:offset + size].split(b'\0')[0].decode()
            offset += size


def check(path):
    with zipfile.ZipFile(path) as package:
        assert package.testzip() is None, 'Corrupt IPA ZIP'
        names = package.namelist()
        assert not any('/UnityRuntime.framework/' in name for name in names), 'Build-time UnityRuntime.framework must not be embedded'
        plists = [n for n in names if n.startswith('Payload/') and n.count('/') == 2 and n.endswith('/Info.plist')]
        assert len(plists) == 1, 'Expected one native app'
        info = plistlib.loads(package.read(plists[0]))
        root = plists[0].rsplit('/', 1)[0]
        assert info['CFBundleIdentifier'] == 'com.adesmith.blastpuzzle'
        for name in (root + '/' + info['CFBundleExecutable'], root + '/Frameworks/UnityFramework.framework/UnityFramework'):
            binary = package.read(name)
            assert binary[:4] == b'\xcf\xfa\xed\xfe' and struct.unpack_from('<I', binary, 4)[0] == 0x100000c, 'Expected ARM64 executable'
            assert not any('UnityRuntime.framework/' in dep for dep in dependencies(binary)), 'Runtime dynamically depends on removed framework'
        print('PASS: native ARM64 app and Unity runtime present; unused build-time framework absent')


def prepare(source, target):
    assert source.resolve() != target.resolve(), 'Keep the original IPA for diagnosis'
    with zipfile.ZipFile(source) as original:
        entries = original.infolist()
        # Unity 6.6 embeds a build-only runtime artifact. Its code is already
        # statically linked into UnityFramework; verify that before omitting it.
        for entry in entries:
            if '/UnityRuntime.framework/' in entry.filename:
                continue
            assert '.app/_CodeSignature/' not in entry.filename, 'Only prepare unsigned build output'
            data = original.read(entry)
            assert not any('UnityRuntime.framework/' in dep for dep in dependencies(data)), 'Refusing to remove a required dynamic dependency'
        temporary = target.with_suffix('.ipa.part')
        with zipfile.ZipFile(temporary, 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as output:
            for entry in entries:
                if '/UnityRuntime.framework/' not in entry.filename and not entry.filename.endswith('/UnityRuntime.framework'):
                    output.writestr(entry, original.read(entry))
    check(temporary)
    temporary.replace(target)
    print('Prepared for local Apple signing:', target)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('source', type=Path)
    parser.add_argument('--output', type=Path, help='Omit the unused build-time framework and verify the result')
    args = parser.parse_args()
    if args.output:
        prepare(args.source, args.output)
    else:
        check(args.source)
