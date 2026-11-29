# 500-level Unity campaign and iPhone delivery

User authorized authoring the remaining levels on 2026-11-29. Existing approved design: original, ad-free physics puzzles, free tooling, offline phone play, distinct stored layouts with saved input solutions. Target: 500 levels in 25 chapters of 20. No additional approval is needed to implement this scope.

## Phases

- [x] Author a varied campaign using existing terrain, supports, slabs, boulders, barrels and direct/indirect blast mechanics. Preserve and retune the original ten layouts.
- [ ] Add structural/duplicate/data checks and native Unity solution authoring/replay support. Validate batches and reject unstable or unsolved layouts.
- [ ] Finish all 500 stored layouts and solution inputs; verify the full campaign and resume/selection behavior.
- [ ] Build the Unity web package with portrait, touch, Home Screen installation and offline caching. Verify in a mobile-sized browser.
- [ ] Publish on existing free GitHub Pages, verify deployed files, document actual device limits and installation steps. Commit/push major milestones.

## Next Step

Verify stable initial assemblies, apply accepted native shot inputs, then rerun all 500 stored solutions before exporting the phone build.

## Validation boundaries

Solvability comes from native replay evidence. Distinctness requires geometry/structure checks beyond mirror/color/name changes. Human enjoyment and actual iPhone performance still require user playtesting. Never count an untested candidate as verified content.

## Errors

Initial full candidate run: 401 passed, 99 rejected for unstable starting assemblies. Geometry checks found unsupported deck feet and six overlapping placements; corrected authoring rules. Cosmetic fragments previously dealt lethal impact damage; fixed and a native regression passes. First contact creation wakes initial sleeping bodies; testing a rest state after two physics steps, guarded against freezing a shot already in progress.
