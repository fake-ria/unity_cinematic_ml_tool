# Unity Cinematic ML Camera Tool

A Unity 6 Editor tool that places cinematic cameras from film grammar rules and learns your personal framing style from your corrections.

Click a character, pick a shot, get a camera. Adjust it, confirm it, and the tool learns from what you changed.

## Features

- **Click to frame:** select a character in the Scene view and the camera is placed instantly.
- **Shot presets as data:** medium shot, close-up, dutch angle, establishing, over-the-shoulder, low angle, high angle and two-shot, stored as ScriptableObjects. New shot types need no code.
- **Live editing:** sliders, move and rotate handles in the viewport, and a camera preview inside the window.
- **One-click Cinemachine 3 rigs:** follow, spline dolly, pan and orbit, aimed at the character's eyes.
- **Learns your style:** every confirmed correction is logged, a small PyTorch network trains on them, and Unity Sentis runs it inside the Editor to refine future shots.
- **Safe by design:** the model predicts corrections on top of the rule-based shot, so the tool works with or without a trained model.

## Requirements
| Component | Version |
| --- | --- |
| Unity | 6 (tested on 6000.0.61f1) |
| Render pipeline | URP |
| Cinemachine | 3.x (installed automatically from `Packages/manifest.json`) |
| Sentis | 2.x (installed automatically from `Packages/manifest.json`) |
| Python | 3.10 or newer, only needed for training |

## Getting started
1. Clone the repository:
   ```
   git clone https://github.com/fake-ria/unity_cinematic_ml_tool.git
   ```
2. In Unity Hub, choose **Add > Add project from disk** and select the cloned folder. Unity installs the packages on first open.
3. Open **Tools > Cinematic ML Tool** and click **Activate Tool**.
4. Click a character in the Scene view. Any object with an `Animator`, a `CharacterController` or the `CinematicSubject` component counts as a character.
5. Pick a shot type. Adjust it with the sliders or handles.

> The test scene uses third-party assets that are not included (see below), so it opens with missing models. Add any character of your own, or a capsule with the `CinematicSubject` component, to try the tool.

## Training your own model
1. Frame shots and click **Confirm + Log** after each correction. Examples are saved to `CinematicTrainingData/` next to `Assets/` (ignored by Git).
2. Install the Python dependencies:
   ```
   python -m pip install torch numpy onnx onnxscript
   ```
3. From the project root, train and export:
   ```
   python train.py
   ```
4. Move `cinematic_framing.onnx` into `Assets/CinematicTool/Models/` and click **Reload Model** in the tool.

The script needs at least 50 examples. Around 500 varied examples per shot type gives a model that actually helps.

<!-- IMAGE: rule-based shot vs learned shot. Replace with: ![Rule-based vs learned framing](docs/images/ml-comparison.png) -->

## Project structure
```
Assets/
  CinematicTool/
    Data/        Shot preset assets
    Editor/      The tool window, split into one partial-class file per feature
    Models/      Trained ONNX model (after training)
    Runtime/     Data types, shot definitions and the ML feature encoder
  Editor/
    ConvertToURPLit.cs   Material conversion utility (see below)
train.py         Training and ONNX export
```

## Utility: Convert Selected Materials To URP Lit
`Assets/Editor/ConvertToURPLit.cs` adds **Tools > Convert Selected Materials To URP Lit**.

**Why it is here:** the test environment comes from the Asset Store and was built for Unity's Built-in render pipeline with custom shaders. Unity's Render Pipeline Converter only upgrades Unity's own built-in shaders (such as Standard), so all of these materials failed to convert and rendered pink in this URP project.

**What it does:**

- Reads each material's textures *before* switching shaders, because URP Lit names its main texture `_BaseMap` while Built-in shaders use `_MainTex`. Switching without this step loses the albedo.
- Copies the base colour, normal map, metallic map and occlusion map, and enables the matching URP keywords.
- Turns on alpha clipping for cutout materials such as leaves, so foliage does not render as solid squares.
- Logs a warning listing the original texture names for any material it could not map fully, so those can be fixed by hand.
- Supports Undo.

It is not part of the camera tool. It is kept in the repository as a practical utility for bringing Built-in pipeline assets into a URP project.

**Usage:** select the materials in the Project panel, then run **Tools > Convert Selected Materials To URP Lit** and check the Console.

## Third-party assets (not included)
The test scene and screenshots use these assets, which are excluded from the repository because their licenses do not allow redistribution:

- Flooded Grounds (Unity Asset Store)
- Butcher
- Cursed Priest

Get them from their original sources if you want to reproduce the test scene exactly.

## Tech stack
Unity 6, C#, Unity Editor scripting, Cinemachine 3, Unity Splines, Unity Sentis, Python, PyTorch, ONNX.

## License
MIT 

## Author
[fake-ria](https://github.com/fake-ria)
