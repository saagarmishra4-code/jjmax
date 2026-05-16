# VR Movie Theater - Mobile VR Edition 📱

Smartphone-based VR cinema for **JioDive**, **Google Cardboard**, and compatible headsets.

## 🎯 What's Different from Quest Version?

| Feature | Quest/Pico Version | Mobile VR Version |
|---------|-------------------|-------------------|
| **Device** | Standalone VR headset | Smartphone + VR headset |
| **Tracking** | 6DOF (full positional) | 3DOF (rotation only) |
| **Controllers** | Hand controllers | Gaze + Touch |
| **Input** | Buttons, triggers, joysticks | Head gaze, screen tap |
| **Performance** | Dedicated VR chipset | Phone processor |
| **Setup** | Standalone device | Insert phone into headset |
| **Price** | ₹25,000 - ₹50,000 | ₹500 - ₹2,000 (headset only) |

## ✨ Features

### 📱 Mobile VR Specific
- ✅ **Gyroscope head tracking** - Look around naturally
- ✅ **Split-screen stereo rendering** - Dual view for each eye
- ✅ **Gaze-based controls** - Look at buttons to select
- ✅ **Touch input** - Tap screen to activate
- ✅ **Magnetic trigger support** - Cardboard button compatible
- ✅ **Auto device optimization** - Adapts to phone capabilities
- ✅ **Thermal management** - Prevents overheating

### 🎥 Video Features
- ✅ Standard 2D movies on virtual screen
- ✅ 360° spherical videos
- ✅ 180° VR content
- ✅ Top-bottom / Side-by-side 3D

### 🎨 Theater Environments
- Classic Cinema
- Modern Luxury
- Home Theater
- IMAX Style
- Drive-In
- Space Theater
- Beach Theater

### 🎧 Audio
- Spatial 3D audio from screen position
- Phone speakers or headphones
- Volume controls

## 📱 Supported Devices

### VR Headsets
- **JioDive** (₹500 - ₹1,000) - India
- **Google Cardboard** (₹300 - ₹800) - Worldwide
- **Xiaomi VR Play** (₹800) - India
- **Samsung Gear VR** (₹5,000 - ₹8,000) - Advanced
- **Any phone-compatible VR headset**

### Phones
**Minimum:**
- Android 7.0+ or iOS 11+
- 3GB RAM
- Gyroscope sensor
- FullHD display

**Recommended:**
- Android 10+ or iOS 14+
- 6GB+ RAM
- QHD display
- 90Hz refresh rate

## 🚀 Quick Start

### 1. Install App
```bash
# Download VRMovieTheater_JioDive.apk
# Install on your phone
adb install VRMovieTheater_JioDive.apk
```

### 2. Launch & Setup
1. Open app on phone
2. Grant permissions (storage, sensors)
3. Hold phone horizontally
4. See split-screen view

### 3. Insert into Headset
1. Open JioDive/Cardboard front
2. Place phone in holder
3. Align screen with lenses
4. Close and secure
5. Put on headset

### 4. Use Gaze Controls
- **Look at UI elements** → Circle fills up
- **Wait 2 seconds** → Selection activates
- **Or tap screen** → Instant activation

## 🎮 Controls

### Gaze Input (Primary)
```
👀 Look at button → Progress circle fills
⏱️  Wait 2 seconds → Button activates
✅ Hands-free control!
```

### Touch Input
```
📱 Tap anywhere → Activate gazed item
👆 Double tap → Go back
👈 Swipe left → Previous video
👉 Swipe right → Next video
👆 Swipe up → Volume up
👇 Swipe down → Volume down
```

### Magnetic Trigger
```
🧲 Pull Cardboard ring → Activate
(if your headset has magnetic trigger)
```

## 📹 Video Formats

### Recommended Settings

**Standard Movies:**
```
Resolution: 1920x1080
Codec: H.264
FPS: 30
Bitrate: 5 Mbps
Format: MP4
```

**360° Videos:**
```
Resolution: 3840x2160 or 3840x1920
Projection: Equirectangular
Codec: H.264
FPS: 30
Bitrate: 10-15 Mbps
Stereo: Top-Bottom or Side-by-Side
```

## 🏗️ Build from Source

