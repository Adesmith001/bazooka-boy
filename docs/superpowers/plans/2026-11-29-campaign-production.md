# Campaign production and phone delivery

**Goal:** Store and replay-verify 500 distinct Unity puzzles, then publish a free installable web build for iPhone.

**Architecture:** Extend the existing JSON authoring workflow with 25 chapter families combining height, enemy grouping, terrain connectivity, cover, supports, slabs, barrels and boulders. Deterministic generation is an offline authoring aid; the game loads final stored layouts. An editor-only batch runner exercises actual aiming input and records accepted solutions. Existing runtime physics remains the source of truth.

**Tech stack:** Unity 6000.6.11f1, C#, Python standard library, existing Playwright installation, free GitHub Pages.

**Spec:** `docs/400-level-design.md`, superseded counts/engine in `docs/unity-migration.md`; user explicitly authorized actual authoring on 2026-11-29.

## Tasks

- [ ] Add `tools/check_campaign.py`. Require exactly 500 levels/25 groups of 20, unique names/IDs, finite in-bounds geometry, complete solution inputs within ammo limits and no identical or mirrored structural signatures. Run against the ten-level file and confirm failure.
- [ ] Add `tools/author_campaign.py`. Preserve the ten verified geometries, author 490 further layouts from varied chapter-specific arrangements, save all definitions and candidate targets. Run the data checks.
- [ ] Add `CampaignReplay.cs`, selecting it from `ValidateProject.cs` with `-blastCampaign`. Replay a configurable level range; reject unstable starts or player death; try alternate target orders/arcs only through aiming and record accepted inputs. Write reports outside Assets to avoid editor reloads during a run.
- [ ] Validate the first 40 layouts, retune authoring rules based on physical failures, and push a concrete milestone. Expand runs through 100, 200 and 500; store verified solutions and record counts honestly.
- [ ] Add progress resume and retain chapter selection for all 500 levels. Verify resume persistence, highest chapter selection and retry behavior.
- [ ] Configure `PrepareProject.BuildWeb` for single-threaded mobile web with decompression fallback. Export using the installed Web Build Support, then add a small portrait/PWA shell and a cache version based on exported resource hashes.
- [ ] Verify touch shooting, UI, resource caching and offline reload in mobile-sized Chromium; inspect captures. Deploy the tested Unity package to the existing public `gh-pages` branch without paid services, then verify HTTP/resources and provide Safari installation steps.

## Acceptance

All 500 must be real stored layouts with native replay evidence, not placeholders or mirror-only copies. Automated solvability does not establish perfection or enjoyment. Actual iPhone/Safari performance requires device playtesting; report it as pending until observed.
