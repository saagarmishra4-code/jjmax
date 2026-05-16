# VR Movie Theater - Detailed Setup Guide

This guide will walk you through setting up the VR Movie Theater project from scratch.

## Table of Contents
1. [System Requirements](#system-requirements)
2. [Unity Setup](#unity-setup)
3. [Project Configuration](#project-configuration)
4. [Scene Setup](#scene-setup)
5. [Building for VR](#building-for-vr)
6. [Testing](#testing)
7. [Deployment](#deployment)

## System Requirements

### Development Machine
- **OS**: Windows 10/11 (64-bit) or macOS 10.15+
- **CPU**: Intel i5/AMD Ryzen 5 or better
- **RAM**: 16 GB minimum (32 GB recommended)
- **GPU**: NVIDIA GTX 1060 / AMD RX 580 or better
- **Storage**: 20 GB free space
- **Unity**: 2021.3 LTS or newer

### Target Devices
- **Meta Quest 1/2/3**: Android-based standalone VR
- **Pico 4/Neo 3**: Android-based standalone VR
- **PC VR**: SteamVR or Oculus PC compatible headsets

## Unity Setup

### 1. Install Unity Hub
1. Download Unity Hub from [unity.com](https://unity.com/download)
2. Install and launch Unity Hub
3. Sign in with your Unity ID

### 2. Install Unity Editor
1. In Unity Hub, go to "Installs"
2. Click "Install Editor"
3. Select **Unity 2021.3 LTS** (recommended)
4. Add modules:
   - ✅ Android Build Support
     - ✅ Android SDK & NDK Tools
     - ✅ OpenJDK
   - ✅ Windows Build Support (if on Mac)
   - ✅ Mac Build Support (if on Windows)
5. Click "Install"

### 3. Setup Android Development (for Quest/Pico)

#### Install Android SDK
Unity will install Android SDK automatically, but verify:
1. Go to `Edit > Preferences > External Tools`
2. Check "Android SDK Tools Installed with Unity"
3. Note the SDK path

#### Setup Meta Quest Developer Account
1. Create account at [developer.oculus.com](https://developer.oculus.com)
2. Create new organization (required for developer mode)
3. Enable Developer Mode on your Quest:
   - Install Meta Quest mobile app
   - Connect Quest to app
   - Go to Settings > Developer Mode > Enable

## Project Configuration

### 1. Import the Project
```bash
git clone https://github.com/yourusername/vr-movie-theater.git
cd vr-movie-theater
```

Open in Unity Hub:
1. Click "Add" → Navigate to project folder
2. Select Unity version (2021.3 LTS)
3. Click "Open"

### 2. Install Required Packages

Unity will automatically import packages via `Packages/manifest.json`:
- XR Interaction Toolkit (2.5.2)
- XR Plugin Management (4.4.0)
- Oculus XR Plugin (4.1.2)
- Universal Render Pipeline (14.0.9)
- Input System (1.7.0)
- TextMeshPro (3.0.6)

Wait for package installation to complete.

### 3. Configure XR Plugin Management

1. Go to `Edit > Project Settings > XR Plug-in Management`
2. **For Android (Quest/Pico)**:
   - Click Android tab (robot icon)
   - ✅ Enable "Oculus"
   - Click "Oculus" in sidebar:
     - Target Devices: Quest 3, Quest 2, Quest
     - Stereo Rendering Mode: Multiview
     - Phase Sync: Enabled
3. **For PC VR**:
   - Click Windows/Mac tab
   - ✅ Enable "Oculus" or "OpenXR"

### 4. Configure Build Settings

#### For Meta Quest
1. `File > Build Settings`
2. Select "Android"
3. Click "Switch Platform" (wait for completion)
4. Player Settings:
   - Company Name: Your name
   - Product Name: VR Movie Theater
   - Package Name: com.yourname.vrmovietheater
   - Minimum API Level: Android 10.0 (API 29)
   - Target API Level: Android 12.0 (API 33)
   - Graphics APIs: OpenGLES3 (remove Vulkan if present)
   - Color Space: Linear
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64 ✅

#### For PC VR
1. `File > Build Settings`
2. Select "Windows, Mac, Linux"
3. Architecture: x86_64
4. Player Settings:
   - Graphics APIs: Direct3D11

### 5. Configure Quality Settings

`Edit > Project Settings > Quality`:
1. Create 4 quality levels:
   - **Low**: For Quest 1
     - Anti Aliasing: 2x MSAA
     - Shadows: Disable
     - Texture Quality: Half Res
   - **Medium**: For Quest 2, Pico
     - Anti Aliasing: 2x MSAA
     - Shadows: Hard Only
     - Texture Quality: Full Res
   - **High**: For Quest 3
     - Anti Aliasing: 4x MSAA
     - Shadows: All
     - Texture Quality: Full Res
   - **Ultra**: For PC VR
     - Anti Aliasing: 8x MSAA
     - Shadows: All
     - Texture Quality: Full Res

2. Set default quality level to "Medium"

## Scene Setup

### 1. Create Main Scene

1. `Assets > Scenes > VRTheater.unity` (already exists)
2. Or create new: `File > New Scene > Empty (Built-in)`

### 2. Setup XR Rig

1. **Right-click in Hierarchy** > XR > XR Origin (Action-based)
2. This creates:
   - XR Origin (parent object)
   - Camera Offset
   - Main Camera
   - Left/Right Controller

3. Configure XR Origin:
   - Position: (0, 0, 0)
   - Camera Y Offset: 1.6 (average eye height)

### 3. Add Theater Environment

Create basic theater geometry:

#### Floor
1. Create: Cube
2. Name: "TheaterFloor"
3. Scale: (20, 0.1, 30)
4. Position: (0, 0, 0)
5. Material: Dark color

#### Walls
1. Create: 4 Cubes for walls
2. Name: "TheaterWalls" (parent object)
3. Scale and position to form room

#### Screen
1. Create: Quad
2. Name: "MovieScreen"
3. Scale: (16, 9, 1)
4. Position: (0, 4, 10)
5. Rotation: (0, 180, 0)

#### Seats
1. Create: Capsules or cubes
2. Arrange in rows
3. Tag as "Seat"

### 4. Add System Managers

Create empty GameObjects:
1. VRManager
2. SceneSetup (add SceneSetup.cs)
3. VRVideoPlayer (add VRVideoPlayer.cs)
4. TheaterEnvironmentManager (add script)
5. SpatialAudioManager (add script)
6. PerformanceOptimizer (add script)
7. VRUIController (add script to Canvas)

### 5. Create VR UI

1. **Create Canvas**:
   - Right-click Hierarchy > UI > Canvas
   - Name: "VRCanvas"
   - Render Mode: World Space
   - Position: (0, 1.5, 2)
   - Scale: (0.001, 0.001, 0.001)

2. **Add Control Panel**:
   - Create Panel under Canvas
   - Add buttons: Play/Pause, Stop, Volume sliders
   - Add TextMeshPro for time display

3. **Make UI Interactable**:
   - Add Tracked Device Graphic Raycaster to Canvas
   - Add XR Ray Interactor to controllers

### 6. Setup Lighting

1. Add Directional Light (if not present)
2. Intensity: 0.1 (dim for theater)
3. Add Point Lights:
   - Position near ceiling
   - Intensity: 0.3
   - Range: 10
   - Color: Warm white

### 7. Add Audio

1. **Audio Listener**: Already on Main Camera
2. **Create AudioSource** on MovieScreen:
   - Spatial Blend: 1.0 (full 3D)
   - Min Distance: 5
   - Max Distance: 50
   - Rolloff: Linear

3. **Add AudioReverbZone**:
   - Position: (0, 5, 0)
   - Preset: Auditorium
   - Min Distance: 5
   - Max Distance: 50

## Building for VR

### Build for Meta Quest

#### 1. Prepare Quest Headset
```bash
# Enable Developer Mode via Meta Quest app
# Connect Quest via USB
adb devices  # Verify connection
```

#### 2. Build Settings
1. `File > Build Settings`
2. Add "VRTheater" scene
3. Platform: Android
4. Run Device: Your Quest
5. Development Build: ✅ (for testing)

#### 3. Build and Run
1. Click "Build and Run"
2. Save APK as "VRMovieTheater.apk"
3. Wait for build and deploy
4. App will launch automatically on Quest

### Build for PC VR

#### 1. Ensure SteamVR Installed
- Download from Steam if using SteamVR
- Or Oculus PC app for Oculus Link

#### 2. Build Settings
1. `File > Build Settings`
2. Platform: Windows
3. Architecture: x86_64

#### 3. Build
1. Click "Build"
2. Select output folder
3. Run the .exe with headset connected

## Testing

### Test in Unity Editor (No VR)

1. Install XR Device Simulator:
   ```
   Window > Package Manager > XR Interaction Toolkit
   Install "XR Device Simulator"
   ```

2. Add to scene:
   - Add "XR Device Simulator" prefab to scene
   - Press Play
   - Controls:
     - WASD: Move
     - Mouse: Look around
     - Shift: Move up/down
     - Right-click: Grip
     - Left-click: Trigger

### Test on Device

#### Quest Testing Checklist
- ✅ VR initializes correctly
- ✅ Controllers tracked properly
- ✅ UI visible and interactable
- ✅ Video loads and plays
- ✅ Audio plays from screen position
- ✅ Frame rate stable (72+ FPS)
- ✅ No tracking drift
- ✅ Buttons respond to input

#### Performance Testing
```csharp
// Enable FPS display in PerformanceOptimizer.cs
[SerializeField] private bool showFPSDisplay = true;
```

Monitor:
- Target: 72 FPS (Quest 1/2) or 90 FPS (Quest 3)
- Frame drops during video playback
- Thermal throttling (long sessions)

## Deployment

### Create Release Build

#### For Quest Store
1. Remove Development Build flag
2. Increase Version Code (integer)
3. Increase Version Name (e.g., 1.0.1)
4. Sign with release keystore:
   ```
   Publishing Settings > Keystore Manager
   Create new keystore or use existing
   ```

#### Build Settings (Release)
- Development Build: ❌
- Script Debugging: ❌
- IL2CPP Code Generation: Faster Runtime
- Stripping Level: High

### Optimize APK Size

1. Compress textures (ASTC)
2. Remove unused assets
3. Enable asset bundle compression
4. Use addressables for large assets

### Distribution

#### Oculus Store
1. Create app at developer.oculus.com
2. Upload APK
3. Fill app details
4. Submit for review

#### SideQuest / App Lab
1. Enable App Lab in developer portal
2. Upload build
3. Share App Lab link

#### Direct APK
```bash
adb install VRMovieTheater.apk
```

## Common Issues & Solutions

### Issue: "No XR Device Found"
**Solution**: 
- Verify XR Plugin Management enabled
- Restart Unity
- Check headset is connected

### Issue: Low Frame Rate
**Solution**:
- Lower quality settings
- Reduce video resolution
- Enable performance optimizer
- Check thermals

### Issue: UI Not Visible
**Solution**:
- Check Canvas render mode (World Space)
- Verify UI scale (0.001)
- Check UI distance from camera
- Add Tracked Device Graphic Raycaster

### Issue: Controllers Not Working
**Solution**:
- Verify Input System package installed
- Check XR Interaction Toolkit setup
- Re-pair controllers
- Check battery level

## Next Steps

1. Add your own videos to `Assets/Resources/Videos/`
2. Customize theater environments
3. Create custom UI themes
4. Add additional features
5. Test with real users
6. Optimize for your target device

## Support

If you encounter issues:
1. Check Unity Console for errors
2. Review logcat for Android builds
3. Refer to Unity XR documentation
4. Open GitHub issue

---

**Happy VR Development! 🎬**
