# Build Instructions for VR Movie Theater

Quick reference guide for building the VR Movie Theater application for different platforms.

## Prerequisites

- Unity 2021.3 LTS or newer
- Git (for version control)
- VR headset (for testing)

## Build for Meta Quest (Android)

### 1. Setup Android Environment

```bash
# Verify Android SDK is installed
# Unity installs this automatically, check:
# Edit > Preferences > External Tools > Android SDK
```

### 2. Configure Build Settings

1. Open Unity project
2. `File > Build Settings`
3. Select **Android**
4. Click **Switch Platform**
5. Click **Player Settings**:
   - **Company Name**: YourCompany
   - **Product Name**: VR Movie Theater
   - **Package Name**: `com.yourcompany.vrmovietheater`
   - **Version**: 1.0.0
   - **Bundle Version Code**: 1
   - **Minimum API Level**: Android 10.0 (API 29)
   - **Target API Level**: Android 12.0 (API 33)
   - **Scripting Backend**: IL2CPP
   - **Target Architectures**: ARM64 ✅
   - **Install Location**: Auto

### 3. Configure Graphics

- **Graphics APIs**: OpenGLES3 (remove Vulkan)
- **Color Space**: Linear
- **Multithreaded Rendering**: ✅
- **Static Batching**: ✅
- **Dynamic Batching**: ✅

### 4. Configure XR

1. `Edit > Project Settings > XR Plug-in Management`
2. Android tab
3. ✅ **Oculus**
4. Oculus settings:
   - **Stereo Rendering Mode**: Multiview
   - **Target Devices**: Quest 3, Quest 2, Quest
   - **Phase Sync**: ✅

### 5. Build

#### Development Build (for testing)
```bash
# In Unity:
File > Build Settings
✅ Development Build
✅ Script Debugging (optional)
Click "Build and Run"
```

#### Release Build (for distribution)
```bash
# In Unity:
File > Build Settings
❌ Development Build
❌ Script Debugging
Click "Build"
Save as: VRMovieTheater.apk
```

### 6. Install on Quest

#### Via USB (ADB)
```bash
# Connect Quest via USB
# Enable Developer Mode on Quest
adb devices
adb install -r VRMovieTheater.apk
```

#### Via SideQuest
1. Open SideQuest
2. Connect Quest
3. Drag and drop APK file
4. App appears in "Unknown Sources" on Quest

## Build for PC VR (Windows)

### 1. Configure Build Settings

1. `File > Build Settings`
2. Select **Windows, Mac, Linux**
3. Architecture: **x86_64**
4. Click **Switch Platform**

### 2. Configure XR

1. `Edit > Project Settings > XR Plug-in Management`
2. Windows tab
3. ✅ **Oculus** (for Oculus Link)
4. ✅ **OpenXR** (for SteamVR)

### 3. Build

```bash
# In Unity:
File > Build Settings
Target Platform: Windows
Architecture: x86_64
Click "Build"
Save to: Builds/Windows/
```

### 4. Run

```bash
# Ensure VR headset is connected and SteamVR/Oculus is running
./Builds/Windows/VRMovieTheater.exe
```

## Build Automation (Optional)

### Using Command Line

Create a build script `Scripts/BuildAll.sh`:

```bash
#!/bin/bash

# Build for Quest
/Applications/Unity/Hub/Editor/2021.3.x/Unity.app/Contents/MacOS/Unity \
  -quit \
  -batchmode \
  -projectPath "$(pwd)" \
  -buildTarget Android \
  -executeMethod BuildScript.BuildQuest

# Build for Windows
/Applications/Unity/Hub/Editor/2021.3.x/Unity.app/Contents/MacOS/Unity \
  -quit \
  -batchmode \
  -projectPath "$(pwd)" \
  -buildTarget Win64 \
  -executeMethod BuildScript.BuildWindows
```

### Unity Build Script

Create `Assets/Editor/BuildScript.cs`:

```csharp
using UnityEditor;
using UnityEngine;

public class BuildScript
{
    [MenuItem("Build/Quest")]
    public static void BuildQuest()
    {
        string[] scenes = { "Assets/Scenes/VRTheater.unity" };
        string path = "Builds/Android/VRMovieTheater.apk";
        
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = path,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        
        BuildPipeline.BuildPlayer(options);
    }
    
    [MenuItem("Build/Windows")]
    public static void BuildWindows()
    {
        string[] scenes = { "Assets/Scenes/VRTheater.unity" };
        string path = "Builds/Windows/VRMovieTheater.exe";
        
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = path,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        
        BuildPipeline.BuildPlayer(options);
    }
}
```

## Optimization Tips

### For Quest (Mobile VR)
- Use texture compression (ASTC)
- Limit draw calls (< 100)
- Optimize shaders for mobile
- Use occlusion culling
- Enable static batching
- Target 72 FPS minimum

### For PC VR
- Enable higher quality settings
- Use MSAA 4x or 8x
- Enable real-time shadows
- Target 90 FPS minimum
- Use higher resolution textures

## Testing Checklist

Before releasing a build, test:

- [ ] VR initializes correctly
- [ ] Controllers work properly
- [ ] Video plays smoothly
- [ ] Audio is spatial and clear
- [ ] UI is readable and responsive
- [ ] No performance drops (maintain target FPS)
- [ ] No tracking issues
- [ ] All buttons function correctly
- [ ] App doesn't crash on startup/exit
- [ ] Tested on target device

## Versioning

Update version before each build:

1. **Player Settings**:
   - Version: `1.0.0` (major.minor.patch)
   - Bundle Version Code: `1` (increment for each build)

2. **Git Tag**:
   ```bash
   git tag -a v1.0.0 -m "Release version 1.0.0"
   git push origin v1.0.0
   ```

## Distribution

### App Lab (Meta Quest)
1. Create organization at developer.oculus.com
2. Create new app
3. Upload APK
4. Fill in app details
5. Submit for review

### SideQuest
1. Upload APK to SideQuest
2. Or share direct download link

### GitHub Releases
1. Create release on GitHub
2. Attach APK/ZIP files
3. Write release notes

## Troubleshooting Build Issues

### Build Fails: "Unable to list target platforms"
- Solution: Install Android Build Support in Unity Hub

### Build Fails: "Gradle build failed"
- Solution: Check Android SDK path in Preferences
- Solution: Update Gradle in Unity

### APK Crashes on Launch
- Solution: Check logcat for errors
- Solution: Verify IL2CPP architecture is ARM64
- Solution: Check API level compatibility

### PC Build Doesn't Start VR
- Solution: Install SteamVR or Oculus PC app
- Solution: Check XR Plugin Management settings
- Solution: Restart VR runtime

## Support

For build issues:
- Check Unity Console for errors
- Review device logcat (`adb logcat`)
- Check Unity Forums
- Open GitHub issue

---

**Happy Building! 🛠️**
