using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

namespace VRMovieTheater.Core
{
    /// <summary>
    /// Optimizes performance for VR to maintain high frame rates
    /// Implements dynamic quality adjustment, occlusion culling, and mobile GPU optimization
    /// </summary>
    public class PerformanceOptimizer : MonoBehaviour
    {
        public static PerformanceOptimizer Instance { get; private set; }

        [Header("Performance Monitoring")]
        [SerializeField] private bool enablePerformanceMonitoring = true;
        [SerializeField] private float targetFrameRate = 72f; // Minimum for VR comfort
        [SerializeField] private float performanceCheckInterval = 1f;

        [Header("Dynamic Quality Settings")]
        [SerializeField] private bool enableDynamicQuality = true;
        [SerializeField] private float lowFPSThreshold = 60f;
        [SerializeField] private float highFPSThreshold = 85f;

        [Header("Optimization Settings")]
        [SerializeField] private bool enableOcclusionCulling = true;
        [SerializeField] private bool enableStaticBatching = true;
        [SerializeField] private bool enableDynamicBatching = true;
        [SerializeField] private bool enableGPUInstancing = true;

        // Performance metrics
        private float currentFPS = 0f;
        private float averageFPS = 0f;
        private float deltaTime = 0f;
        private int currentQualityLevel = 2; // 0=Low, 1=Medium, 2=High, 3=Ultra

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
            InitializePerformanceSettings();

            if (enablePerformanceMonitoring)
            {
                StartCoroutine(MonitorPerformance());
            }
        }

        /// <summary>
        /// Initialize performance optimization settings
        /// </summary>
        private void InitializePerformanceSettings()
        {
            // Determine initial quality level based on device
            SetQualityBasedOnDevice();

            // Apply VR-specific optimizations
            ApplyVROptimizations();

            // Configure rendering
            ConfigureRendering();

            // Setup batching
            ConfigureBatching();

            Debug.Log($"[Performance Optimizer] Initialized with quality level: {currentQualityLevel}");
        }

        /// <summary>
        /// Set quality level based on detected VR device
        /// </summary>
        private void SetQualityBasedOnDevice()
        {
            if (VRManager.Instance == null) return;

            var tier = VRManager.Instance.GetPerformanceTier();

            switch (tier)
            {
                case VRManager.PerformanceTier.Low:
                    SetQualityLevel(0); // Low
                    break;
                case VRManager.PerformanceTier.Medium:
                    SetQualityLevel(1); // Medium
                    break;
                case VRManager.PerformanceTier.High:
                    SetQualityLevel(2); // High
                    break;
                case VRManager.PerformanceTier.Ultra:
                    SetQualityLevel(3); // Ultra
                    break;
            }
        }

        /// <summary>
        /// Apply VR-specific optimizations
        /// </summary>
        private void ApplyVROptimizations()
        {
            // Disable VSync (handled by VR runtime)
            QualitySettings.vSyncCount = 0;

            // Minimize frame queue for lower latency
            QualitySettings.maxQueuedFrames = 0;

            // Set target frame rate
            Application.targetFrameRate = (int)targetFrameRate;

            // Disable unnecessary features for VR
            QualitySettings.realtimeReflectionProbes = false;

            // Optimize physics
            Physics.autoSimulation = true;
            Physics.autoSyncTransforms = false;

            // Set fixed timestep for consistent physics
            Time.fixedDeltaTime = 1f / 90f; // 90 Hz physics

            Debug.Log("[Performance Optimizer] VR optimizations applied");
        }

        /// <summary>
        /// Configure rendering settings
        /// </summary>
        private void ConfigureRendering()
        {
            // Enable occlusion culling
            if (enableOcclusionCulling)
            {
                Camera.main.useOcclusionCulling = true;
            }

            // Configure LOD bias
            QualitySettings.lodBias = currentQualityLevel >= 2 ? 1.5f : 1.0f;

            // Set shadow distance based on quality
            switch (currentQualityLevel)
            {
                case 0: // Low
                    QualitySettings.shadows = ShadowQuality.Disable;
                    QualitySettings.shadowDistance = 0f;
                    break;
                case 1: // Medium
                    QualitySettings.shadows = ShadowQuality.HardOnly;
                    QualitySettings.shadowDistance = 20f;
                    break;
                case 2: // High
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowDistance = 50f;
                    break;
                case 3: // Ultra
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowDistance = 100f;
                    break;
            }

            // Configure anti-aliasing for VR
            QualitySettings.antiAliasing = currentQualityLevel >= 2 ? 4 : 2;

            // Anisotropic filtering
            QualitySettings.anisotropicFiltering = currentQualityLevel >= 2
                ? AnisotropicFiltering.ForceEnable
                : AnisotropicFiltering.Disable;
        }

