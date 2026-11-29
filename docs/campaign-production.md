# 500-level campaign production

Status: 500 layouts authored; the revised native authoring run has passed the first 249 without a failure. Full verification is still in progress. The hosted phone link still contains the older Godot checkpoint until the Unity package passes its browser checks.

There are 25 chapter families with 20 stored layouts each: arcs, sand steps, barrel lines, timber, roofs, slabs, rocks, shields, islands, reverse aiming, high supports, barrel stairs, stone galleries, arches, rock ridges, split slabs, three target groups, windows, overhangs, elevated launch positions, sand columns, twin decks, hills, mixed demolition and final combinations. Geometry varies platform heights/widths/connectivity, grouping, load-bearing supports, cover and indirect blast opportunities. Names and reflections alone do not establish distinctness.

`tools/check_campaign.py` checks counts/IDs, bounds/ammo, resting supports, initial body overlaps and mirrored coarse-geometry duplicates. `tools/author_campaign.py` is an offline aid; the game never generates unknown puzzles at runtime. The native editor authoring runner tries actual aiming/release inputs and stores the accepted sequence, including a third rocket when necessary. Pure replay mode never invents additional shots.

Broader testing exposed unfair cosmetic-fragment damage and fragile starting assemblies. Cosmetic chips are lightweight and cannot deal crushing damage. The terrain's contact geometry merges cell seams while retaining crater holes. Initial supported assemblies enter their rest state after their first contacts form, with a guard that prevents freezing any shot already in progress. Unsupported/overlapping layouts are rejected by the data checks.

The campaign also resumes the last visited level. The phone package will use the existing free public GitHub Pages site, a portrait Home Screen manifest and a complete offline resource cache. No ads, purchases, backend or paid hosting. Actual Safari performance and gameplay enjoyment require the user's device test; automated solvability does not establish perfection.