### Prerequisites
- Unity 2021.3 LTS+
- Android Build Support
- Google Cardboard XR Plugin

### Setup Steps

1. **Clone Project**
   ```bash
   git clone https://github.com/yourusername/vr-movie-theater.git
   cd "3d theatre"
   ```

2. **Switch to Mobile VR**
   ```bash
   cp Packages/manifest-mobile-vr.json Packages/manifest.json
   ```

3. **Open in Unity**
   - Unity Hub → Add → Select folder
   - Open with Unity 2021.3+

4. **Install Cardboard XR**
   ```
   Window > Package Manager
   + → Add package from git URL
   https://github.com/googlevr/cardboard-xr-plugin.git
   ```

5. **Build Settings**
   ```
   File > Build Settings
   Platform: Android
   Switch Platform
   
   Player Settings:
   - Minimum API: 24
   - Target API: 31
   - IL2CPP
   - ARM64
   ```

6. **Build APK**
   ```
   Build and Run
   ```

## 📂 Project Structure (Mobile VR)

```
Assets/
├── Scripts/
│   ├── MobileVR/
│   │   ├── MobileVRManager.cs           # Gyro tracking, stereo
│   │   ├── GazeInputController.cs       # Gaze-based selection
│   │   ├── TouchInputHandler.cs         # Touch/tap controls
│   │   └── MobilePerformanceOptimizer.cs # Phone optimization
│   ├── Video/
│   │   ├── VRVideoPlayer.cs
│   │   └── VideoLibraryManager.cs
│   └── ...
└── ...
```

## ⚙️ Configuration

### Adjust IPD (Eye Distance)
```csharp
// In MobileVRManager
Stereo Separation: 0.064 (default)
// Range: 0.058 - 0.072 meters
```

### Gaze Timing
```csharp
// In GazeInputController
Gaze Activation Time: 2.0 seconds
// Faster = 1.5s, Easier = 2.5s
```

### Performance Level
```csharp
// Auto-detected or manual:
Low: Older phones (< ₹15,000)
Medium: Mid-range (₹15k - ₹30k)
High: Flagship (> ₹30,000)
```

## 🐛 Common Issues

### "Gyroscope not available"
❌ Your phone lacks gyroscope sensor
✅ Check specs, not all phones have it

### Screen split but images misaligned
❌ IPD not matching your eyes
✅ Adjust Stereo Separation setting

### Laggy video playback
❌ Phone too slow / overheating
✅ Lower quality, use 1080p, cool phone

### Touch not working in headset
❌ Screen not accessible
✅ Remove phone, test outside headset

## 📊 Performance Tips

1. **Close background apps** before launching
2. **Keep phone charged** (> 50%)
3. **Use 1080p videos** on budget phones
4. **Take breaks** every 20-30 minutes
5. **Clean phone screen** before inserting
6. **Let phone cool** if overheating

## 🎯 Recommended Phones

### Budget (₹10k - ₹20k)
- Realme 8 Pro
- Redmi Note 11 Pro
- Samsung Galaxy M52

### Mid-Range (₹20k - ₹35k)
- OnePlus Nord 2
- Samsung S21 FE
- Realme GT Master

### Flagship (₹35k+)
- OnePlus 11
- Samsung S23
- iPhone 14

## 📥 Download

**Latest Release:**
- [VRMovieTheater_JioDive.apk](releases/latest)

**Requirements:**
- Android 7.0+
- Gyroscope
- ~200 MB storage

## 📖 Documentation

- [JioDive Setup Guide](JIODIVE_SETUP_GUIDE.md) - Detailed setup
- [README.md](README.md) - Main documentation
- [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md) - Build guide

## 🤝 Contributing

PRs welcome for:
- New VR headset profiles
- Performance improvements
- UI enhancements
- Bug fixes

## 📝 License

MIT License - See [LICENSE](LICENSE)

## 🙏 Acknowledgments

- Google for Cardboard XR Plugin
- Unity Technologies
- JioPhone VR team
- VR community

---

**Made with ❤️ for mobile VR enthusiasts in India and worldwide**

**Watch movies anywhere, anytime, in your pocket-sized VR cinema! 🎬📱🥽**
