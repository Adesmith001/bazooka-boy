#!/usr/bin/env bash
set -euo pipefail

python3 - <<'PY'
import hashlib,json,pathlib,urllib.request
manifest=json.loads(pathlib.Path('native-build/input.json').read_text())
prefix='https://github.com/Adesmith001/bazooka-boy/releases/download/'
assert manifest['url'].startswith(prefix),'Export must come from this repository'
archive=pathlib.Path('ios-export.zip')
urllib.request.urlretrieve(manifest['url'],archive)
assert hashlib.sha256(archive.read_bytes()).hexdigest()==manifest['sha256'],'Export checksum mismatch'
PY

PROJECT="$RUNNER_TEMP/BlastPuzzle-iOS"
mkdir -p "$PROJECT"
ditto -x -k ios-export.zip "$PROJECT"
# Windows ZIP exports do not retain executable bits on Unity's Mac tools.
find "$PROJECT" -type f \( -name il2cpp -o -name bee_backend -o -name UnityLinker -o -name dotnet \) -exec chmod +x {} +
xcodebuild -version
xcodebuild -project "$PROJECT/Unity-iPhone.xcodeproj" -scheme Unity-iPhone \
  -configuration Release -sdk iphoneos -destination 'generic/platform=iOS' \
  -derivedDataPath "$RUNNER_TEMP/BlastPuzzle-derived" -jobs 3 \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY='' build \
  > "$RUNNER_TEMP/ios-build.log" 2>&1 || { tail -100 "$RUNNER_TEMP/ios-build.log"; exit 1; }

APP=$(find "$RUNNER_TEMP/BlastPuzzle-derived/Build/Products/Release-iphoneos" -maxdepth 1 -type d -name '*.app' -print -quit)
test -n "$APP"
mkdir -p "$RUNNER_TEMP/BlastPuzzle-package/Payload"
ditto "$APP" "$RUNNER_TEMP/BlastPuzzle-package/Payload/$(basename "$APP")"
(cd "$RUNNER_TEMP/BlastPuzzle-package" && ditto -c -k --keepParent Payload "$RUNNER_TEMP/BlastPuzzle-raw.ipa")
python3 tools/prepare_native_ipa.py "$RUNNER_TEMP/BlastPuzzle-raw.ipa" --output "$GITHUB_WORKSPACE/BlastPuzzle-unsigned.ipa"
shasum -a 256 BlastPuzzle-unsigned.ipa > BlastPuzzle-unsigned.ipa.sha256
TAG=$(python3 -c "import json;print(json.load(open('native-build/input.json'))['tag'])")
gh release upload "$TAG" BlastPuzzle-unsigned.ipa BlastPuzzle-unsigned.ipa.sha256 --clobber --repo "$GITHUB_REPOSITORY"
echo "Native unsigned IPA built and published. Sign/install locally with the user's Apple account."
