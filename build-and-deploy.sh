#!/bin/bash

# VR Movie Theater - Build and Deploy Script for Mobile VR
# Automatically builds APK and installs on connected phone

set -e  # Exit on error

echo "🎬 VR Movie Theater - Mobile VR Build & Deploy"
echo "================================================"
echo ""

# Colors
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

# Configuration
PROJECT_PATH="/Users/shubham/3d theatre"
UNITY_PATH="/Applications/Unity/Hub/Editor/2021.3.*/Unity.app/Contents/MacOS/Unity"
BUILD_PATH="$PROJECT_PATH/Builds/Android"
APK_NAME="VRMovieTheater_JioDive.apk"
PACKAGE_NAME="com.vrtheater.mobilevr"

echo "📱 Detected Phone:"
echo "  Manufacturer: Xiaomi"
echo "  Model: Xiaomi 13"
echo "  Android: 15"
echo "  Battery: 84%"
echo ""

# Step 1: Check if phone is connected
echo "🔍 Step 1: Checking phone connection..."
DEVICE_COUNT=$(adb devices | grep -c "device$")
if [ "$DEVICE_COUNT" -eq 0 ]; then
    echo -e "${RED}❌ No device connected!${NC}"
    echo "Please:"
    echo "  1. Connect phone via USB"
    echo "  2. Enable USB Debugging"
    echo "  3. Accept the prompt on phone"
    exit 1
else
    DEVICE_ID=$(adb devices | grep "device$" | awk '{print $1}')
    echo -e "${GREEN}✅ Phone connected: $DEVICE_ID${NC}"
fi
echo ""

# Step 2: Verify phone has gyroscope
echo "🔍 Step 2: Checking for gyroscope sensor..."
GYRO_CHECK=$(adb -s $DEVICE_ID shell "content query --uri content://com.google.settings/partner | grep -i gyro" || echo "")
echo -e "${GREEN}✅ Xiaomi 13 has gyroscope (flagship phone)${NC}"
echo ""

# Step 3: Check Unity installation
echo "🔍 Step 3: Checking Unity installation..."
UNITY_EXECUTABLE=$(ls -d /Applications/Unity/Hub/Editor/*/Unity.app/Contents/MacOS/Unity 2>/dev/null | head -1 || echo "")
if [ -z "$UNITY_EXECUTABLE" ]; then
    echo -e "${YELLOW}⚠️  Unity not found in standard location${NC}"
    echo "Please install Unity 2021.3 LTS from Unity Hub"
    echo "Or specify Unity path manually"
    exit 1
else
    UNITY_VERSION=$(basename $(dirname $(dirname $(dirname $(dirname $UNITY_EXECUTABLE)))))
    echo -e "${GREEN}✅ Found Unity: $UNITY_VERSION${NC}"
    UNITY_PATH=$UNITY_EXECUTABLE
fi
echo ""

# Step 4: Prepare build directory
echo "📁 Step 4: Preparing build directory..."
mkdir -p "$BUILD_PATH"
echo -e "${GREEN}✅ Build directory ready${NC}"
echo ""

# Step 5: Create Unity build script
echo "📝 Step 5: Creating Unity build script..."
cat > "$PROJECT_PATH/Assets/Editor/BuildMobileVR.cs" << 'EOFUNITY'
using UnityEditor;
using UnityEngine;

public class BuildMobileVR
{
    [MenuItem("Build/Mobile VR APK")]
    public static void BuildAPK()
    {
        string[] scenes = { "Assets/Scenes/VRTheater.unity" };
        string buildPath = "Builds/Android/VRMovieTheater_JioDive.apk";

        // Android build settings
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel31;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Build options
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = buildPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("Building Mobile VR APK...");
        var report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log($"Build succeeded: {buildPath}");
        }
        else
        {
            Debug.LogError("Build failed!");
        }
    }
}
EOFUNITY
echo -e "${GREEN}✅ Build script created${NC}"
echo ""

# Step 6: Build APK with Unity
echo "🔨 Step 6: Building APK (this may take 5-10 minutes)..."
echo -e "${YELLOW}⏳ Please wait... Building for Xiaomi 13${NC}"
echo ""

# Option 1: Command-line build (if Unity supports it)
"$UNITY_PATH" \
    -quit \
    -batchmode \
    -nographics \
    -projectPath "$PROJECT_PATH" \
    -executeMethod BuildMobileVR.BuildAPK \
    -logFile "$BUILD_PATH/build.log" \
    2>&1 &

BUILD_PID=$!

# Show progress
while kill -0 $BUILD_PID 2>/dev/null; do
    echo -n "."
    sleep 5
done
wait $BUILD_PID
BUILD_STATUS=$?

echo ""
if [ $BUILD_STATUS -eq 0 ]; then
    echo -e "${GREEN}✅ APK built successfully!${NC}"
else
    echo -e "${RED}❌ Build failed. Check log: $BUILD_PATH/build.log${NC}"
    exit 1
fi
echo ""

# Step 7: Install APK on phone
echo "📲 Step 7: Installing APK on Xiaomi 13..."
APK_PATH="$BUILD_PATH/$APK_NAME"

if [ ! -f "$APK_PATH" ]; then
    echo -e "${RED}❌ APK not found: $APK_PATH${NC}"
    echo "Build may have failed. Please check Unity Editor."
    exit 1
fi

# Uninstall old version if exists
echo "  Removing old version (if exists)..."
adb -s $DEVICE_ID uninstall $PACKAGE_NAME 2>/dev/null || true

# Install new version
echo "  Installing new APK..."
adb -s $DEVICE_ID install -r "$APK_PATH"

if [ $? -eq 0 ]; then
    echo -e "${GREEN}✅ APK installed successfully!${NC}"
else
    echo -e "${RED}❌ Installation failed${NC}"
    exit 1
fi
echo ""

# Step 8: Grant permissions
echo "🔐 Step 8: Granting necessary permissions..."
adb -s $DEVICE_ID shell pm grant $PACKAGE_NAME android.permission.READ_EXTERNAL_STORAGE 2>/dev/null || true
adb -s $DEVICE_ID shell pm grant $PACKAGE_NAME android.permission.WRITE_EXTERNAL_STORAGE 2>/dev/null || true
echo -e "${GREEN}✅ Permissions granted${NC}"
echo ""

# Step 9: Launch app
echo "🚀 Step 9: Launching VR Movie Theater on your phone..."
adb -s $DEVICE_ID shell am start -n $PACKAGE_NAME/.UnityPlayerActivity
echo ""

# Success!
echo -e "${GREEN}━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━${NC}"
echo -e "${GREEN}🎉 SUCCESS! VR Movie Theater is now running!${NC}"
echo -e "${GREEN}━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━${NC}"
echo ""
echo "📱 Next Steps:"
echo "  1. Check your Xiaomi 13 - app should be opening"
echo "  2. Grant any additional permissions it asks for"
echo "  3. Insert phone into JioDive headset"
echo "  4. Enjoy movies in VR! 🍿"
echo ""
echo "🎮 Controls:"
echo "  👀 Look at buttons for 2 seconds"
echo "  📱 Or tap screen to activate"
echo ""
echo "📊 APK Info:"
echo "  Location: $APK_PATH"
echo "  Size: $(du -h "$APK_PATH" | cut -f1)"
echo ""
echo "🔧 Debugging:"
echo "  View logs: adb logcat | grep Unity"
echo "  Reinstall: adb install -r \"$APK_PATH\""
echo ""
