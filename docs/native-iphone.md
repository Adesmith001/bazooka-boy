# Native iPhone installation

Target: iPhone 14 Pro, iOS 26.5. App name: **Blast Puzzle**. Bundle ID: `com.adesmith.blastpuzzle`. This is a native Unity IL2CPP iOS app with 500 stored puzzles.

## Current state

**Installed and playable on the owner's iPhone 14 Pro, iOS 26.5.** On 2026-11-29 the owner confirmed installation/launch, then confirmed that drag/release fires rockets and gameplay responds normally. This is a phone smoke playtest, not a manual playthrough of every level.

The first package failed device installation because Unity 6.6 embedded its unused build-time `UnityRuntime.framework`. The corrected local package is `Downloads/BlastPuzzle-iPhone.ipa`; every retained game file is byte-identical to the compiled output. The CI packaging step applies the same correction before publishing `BlastPuzzle-unsigned.ipa` and its checksum.

If Sideloadly reports `ApplicationVerificationFailed` naming `UnityRuntime.framework`, cancel the old retry and select the corrected IPA. This failure requires correcting the package; phone trust settings alone do not repair that framework. The build-time library is already linked into `UnityFramework.framework`, which stays in the app. [Unity's resolution notes](https://issuetracker.unity.com/issues/24433/minimumosversion-value-in-infoplist-does-not-change-when-setting-target-minimum-ios-version-in-the-editor) confirm it should not be embedded. The packaging check also refuses removal if any native binary actually loads it.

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
