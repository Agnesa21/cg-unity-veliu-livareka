# 3D Virtual Museum

**▶ Play in the browser: https://agnesa21.github.io/cg-unity-veliu-livareka/**
🎬 Demo video: _VIDEO LINK (YouTube unlisted / Google Drive)_ · 📦 Release v1.0 (Windows build): https://github.com/Agnesa21/cg-unity-veliu-livareka/releases/tag/v1.0

**Team:** Agnesa Veliu (1008382) · Arta Livareka (1007910)
**Course:** Computer Graphics – Department of Computer Engineering – Asst. Amra Abazi – Winter semester 2026/27

---

## Description

The 3D Virtual Museum is an interactive Unity application in which the visitor walks through a small
open-air museum and explores exhibits that each demonstrate a computer-graphics topic from the course.
You play as an animated character (third person, or first person with **V**), walk with WASD, run with
Shift and click an exhibit to read what it shows and how it works. The exhibits include an animated
solar system (transform hierarchy), a hologram and a marble sphere with our own HLSL shaders, a fountain
with scrolling water and a procedural noise texture, a torus knot whose mesh is generated in code, a
physics experiment with bouncing balls, a torch with a particle fire, and a side room behind a keyframed
door that holds a golden vase we modelled in Blender. A top-down map (**M**) switches the camera to an
orthographic projection, and a guided tour (**T**) flies the camera along a Bézier curve. The goal was to
build one coherent, polished space in which every mandatory topic of the course is visible and can be
explained, and that runs both in the browser (WebGL) and as a Windows build.

## Screenshots

| | |
|---|---|
| ![Start menu](Screenshots/01_menu.png) | ![Museum hall](Screenshots/02_hall.png) |
| ![Exhibits](Screenshots/03_exhibits.png) | ![Map view](Screenshots/04_map.png) |

![Walking through the museum](Screenshots/museum.gif)

## Controls

| Input | Action |
|---|---|
| **W A S D** | Walk |
| **Shift** | Run |
| **Mouse** | Look around |
| **Left click** | Show information about the exhibit in the centre of the screen (raycast) |
| **V** | Switch third-person / first-person view |
| **M** | Map view (orthographic top-down camera) |
| **T** | Start / stop the guided tour (camera on a Bézier curve) |
| **Esc** | Open the menu (Resume, Controls, Restart, Quit) |

In the browser, click into the game once so it can capture the mouse.

## Topic mapping

All objects are in the scene `Assets/_Project/Scenes/Museum.unity`; scripts are in `Assets/_Project/Scripts`, shaders in `Assets/_Project/Shaders`.

### 3.1 Transformations

| Requirement | Where | Explanation |
|---|---|---|
| [M] Transform hierarchy | `SolarSystem → EarthOrbit → Earth → MoonOrbit → Moon` (`Spinner.cs`) | Each orbit object only rotates around its own Y axis in **local** space; because children inherit their parent's transform, Earth orbits the sun and the Moon orbits the Earth in **world** space. |
| [M] Move, rotate, scale every frame with `Time.deltaTime` | `PulseAndFloat.cs` (solar system), `Spinner.cs`, `ProceduralKnot.cs` | Position (sine float), rotation (degrees/second) and scale (pulse) are updated each frame and multiplied by `Time.deltaTime`, so the speed does not depend on the frame rate. |
| [M] Quaternion rotations | `GuidedTour.cs`, `ThirdPersonView.cs`, `NPCWalker.cs` | `Quaternion.LookRotation` builds the target orientation from a direction and `Quaternion.Slerp` interpolates to it. See *Why quaternions* below. |
| [M] Perspective ↔ orthographic switch | `VisitorRig/MapCamera`, `CameraModeSwitcher.cs` (key **M**) | Switches between the perspective player camera and an orthographic top-down map camera at runtime. |
| [M] Model → View → Projection | see paragraph below | |
| [B] Manual follow camera | `Player`, `ThirdPersonView.cs` | Our own third-person camera (no Cinemachine): orbit offset rotated by the look quaternion, pulled in front of walls with a `SphereCast`. |

