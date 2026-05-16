# VR Movie Theater - Quick Start Guide

Get your VR theater up and running in 5 minutes!

## 🚀 Super Quick Setup (For Unity Users)

### Step 1: Open in Unity (2 minutes)
1. Open Unity Hub
2. Click "Add" → Select this project folder
3. Open with **Unity 2021.3 LTS** or newer
4. Wait for packages to import

### Step 2: Setup XR (1 minute)
1. Go to `Edit > Project Settings > XR Plug-in Management`
2. **For Quest/Pico**: 
   - Click Android tab → ✅ Enable "Oculus"
3. **For PC VR**: 
   - Click Windows tab → ✅ Enable "Oculus" or "OpenXR"

### Step 3: Build Settings (1 minute)
1. `File > Build Settings`
2. **For Quest**: 
   - Platform: Android → Switch Platform
3. **For PC**: 
   - Platform: Windows → Switch Platform

### Step 4: Create Scene (1 minute)
1. Go to `VR Movie Theater > Setup Wizard` (top menu)
2. Click "Create Theater Scene"
3. Done! 🎉

## 📱 Deploy to Quest

### Quick Deploy
```bash
# Connect Quest via USB
# Enable Developer Mode on Quest
# In Unity: File > Build Settings > Build and Run
```

### Manual Deploy
```bash
adb install -r Builds/Android/VRMovieTheater.apk
```

## 🎮 Controls

### VR Controller
- **Menu Button (Left)**: Open/close UI
- **Trigger (Right)**: Select buttons
- **Thumbstick**: Navigate menus

### In-Editor Testing (No VR)
1. Install XR Device Simulator from Package Manager
2. Add XR Device Simulator prefab to scene
3. Press Play
4. Use **WASD** to move, **Mouse** to look

## 🎥 Adding Videos

### Method 1: StreamingAssets (Recommended)
```bash
# Create folder if it doesn't exist
mkdir -p Assets/StreamingAssets/Videos

# Copy your video files
cp ~/Movies/my-movie.mp4 Assets/StreamingAssets/Videos/
```

### Method 2: Resources Folder
```bash
# Create folder
mkdir -p Assets/Resources/Videos

# Copy your video files
cp ~/Movies/my-movie.mp4 Assets/Resources/Videos/
```

### Method 3: Via Script
```csharp
// Load from URL or local path
VRVideoPlayer.Instance.LoadVideo("file:///path/to/video.mp4");
VRVideoPlayer.Instance.Play();
```

## 🎨 Customization

### Change Theater Theme
```csharp
// In Unity or via script
TheaterEnvironmentManager.Instance.SetTheaterEnvironment(1);
// 0=Classic, 1=Modern, 2=Home, 3=IMAX
```

### Adjust Performance
```csharp
// Set quality level (0-3)
PerformanceOptimizer.Instance.SetQualityLevel(2);

// Enable dynamic quality
PerformanceOptimizer.Instance.SetPerformanceMonitoring(true);
```

### Modify UI
1. Find "VRCanvas" in Hierarchy
2. Edit panels and buttons
3. Wire up events in VRUIController

## 🔧 Troubleshooting

### "No XR Device Found"
✅ Enable XR Plugin in Project Settings

### Video Won't Play
✅ Check video codec (use H.264)
✅ Verify file path is correct
✅ Check Console for errors

### Low FPS
✅ Reduce video resolution
✅ Lower quality settings
✅ Enable dynamic quality

### Controllers Not Working
✅ Check batteries
✅ Re-pair controllers
✅ Verify XR Input enabled

## 📚 Next Steps

1. **Read Full Documentation**: [README.md](README.md)
2. **Setup Guide**: [SETUP_GUIDE.md](SETUP_GUIDE.md)
3. **Build Instructions**: [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md)
4. **Project Structure**: [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)

## 🎯 Key Features to Explore

- ✅ Multiple video formats (2D, 360°, 3D)
- ✅ 7 theater themes
- ✅ Spatial 3D audio
- ✅ VR-optimized UI
- ✅ Dynamic performance scaling
- ✅ Multi-device support (Quest, Pico, PC VR)

## 💡 Tips

### Best Video Settings
- **Codec**: H.264
- **Resolution**: 1920x1080 (2D) or 4096x2048 (360°)
- **Framerate**: 30-60 fps
- **Bitrate**: 5-10 Mbps

### Performance Tips
- Use 1080p videos on Quest 1/2
- Use 4K videos on Quest 3 and PC VR
- Enable hardware acceleration
- Test different quality levels

### Development Tips
- Use XR Device Simulator for quick testing
- Check Console regularly for errors
- Monitor FPS with PerformanceOptimizer
- Test on actual device frequently

## 🆘 Getting Help

- **Issues**: Check GitHub Issues
- **Documentation**: Read the guides
- **Community**: Unity Forums / VR Dev Discord
- **Support**: Open an issue on GitHub

---

**Ready to watch movies in VR! 🍿**

Enjoy your virtual cinema experience!
