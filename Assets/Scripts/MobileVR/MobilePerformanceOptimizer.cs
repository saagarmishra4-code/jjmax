using UnityEngine;
using System.Collections;

namespace VRMovieTheater.MobileVR
{
    /// <summary>
    /// Performance optimizer specifically for mobile phone VR
    /// Ensures smooth 60fps on smartphones for VR comfort
    /// </summary>
    public class MobilePerformanceOptimizer : MonoBehaviour
    {
        public static MobilePerformanceOptimizer Instance { get; private set; }

        [Header("Performance Targets")]
        [SerializeField] private int targetFPS = 60;
        [SerializeField] private float lowFPSThreshold = 50f;
        [SerializeField] private float highFPSThreshold = 58f;

        [Header("Quality Settings")]
        [SerializeField] private bool enableDynamicQuality = true;
        [SerializeField] private int currentQualityLevel = 1; // 0=Low, 1=Medium, 2=High

        [Header("Mobile Optimizations")]
        [SerializeField] private bool disableShadows = true;
        [SerializeField] private bool reduceParticles = true;
        [SerializeField] private bool simplifyShaders = true;
        [SerializeField] private int maxTextureSize = 1024;

        [Header("Thermal Management")]
        [SerializeField] private bool enableThermalMonitoring = true;
        [SerializeField] private float thermalCheckInterval = 5f;

        // Performance metrics
        private float currentFPS = 60f;
        private float averageFPS = 60f;
        private float deltaTime = 0f;

        // Thermal tracking
        private float deviceTemperature = 0f;
        private bool isThrottling = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            InitializeMobileOptimizations();

            if (enableDynamicQuality)
            {
                StartCoroutine(MonitorPerformance());
            }

            if (enableThermalMonitoring)
            {
                StartCoroutine(MonitorThermals());
            }
        }

        /// <summary>
        /// Initialize mobile-specific optimizations
        /// </summary>
        private void InitializeMobileOptimizations()
        {
            Debug.Log("[Mobile Performance] Initializing mobile optimizations...");

            // Set target frame rate
            Application.targetFrameRate = targetFPS;

            // Disable VSync (VR runtime handles timing)
            QualitySettings.vSyncCount = 0;

            // Set aggressive battery mode OFF (we need performance)
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            // Apply quality level based on device
            SetQualityForDevice();

            // Mobile-specific graphics settings
            ApplyMobileGraphicsSettings();

            // Optimize physics
            OptimizePhysics();

            Debug.Log($"[Mobile Performance] Optimizations applied. Target FPS: {targetFPS}");
        }

        /// <summary>
        /// Set quality level based on device capabilities
        /// </summary>
        private void SetQualityForDevice()
        {
            // Get device info
            int systemMemory = SystemInfo.systemMemorySize;
            int graphicsMemory = SystemInfo.graphicsMemorySize;
            string deviceModel = SystemInfo.deviceModel.ToLower();

            Debug.Log($"[Mobile Performance] Device: {deviceModel}, RAM: {systemMemory}MB, VRAM: {graphicsMemory}MB");

            // Determine quality level
            if (systemMemory >= 8000 && graphicsMemory >= 2000)
            {
                // High-end device (flagship phones)
                currentQualityLevel = 2; // High
            }
            else if (systemMemory >= 4000 && graphicsMemory >= 1000)
            {
                // Mid-range device
                currentQualityLevel = 1; // Medium
            }
            else
            {
                // Low-end device
                currentQualityLevel = 0; // Low
            }

            SetQualityLevel(currentQualityLevel);
        }

        /// <summary>
        /// Apply mobile-specific graphics settings
        /// </summary>
        private void ApplyMobileGraphicsSettings()
        {
            // Disable shadows for mobile VR
            if (disableShadows)
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowDistance = 0;
            }

            // Reduce anti-aliasing
            QualitySettings.antiAliasing = 0; // No MSAA on mobile

            // Disable anisotropic filtering
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;

            // Set texture quality
            QualitySettings.masterTextureLimit = GetTextureLimit();

            // Reduce LOD bias for mobile
            QualitySettings.lodBias = 0.7f;

            // Disable soft particles
            QualitySettings.softParticles = false;

            // Reduce particle budget
            if (reduceParticles)
            {
                QualitySettings.particleRaycastBudget = 16;
            }

            // Set pixel light count to minimum
            QualitySettings.pixelLightCount = 1;

            // Disable realtime reflection probes
            QualitySettings.realtimeReflectionProbes = false;