**Why quaternions avoid gimbal lock.** With Euler angles a rotation is three rotations applied one after
another; when the middle one reaches ±90° two axes line up and one degree of freedom is lost (gimbal
lock), and interpolating Euler angles gives uneven, wobbly paths. A unit quaternion stores the whole
orientation as one rotation about one axis, so there is no fixed order of axes that can collapse, and
`Slerp` interpolates along the shortest arc on the 4D unit sphere at constant angular speed. That is why
the tour camera and the character turn smoothly in every direction.

**Model → View → Projection in our scene.** Every vertex of, for example, the Earth starts in **object
(model) space**. The **model matrix** – the product of the Transform matrices along the hierarchy
`SolarSystem → EarthOrbit → Earth` – moves it into **world space**, which is why the Earth orbits when only
its parent rotates. The **view matrix** is the inverse of the active camera's transform (player, map or
tour camera) and expresses the vertex relative to the camera. The **projection matrix** then maps view
space into clip space: the player camera uses a perspective projection (field of view, distant objects
appear smaller), the map camera an orthographic one (parallel lines stay parallel, no foreshortening).
After the perspective divide the GPU maps the result to the screen. In our HLSL shaders this chain is the
call `TransformObjectToHClip(positionOS)` in the vertex shader.

### 3.2 Modeling

| Requirement | Where | Explanation |
|---|---|---|
| [M] Own Blender model (+ .blend) | `Blender/PedestalVase.blend` → `Assets/_Project/Models/Pedestal/PedestalVase.fbx`, scene object `PedestalVase` (side room) | Pedestal (box parts + bevel) and a vase made by revolving a profile around the Z axis, with Solidify for wall thickness; exported as FBX with smooth normals. |
| [M] Procedural mesh (Mesh API) | `ProceduralSculpture/TorusKnot`, `ProceduralKnot.cs` | A (2,3) torus knot: a centre curve, a ring of vertices around each curve point using a tangent/normal/binormal frame, two triangles per quad, outward normals and UVs. The tube radius ripples, so vertices are rewritten every frame. |
| [M] Bézier curve (own implementation) | `VisitorRig/TourPath`, `BezierCurve.cs`, `GuidedTour.cs` | De Casteljau evaluation of a cubic Bézier curve (control points = child objects); the tour camera moves along it. |

### 3.3 Texture mapping

| Requirement | Where | Explanation |
|---|---|---|
| [M] Blender model UV-unwrapped and textured | `PedestalVase`, materials `PedestalStone`, `VaseGold` | Smart UV Project unwrap in Blender; the pedestal shows the marble albedo + normal map through these UVs, the vase uses a metallic gold PBR material. |
| [M] PBR material with multiple maps | `Floor`, material `FloorTiles` | URP Lit with albedo, normal map and a metallic/smoothness map (smoothness = 1 − roughness, made from the Marble016 roughness map). |
| [M] Tiling/offset + animated UVs | `FloorTiles` (tiling 8×8); `Fountain/Water`, `ScrollingWater.shader` | The floor texture repeats 8×8 times over the floor plane; the water shader scrolls two UV layers in different directions with `_Time`. |
| [M] Procedural texture | `Fountain/Water`, `ProceduralNoiseTexture.cs` | Fractal Perlin noise (4 octaves, tileable) written into a `Texture2D` at runtime. |
| [M] Skybox + filtering/mipmaps note | `Materials/Sky.mat` (Skybox/Panoramic with an HDRI) | See note below. |

**Texture filtering and mipmaps.** All textures use mipmaps. The marble floor is tiled 8×8 and is mostly
seen at a low angle, so its albedo, normal and metallic/smoothness maps use **trilinear filtering with 8×
anisotropic filtering**: trilinear blends between mip levels (no visible bands where the mip level
changes) and anisotropic sampling keeps the tiles sharp at grazing angles instead of blurring them.
The procedural noise texture uses `Repeat` wrap mode so it tiles seamlessly. The HDR skybox is panoramic
(equirectangular) and is sampled bilinearly.

