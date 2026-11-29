# Native iPhone installation

Target: iPhone 14 Pro, iOS 26.5. App name: **Blast Puzzle**. Bundle ID: `com.adesmith.blastpuzzle`. This is a native Unity IL2CPP iOS app with 500 stored puzzles.

## Current state

The Windows Unity export succeeded and its runtime scripts/gameplay layouts match the verified 500-level campaign. The native compiler is running on a standard GitHub macOS runner. Installation and actual phone play are pending; an Xcode project ZIP alone is not an installable app.

## Free route without a personal Mac

1. Windows Unity exports the native Xcode project using the installed free Personal license and iOS Build Support.
2. `.github/workflows/ios-native.yml` compiles it without signing on a standard macOS runner. This workflow is restricted to the existing public repository, for which standard hosted runner use is free.
3. The verified `BlastPuzzle-unsigned.ipa` is downloaded from the build release. It must be signed locally before iOS can install it.
4. Sideloadly on Windows detects the USB-connected, unlocked iPhone. Load the IPA, use the owner's Apple account and start installation. The owner enters any password/verification code directly in Sideloadly and handles phone trust/security prompts. No Apple credentials go to GitHub.
5. If iOS requests it, the owner enables **Settings → Privacy & Security → Developer Mode**, follows restart/confirmation prompts, and trusts their developer profile under **Settings → General → VPN & Device Management**. Then open **Blast Puzzle** and drag/release to fire.

Free signing expires after seven days. Refresh by installing over the existing app with the same Apple account and bundle ID; deleting the app deletes local progress. Sideloadly offers automatic refreshing while the PC can detect the phone. No paid Apple Developer membership or Patreon feature is required.

## Rebuilding

```powershell
./tools/build_unity_ios.ps1
python tools/native_release.py prepare --source UnityGame/Builds/iOS
# Commit/push native-build/input.json to trigger the compiler.
python tools/native_release.py status
python tools/native_release.py download
```

The download helper verifies the published IPA checksum and writes `BlastPuzzle-unsigned.ipa` to Windows Downloads. The workflow publishes the IPA as a release asset. The export archive checksum is pinned in `native-build/input.json`.

Sources: [Unity iOS build process](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/iphone/ios-building-and-delivering/build-process), [GitHub standard runner pricing](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax), [Apple free account limitations](https://developer.apple.com/help/account/basics/about-your-developer-account), [Sideloadly setup, refresh and troubleshooting](https://sideloadly.io/faq.html).
