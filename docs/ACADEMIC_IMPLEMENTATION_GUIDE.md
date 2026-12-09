# Academic Project Documentation: AR-Based Medical Anatomy Visualization System

## 1. Abstract
Traditional medical and biological education relies heavily on 2D textbook diagrams or costly physical cadaver labs. The **AR-Based Medical Anatomy Visualization System** leverages mobile **Augmented Reality (AR)**, real-time **3D rendering**, **Text-to-Speech voice guidance**, and **interactive self-assessment quizzes** to deliver an accessible, portable anatomy learning platform on Android smartphones.

---

## 2. System Architecture

```text
+-----------------------------------------------------------------------+
|                        Presentation / UI Layer                        |
|  HomeScreen | Dashboard | OrganSelection | 3DViewer | InfoPage | Quiz |
+----------------------------------+------------------------------------+
                                   |
          +------------------------+------------------------+
          v                        v                        v
+-------------------+   +---------------------+   +---------------------+
|  3D Viewer Engine |   |  AR Foundation Core |   | Voice & Quiz Engine |
| Orbit/Zoom/Pan    |   | ARSession / XROrigin|   | Android Native TTS  |
| Raycast Selection |   | ARRaycastManager    |   | JSON QuizBank       |
| Heart/Lung Motion |   | ARPlaneManager      |   | Score Persistence   |
+---------+---------+   +----------+----------+   +---------------------+
          |                        |
          +------------+-----------+
                       v
        +-----------------------------+
        |  Anatomy Asset & Data Layer |
        |  OrganData ScriptableObjects|
        |  ProceduralAnatomyFactory   |
        |  Blender FBX Resource Loader|
        +-----------------------------+
```

---

## 3. Module-Wise Implementation Details

1. **Data & Catalog Module (`Assets/Scripts/Data/`)**
   - Uses `OrganData` (`ScriptableObject`) and `AnatomyCatalog` to store structured medical metadata: Latin nomenclature, physiological system, function, anatomical structure, clinical facts, and narration scripts.
   - `QuizBank` loads structured multiple-choice questions from `Assets/Resources/QuizData.json` with an embedded fallback bank.

2. **3D Modeling & Procedural Factory (`Assets/Scripts/ProceduralAnatomy/` & `BlenderScripts/`)**
   - `BlenderScripts/generate_anatomy_models.py` uses Blender's `bpy` Python API to construct subdivided anatomical meshes and export Unity-ready `.fbx` files.
   - `ProceduralAnatomyFactory` provides instant built-in 3D models (including a complete human body with translucent shell and embedded clickable organs) and seamlessly loads Blender `.fbx` models if present in `Resources/Models/`.

3. **3D Visualization & Gesture Engine (`Assets/Scripts/Viewer3D/`)**
   - `Anatomy3DViewerController` implements spherical orbit rotation, pinch/scroll zoom clamping, two-finger/right-click pan movement, X-Ray shell toggling, and physics raycast picking for internal organs.
   - `OrganMotionAnimator` simulates physiological motion (double-peak cardiac contraction for the Heart, cyclic chest expansion for the Lungs).

4. **Augmented Reality Placement Engine (`Assets/Scripts/AR/`)**
   - Uses **Unity AR Foundation 5.x** (`ARSession`, `XROrigin`, `ARPlaneManager`, `ARRaycastManager`) backed by **Google ARCore**.
   - Projects a live placement reticle onto detected horizontal/vertical planes and supports tap-to-place, 1-finger drag repositioning/rotation, 2-finger pinch scaling, 2-finger twist rotation, and elevation sliders.

5. **Voice Explanation Engine (`Assets/Scripts/Audio/`)**
   - `VoiceNarrationManager` bridges Unity C# directly to Android's native `android.speech.tts.TextToSpeech` via `AndroidJavaObject` and `AndroidJavaProxy` for offline speech synthesis with configurable rate (`0.85x`, `1.0x`, `1.25x`).

---

## 4. Suggested Viva / Demo Flow for Final-Year Evaluation
1. Launch **Home Screen** and explain the problem statement and technology stack.
2. Open **Human Anatomy Dashboard**, toggle the **X-Ray Shell**, and tap an organ inside the 3D human body.
3. Navigate to **Organ Selection**, filter by system or search by name, and open the **3D Anatomy Viewer** for the Heart (highlight heartbeat animation + rotate/zoom/move controls).
4. Open **Organ Information**, play the **Voice-Based Explanation**, and review clinical facts.
5. Tap **Place in AR**, scan a desk/floor surface with the Android camera, place the 3D organ in the real world, and resize/rotate it.
6. Complete a short **Interactive Quiz** and present the instant feedback and mastery summary.