            Debug.Log("[Mobile Performance] Mobile graphics settings applied");
        }

        /// <summary>
        /// Get texture limit based on quality level
        /// </summary>
        private int GetTextureLimit()
        {
            switch (currentQualityLevel)
            {
                case 0: return 2; // Quarter res
                case 1: return 1; // Half res
                case 2: return 0; // Full res
                default: return 1;
            }
        }

        /// <summary>
        /// Optimize physics for mobile
        /// </summary>
        private void OptimizePhysics()
        {
            // Reduce physics update rate
            Time.fixedDeltaTime = 0.02f; // 50Hz instead of 60Hz

            // Disable auto simulation (we don't need physics for video player)
            Physics.autoSimulation = false;

            // Disable auto sync transforms
            Physics.autoSyncTransforms = false;

            Debug.Log("[Mobile Performance] Physics optimized for mobile");
        }

        /// <summary>
        /// Set quality level (0=Low, 1=Medium, 2=High)
        /// </summary>
        public void SetQualityLevel(int level)
        {
            currentQualityLevel = Mathf.Clamp(level, 0, 2);

            switch (currentQualityLevel)
            {
                case 0: // Low
                    QualitySettings.SetQualityLevel(0);
                    break;
                case 1: // Medium
                    QualitySettings.SetQualityLevel(1);
                    break;
                case 2: // High
                    QualitySettings.SetQualityLevel(2);
                    break;
            }

            ApplyMobileGraphicsSettings();
            Debug.Log($"[Mobile Performance] Quality level: {GetQualityName()}");
        }

        /// <summary>
        /// Monitor performance and adjust quality dynamically
        /// </summary>
        private IEnumerator MonitorPerformance()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);

                CalculateFPS();

                // Adjust quality if FPS is too low
                if (averageFPS < lowFPSThreshold && currentQualityLevel > 0)
                {
                    SetQualityLevel(currentQualityLevel - 1);
                    Debug.LogWarning($"[Mobile Performance] FPS low ({averageFPS:F1}), reducing quality");
                }
                // Increase quality if FPS is stable
                else if (averageFPS > highFPSThreshold && currentQualityLevel < 2 && !isThrottling)
                {
                    SetQualityLevel(currentQualityLevel + 1);
                    Debug.Log($"[Mobile Performance] FPS stable ({averageFPS:F1}), increasing quality");
                }
            }
        }

        /// <summary>
        /// Calculate current and average FPS
        /// </summary>
        private void CalculateFPS()
        {
            currentFPS = 1f / Time.unscaledDeltaTime;
            averageFPS = Mathf.Lerp(averageFPS, currentFPS, 0.1f);
        }

        /// <summary>
        /// Monitor device thermals
        /// </summary>
        private IEnumerator MonitorThermals()
        {
            while (true)
            {
                yield return new WaitForSeconds(thermalCheckInterval);

                #if UNITY_ANDROID && !UNITY_EDITOR
                // Check Android thermal state
                CheckAndroidThermals();
                #endif
            }
        }

        /// <summary>
        /// Check Android device thermal state
        /// </summary>
        private void CheckAndroidThermals()
        {
            // This would require Android native plugin
            // For now, we estimate based on FPS drops
            if (averageFPS < lowFPSThreshold - 10f)
            {
                isThrottling = true;

                if (currentQualityLevel > 0)
                {
                    SetQualityLevel(0); // Drop to lowest quality
                    Debug.LogWarning("[Mobile Performance] Device thermal throttling detected, reducing quality");
                }
            }
            else
            {
                isThrottling = false;
            }
        }

        /// <summary>
        /// Optimize for video playback
        /// </summary>
        public void OptimizeForVideoPlayback()
        {
            // Further reduce quality for smooth video
            QualitySettings.particleRaycastBudget = 4;
            QualitySettings.asyncUploadTimeSlice = 4; // Faster video frame upload
            QualitySettings.asyncUploadBufferSize = 16;

            Debug.Log("[Mobile Performance] Video playback optimizations applied");
        }

        /// <summary>
        /// Restore normal rendering
        /// </summary>
        public void RestoreNormalRendering()
        {
            QualitySettings.particleRaycastBudget = 16;
            QualitySettings.asyncUploadTimeSlice = 2;
            QualitySettings.asyncUploadBufferSize = 4;
        }

        private void Update()
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        }

        /// <summary>
        /// Get current quality level name
        /// </summary>
        private string GetQualityName()
        {
            switch (currentQualityLevel)
            {
                case 0: return "Low (optimized for older phones)";
                case 1: return "Medium (recommended for most phones)";
                case 2: return "High (for flagship phones)";
                default: return "Unknown";
            }
        }

        /// <summary>
        /// Get performance stats
        /// </summary>
        public string GetPerformanceStats()
        {
            return $"FPS: {averageFPS:F1} | Quality: {GetQualityName()} | Throttling: {isThrottling}";
        }

        // Public getters
        public float GetCurrentFPS() => currentFPS;
        public float GetAverageFPS() => averageFPS;
        public int GetQualityLevel() => currentQualityLevel;
        public bool IsThrottling() => isThrottling;
    }
}
