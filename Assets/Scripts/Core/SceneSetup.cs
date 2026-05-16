using UnityEngine;
using VRMovieTheater.Core;
using VRMovieTheater.Video;
using VRMovieTheater.Environment;
using VRMovieTheater.Audio;
using VRMovieTheater.UI;
using VRMovieTheater.VR;

namespace VRMovieTheater.Core
{
    /// <summary>
    /// Scene setup and initialization manager
    /// Coordinates all VR theater systems on startup
    /// </summary>
    public class SceneSetup : MonoBehaviour
    {
        [Header("Auto Setup")]
        [SerializeField] private bool autoInitialize = true;

        [Header("System References")]
        [SerializeField] private VRManager vrManager;
        [SerializeField] private VRVideoPlayer videoPlayer;
        [SerializeField] private TheaterEnvironmentManager environmentManager;
        [SerializeField] private SpatialAudioManager audioManager;
        [SerializeField] private VRUIController uiController;
        [SerializeField] private VRInputController inputController;
        [SerializeField] private PerformanceOptimizer performanceOptimizer;

        [Header("Default Video")]
        [SerializeField] private string defaultVideoPath;
        [SerializeField] private VRVideoPlayer.VideoType defaultVideoType = VRVideoPlayer.VideoType.FlatScreen;

        [Header("Startup Settings")]
        [SerializeField] private int defaultEnvironment = 0;
        [SerializeField] private bool showUIOnStartup = true;
        [SerializeField] private float initialVolume = 0.7f;

        private bool isInitialized = false;

        private void Start()
        {
            if (autoInitialize)
            {
                InitializeScene();
            }
        }

        /// <summary>
        /// Initialize all VR theater systems
        /// </summary>
        public void InitializeScene()
        {
            if (isInitialized)
            {
                Debug.LogWarning("[Scene Setup] Scene already initialized");
                return;
            }

            Debug.Log("[Scene Setup] Initializing VR Movie Theater...");

            // 1. Find or create system managers
            FindOrCreateManagers();

            // 2. Wait for VR to be ready
            if (vrManager != null)
            {
                vrManager.OnVRInitialized += OnVRReady;
            }
            else
            {
                // VR not available, continue anyway for testing
                OnVRReady();
            }
        }

        /// <summary>
        /// Find existing managers or create them
        /// </summary>
        private void FindOrCreateManagers()
        {
            // VR Manager
            if (vrManager == null)
            {
                vrManager = FindObjectOfType<VRManager>();
                if (vrManager == null)
                {
                    GameObject vrManagerObj = new GameObject("VRManager");
                    vrManager = vrManagerObj.AddComponent<VRManager>();
                }
            }

            // Video Player
            if (videoPlayer == null)
            {
                videoPlayer = FindObjectOfType<VRVideoPlayer>();
                if (videoPlayer == null)
                {
                    GameObject videoPlayerObj = new GameObject("VRVideoPlayer");
                    videoPlayer = videoPlayerObj.AddComponent<VRVideoPlayer>();
                }
            }

            // Environment Manager
            if (environmentManager == null)
            {
                environmentManager = FindObjectOfType<TheaterEnvironmentManager>();
                if (environmentManager == null)
                {
                    GameObject envManagerObj = new GameObject("TheaterEnvironmentManager");
                    environmentManager = envManagerObj.AddComponent<TheaterEnvironmentManager>();
                }
            }

            // Audio Manager
            if (audioManager == null)
            {
                audioManager = FindObjectOfType<SpatialAudioManager>();
                if (audioManager == null)
                {
                    GameObject audioManagerObj = new GameObject("SpatialAudioManager");
                    audioManager = audioManagerObj.AddComponent<SpatialAudioManager>();
                }
            }

            // UI Controller
            if (uiController == null)
            {
                uiController = FindObjectOfType<VRUIController>();
            }

            // Input Controller
            if (inputController == null)
            {
                inputController = FindObjectOfType<VRInputController>();
            }

            // Performance Optimizer
            if (performanceOptimizer == null)
            {
                performanceOptimizer = FindObjectOfType<PerformanceOptimizer>();
                if (performanceOptimizer == null)
                {
                    GameObject perfOptimizerObj = new GameObject("PerformanceOptimizer");
                    performanceOptimizer = perfOptimizerObj.AddComponent<PerformanceOptimizer>();
                }
            }

            Debug.Log("[Scene Setup] All managers found or created");
        }

        /// <summary>
        /// Called when VR is ready
        /// </summary>
        private void OnVRReady()
        {
            Debug.Log("[Scene Setup] VR ready, configuring theater...");

            // Configure environment
            if (environmentManager != null)
            {
                environmentManager.SetTheaterEnvironment(defaultEnvironment);
            }

            // Configure audio
            if (audioManager != null)
            {
                audioManager.SetMasterVolume(initialVolume);
            }

            // Setup input handlers
            SetupInputHandlers();

            // Load default video if specified
            if (!string.IsNullOrEmpty(defaultVideoPath) && videoPlayer != null)
            {
                LoadDefaultVideo();
            }

            // Show UI if enabled
            if (showUIOnStartup && uiController != null)
            {
                uiController.ShowControlPanel();
            }

            isInitialized = true;
            Debug.Log("[Scene Setup] VR Movie Theater initialized successfully!");
        }

        /// <summary>
        /// Setup input event handlers
        /// </summary>
        private void SetupInputHandlers()
        {
            if (inputController == null) return;

            // Menu button opens/closes UI
            inputController.OnMenuButtonPressed += (pressed) =>
            {
                if (pressed && uiController != null)
                {
                    uiController.ToggleUI();
                }
            };

            // Trigger button for interactions
            inputController.OnTriggerPressed += () =>
            {
                Debug.Log("[Scene Setup] Trigger pressed");
            };

            Debug.Log("[Scene Setup] Input handlers configured");
        }

        /// <summary>
        /// Load default video
        /// </summary>
        private void LoadDefaultVideo()
        {
            if (videoPlayer != null && !string.IsNullOrEmpty(defaultVideoPath))
            {
                videoPlayer.LoadVideo(defaultVideoPath, defaultVideoType);
                Debug.Log($"[Scene Setup] Loading default video: {defaultVideoPath}");
            }
        }

        /// <summary>
        /// Recenter VR view
        /// </summary>
        public void RecenterView()
        {
            if (vrManager != null)
            {
                vrManager.RecenterView();
            }
        }

        /// <summary>
        /// Reset theater to default state
        /// </summary>
        public void ResetTheater()
        {
            // Stop video
            if (videoPlayer != null)
            {
                videoPlayer.Stop();
            }

            // Reset environment
            if (environmentManager != null)
            {
                environmentManager.SetTheaterEnvironment(defaultEnvironment);
                environmentManager.ConfigureLighting(false);
            }

            // Reset audio
            if (audioManager != null)
            {
                audioManager.SetMasterVolume(initialVolume);
            }

            Debug.Log("[Scene Setup] Theater reset to default state");
        }

        /// <summary>
        /// Get initialization status
        /// </summary>
        public bool IsInitialized()
        {
            return isInitialized;
        }

        private void OnDestroy()
        {
            // Cleanup event subscriptions
            if (vrManager != null)
            {
                vrManager.OnVRInitialized -= OnVRReady;
            }
        }
    }
}
