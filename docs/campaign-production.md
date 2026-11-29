# 500-level campaign production

Status: **500/500 stored puzzles passed native Unity replay with authoring disabled.** Results and source hashes are in `docs/campaign-validation.json`. The native app is installed on the owner's iPhone 14 Pro/iOS 26.5; the owner confirmed launch and drag/release shooting on 2026-11-29. The campaign has not been manually played through in full on the phone.

There are 25 chapter families with 20 stored layouts each: arcs, sand steps, barrel lines, timber, roofs, slabs, rocks, shields, islands, reverse aiming, high supports, barrel stairs, stone galleries, arches, rock ridges, split slabs, three target groups, windows, overhangs, elevated launch positions, sand columns, twin decks, hills, mixed demolition and final combinations. Geometry varies platform heights/widths/connectivity, grouping, load-bearing supports, cover and indirect blast opportunities. Names and reflections alone do not establish distinctness.

`tools/check_campaign.py` checks counts/IDs, bounds/ammo, resting supports, initial body overlaps and mirrored coarse-geometry duplicates. `tools/author_campaign.py` is an offline aid; the game never generates unknown puzzles at runtime. The native editor authoring runner tries actual aiming/release inputs and stores the accepted sequence, including a third rocket when necessary. Pure replay mode never invents additional shots.

Broader testing exposed unfair cosmetic-fragment damage and fragile starting assemblies. Cosmetic chips are lightweight and cannot deal crushing damage. The terrain's contact geometry merges cell seams while retaining crater holes. Initial supported assemblies enter their rest state after their first contacts form, with a guard that prevents freezing any shot already in progress. Unsupported/overlapping layouts are rejected by the data checks.

Each level uses a fresh local PhysicsScene2D, explicit fixed-step simulation and its own random stream, so previous puzzles and retries cannot alter physics-world history. Rocket trigger fuses make the explosion the sole impact damage source. Pure saved-input replay passed after these runtime corrections.

The campaign resumes the last visited level. Native delivery uses a Unity IL2CPP iOS app. No ads, purchases, backend or paid hosting. Actual iPhone performance and gameplay enjoyment require the user's device test; automated solvability does not establish perfection.
