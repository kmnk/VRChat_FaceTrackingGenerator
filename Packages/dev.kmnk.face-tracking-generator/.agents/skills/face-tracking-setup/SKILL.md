---
name: face-tracking-setup
description: Sets up the Face Tracking Generator's settings of a VRChat avatar from its files, without Unity - chooses the avatar's blendshape for each face movement (part) that the expression table uses, and sets the transition values from the user's ft-measure recordings. Use when the user asks to set up, continue or fill the face tracking (FT) settings, parts or blendshapes of an avatar with the Face Tracking Generator.
---

# Face Tracking Generator: parts and transition values

This skill is part of the Face Tracking Generator package (`dev.kmnk.face-tracking-generator`). It writes two things into
the settings that the user made in Unity, and leaves the rest to the user in Unity:

- the avatar table's `parts`: for each part the expression table uses, the avatar's blendshape that moves it
- the expression table's transition values: from the user's own ft-measure recordings, per device (VR, desktop)

Reply to the user in the language they write in.

## Where things are

The working folder is this package's folder (`Packages/dev.kmnk.face-tracking-generator/` of the avatar project). The
project root is `../..`. Paths below are relative to the package folder unless they start with `Assets/`, which is
relative to the project root.

- The tool: `.agents/skills/face-tracking-setup/ftg.sh <command>` on macOS and Linux, and
  `powershell -ExecutionPolicy Bypass -File .agents/skills/face-tracking-setup/ftg.ps1 <command>` on Windows. It
  compiles itself with the mono that comes with the project's Unity the first time (a few seconds), then prints one JSON
  object per line. Exit 0: done; 1: a check failed (read `problem` / `error`); 2: it could not run (read `error`)
- When it says Unity was not found, ask the user where the project's Unity is (the folder that has `MonoBleedingEdge`:
  `.../Unity.app/Contents` on macOS, `...\Editor\Data` on Windows) and pass it: `ftg.sh --unity <folder> <command>`,
  `ftg.ps1 -Unity <folder> <command>`. Do not guess other places
- Files under `Assets/` are outside the working folder. If the tool asks for permission for each file, tell the user that
  they can add the project root as a working folder (Claude Code: start it with `--add-dir ../..`; Codex: `--add-dir ../..`;
  desktop apps: add the project folder) and continue

The table format is not copied here. Read it from this package when you need it:

- `Templates/avatar.template.jsonc` and `Templates/expression.template.jsonc`: the keys, with comments
- `Documentation~/perfect-sync.md`: what each `neutral` part (`<region>.<ARKit name>`) moves
- `Templates/parameters.jsonc`: what each tracking key is (`EyeClosedLeft` and so on)

## Steps

### 1. Before writing

Tell the user: if the Face Tracking Settings Editor in Unity has unsaved changes, press Save now. The tool writes the
files; saving the editor afterwards without Reload would write the old contents over them.

### 2. The settings

Run `settings`. It lists `Assets/Kmnk/FaceTrackingGenerator/Settings/*/avatar.jsonc` with their prefab, mesh, number of
parts and recordings.

- One settings: use it. Several: ask the user which, by name
- None: the user normally makes them in Unity first (Tools > Kmnk > Face Tracking Generator). If they want you to make
  them, run `settings --create <name>` (it copies the two templates, as the window does) and tell them that recordings are
  added in the Settings Editor's Devices tab

### 3. The avatar prefab

If the avatar table has a `prefab` whose `path` exists, use it. Otherwise run `avatars` (prefabs with an Avatar
Descriptor, and Prefab Variants made from them, with `source`). One candidate: say you use it and go on. Several: ask
the user which one they upload; do not choose yourself (a Variant and its source can both look right).

### 4. The face mesh and its blendshapes

Run `shapes <prefab>`. Each line is a mesh of the prefab's FBX with `mesh` (the renderer path the table uses), `count`
and `shapes`. Choose the face mesh by reading the names and the lists (the face usually has far more blendshapes, with
eye, brow and mouth names). If `mesh` is null, the model is nested in the prefab and its path is unknown: tell the user
and stop. Tell the user which mesh you chose; they can change `mesh` in the Avatar tab.

### 5. Choose a blendshape for each part

Run `parts <avatar table>`. Parts with `"set": false` need a blendshape. A part name is `region.movement` or
`region.state.movement`; the movement says what moves:

- `neutral` parts are ARKit names (`eye.eyeBlinkLeft`, `jaw.jawOpen`, `lip.mouthSmileLeft`...): see `perfect-sync.md`
- the template's states: `eye.<state>.eyeBlinkLeft/Right` close the eyes in the state's way (joy: smiling eyes that
  close in an arc; angry: sharp, narrowed eyes; sad: drooping eyes); `cheek.joy.blush` is a blush;
  `brow.angry.browDownLeft/Right` lower the brows towards the middle; `brow.sad.browInnerUpLeft/Right` raise the inner
  ends of the brows (a worried look)

Rules:

- Choose only blendshapes whose name says the movement and the side for certain (`..._L` / `Left` for a `Left` part).
  When two or more fit, or the side or direction is unclear (eyes looking in or out, for example), do not choose:
  list the candidates for the user instead
- Never choose shapes that are not face movements: face shape options, eyelash / highlight / pupil shapes, visemes
  (`vrc.v_*` and similar), and separator names
- For every part you leave without a blendshape, look through the whole list once more and name the candidates that
  could move it, even when you are not sure; say "none" only when no name could. Many avatars name mouth shapes by vowel
  (a, i, u, e, o, or the same in the avatar's language): an open "a" shape or a big open mouth is a candidate for
  `jaw.jawOpen`, and "u" / "o" shapes for `lip.mouthPucker` / `lip.mouthFunnel`
- A part may stay without a blendshape. It is left out of the face, which is not an error
- Do not write `scale`, `strength` or fixed amounts, and do not change the expression table's states, rows or parts

### 6. Write

Write the input to a file in the system's temporary folder, for example:

```json
{"prefab": "Assets/<folder>/<Avatar>.prefab", "mesh": "Body", "parts": {"eye.eyeBlinkLeft": "<blendshape>"}, "thresholds": true}
```

and run `write <avatar table> <file>`. `"thresholds": true` also sets the transition values from the recordings (the
same values as `thresholds <avatar table>` prints; you do not write numbers yourself). The tool checks everything first
and writes nothing when a check fails: fix the input from its `problem` lines and run it again. It never changes parts
that are already set, the prefab when one is set, or anything outside the two tables.

### 7. Report

Tell the user, in this order:

- the settings, prefab and face mesh used
- the parts written, with their blendshapes
- the parts left without a blendshape, each with your candidates
- the states whose parts all stayed without a blendshape (their face does not show, but they stay in the menu)
- the transitions changed, before and after, per device; and the ones kept, with the reason the tool gave
- what to do next in Unity:
  1. In the Face Tracking Settings Editor, press **Reload** (it shows the old contents until then). Do not press Save
     before Reload: it would write the old contents over what the tool wrote
  2. Press **Fill from Prefab** in the Avatar tab: it fills the menu, the AFK clips and the parts whose blendshape has
     the same name, or a name of a common convention for blinks, smiles and joy's eyes. It keeps the parts already set
  3. Choose a blendshape for the remaining parts in the Avatar tab while looking at the face
  4. Check the face in Preview; adjust a part's scale there if it moves too much
  5. Add the settings component to the avatar in the Face Tracking Generator window, and check with Build & Test
