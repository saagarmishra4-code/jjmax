# VR Movie Theater for JioDive & Mobile VR Headsets 📱🥽

Complete guide to build and deploy VR Movie Theater for smartphone-based VR headsets like **JioDive**, **Google Cardboard**, and similar devices.

## 🎯 What is Mobile VR?

Mobile VR uses your **smartphone as the display and processor** by inserting it into a VR headset like JioDive. The phone's gyroscope tracks your head movement for an immersive 360° experience.

### Supported Devices:
- ✅ **JioDive VR Headset** (India)
- ✅ **Google Cardboard** (Worldwide)
- ✅ **Samsung Gear VR** (with phone)
- ✅ **Xiaomi VR Play** (India)
- ✅ **Any phone-based VR headset**

## 📱 Phone Requirements

### Minimum Requirements:
- **OS**: Android 7.0+ or iOS 11+
- **RAM**: 3 GB
- **Display**: 5.5" - 6.5" FullHD (1920x1080)
- **Processor**: Snapdragon 660 or equivalent
- **Gyroscope**: Required ✅
- **Storage**: 500 MB free space

### Recommended (for best experience):
- **RAM**: 6 GB+
- **Display**: 6.0" - 6.7" QHD (2560x1440)
- **Processor**: Snapdragon 845+
- **Refresh Rate**: 90Hz display

### Compatible Phones:
**Budget** (₹10,000 - ₹20,000):
- Realme 8 Pro
- Redmi Note 11 Pro
- Samsung Galaxy M52
- Poco X3 Pro

**Mid-Range** (₹20,000 - ₹35,000):
- OnePlus Nord 2
- Samsung Galaxy S21 FE
- Realme GT Master Edition
- Vivo V23 Pro

**Flagship** (₹35,000+):
- OnePlus 11
- Samsung Galaxy S23
- iPhone 13/14
- Google Pixel 7

## 🚀 Quick Setup (5 Steps)

### Step 1: Setup Unity Project

1. **Open Project in Unity**
   ```bash
   # Open Unity Hub > Add Project
   # Select "3d theatre" folder
   ```

2. **Switch to Mobile VR Packages**
   ```bash
   # Replace Packages/manifest.json with manifest-mobile-vr.json
   cp Packages/manifest-mobile-vr.json Packages/manifest.json
   ```

3. **Install Google Cardboard XR Plugin**
   - `Window > Package Manager`
   - Click "+" → "Add package from git URL"
   - Enter: `https://github.com/googlevr/cardboard-xr-plugin.git`
   - Click "Add"

### Step 2: Configure Build Settings

1. **Switch to Android Platform**
   ```
   File > Build Settings > Android > Switch Platform
   ```

2. **Player Settings**
   ```
   Company Name: YourName
   Product Name: VR Movie Theater
   Package Name: com.yourname.vrmovietheater
   
   Minimum API Level: Android 7.0 (API 24)
   Target API Level: Android 12.0 (API 31)
   
   Scripting Backend: IL2CPP
   Target Architectures: ARMv7 ✅ ARM64 ✅
   
   Graphics APIs: OpenGLES3 (remove Vulkan)
   Color Space: Linear
   ```

3. **XR Settings**
   ```
   Edit > Project Settings > XR Plug-in Management
   Android Tab > Enable "Google Cardboard"
   ```

### Step 3: Setup Mobile VR Scene

1. **Create New Scene or Modify Existing**
   ```
   File > New Scene > Basic (Built-in)
   ```

2. **Add Mobile VR Components**
   - Create Empty GameObject: "MobileVRManager"
   - Add Component: `MobileVRManager.cs`
   - Add Component: `GazeInputController.cs`
   - Add Component: `TouchInputHandler.cs`
   - Add Component: `MobilePerformanceOptimizer.cs`

3. **Setup Camera**
   - Main Camera will be auto-configured by MobileVRManager
   - Position: (0, 1.6, -5)
   - Clear Flags: Skybox
   - Field of View: 90

4. **Create 360° Video Sphere**
   ```
   GameObject > 3D Object > Sphere
   Name: "Video360Sphere"
   Position: (0, 0, 0)
   Scale: (100, 100, 100)
   Invert normals in shader (renders inside)
   ```

