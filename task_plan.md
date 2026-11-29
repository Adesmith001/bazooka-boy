# 500-level Unity campaign and native iPhone delivery

User authorized authoring the remaining levels on 2026-11-29. Existing approved design: original, ad-free physics puzzles, free tooling, offline phone play, distinct stored layouts with saved input solutions. Target: 500 levels in 25 chapters of 20. No additional approval is needed to implement this scope.

## Phases

- [x] Author a varied campaign using existing terrain, supports, slabs, boulders, barrels and direct/indirect blast mechanics. Preserve and retune the original ten layouts.
- [x] Add structural/duplicate/data checks and native Unity solution authoring/replay support. Validate batches and reject unstable or unsolved layouts.
- [x] Finish all 500 stored layouts and solution inputs; verify the full campaign and resume/selection behavior.
- [x] Export a native Unity iOS Xcode project on Windows with the free installed Personal license/iOS module.
- [x] Compile an unsigned .ipa on a free standard GitHub macOS runner for this PUBLIC repository. Publish release assets, not paid artifact storage; never upload Apple account credentials.
- [ ] Prepare free Windows sideloading, sign/install using the user's free Apple account, and continue until the user can launch and play the native app. The user has no Mac; target iPhone 14 Pro, iOS 26.5.
- [ ] Verify actual phone launch/play and push the final milestones. Free Apple signing requires periodic seven-day refresh.

## Next Step

The first native install exposed an extra Unity build-only framework that iOS rejected. Corrected package is Downloads/BlastPuzzle-iPhone.ipa; regression/payload checks pass and retained game files match the original. Push the packaging correction, retry local signing/install, and verify actual phone play. The user's Apple account/security actions must be manual.

## Validation boundaries

Solvability comes from native replay evidence. Distinctness requires geometry/structure checks beyond mirror/color/name changes. Human enjoyment and actual iPhone performance still require user playtesting. Never count an untested candidate as verified content.

## Errors

Initial full candidate run: 401 passed, 99 rejected for unstable starting assemblies. Geometry checks found unsupported deck feet and six overlapping placements; corrected authoring rules. Cosmetic fragments previously dealt lethal impact damage; fixed and a native regression passes. First contact creation wakes initial sleeping bodies; testing a rest state after two physics steps, guarded against freezing a shot already in progress.