        /// <summary>
        /// Configure batching for better performance
        /// </summary>
        private void ConfigureBatching()
        {
            // Static batching (combine static objects)
            if (enableStaticBatching)
            {
                StaticBatchingUtility.Combine(gameObject);
            }

            // Dynamic batching is set in Player Settings, but we can log it
            Debug.Log($"[Performance Optimizer] Dynamic batching: {enableDynamicBatching}");
            Debug.Log($"[Performance Optimizer] GPU instancing: {enableGPUInstancing}");
        }

        /// <summary>
        /// Set quality level (0=Low, 1=Medium, 2=High, 3=Ultra)
        /// </summary>
        public void SetQualityLevel(int level)
        {
            currentQualityLevel = Mathf.Clamp(level, 0, 3);
            QualitySettings.SetQualityLevel(currentQualityLevel);
            ConfigureRendering();

            Debug.Log($"[Performance Optimizer] Quality level set to: {GetQualityLevelName(currentQualityLevel)}");
        }

        /// <summary>
        /// Monitor performance and adjust quality dynamically
        /// </summary>
        private IEnumerator MonitorPerformance()
        {
            while (true)
            {
                yield return new WaitForSeconds(performanceCheckInterval);

                // Calculate FPS
                CalculateFPS();

                // Adjust quality if enabled
                if (enableDynamicQuality)
                {
                    AdjustQualityDynamically();
                }
            }
        }

        /// <summary>
        /// Calculate current and average FPS
        /// </summary>
        private void CalculateFPS()
        {
            currentFPS = 1f / Time.unscaledDeltaTime;

            // Smooth average using exponential moving average
            averageFPS = Mathf.Lerp(averageFPS, currentFPS, 0.1f);
        }

        /// <summary>
        /// Dynamically adjust quality based on frame rate
        /// </summary>
        private void AdjustQualityDynamically()
        {
            // If FPS is too low, reduce quality
            if (averageFPS < lowFPSThreshold && currentQualityLevel > 0)
            {
                SetQualityLevel(currentQualityLevel - 1);
                Debug.LogWarning($"[Performance Optimizer] FPS too low ({averageFPS:F1}), reducing quality");
            }
            // If FPS is consistently high, increase quality
            else if (averageFPS > highFPSThreshold && currentQualityLevel < 3)
            {
                SetQualityLevel(currentQualityLevel + 1);
                Debug.Log($"[Performance Optimizer] FPS high ({averageFPS:F1}), increasing quality");
            }
        }

        /// <summary>
        /// Optimize video playback rendering
        /// </summary>
        public void OptimizeVideoPlayback()
        {
            // Reduce other rendering while video is playing
            QualitySettings.particleRaycastBudget = 16; // Reduce particle physics
            QualitySettings.asyncUploadTimeSlice = 2; // Faster texture uploading
            QualitySettings.asyncUploadBufferSize = 16; // Larger buffer for video frames

            Debug.Log("[Performance Optimizer] Video playback optimizations applied");
        }

        /// <summary>
        /// Restore normal rendering after video stops
        /// </summary>
        public void RestoreNormalRendering()
        {
            QualitySettings.particleRaycastBudget = 256;
            QualitySettings.asyncUploadTimeSlice = 2;
            QualitySettings.asyncUploadBufferSize = 4;
        }

        /// <summary>
        /// Force garbage collection (use sparingly)
        /// </summary>
        public void ForceGarbageCollection()
        {
            System.GC.Collect();
            Resources.UnloadUnusedAssets();
            Debug.Log("[Performance Optimizer] Forced garbage collection");
        }

        /// <summary>
        /// Get current quality level name
        /// </summary>
        private string GetQualityLevelName(int level)
        {
            switch (level)
            {
                case 0: return "Low";
                case 1: return "Medium";
                case 2: return "High";
                case 3: return "Ultra";
                default: return "Unknown";
            }
        }

        /// <summary>
        /// Get performance statistics
        /// </summary>
        public PerformanceStats GetPerformanceStats()
        {
            return new PerformanceStats
            {
                currentFPS = currentFPS,
                averageFPS = averageFPS,
                qualityLevel = currentQualityLevel,
                qualityLevelName = GetQualityLevelName(currentQualityLevel)
            };
        }

        private void Update()
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        }

        /// <summary>
        /// Enable/disable performance monitoring display
        /// </summary>
        public void SetPerformanceMonitoring(bool enabled)
        {
            enablePerformanceMonitoring = enabled;
        }

        // Public getters
        public float GetCurrentFPS() => currentFPS;
        public float GetAverageFPS() => averageFPS;
        public int GetQualityLevel() => currentQualityLevel;
    }

    /// <summary>
    /// Performance statistics structure
    /// </summary>
    [System.Serializable]
    public struct PerformanceStats
    {
        public float currentFPS;
        public float averageFPS;
        public int qualityLevel;
        public string qualityLevelName;
    }
}