5. **Add Gaze Reticle**
   - Created automatically by GazeInputController
   - Or create manually: Small sphere in center of view

### Step 4: Build APK

1. **Build Settings**
   ```
   File > Build Settings
   Add Open Scenes
   Platform: Android
   ```

2. **Development Build** (for testing)
   ```
   ✅ Development Build
   ✅ Script Debugging
   Click "Build and Run"
   ```

3. **Release Build** (for distribution)
   ```
   ❌ Development Build
   ❌ Script Debugging
   Click "Build"
   Save as: VRMovieTheater_JioDive.apk
   ```

### Step 5: Install on Phone

#### Option A: Direct USB Install
```bash
# Enable Developer Mode on phone
# Connect phone via USB
# Enable USB Debugging
adb install -r VRMovieTheater_JioDive.apk
```

#### Option B: Via File Transfer
```bash
# Copy APK to phone
# Open file manager on phone
# Tap APK file
# Allow "Install from Unknown Sources"
# Install
```

#### Option C: Google Drive/Dropbox
```bash
# Upload APK to cloud
# Download on phone
# Install from Downloads
```

## 🎮 How to Use with JioDive

### 1. Launch App
1. Open "VR Movie Theater" app on your phone
2. Hold phone in landscape mode
3. App will start in split-screen stereo mode

### 2. Insert Phone into JioDive
1. Open JioDive headset front cover
2. Place phone in holder (landscape orientation)
3. Align phone screen with lenses
4. Close and secure front cover
5. Put on headset

### 3. Controls

#### Gaze Control (Primary Method)
- **Look at buttons** for 2 seconds → Button activates
- **Progress circle** shows selection progress
- **Works hands-free!**

#### Touch Control
- **Tap anywhere on screen** → Activate gazed item
- **Double tap** → Go back/cancel
- **Swipe left/right** → Next/previous video
- **Swipe up/down** → Volume control

#### Magnetic Trigger (if available)
- Pull magnetic ring on JioDive
- Activates gazed item

### 4. Using the App

**Main Menu:**
- Look at "Play Video" button
- Wait for circle to complete
- Or tap screen

**Video Playback:**
- Gaze at Play/Pause button to control
- Look around to enjoy 360° view
- Gaze at Volume to adjust

**Change Theater:**
- Look at Settings
- Select different theater theme
- Choose Classic, Modern, IMAX, etc.

## 🎥 Adding Videos to App

### Method 1: Include in APK (Best for personal use)

1. **Add Videos to Unity**
   ```bash
   # Create folder
   mkdir -p Assets/StreamingAssets/Videos
   
   # Copy videos
   cp ~/Movies/my-360-video.mp4 Assets/StreamingAssets/Videos/
   ```

2. **Rebuild APK**
   - Videos will be included in APK
   - Larger APK size
   - Videos work offline

### Method 2: Download Videos (Best for distribution)

1. **Upload videos to cloud** (Google Drive, Dropbox)
2. **Get direct download link**
3. **Load in app via URL**:
   ```csharp
   VRVideoPlayer.Instance.LoadVideo("https://your-url.com/video.mp4");
   ```

### Method 3: Phone Storage Access

1. **Grant storage permission** in app
2. **Browse phone's video folder**
3. **Select video to play**

## 📹 Best Video Settings for JioDive

### Standard 2D Videos:
```
Resolution: 1920x1080 (FullHD)
Codec: H.264
Framerate: 30 fps
Bitrate: 5 Mbps
Container: MP4
```

### 360° Videos:
```
Resolution: 3840x2160 (4K) or 3840x1920
Projection: Equirectangular
Codec: H.264
Framerate: 30 fps
Bitrate: 10-15 Mbps
Container: MP4
Stereo: Top-Bottom or Side-by-Side
```

### Where to Get 360° Videos:
- **YouTube VR** (download with youtube-dl)
- **Facebook 360**
- **Jaunt VR**
- **VeeR VR**
- **Oculus Video** (some free content)

## ⚙️ Configuration

### Adjust Settings in App:

**IPD (Inter-Pupillary Distance)**
```csharp
// In Unity: MobileVRManager
Stereo Separation: 0.064 (default)
// Adjust between 0.058 - 0.072 based on comfort
```

