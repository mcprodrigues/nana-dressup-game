# AGENTS.md

## Mission

A free, non-commercial 2D pixel-art dress-up fan game for *NANA* (Ai Yazawa),
made by one person. Players dress Nana Osaki and Nana Komatsu (Hachi) and save
the look as a polaroid. The game wins on polish and care, not on system count:
a small, finished, beautiful MVP beats more content.

This file is the source of truth for the repository. If code or another
document disagrees with it, point out the divergence. A new rule or a resolved
pending item (`P-N`) updates this file in the same PR. `contexto.md` is local,
unversioned creative vision: use it for tone and art direction, never as a rule.

## Stack

- Unity 6 LTS, URP with the 2D Renderer, Pixel Perfect Camera
- C# (Unity default), new Input System
- UI: uGUI (Canvas) with pixel-art 9-slice sprites
- Player-facing strings: one ScriptableObject string table (no Localization package)
- Art: Aseprite, imported directly via the 2D Aseprite Importer
- Binary assets tracked with Git LFS
- CI: GitHub Actions + GameCI

The repository root is the Unity project. Open it with the Unity version pinned
in `ProjectSettings/ProjectVersion.txt` (see P-1).

Run EditMode tests headless:
`unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml`

## Targets

- WebGL is the primary target; Windows and Linux builds must keep working.
- Code shall not depend on desktop-only APIs (direct filesystem access,
  threads, native plugins) without a WebGL-compatible path.

## Testing

- Unity Test Framework, EditMode tests in `Assets/_Project/Tests/EditMode/`.
- Game rules (outfit state, slot occupancy, style tags, reactions) live in
  plain C# with no MonoBehaviour and no scene dependency, so they are
  testable in EditMode.
- Tests are named after the rule they verify, e.g.
  `EquippingASlotReplacesThePreviousGarment`, not `TestEquip2`.
- Every new rule and every bug fix ships with a test.
- PlayMode: one smoke test that loads the main scene without errors.
- No coverage percentage gate; the rule-per-test discipline is the standard.
- All tests must pass locally before a PR is opened, and in CI once P-3 is
  resolved.

## Repository layout

- `Assets/_Project/Scripts/Core/` — pure game rules. Assembly `NanaDressup.Core`,
  no references to scenes, MonoBehaviours or rendering.
- `Assets/_Project/Scripts/Game/` — MonoBehaviours, presentation, input, audio,
  juice. Assembly `NanaDressup.Game`, depends on Core; Core never depends on Game.
- `Assets/_Project/Data/` — ScriptableObject content assets (garments,
  hairstyles, backgrounds, string tables).
- `Assets/_Project/Art/` — `.aseprite` sources, one garment per file.
- `Assets/_Project/Audio/`, `Assets/_Project/Scenes/`
- `Assets/_Project/Tests/EditMode/`, `Assets/_Project/Tests/PlayMode/`
- Third-party packages stay outside `_Project/`.

Naming: PascalCase types and assets, namespaces `NanaDressup.<Assembly>`,
private fields `_camelCase`, one public type per file.

## Architecture

- Data flows one way: input → controller → Core → change event → views.
  Only the controller calls Core; views (character, expression, feedback, UI)
  react to change events and never mutate outfit state.
- Core knows content only by ID; it never references sprites, audio or any
  Unity object.
- Every outfit operation returns what changed (equipped, replaced, removed).
  Views and feedback consume that result; they never diff state themselves.
- A garment declares the set of slots it occupies; equipping removes every
  garment that overlaps. Draw order is defined per garment, not per slot.
- Every garment has one sprite variant per character body (one layer per body
  in its `.aseprite`). A missing variant is a content error caught by an
  EditMode validation test over all content assets, never a silent gap.
- Tunable numbers (tween durations, pop scale, particle counts) live in one
  settings asset, never as literals in scripts.
- One gameplay scene; backgrounds are swappable content data, not scenes.
- Platform-specific behavior (photo export, file access) sits behind an
  interface with one implementation per platform family (WebGL, desktop),
  selected in one place.
- Every AudioSource routes to a mixer group (Music or SFX); group volumes are
  exposed as `MusicVol` and `SFXVol`.
- All sprites share one pixels-per-unit value; the camera is URP's
  PixelPerfectCamera.

## Workflow

- GitHub. Long-lived branches: `main` (releases) and `dev` (integration).
- Feature branches `type/N-slug` (e.g. `feat/12-polaroid-flash`) off `dev`;
  PRs target `dev`. `dev` → `main` only for a release.
- Specs live in GitHub issues (Problem / Goal / Acceptance criteria); one
  issue per PR. Decisions are recorded on the issue before code is written.
- Commits: `type(#N - module): description`, present tense, e.g.
  `feat(#4 - wardrobe): equip garment by slot`.
- PR body: what was done, how to test (test names), `Issue: #N`; flag any
  choice made without approval.
- CI runs EditMode tests on every PR to `dev` and must pass. Until P-3 is
  resolved the workflow runs only on manual dispatch, and the EditMode suite
  is run locally before each PR.
- The maintainer approves decisions and performs every merge.

## Engineering principles

- Content is data: garments, hairstyles and backgrounds shall be
  ScriptableObject assets. Adding a piece of content shall never require a
  code change.
- Every garment is a complete, independent layer on the shared character
  canvas; any garment can be worn by either character.
- Game rules shall be deterministic and independent of frame rate, scene
  state and input method.
- Every player action that changes the outfit shall produce feedback (visual
  and audio). No silent state changes.
- All player-facing text is pt-BR and lives in a centralized string asset;
  scripts and scenes shall never hardcode player-facing strings.
- Pixel-perfect rendering is preserved: point filtering, no compression on
  sprites, positions snapped to the pixel grid, no non-integer scaling.
- All art is original and hand-drawn by the maintainer; nothing is traced or
  taken from the manga, anime or any other source.
- When a definition is missing, ask; do not invent rules or values. If work
  can proceed, leave a `TODO(P-N)` that fails loudly.

## Never do

- Never create, edit, generate or "fix" art (pixels, palettes, `.aseprite`
  content). Agents only wire assets up (import settings, ScriptableObjects).
  If a placeholder is unavoidable, use a flat-colored box named `PLACEHOLDER_*`.
- Never edit Unity-generated folders (`Library/`, `Temp/`, `Logs/`, `obj/`,
  `UserSettings/`) or commit them.
- Never delete or regenerate `.meta` files by hand; moving an asset moves its
  `.meta` with it.
- Never upgrade the Unity version or packages without approval.
- Never commit secrets (Unity license, tokens); CI secrets live in GitHub
  Actions secrets only.
- Never push directly to `main` or `dev`, never merge a PR, never use
  `--no-verify`, never force-push shared branches.
- Never add attribution footers (`Co-Authored-By`, "Generated with…") to
  commits, PRs or issues.
- Never take external actions (create repo/issue/PR/comment, push) without
  approval for that step.

## Pending items

- ~~P-1~~ Resolved: Unity 6000.3.30f1 (6.3 LTS), pinned in `ProjectSettings/ProjectVersion.txt`.
- P-2: Confirm Git LFS patterns (`*.aseprite`, `*.png`, `*.wav`, `*.ogg`)
  with the first assets.
- P-3: CI license activation. The Hub `.ulf` is machine-bound and the Unity
  account login was rejected (social login or 2FA). Fix with a password-based
  Unity ID without 2FA (ideally a CI-only account), then restore the
  `pull_request` trigger and make the check required on `dev` and `main`.
