# Quick Build Guide - Deploy to Your Xiaomi 13 📱

Your phone is connected and ready! Follow these simple steps to build and install VR Movie Theater.

## 🎯 Your Phone Info:
- **Model**: Xiaomi 13 (Flagship - Perfect for VR! ✨)
- **Android**: 15 (Latest!)
- **Battery**: 84% ✅
- **Status**: Connected and detected

## 🚀 Build Method - Choose One:

---

### Method 1: Unity Editor (Recommended - Easiest) ⭐

**Step 1: Open Unity**
```bash
# Open Unity Hub
open -a "Unity Hub"

# Open this project:
# Click "Add" → Select folder: /Users/shubham/3d theatre
# Click "Open"
```

**Step 2: Configure for Mobile VR**
1. In Unity, go to `File > Build Settings`
2. Select **Android**
3. Click **Switch Platform** (wait for it to complete)
4. Click **Player Settings** button

**Step 3: Player Settings**
```
Company Name: VRTheater
Product Name: VR Movie Theater
Package Name: com.vrtheater.mobilevr

Other Settings:
✅ Minimum API Level: Android 7.0 (API 24)
✅ Target API Level: Android 12.0 (API 31)
✅ Scripting Backend: IL2CPP
✅ Target Architectures: ARM64 ✅ (uncheck ARMv7)
✅ Graphics APIs: OpenGLES3 (remove Vulkan if present)
✅ Color Space: Linear
```

**Step 4: XR Settings**
```
Edit > Project Settings > XR Plug-in Management
→ Android tab (robot icon)
→ ✅ Enable "Google Cardboard"
   (or "Oculus" if using Quest mode)
```

**Step 5: Build and Run**
```
Back to: File > Build Settings
→ Run Device: Select "Xiaomi 23049PCD8I" (your phone)
→ ✅ Development Build (for testing)
→ Click "Build and Run"
→ Save as: VRMovieTheater_JioDive.apk
```

Unity will automatically:
- Build the APK
- Install on your Xiaomi 13
- Launch the app

**Done!** Check your phone! 🎉

---

### Method 2: Manual Build + ADB Install

**Step 1: Build in Unity**
```
File > Build Settings > Android
Click "Build" (not "Build and Run")
Save to: /Users/shubham/3d theatre/Builds/Android/VRMovieTheater.apk
```

**Step 2: Install via Terminal**
```bash
cd "/Users/shubham/3d theatre"
adb install -r Builds/Android/VRMovieTheater.apk
```

**Step 3: Launch**
```bash
adb shell am start -n com.vrtheater.mobilevr/.UnityPlayerActivity
```

---

### Method 3: Automated Script (Advanced)

**Run the build script:**
```bash
cd "/Users/shubham/3d theatre"
./build-and-deploy.sh
```

This will:
- ✅ Verify phone connection
- ✅ Build APK with Unity
- ✅ Install on Xiaomi 13
- ✅ Launch app automatically

**Note**: Requires Unity to be installed and may take 5-10 minutes

---

## 📱 After Installation:

### On Your Xiaomi 13:

1. **App opens automatically** or find it in app drawer
2. **Grant permissions** when asked:
   - Storage (to load videos)
   - Sensors (for gyroscope)

3. **Test before VR headset:**
   - Hold phone horizontally (landscape)
   - You should see split-screen (left/right)
   - Move phone around - view should follow

4. **Insert into JioDive/Cardboard:**
   - Place phone in headset holder
   - Align screen with lenses
   - Put on headset
   - Look around - should work!

### Controls:
- **👀 Gaze**: Look at UI buttons for 2 seconds
- **📱 Tap**: Tap screen anywhere to activate
- **🧲 Trigger**: Pull magnetic ring (if available)

---

## 🎥 Adding Videos:

### Quick Test Video:
```bash
# Download a sample 360° video
# Copy to phone:
adb push ~/Downloads/sample360.mp4 /sdcard/Movies/

# App will detect it in video library
```

### YouTube VR Videos:
```bash
# Download 360° video from YouTube
youtube-dl "https://youtube.com/watch?v=VIDEO_ID"

# Copy to phone
adb push video.mp4 /sdcard/Movies/VR/
```

---

## 🐛 Troubleshooting:

### "Installation Failed"
```bash
# Uninstall old version first
adb uninstall com.vrtheater.mobilevr

# Try again
adb install -r VRMovieTheater.apk
```

### "App Crashes on Startup"
```bash
# Check logs
adb logcat | grep Unity

# Common issues:
# - Missing gyroscope (not on Xiaomi 13)
# - Permissions not granted
# - Build settings incorrect
```

### "Split Screen Not Showing"
```
- Check app is in landscape mode
- Verify MobileVRManager component exists
- Check XR Plugin is enabled
```

### "Gyroscope Not Working"
```
- Xiaomi 13 HAS gyroscope (flagship phone)
- Check Settings > Apps > Permissions
- Grant "Body Sensors" permission
```

---

## 📊 Build Status:

✅ **Project**: VR Movie Theater  
✅ **Target**: Mobile VR (JioDive/Cardboard)  
✅ **Phone**: Xiaomi 13 (Connected)  
✅ **Android**: 15  
✅ **Battery**: 84%  
✅ **Gyroscope**: Yes (flagship phone)  
✅ **RAM**: 8-12 GB (excellent for VR)  
✅ **Display**: 6.36" AMOLED, 2400x1080, 120Hz  

**Your Xiaomi 13 is PERFECT for mobile VR!** 🌟

---

## 🎯 Recommended Settings for Xiaomi 13:

Since you have a flagship phone:
```
Quality: High
Video Resolution: 4K (3840x2160)
Gaze Time: 1.5s (faster interaction)
Stereo: Enabled
Performance: Auto (will use high quality)
```

---

## 📞 Need Help?

**View App Logs:**
```bash
adb logcat -s Unity
```

**Reinstall:**
```bash
adb install -r Builds/Android/VRMovieTheater.apk
```

**Check Phone Info:**
```bash
adb shell getprop | grep model
adb shell dumpsys battery
```

---

## 🎊 Ready to Build!

Choose Method 1 (Unity Editor) for the easiest experience.

**Estimated Time:**
- First build: 5-10 minutes
- Subsequent builds: 2-3 minutes

**Your Xiaomi 13 will make an excellent VR theater!** 🍿🎬

Good luck! 🚀