**Gaze Activation Time**
```csharp
// In Unity: GazeInputController
Gaze Activation Time: 2.0 seconds
// Increase for easier use, decrease for faster interaction
```

**Performance Quality**
```csharp
// In Unity: MobilePerformanceOptimizer
Auto-detect based on phone
Or manually set: Low/Medium/High
```

## 📊 Performance Optimization

### For Smooth Performance:

1. **Close Background Apps**
   ```
   Before launching app, close all other apps
   Clear RAM using phone's task manager
   ```

2. **Charge Phone**
   ```
   Keep phone > 50% charged
   Low battery can throttle performance
   ```

3. **Cool Down**
   ```
   If phone gets hot, take a break
   Phone will throttle when overheating
   ```

4. **Lower Quality**
   ```
   In app settings, set to "Low Quality"
   for older phones
   ```

5. **Reduce Video Resolution**
   ```
   Use 1080p instead of 4K on budget phones
   ```

## 🐛 Troubleshooting

### "Gyroscope not available"
✅ **Solution**: Your phone doesn't have a gyroscope
- Check phone specs
- Try these apps to verify: Sensor Kinetics, AIDA64

### Screen is split but images don't align
✅ **Solution**: Adjust IPD settings
- In app, go to Settings > IPD
- Adjust until comfortable

### Video is laggy/stuttering
✅ **Solution**: Phone performance issue
- Lower video resolution (use 1080p)
- Set app quality to "Low"
- Close background apps
- Let phone cool down

### Touch doesn't work
✅ **Solution**: Screen not responding
- Remove phone from headset
- Test touch outside headset
- Re-insert phone properly

### Gaze cursor not visible
✅ **Solution**: Reticle settings
- Check GazeInputController enabled
- Adjust reticle distance in settings

### Video has no sound
✅ **Solution**: Check phone volume
- Phone must be unmuted
- Volume up before inserting into headset

### App crashes on startup
✅ **Solution**: Compatibility issue
- Check Android version (7.0+ required)
- Verify gyroscope exists
- Reinstall app
- Check logcat for errors

## 🎯 Recommended Settings by Phone

### Budget Phones (< ₹15,000)
```
Quality: Low
Video: 1080p max
Stereo: Enabled
Gaze Time: 2.5s (easier)
```

### Mid-Range (₹15,000 - ₹30,000)
```
Quality: Medium
Video: 1440p / 2K
Stereo: Enabled
Gaze Time: 2.0s
```

### Flagship (> ₹30,000)
```
Quality: High
Video: 4K (3840x2160)
Stereo: Enabled
Gaze Time: 1.5s (faster)
```

## 🌟 Tips for Best Experience

1. **Adjust JioDive straps** for comfort
2. **Clean phone screen** before inserting
3. **Take breaks** every 20-30 minutes
4. **Start with short videos** (5-10 min)
5. **Sit in swivel chair** for 360° videos
6. **Use headphones** for immersive audio
7. **Watch in dark room** for better contrast

## 📦 Distribution

### Share Your App:

1. **Upload APK to Google Drive**
   - Share link with friends
   
2. **Submit to Google Play Store**
   - Create developer account (₹1,500 one-time)
   - Upload APK
   - Free or paid distribution

3. **Host on Website**
   - Upload to your server
   - Provide download link

## 🔐 Permissions Required

Your app will request:
```
✅ CAMERA (for potential AR features)
✅ READ_EXTERNAL_STORAGE (load videos from phone)
✅ WRITE_EXTERNAL_STORAGE (save settings)
✅ INTERNET (stream videos)
✅ ACCESS_NETWORK_STATE (check connection)
```

## 📞 Support

### For Issues:
1. Check phone compatibility
2. Verify gyroscope present
3. Test outside headset first
4. Check Unity Console for errors
5. Review logcat: `adb logcat | grep Unity`

---

## 🎊 You're All Set!

Your VR Movie Theater now works with **JioDive and any phone-based VR headset**! 

Enjoy watching movies in your personal virtual cinema! 🍿🎬

**Happy VR Movie Watching!** 📱🥽
