# VR Movie Theater - Project Structure

Complete overview of the project architecture and file organization.

## 📁 Directory Structure

```
3d-theatre/
│
├── .gitignore                          # Git ignore rules
├── LICENSE                             # MIT License
├── README.md                           # Main documentation
├── SETUP_GUIDE.md                      # Detailed setup instructions
├── BUILD_INSTRUCTIONS.md               # Build guide
├── PROJECT_STRUCTURE.md                # This file
│
├── Assets/                             # Unity assets
│   │
│   ├── Scenes/                         # Unity scenes
│   │   └── VRTheater.unity            # Main theater scene
│   │
│   ├── Scripts/                        # C# scripts
│   │   ├── Core/                      # Core systems
│   │   │   ├── VRManager.cs           # VR initialization & device management
│   │   │   ├── SceneSetup.cs          # Scene initialization coordinator
│   │   │   └── PerformanceOptimizer.cs # Performance monitoring & optimization
│   │   │
│   │   ├── VR/                        # VR interaction
│   │   │   └── VRInputController.cs   # Controller input handling
│   │   │
│   │   ├── Video/                     # Video playback
│   │   │   ├── VRVideoPlayer.cs       # Video playback system
│   │   │   └── VideoLibraryManager.cs # Video library management
│   │   │
│   │   ├── Environment/               # Theater environment
│   │   │   └── TheaterEnvironmentManager.cs # Theater themes & lighting
│   │   │
│   │   ├── Audio/                     # Audio systems
│   │   │   └── SpatialAudioManager.cs # 3D audio & acoustics
│   │   │
│   │   └── UI/                        # User interface
│   │       └── VRUIController.cs      # VR user interface controller
│   │
│   ├── Shaders/                        # Custom shaders
│   │   ├── VideoScreen.shader         # Video screen shader with color adjustment
│   │   └── Video360Sphere.shader      # 360° video sphere shader
│   │
│   ├── Editor/                         # Unity Editor tools
│   │   └── VRTheaterSetupWizard.cs    # Scene setup wizard
│   │
│   ├── Materials/                      # Material assets
│   │   ├── TheaterFloor.mat
│   │   ├── TheaterWalls.mat
│   │   ├── MovieScreen.mat
│   │   └── Seats.mat
│   │
│   ├── Prefabs/                        # Reusable prefabs
│   │   ├── VRTheaterComplete.prefab
│   │   ├── MovieScreen.prefab
│   │   ├── TheaterSeats.prefab
│   │   └── VRUICanvas.prefab
│   │
│   ├── Environments/                   # Environment assets
│   │   ├── ClassicCinema/
│   │   ├── ModernLuxury/
│   │   └── HomeTheater/
│   │
│   └── Resources/                      # Runtime loadable resources
│       ├── Videos/                     # Video files (not in git)
│       ├── Thumbnails/                 # Video thumbnails
│       └── Audio/                      # Audio clips
│
├── Packages/                           # Unity packages
│   └── manifest.json                   # Package dependencies
│
├── ProjectSettings/                    # Unity project settings
│   ├── ProjectSettings.asset          # Main project settings
│   └── EditorBuildSettings.asset      # Build settings
│
└── Builds/                             # Build output (not in git)
    ├── Android/                        # Quest/Pico builds
    └── Windows/                        # PC VR builds
```

## 🏗️ System Architecture

### Core Systems Layer

```
┌─────────────────────────────────────────────────────┐
│                  Core Systems                       │
├─────────────────────────────────────────────────────┤
│ VRManager              │ SceneSetup                │
│ - Device detection     │ - Initialization          │
│ - VR initialization    │ - System coordination     │
│ - Settings config      │ - Event routing           │
├────────────────────────┼───────────────────────────┤
│ PerformanceOptimizer                                │
│ - FPS monitoring                                    │
│ - Dynamic quality adjustment                        │
│ - Device-specific optimization                      │
└─────────────────────────────────────────────────────┘
```

### Feature Systems Layer

```
┌──────────────┬──────────────┬──────────────┬──────────────┐
│   Video      │ Environment  │    Audio     │     UI       │
├──────────────┼──────────────┼──────────────┼──────────────┤
│ VRVideo      │ Theater      │ Spatial      │ VRUIController│
│ Player       │ Environment  │ Audio        │              │
│              │ Manager      │ Manager      │              │
├──────────────┼──────────────┼──────────────┼──────────────┤
│ Video        │ - Themes     │ - 3D Audio   │ - World      │
│ Library      │ - Lighting   │ - Reverb     │   Space UI   │
│ Manager      │ - Seating    │ - Mixing     │ - Controls   │
└──────────────┴──────────────┴──────────────┴──────────────┘
```

### VR Interaction Layer

```
┌─────────────────────────────────────────────────────┐
│              VR Interaction System                  │
├─────────────────────────────────────────────────────┤
│ VRInputController                                   │
│ - Controller input (Oculus Touch, Pico)            │
│ - Gaze-based interaction                           │
│ - Haptic feedback                                  │
│ - Ray interactors                                  │
└─────────────────────────────────────────────────────┘
```

## 🔄 Data Flow

### Video Playback Flow
```
User Action (Play Button)
    ↓
VRUIController.OnPlayPauseClicked()
    ↓
VRVideoPlayer.LoadVideo()
    ↓
Configure VideoPlayer component
    ↓
Setup RenderTexture (device-adaptive resolution)
    ↓
Apply texture to screen surface
    ↓
Start playback
    ↓
SpatialAudioManager configures 3D audio
    ↓
Video plays with spatial sound
```

