# MedVision AR — AR-Based Medical Anatomy Visualization System

- **Student Name**: Thenarasu
- **Register Number**: 481
- **Project Name**: MedVision AR
- **GitHub Username**: `thenarasu250481-pixel`
- **GitHub Pages Target**: https://thenarasu250481-pixel.github.io/MedVision-AR-481/

A complete, interactive **Augmented Reality Medical Anatomy Learning Application** built with **Unity 3D (C#)**, **AR Foundation (ARCore)**, **Blender**, and **Three.js WebAR**, designed for final-year engineering students.

---

## 1. Key Features

- **Modern Home Screen**: Dark medical-tech UI with animated transitions, study progress summary, and direct launch cards.
- **Human Anatomy Dashboard**: Interactive **Complete 3D Human Body** with an X-Ray outer shell toggle and embedded internal organs—tap any organ directly on the 3D body to select and inspect it.
- **Organ Selection Library**: Searchable, system-filterable catalog covering:
  - Complete Human Body
  - Heart (*Cor*) — with realistic double-beat cardiac pulse animation
  - Brain (*Encephalon*)
  - Lungs (*Pulmones*) — with breathing expansion animation
  - Liver (*Hepar*)
  - Kidneys (*Renes*)
  - Stomach (*Gaster*)
  - Human Skeleton (*Systema Skeletale*)
- **3D Anatomy Viewer**: Smooth 360° orbit rotation, pinch/scroll zoom, 2-finger/right-drag movement, on-screen precision controls, auto-spin toggle, and reset view.
- **AR Camera Visualization (AR Foundation)**: Real-world surface detection with visual reticle, tap-to-place 3D organs, drag-to-reposition, pinch-to-scale, twist-to-rotate, vertical height slider, and live organ switching in AR.
- **Organ Information Page**: Detailed physiological function, anatomical structure, full description, and clinical/academic key facts.
- **Voice-Based Explanations**: Offline native **Android TextToSpeech** (`android.speech.tts.TextToSpeech`) with adjustable playback speeds (`0.85x`, `1.0x`, `1.25x`), plus Windows SAPI preview inside Unity Editor.
- **Interactive Quiz Module**: 14 medical anatomy questions filterable by organ, instant color-coded validation, anatomical explanations, streak tracking, and score summary.

---

## 2. Complete Project Structure

```text
ar-medical-anatomy/
├── Assets/
│   ├── Plugins/Android/
│   │   └── AndroidManifest.xml                  # Camera & ARCore Android permissions
│   ├── Resources/
│   │   ├── QuizData.json                        # Interactive quiz question bank
│   │   ├── Organs/                              # Generated ScriptableObject organ assets
│   │   └── Models/                              # Optional Blender FBX exports
│   └── Scripts/
│       ├── AR/
│       │   └── ARAnatomyManager.cs              # AR Foundation plane scan, placement & gestures
│       ├── Audio/
│       │   └── VoiceNarrationManager.cs         # Android native TTS + Editor speech + AudioClip
│       ├── Data/
│       │   ├── AnatomyCatalog.cs                # Complete medical data for all 8 modules
│       │   ├── OrganData.cs                     # ScriptableObject & runtime organ definitions
│       │   └── QuizModels.cs                    # Quiz models & JSON loader
│       ├── Editor/
│       │   └── AnatomyProjectSetup.cs           # 1-click Unity scene, asset & Android setup
│       ├── ProceduralAnatomy/
│       │   └── ProceduralAnatomyFactory.cs      # Procedural 3D anatomy + Blender FBX resolver
│       ├── UI/
│       │   ├── AppManager.cs                    # Screen router & Home/Dashboard/Viewer/Info UI
│       │   ├── ARSceneUIController.cs           # AR camera HUD & manipulation dock
│       │   ├── QuizController.cs                # Interactive quiz engine & summary UI
│       │   ├── ThemePalette.cs                  # Medical-tech color system
│       │   ├── UIAnimator.cs                    # Smooth fade/slide/pulse animations
│       │   └── UIBuilderHelpers.cs              # Responsive rounded UI component builders
│       └── Viewer3D/
│           ├── Anatomy3DViewerController.cs     # Orbit, zoom, pan, tap-to-select 3D controller
│           └── OrganSelectable.cs               # Organ highlight & heartbeat/breathing motion
├── BlenderScripts/
│   └── generate_anatomy_models.py               # Blender Python script to export FBX models
├── Packages/
│   └── manifest.json                            # AR Foundation 5.1.5, ARCore, XR Management, TMP
├── ProjectSettings/
│   ├── EditorBuildSettings.asset
│   └── ProjectVersion.txt                       # Unity 2022.3 LTS
└── docs/
    └── ACADEMIC_IMPLEMENTATION_GUIDE.md         # Architecture, workflow & viva reference
```

---

## 3. Setup & Build Instructions

### Laptop Web App (Run Immediately in Browser)
No Unity or Node.js installation is required to run the Laptop Web & Webcam AR version:
1. Run `web-app/start-server.ps1` in PowerShell:
   ```powershell
   powershell -ExecutionPolicy Bypass -File "web-app\start-server.ps1"
   ```
2. Open **http://localhost:8085** in Chrome or Microsoft Edge on your laptop.
3. Use **Body Dashboard**, **3D Viewer**, **AR Camera** (laptop webcam or Desk Backdrop mode), **Organ Info** (Web Speech API voice), and **Quiz** directly in the browser.

---

### Prerequisites (Unity & Android Build)
1. **Unity Hub + Unity 2022.3 LTS** (with **Android Build Support**, OpenJDK, Android SDK & NDK installed).
2. **Blender 3.6+ or 4.x** (optional, for generating/customizing `.fbx` meshes—the app works out of the box even before running Blender thanks to `ProceduralAnatomyFactory`).
3. **ARCore-supported Android phone** (Android 7.0+ / API 24+) with **Google Play Services for AR** installed.

### Step 1: Open Project in Unity
1. Open **Unity Hub** -> **Add** -> select the `ar-medical-anatomy` folder.
2. Open the project in Unity 2022.3 LTS and wait for packages (`AR Foundation`, `Google ARCore XR Plugin`, `TextMeshPro`, `Universal RP`) to resolve.
3. If prompted to import **TMP Essential Resources**, click **Import TMP Essentials**.

### Step 2: Run the 1-Click Auto-Setup Wizard
1. In the Unity top menu bar, click:
   **`AR Anatomy > Setup Project & Scenes`**
2. This automatically generates:
   - `Assets/Scenes/MainApp.unity`
   - `Assets/Scenes/ARAnatomyScene.unity`
   - `Assets/Resources/Organs/*.asset` (ScriptableObjects for all organs)
   - `Assets/Prefabs/ARDefaultPlane.prefab`
   - Android Player Settings (`minSdkVersion = 24`, `IL2CPP`, `ARM64`).

### Step 3: Enable ARCore in XR Plug-in Management
1. Open **`Edit > Project Settings > XR Plug-in Management`**.
2. Select the **Android** tab and check **Google ARCore**.

### Step 4: (Optional) Generate & Import Blender 3D Models
Run the included Blender script to export smooth `.fbx` anatomical models straight into `Assets/Resources/Models/`:
```bash
blender --background --python BlenderScripts/generate_anatomy_models.py
```
`ProceduralAnatomyFactory.cs` automatically detects `Assets/Resources/Models/<OrganType>.fbx` and loads them in both the 3D Viewer and AR Scene!

### Step 5: Test in Unity Editor & Build Android APK
1. Open `Assets/Scenes/MainApp.unity` and press **Play** to test Home, Dashboard, Organ Selection, 3D Viewer, Voice Guide, and Quiz.
2. Open **`File > Build Settings`**, select **Android**, verify both `MainApp` and `ARAnatomyScene` are checked, and click **Build And Run** to deploy to your connected Android device.