### 3.4 Shading

| Requirement | Where | Explanation |
|---|---|---|
| [M] Two own shaders | `Shaders/Hologram.shader`, `Shaders/BlinnPhong.shader`, `Shaders/ScrollingWater.shader` | Three HLSL URP shaders written by us. |
| [M] Own lighting model | `MarbleSphere`, `BlinnPhong.shader` | Lambert diffuse `max(0, N·L)` + Blinn-Phong specular `pow(max(0, N·H), shininess)` with the half vector `H = normalize(L + V)`, plus spherical-harmonics ambient, for the main light and all additional lights. |
| [M] Normal mapping | `MarbleSphere` (`BlinnPhong.shader`), `Floor`, `PedestalVase` | The tangent-space normal map is unpacked and transformed with the TBN matrix into world space before lighting. |
| [M] Transparent / emissive material | `HologramFigure`, `Hologram.shader` | Additive transparent blending (`Blend SrcAlpha One`, `ZWrite Off`), Fresnel rim `pow(1 − N·V, power)` and moving scanlines, emissive glow (picked up by Bloom). |

### 3.5 Rendering

| Requirement | Where | Explanation |
|---|---|---|
| [M] Directional, point, spot lights + real-time shadows + bias | `Directional Light` (mixed, custom shadow bias), `Point Light` (baked), `Spot Light` (real-time, lights the marble sphere), `Torch/TorchLight`, `VaseLight` | The directional light uses custom depth bias 0.5 / normal bias 0.5 to avoid both shadow acne and Peter Panning. |
| [M] Baked/mixed lighting, light probes, reflection probe | `Light Probe Group`, `Reflection Probe` (baked, box projection); lightmaps in `Scenes/Museum/` | Static walls/floor are lightmapped (Progressive GPU, ambient occlusion, Shadowmask mixed mode); moving objects are lit by the light probes. |
| [M] Linear colour space + post-processing | Project Settings → Player (Linear); `PostProcessVolume` | ACES tonemapping, Bloom, Vignette; SMAA anti-aliasing on the cameras. |
| [M] Raycasting | `ExhibitSelector.cs` | `Physics.Raycast` from the centre of the camera (`ViewportPointToRay(0.5, 0.5)`) selects the exhibit and shows its `ExhibitInfo` in the UI panel. |
| [M] Performance | Occlusion culling baked (`Window → Rendering → Occlusion Culling`), frustum culling (default) | Static occluders/occludees; the WebGL build runs smoothly in the browser. |

*WebGL note:* in the browser build real-time shadow maps are switched off (the web URP asset), because
WebGL rejected URP's shadow-map sampler on our setup and dropped every shadow-receiving object. Baked
shadows from the lightmaps are still visible on the web; the editor and the Windows build keep all
real-time shadows.

### 3.6 Animation & simulation

| Requirement | Where | Explanation |
|---|---|---|
| [M] Keyframe animation with easing (Animation window) | `Door` (side room), `Animations/DoorOpen.anim`, `DoorClose.anim`, `DoorController.controller`, `DoorAnimator.cs` | Keyframes on the hinge's Y rotation with flat tangents (ease-in/ease-out) and a small overshoot; Animator states Closed → Open → Closing driven by the bool `Open` when the player is within 3 m. |
| [M] Rigged character, Animator + blend tree | `Player/Avatar`, `Models/Character/CharacterAnimator.controller`, `ThirdPersonView.cs` | Skinned character with a 1D blend tree on `Speed`: Idle (0) → Walk (1.5) → Run (4); `Speed` is the player's real horizontal velocity. |
| [M] Physics + collision events | `PhysicsExhibit`, `BallSpawner.cs`, `ImpactFlash.cs` | Balls with Rigidbodies fall by gravity, get a random impulse and bounce on the ramp (physics material); `OnCollisionEnter` changes their colour and plays a 3D sound. |
| [M] Particle system | `Torch/Fire`, `FireParticles.cs` | Fire configured in code: cone emitter, colour over lifetime (yellow → orange → smoke), size over lifetime, negative gravity. |

