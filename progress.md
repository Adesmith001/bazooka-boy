# Progress

## 2026-11-29: 500-level production

User requested actual authoring and iPhone installation instructions. Continuing the approved campaign design without another approval round. Read current Unity data, editor setup, replay runner and build tooling. Explained the existing Safari Home Screen route and clearly identified the hosted build as the older checkpoint.

Next: authoring candidates, validation workflow and Unity web delivery.

Authored all 500 candidate layouts, preserved the checkpoint in data/unity-checkpoint.json and added structural checks. Added editor-only batch replays and optional alternate input authoring. First range 1–40 completed with 38 passing and two actionable checkpoint defects; correcting those before expanding validation.

Full candidate pass completed: 401 passed, 99 rejected solely for initial stack instability. Data checks now also require actual supporting surfaces and reject overlapping bodies; fixed unsupported deck feet and two floating checkpoint figures. Composite terrain collision preserves tested crater holes. Testing rest initialization after contact-manifold creation, because the first native contacts wake bodies that were initially marked asleep. The iPhone target is iPhone 14 Pro, iOS 26.5.

Post-contact rest initialization eliminated all starting-collapse failures in the next 100-level test. Added a real third-shot finisher in authoring mode for two roof puzzles; its exact input is recorded. The current full authoring run has passed the first 249 without a failure. PWA shell, strict packaging gate and browser integration checks are ready; a matching successful 500-level pure-replay certificate is required before phone packaging.

Authoring run completed: all 500 passed. Stored all accepted aiming sequences. A new full run is replaying those stored inputs with authoring disabled. Added final-campaign completion UI and the browser test now also completes level 500 through real touch events. First authoring/data/native tooling milestone pushed at 5f0d0cf.

The first pure run exposed fragile timing-dependent outcomes; stopped the owned hidden batch editor after saving its partial report. Changed native replay waits to exact fixed-step counts and isolated gameplay torque/debris randomness in a per-level System.Random instead of Unity's global editor RNG. Re-author and verify after this change; do not treat the earlier 500-authoring result as final certification.

Environment: Unity CLI is C:/Users/USER/AppData/Local/Packages/UnityTechnologies.UnityHub_2vrhnee42bhxm/LocalCache/Local/Unity/bin/unity.exe . Cached Node Playwright is C:/Users/USER/AppData/Local/npm-cache/_npx/e41f203b7505f1fb/node_modules ; set NODE_PATH there and CHROMIUM_PATH to C:/Users/USER/AppData/Local/ms-playwright/chromium-1255/chrome-win64/chrome.exe . Chromium preflight succeeds. Python 3.8.2 has no Playwright package; use the existing Node tests and the skill's with_server.py helper.

The fixed-step/per-level-RNG authoring run and subsequent helper-free replay both passed 40/40. Retaining planned backup inputs within the three-rocket budget makes stored sequences less dependent on an early lucky chain. Native reports now hash gameplay scripts as well as level data; packaging rejects stale certificates.

USER STEERING: They cannot find a playable app and explicitly require a NATIVE iPhone app, NOT A PWA, continuing until playable. No Mac access. Stop work on web delivery; preserve existing PWA tools only as unused history. Found a free route: Windows Unity iOS export → standard GitHub macOS runner (free/unlimited for PUBLIC repos) builds unsigned IPA → Windows Sideloadly with user's free Apple account signs/installs over USB. Apple free provisioning expires after seven days; explained this. Never upload Apple credentials or purchase cloud builds/developer membership.

Latest fixed-step/per-level-RNG full authoring run passed 500/500 (Logs/campaign-1-500-seed47.json, session 94958 ended successfully). Apply those exact inputs, then do final pure 500 replays. iOS module not yet installed; dry run succeeded: 620,514,656-byte download / 2.66GB installed. Unity CLI install-modules --editor-version 6000.6.11f1 --module ios --yes --non-interactive (NO accept-eula flag); inspect any actual agreement prompt rather than auto-accepting.

Native sources: https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/iphone/ios-building-and-delivering/build-process ; https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax ; https://sideloadly.io/ ; https://sideloadly.io/faq.html ; https://developer.apple.com/help/account/basics/about-your-developer-account . Sideloadly supports Windows/iOS 26+, free Apple IDs, requires web iTunes and iCloud. User must handle Apple login, USB trust and Developer Mode on their own phone. No sideloader is installed yet.

Latest pure replay still exposed context-dependent outcomes in dynamic structures. Identified an actual projectile callback issue: enemies/barrels could take lethal collision damage and deactivate before the rocket's collision callback detonated it, making explosion outcomes depend on callback order. Changing rockets to trigger-based impact fuses makes the explosion the sole damage source and avoids imparting contact impulses before detonation. Re-author/replay after this fix. Native build preparations continue independently.

Projectile-trigger authoring passed 100/100; pure replay still differed for six stacked layouts. Moving each level to a fresh local PhysicsScene2D with explicit fixed-step simulation resets physics-world history across retries/authoring attempts. Default-world raycasts were updated to query the level scene. This is a runtime correctness change; verify core physics and author/pure batches again. Native workflow/script and native release transport are prepared, but no iOS export/IPA exists yet. iOS Build Support installation completed successfully. Existing web iTunes 12.13.10.3 and Apple Mobile Device Support 19.4.0.10 are installed; iCloud/Sideloadly are not.
