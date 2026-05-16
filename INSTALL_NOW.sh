#!/bin/bash

# Quick Unity Hub Installer
echo "🎮 Unity Hub Quick Installer"
echo "=============================="
echo ""

# Download Unity Hub
echo "📥 Downloading Unity Hub..."
curl -L "https://public-cdn.cloud.unity3d.com/hub/prod/UnityHubSetup.dmg" -o ~/Downloads/UnityHubSetup.dmg

if [ $? -eq 0 ]; then
    echo "✅ Downloaded to ~/Downloads/UnityHubSetup.dmg"
    echo ""
    echo "📝 Next Steps:"
    echo "  1. Open ~/Downloads/UnityHubSetup.dmg"
    echo "  2. Drag Unity Hub to Applications"
    echo "  3. Open Unity Hub"
    echo "  4. Follow INSTALL_UNITY.md guide"
    echo ""

    # Open the DMG
    open ~/Downloads/UnityHubSetup.dmg

    # Open the guide
    open "/Users/shubham/3d theatre/INSTALL_UNITY.md"
else
    echo "❌ Download failed. Please visit: https://unity.com/download"
fi