### VR Initialization Flow
```
Application Start
    ↓
SceneSetup.InitializeScene()
    ↓
Find or create managers
    ↓
VRManager.InitializeVRSystem()
    ↓
Detect VR device
    ↓
Configure device-specific settings
    ↓
PerformanceOptimizer sets quality level
    ↓
TheaterEnvironmentManager loads environment
    ↓
VRUIController shows interface
    ↓
Ready for user interaction
```

## 📊 Component Dependencies

### Required Unity Packages
- **XR Interaction Toolkit** (2.5.2) - VR interaction foundation
- **XR Plugin Management** (4.4.0) - XR system management
- **Oculus XR Plugin** (4.1.2) - Oculus headset support
- **Universal Render Pipeline** (14.0.9) - Modern rendering
- **Input System** (1.7.0) - New input handling
- **TextMeshPro** (3.0.6) - UI text rendering
- **Video Player** (1.0.0) - Video playback

### Script Dependencies
```
SceneSetup
    ├── VRManager
    ├── VRVideoPlayer
    ├── TheaterEnvironmentManager
    ├── SpatialAudioManager
    ├── VRUIController
    ├── VRInputController
    └── PerformanceOptimizer

VRVideoPlayer
    ├── VideoPlayer (Unity component)
    ├── AudioSource (Unity component)
    └── VideoLibraryManager

VRUIController
    ├── VRVideoPlayer
    ├── TheaterEnvironmentManager
    └── SpatialAudioManager

VRInputController
    ├── XRRayInteractor
    └── LineRenderer
```

## 🎮 Singleton Pattern Usage

All manager classes use the singleton pattern for global access:

```csharp
public class ManagerName : MonoBehaviour
{
    public static ManagerName Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}
```

**Singletons in Project:**
- VRManager
- VRVideoPlayer
- TheaterEnvironmentManager
- SpatialAudioManager
- VRUIController
- VRInputController
- PerformanceOptimizer
- VideoLibraryManager

## 🔧 Configuration Files

### Package Configuration
`Packages/manifest.json` - Defines Unity package dependencies

### Project Settings
`ProjectSettings/ProjectSettings.asset` - Platform and quality settings

### Build Settings
`ProjectSettings/EditorBuildSettings.asset` - Scene build list

## 🎨 Asset Organization

### Materials
- **TheaterFloor.mat** - Floor material with dark color
- **TheaterWalls.mat** - Wall material with cinema texture
- **MovieScreen.mat** - Screen material with VideoScreen shader
- **Seats.mat** - Seat material with fabric texture

### Prefabs
- **VRTheaterComplete.prefab** - Complete theater setup
- **MovieScreen.prefab** - Screen with video player
- **TheaterSeats.prefab** - Seat arrangement
- **VRUICanvas.prefab** - Pre-configured UI

## 🎯 Build Targets

### Android (Quest/Pico)
- **Platform**: Android
- **API Level**: 29-33
- **Architecture**: ARM64
- **Scripting Backend**: IL2CPP
- **Graphics**: OpenGLES3

### Windows (PC VR)
- **Platform**: Windows x64
- **Graphics**: Direct3D11
- **XR**: OpenXR or Oculus PC

## 📝 Naming Conventions

### Scripts
- **Manager classes**: `*Manager.cs` (e.g., `VRManager.cs`)
- **Controller classes**: `*Controller.cs` (e.g., `VRInputController.cs`)
- **Utility classes**: `*Utility.cs` or `*Helper.cs`

### GameObjects
- **Managers**: Prefixed with role (e.g., "VRManager")
- **Environment**: Descriptive (e.g., "TheaterFloor", "MovieScreen")
- **Collections**: Parent objects (e.g., "TheaterWalls", "SeatPositions")

### Variables
- **Private fields**: camelCase (e.g., `currentVideo`)
- **Public properties**: PascalCase (e.g., `CurrentDevice`)
- **Constants**: UPPER_SNAKE_CASE (e.g., `MAX_VIDEOS`)

## 🔐 Access Modifiers

### Public
- Singleton instances
- Public API methods
- Events
- Inspector-serialized fields

### Private
- Internal state
- Helper methods
- Cached references

### Protected
- Rarely used (virtual methods for inheritance)

## 🚀 Extension Points

To add new features:

### New Video Format
1. Add enum to `VRVideoPlayer.VideoType`
2. Create display surface in scene
3. Add configuration in `ConfigureVideoType()`

### New Theater Theme
1. Create `TheaterEnvironment` configuration
2. Add to `CreateDefaultEnvironments()`
3. Create material assets

### New UI Panel
1. Create panel GameObject under Canvas
2. Add show/hide methods in `VRUIController`
3. Wire up button events

## 📖 Documentation Standards

All public classes and methods should include:
- XML documentation comments (`///`)
- Description of purpose
- Parameter descriptions
- Return value description
- Usage examples where helpful

Example:
```csharp
/// <summary>
/// Plays a video from the library by index
/// </summary>
/// <param name="index">The index of the video in the library</param>
public void PlayVideo(int index)
{
    // Implementation
}
```

---

**This structure provides a solid foundation for VR movie theater development and future enhancements.**
