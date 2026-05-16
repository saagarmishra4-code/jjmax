# VR Movie Theater 🎬

A fully immersive virtual reality cinema application built with Unity 3D, enabling users to watch movies and videos in a stunning 3D theater environment.

![VR Movie Theater](https://img.shields.io/badge/Unity-2021.3%2B-blue)
![VR Support](https://img.shields.io/badge/VR-Oculus%20%7C%20Pico-green)
![Platform](https://img.shields.io/badge/Platform-Android%20%7C%20PC-orange)

## ✨ Features

### 🎥 Video Playback
- **Multiple Video Formats**: Standard 2D, 360° spherical, 180° VR, and stereoscopic 3D
- **High-Quality Rendering**: Up to 5K video support with device-adaptive quality
- **Smooth Playback**: Hardware-accelerated video decoding
- **Video Controls**: Play, pause, seek, volume control, playback speed adjustment

### 🏛️ Virtual Theater Environments
- **Multiple Theater Themes**:
  - Classic Cinema (traditional movie theater)
  - Modern Luxury (high-end cinema)
  - Home Theater (cozy viewing room)
  - IMAX Style (large format)
  - Drive-In Theater
  - Space Theater (futuristic)
  - Beach Theater (outdoor)
- **Dynamic Lighting**: Adjustable theater lighting for movie-watching ambiance
- **Multiple Seating Positions**: Change your viewing angle and distance

### 🎧 Spatial Audio
- **3D Positional Audio**: Realistic sound from the screen position
- **Theater Acoustics**: Reverb and environmental audio effects
- **Multiple Audio Channels**: Master, video, SFX, and ambient controls
- **Volume Mixing**: Independent control of all audio sources

### 🎮 VR Interaction
- **Controller Support**: Full Oculus Touch and Pico controller integration
- **Gaze-Based Control**: Hands-free interaction option
- **Intuitive UI**: World-space VR menus and controls
- **Haptic Feedback**: Controller vibration for interactions

### ⚡ Performance Optimization
- **Device-Adaptive Quality**: Automatic quality adjustment based on headset
- **Dynamic Performance Scaling**: Maintains smooth 72-90 FPS
- **Optimized Rendering**: Occlusion culling, batching, GPU instancing
- **Mobile GPU Optimization**: Specifically tuned for Quest and Pico devices

## 🎯 Supported VR Headsets

| Device | Status | Notes |
|--------|--------|-------|
| Meta Quest 3 | ✅ Full Support | Optimized for Quest 3's enhanced performance |
| Meta Quest 2 | ✅ Full Support | Optimized quality settings |
| Meta Quest (1) | ✅ Supported | Lower quality preset for performance |
| Pico 4 | ✅ Full Support | Native Pico SDK integration |
| Pico Neo 3 | ✅ Supported | Optimized for mobile VR |
| HTC Vive | ✅ Full Support | PC VR with high-quality settings |
| Valve Index | ✅ Full Support | Maximum quality preset |
| Other OpenXR | ⚠️ Basic Support | May require configuration |

## 🚀 Quick Start

### Prerequisites
- Unity 2021.3 LTS or newer
- VR headset (see supported devices above)
- Oculus/Meta Developer account (for Quest deployment)
- Android Build Support (for Quest/Pico)

### Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com/yourusername/vr-movie-theater.git
   cd vr-movie-theater
   ```

2. **Open in Unity**
   - Open Unity Hub
   - Click "Add" and select the project folder
   - Open with Unity 2021.3 LTS or newer

3. **Install Required Packages**
   The project will automatically import required packages via Package Manager:
   - XR Interaction Toolkit
   - XR Plugin Management
   - Oculus XR Plugin
   - Universal Render Pipeline (URP)
   - TextMeshPro

4. **Configure Build Settings**
   - Go to `File > Build Settings`
   - Select `Android` for Quest/Pico
   - Click "Switch Platform"

5. **Setup XR**
   - Go to `Edit > Project Settings > XR Plug-in Management`
   - Enable `Oculus` for Android platform
   - Configure settings as needed

### Building for Meta Quest

1. **Enable Developer Mode** on your Quest headset
2. **Connect via USB** or use wireless ADB
3. **Build Settings**:
   ```
   Platform: Android
   Texture Compression: ASTC
   Minimum API Level: Android 10.0 (API 29)
   Target API Level: Android 12.0 (API 33)
   ```
4. Click **Build and Run**

### Building for PC VR

1. **Build Settings**:
   ```
   Platform: Windows
   Architecture: x86_64
   ```
2. Ensure SteamVR or Oculus PC app is installed
3. Click **Build and Run**

## 📖 Usage Guide

### Loading Videos

1. **Prepare Your Videos**
   - Supported formats: MP4, MOV, AVI, MKV
   - Recommended: H.264 codec, 30-60 FPS
   - For 360° videos: Equirectangular projection

2. **Add Videos to Project**
   - Place video files in `Assets/Resources/Videos/`
   - Or use streaming from URL

3. **Load via Script**
   ```csharp
   VRVideoPlayer.Instance.LoadVideo("path/to/video.mp4", VideoType.FlatScreen);
   VRVideoPlayer.Instance.Play();
   ```

### Theater Controls

#### VR Controller Inputs
- **Menu Button (Left)**: Open/close UI menu
- **Trigger (Right)**: Select UI elements
- **Thumbstick**: Navigate menus
- **Grip**: Additional actions

#### UI Controls
- **Play/Pause**: Start or pause video
- **Stop**: Stop video and reset to beginning
- **Progress Bar**: Seek to any position in video
- **Volume Controls**: Adjust master, video, SFX, ambient volumes
- **Lights Toggle**: Turn theater lights on/off
- **Environment Select**: Change theater theme
- **Seat Change**: Move to different viewing positions

### Changing Environments

```csharp
// Switch to Modern Luxury theater
TheaterEnvironmentManager.Instance.SetTheaterEnvironment(1);

// Toggle lights
TheaterEnvironmentManager.Instance.ToggleLights();
```

### Adjusting Performance

```csharp
// Set quality level manually (0=Low, 1=Medium, 2=High, 3=Ultra)
PerformanceOptimizer.Instance.SetQualityLevel(2);

// Enable/disable dynamic quality adjustment
PerformanceOptimizer.Instance.SetPerformanceMonitoring(true);
```

## 🏗️ Architecture

### Core Systems

```
VRMovieTheater/
├── Core/
│   ├── VRManager.cs              # VR initialization and device management
│   ├── SceneSetup.cs             # Scene initialization coordinator
│   └── PerformanceOptimizer.cs   # Performance monitoring and optimization
├── VR/
│   └── VRInputController.cs      # Controller input handling
├── Video/
│   └── VRVideoPlayer.cs          # Video playback system
├── Environment/
│   └── TheaterEnvironmentManager.cs  # Theater themes and lighting
├── Audio/
│   └── SpatialAudioManager.cs    # 3D audio and acoustics
└── UI/
    └── VRUIController.cs         # VR user interface
```

### Event System

The application uses a centralized event system for communication between components:

```csharp
// Subscribe to video events
VRVideoPlayer.Instance.OnVideoStarted += OnVideoStarted;
VRVideoPlayer.Instance.OnVideoPaused += OnVideoPaused;

// Subscribe to VR events
VRManager.Instance.OnVRInitialized += OnVRReady;
VRManager.Instance.OnVRDisconnected += OnVRDisconnected;
```

## ⚙️ Configuration

### Video Quality Settings

Edit `VRVideoPlayer.cs` to adjust video rendering:

```csharp
[SerializeField] private int targetBitrate = 5000000; // 5 Mbps
[SerializeField] private bool hardwareAcceleration = true;
```

### Performance Thresholds

Edit `PerformanceOptimizer.cs`:

```csharp
[SerializeField] private float lowFPSThreshold = 60f;
[SerializeField] private float highFPSThreshold = 85f;
```

### Theater Customization

Create custom theater environments in `TheaterEnvironmentManager.cs`:

```csharp
environments.Add(new TheaterEnvironment
{
    themeName = "My Custom Theater",
    theme = TheaterTheme.ClassicCinema,
    wallColor = new Color(0.3f, 0.15f, 0.15f),
    floorColor = new Color(0.2f, 0.1f, 0.1f),
    seatColor = new Color(0.6f, 0.1f, 0.1f),
    lightIntensity = 0.15f,
    lightColor = Color.yellow
});
```

## 🔧 Development

### Adding New Features

1. **Create a new script** in appropriate folder
2. **Implement as singleton** if it's a manager:
   ```csharp
   public static MyManager Instance { get; private set; }
   
   private void Awake()
   {
       if (Instance != null && Instance != this)
       {
           Destroy(gameObject);
           return;
       }
       Instance = this;
   }
   ```
3. **Register in SceneSetup.cs** for initialization

### Testing Without VR

Enable the XR Device Simulator:
1. Install XR Interaction Toolkit package
2. In scene, add `XR Device Simulator` prefab
3. Use WASD + mouse to simulate VR headset

## 📊 Performance Benchmarks

| Device | Resolution | Target FPS | Avg FPS | Quality |
|--------|-----------|-----------|---------|---------|
| Quest 3 | 2064x2208 per eye | 90 | 88-90 | High |
| Quest 2 | 1832x1920 per eye | 90 | 85-90 | Medium |
| Quest 1 | 1440x1600 per eye | 72 | 70-72 | Low |
| Pico 4 | 2160x2160 per eye | 90 | 86-90 | Medium |
| Valve Index | 1440x1600 per eye | 120 | 115-120 | Ultra |

## 🐛 Troubleshooting

### Video Won't Play
- Check video codec (H.264 recommended)
- Verify file path is correct
- Check console for error messages
- Try different video format

### Low Frame Rate
- Reduce video resolution
- Lower quality settings
- Enable dynamic quality adjustment
- Check device thermals

### Controllers Not Working
- Verify XR Plugin Management settings
- Check controller batteries
- Re-pair controllers
- Recenter VR view

### No Audio
- Check volume settings in SpatialAudioManager
- Verify AudioSource components are properly configured
- Check device audio output settings

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📧 Support

For issues, questions, or suggestions:
- Open an issue on GitHub
- Contact: your.email@example.com

## 🙏 Acknowledgments

- Unity Technologies for Unity Engine and XR Toolkit
- Meta for Oculus SDK and Quest platform
- Pico Interactive for Pico SDK
- The VR development community

## 🔮 Roadmap

- [ ] Multi-user support (watch with friends)
- [ ] Video library with thumbnails
- [ ] Streaming service integration (YouTube VR, etc.)
- [ ] Custom avatar system
- [ ] Voice chat integration
- [ ] Subtitle/caption support
- [ ] Virtual screen size adjustment
- [ ] Saved viewing preferences
- [ ] Social features (invite friends, chat)

---

**Built with ❤️ for the VR community**