### 3.7 Interaction & application

| Requirement | Where | Explanation |
|---|---|---|
| [M] Input System | `PlayerController.cs`, `CameraModeSwitcher.cs`, `GuidedTour.cs`, `StartMenu.cs` | Keyboard and mouse through the new Input System (`Keyboard.current`, `Mouse.current`). |
| [M] Start menu + controls + restart/quit | `StartMenu`, `StartMenu.cs` | Start screen with controls panel; Esc opens it as a pause menu with Resume, Restart (reloads the scene) and Quit. |
| [M] Audio (credited) | `MuseumAudio` (`MuseumAudio.cs`), `Door` (`DoorSound.cs`), `ImpactFlash.cs` | Looping ambient music (2D), menu clicks, 3D door creak and ball bounces; all synthesized by us (`Tools/make_audio.py`). |

## How to run

- **Unity version:** 6000.3.27f1 (Unity 6.3 LTS), **Universal Render Pipeline**, Linear colour space.
- Open the project folder in Unity Hub, then open `Assets/_Project/Scenes/Museum.unity` and press Play.
- **Builds:** menu **Museum → Build Windows (Builds folder)** or **Museum → Build WebGL (docs folder)**
  (WebGL is built into `docs/`, which GitHub Pages serves; Gzip compression with decompression fallback).
- Git LFS is required to clone the binary assets (`git lfs install` before cloning).

## Team contribution

| Member | Work |
|---|---|
| **Agnesa Veliu** | Museum scene layout, skybox, solar-system hierarchy, lighting (three light types, shadow bias), baked lighting, light probes, reflection probe, occlusion culling, physics exhibit and collision events, torch particle fire, keyframed door and side room, animated character with blend tree and third-person control, Blender pedestal and vase. |
| **Arta Livareka** | Player controller and Input System, camera switch (perspective ↔ orthographic), raycast exhibit selection and info UI, Bézier curve and guided tour, Hologram / Blinn-Phong / scrolling-water shaders, procedural noise texture, post-processing, procedural torus-knot mesh, start/pause menu, audio, WebGL build and GitHub Pages. |

## Credits & licenses

| Asset | Source | License |
|---|---|---|
| Sky HDRI "The Sky is On Fire" | Poly Haven – https://polyhaven.com/a/the_sky_is_on_fire | CC0 |
| Marble016 textures (colour, normal, roughness) | ambientCG – https://ambientcg.com/view?id=Marble016 | CC0 |
| Character "Casual_Female" with Idle/Walk/Run animations | Quaternius, Ultimate Animated Character Pack – https://quaternius.com | CC0 |
| Music and sound effects | Synthesized by us (`Tools/make_audio.py`) | own work |
| Pedestal and vase model | Made by us in Blender (`Blender/`) | own work |
| Unity packages: URP, Input System, TextMeshPro (LiberationSans font) | Unity Technologies | Unity Companion License / SIL OFL (font) |

## AI-tool disclosure

We used **Claude (Anthropic)** as an assistant throughout the project: it explained the Git/GitHub
workflow, wrote and explained large parts of the C# scripts, the three HLSL shaders and the editor
helper scripts (`Assets/_Project/Scripts/Editor`), wrote the Blender Python script that built the
pedestal and vase (`Blender/build_pedestal_vase.py`) and the Python script that synthesized the audio
(`Tools/make_audio.py`), carried out parts of the Unity editor setup on our machines, diagnosed the WebGL
rendering problem, and drafted this README. We reviewed, tested and integrated everything ourselves, ran
all Git commands, commits and pull requests ourselves, and we can explain every script and shader in the
Q&A.
