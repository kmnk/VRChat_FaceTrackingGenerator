# Captures of the manual's images

How each image in `images/` was made, so it can be made again for a new version. This file is outside `images/`, so `scripts/manual-html.ts` does not copy it and it is not in the package's manual.

The window images come from `TableEditorChecks.Capture` (the checks package) run with `scripts/unity-gui.sh <project> Kmnk.FaceTrackingGenerator.TableEditorChecks.Capture ...` on a Unity project with an avatar and its settings file (`<table>` below). After each run, restore `ProjectSettings/EditorBuildSettings.asset` of the project with `git checkout`.

`-ftAvatarName` and `-ftChooseAvatar` are remembered by the project (`UserSettings/`): keep a copy of `UserSettings/Kmnk.FaceTrackingGenerator.asset` before capturing and put it back afterwards.

Images must not show the names of a bought avatar's blendshapes, meshes or assets. Where a window shows them, they are covered with a plain box after capturing (headless Chrome drawing boxes over the image), as listed below.

| Image | Arguments | Covered |
| --- | --- | --- |
| `generator-window.png` | `-ftWindow generator -ftTable <table> -ftHelp ja -ftAvatarName MyAvatar -ftChooseAvatar none -ftSize 560x900`, top 560x335 kept | none |
| `avatar-tab.png` | `-ftTable <table> -ftTab avatar -ftHelp ja -ftSize 560x1000` | the Prefab, Face mesh and Menu fields, and every assigned Blendshape / Property cell |
| `preview-tab.png` | `-ftTable <table> -ftTab preview -ftHelp ja -ftSize 560x1000`, with the Live input port set back to its default 9000 first (the editor keeps the last port in EditorPrefs `Kmnk.FaceTrackingGenerator.LivePort`; set it back afterwards) | the Avatar in scene field (the avatar's name) |
| `state-machine.png` | settings made from the templates and filled, with nothing added to `joy` (the manual says it has no fixed movements); `-ftWindow statemachine -ftTable <table> -ftHelp ja -ftSmMachine Emotion -ftSmSelect joy -ftSize 1100x700` | none (face movement names of the settings, such as `eye.joy.eyeBlinkLeft`; no blendshape names) |
| `face-view-joy.png` | the Face view window that the `state-machine.png` run writes next to it (`<out>.faceview.png`) | none |
| `generator-check.png` | `-ftWindow generator -ftTable <table> -ftHelp ja -ftAvatarName MyAvatar -ftChooseAvatar none -ftGenPress check -ftSize 560x900`, top 560x380 kept | none |
| `state-machine-transition.png` | `-ftWindow statemachine -ftTable <table> -ftHelp ja -ftSmMachine Emotion -ftSmSelect 'neutral->joy' -ftSize 1100x700` | none |
| `state-machine-desktop.png` | `-ftWindow statemachine -ftTable <table> -ftHelp ja -ftSmMachine Emotion -ftSmDevice desktop -ftSmSelect 'neutral->sad' -ftSize 1100x700` | none |
| `devices-tab.png` | `-ftTable <table> -ftTab devices -ftHelp ja -ftSize 560x700`, top 560x200 kept | none |
| `generator-avatar.png` | `-ftWindow generator -ftTable <table> -ftHelp ja -ftAvatarName MyAvatar -ftOpenScene <scene> -ftChooseAvatar <avatar> -ftSize 560x900`, top 560x335 kept | the Avatar in scene field (the avatar's name) |
| `devices-recorded.png` | the settings with two real ft-measure recordings added to `"measurements"` (VR and desktop), `-ftTable <table> -ftTab devices -ftHelp ja -ftDevicesSide vr -ftDevicesFace mouth_smile -ftSize 560x1000`, top 560x515 kept | none |
| `preview-records.png` | the same settings, `-ftTable <table> -ftTab preview -ftHelp ja -ftDevice measured-vr -ftSize 560x1000` with the Live input port at 9000, top 560x745 kept | the Avatar in scene field |
| `value-flow.png` | `value-flow.html` (next to this file) rendered with headless Chrome at 1200x415. The 90 in it was checked with `Cli.Curve -ftSet "EyeClosedLeft=0.9"` (and `-ftStates "Emotion=joy"`) on the settings | none |
| `overview.png` | `overview.html` (next to this file) rendered with headless Chrome at 1200x520 | none |

## Images of "はじめての FT"

The images of the first chapter (`first-*.png`) are captures with numbered red frames drawn over them. Capture each with the arguments below, using settings made from the templates for the avatar (`Cli.CreateSettings -ftName MyAvatar`; for `first-preview`, `first-attach` and `first-parts`, then `Cli.FillFromAvatar -ftTable <table> -ftAvatar <avatar prefab>` so that the fill is saved), and save the capture as `annotate/raw/<image name>.png`. `annotate/raw/` is not committed, because the captures show the avatar's names. Then render `annotate/<image name>.html` with headless Chrome at the size below (`"Google Chrome" --headless=new --hide-scrollbars --force-device-scale-factor=1 --window-size=<w>,<h> --screenshot=images/<image name>.png file://.../annotate/<image name>.html`). The HTML shows the capture from its `top` offset, covers the avatar's names with plain boxes and draws the frames; when a window changes, move the boxes and frames in the HTML (positions are in pixels of the capture).

| Image | Arguments | Size | Covered |
| --- | --- | --- | --- |
| `first-vcc.png` | not a Unity window: a screenshot of VCC 2.4.5 on Windows, **Settings** > **Packages** after **Add Repository**, with the FTG listing's URL typed and before **Add** (1277x463); check that it shows no personal names or paths | 1120x244 | none |
| `first-create.png` | `-ftWindow generator -ftTable <table> -ftHelp ja -ftAvatarName MyAvatar -ftChooseAvatar none -ftSize 560x900` | 560x120 | none |
| `first-prefab.png` | `-ftTable <table> -ftTab avatar -ftHelp ja -ftSize 560x1000 -ftOpenScene <scene> -ftAvatarPrefab <avatar in the scene>` (before the fill) | 560x165 | the Prefab and Face mesh fields |
| `first-parts.png` | two captures, `-ftTable <table> -ftTab avatar -ftHelp ja -ftSize 560x1000` with `-ftScroll 830` (the eye rows, `raw/first-parts.png`) and `-ftScroll 1720` (the jaw rows, `raw/first-parts-jaw.png`); the HTML joins them and leaves out the rows between | 560x414 | every assigned Blendshape / Property cell |
| `first-preview.png` | `-ftTable <table> -ftTab preview -ftHelp ja -ftSize 560x1000 -ftOpenScene <scene> -ftChooseAvatar <avatar in the scene>`, with the Live input port at 9000 (as for `preview-tab.png`) | 560x250 | the Avatar in scene field |
| `first-attach.png` | `-ftWindow generator -ftTable <table> -ftHelp ja -ftAvatarName MyAvatar -ftOpenScene <scene> -ftChooseAvatar <avatar in the scene> -ftGenPress check -ftSize 560x900` | 560x345 | the Avatar in scene field |
