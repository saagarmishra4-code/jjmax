using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VRMovieTheater.Video;
using VRMovieTheater.Environment;
using VRMovieTheater.Audio;

namespace VRMovieTheater.UI
{
    /// <summary>
    /// VR-optimized UI controller for theater controls
    /// Provides world-space UI panels for video control, environment settings, and more
    /// </summary>
    public class VRUIController : MonoBehaviour
    {
        public static VRUIController Instance { get; private set; }

        [Header("UI Panels")]
        [SerializeField] private GameObject mainControlPanel;
        [SerializeField] private GameObject videoLibraryPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject volumePanel;

        [Header("Video Controls")]
        [SerializeField] private Button playPauseButton;
        [SerializeField] private Button stopButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button prevButton;
        [SerializeField] private Slider progressSlider;
        [SerializeField] private TextMeshProUGUI timeText;

        [Header("Volume Controls")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider videoVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider ambientVolumeSlider;

        [Header("Environment Controls")]
        [SerializeField] private Button lightsToggleButton;
        [SerializeField] private Dropdown environmentDropdown;
        [SerializeField] private Button nextSeatButton;
        [SerializeField] private Button prevSeatButton;

        [Header("Video Library")]
        [SerializeField] private Transform videoListContent;
        [SerializeField] private GameObject videoItemPrefab;

        [Header("UI Settings")]
        [SerializeField] private float uiDistance = 2f;
        [SerializeField] private float uiScale = 0.001f;
        [SerializeField] private bool followPlayer = true;

        private bool isPanelVisible = false;
        private Transform playerCamera;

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
            playerCamera = Camera.main.transform;
            InitializeUI();
            SetupUIInteractions();
            HideAllPanels();
        }

        /// <summary>
        /// Initialize VR UI components
        /// </summary>
        private void InitializeUI()
        {
            // Position UI in front of player
            PositionUI();

            // Scale for VR viewing
            transform.localScale = Vector3.one * uiScale;

            // Setup canvas for VR
            Canvas[] canvases = GetComponentsInChildren<Canvas>();
            foreach (var canvas in canvases)
            {
                canvas.renderMode = RenderMode.WorldSpace;
            }

            Debug.Log("[VR UI] UI initialized");
        }

        /// <summary>
        /// Position UI panel in front of player
        /// </summary>
        private void PositionUI()
        {
            if (playerCamera != null)
            {
                Vector3 forward = playerCamera.forward;
                forward.y = 0; // Keep UI at same height
                forward.Normalize();

                transform.position = playerCamera.position + forward * uiDistance;
                transform.rotation = Quaternion.LookRotation(forward);
            }
        }

        /// <summary>
        /// Setup button and control interactions
        /// </summary>
        private void SetupUIInteractions()
        {
            // Video controls
            if (playPauseButton != null)
            {
                playPauseButton.onClick.AddListener(OnPlayPauseClicked);
            }

            if (stopButton != null)
            {
                stopButton.onClick.AddListener(OnStopClicked);
            }

            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNextClicked);
            }

            if (prevButton != null)
            {
                prevButton.onClick.AddListener(OnPrevClicked);
            }

            if (progressSlider != null)
            {
                progressSlider.onValueChanged.AddListener(OnProgressSliderChanged);
            }

            // Volume controls
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (videoVolumeSlider != null)
            {
                videoVolumeSlider.onValueChanged.AddListener(OnVideoVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            if (ambientVolumeSlider != null)
            {
                ambientVolumeSlider.onValueChanged.AddListener(OnAmbientVolumeChanged);
            }

            // Environment controls
            if (lightsToggleButton != null)
            {
                lightsToggleButton.onClick.AddListener(OnLightsToggleClicked);
            }

            if (environmentDropdown != null)
            {
                environmentDropdown.onValueChanged.AddListener(OnEnvironmentChanged);
                PopulateEnvironmentDropdown();
            }

            if (nextSeatButton != null)
            {
                nextSeatButton.onClick.AddListener(OnNextSeatClicked);
            }

            if (prevSeatButton != null)
            {
                prevSeatButton.onClick.AddListener(OnPrevSeatClicked);
            }

            Debug.Log("[VR UI] UI interactions setup complete");
        }

        /// <summary>
        /// Populate environment dropdown with available theaters
        /// </summary>
        private void PopulateEnvironmentDropdown()
        {
            if (environmentDropdown == null || TheaterEnvironmentManager.Instance == null)
                return;

            environmentDropdown.ClearOptions();
            var environments = TheaterEnvironmentManager.Instance.GetEnvironmentNames();
            environmentDropdown.AddOptions(environments);
        }

        // UI Event Handlers

        private void OnPlayPauseClicked()
        {
            if (VRVideoPlayer.Instance != null)
            {
                if (VRVideoPlayer.Instance.IsPlaying())
                {
                    VRVideoPlayer.Instance.Pause();
                    UpdatePlayPauseButtonText("Play");
                }
                else
                {
                    VRVideoPlayer.Instance.Play();
                    UpdatePlayPauseButtonText("Pause");
                }
            }
        }

        private void OnStopClicked()
        {
            if (VRVideoPlayer.Instance != null)
            {
                VRVideoPlayer.Instance.Stop();
                UpdatePlayPauseButtonText("Play");
            }
        }

        private void OnNextClicked()
        {
            // Load next video from library
            Debug.Log("[VR UI] Next video requested");
        }

        private void OnPrevClicked()
        {
            // Load previous video from library
            Debug.Log("[VR UI] Previous video requested");
        }

        private void OnProgressSliderChanged(float value)
        {
            if (VRVideoPlayer.Instance != null)
            {
                VRVideoPlayer.Instance.SeekPercent(value);
            }
        }

        private void OnMasterVolumeChanged(float value)
        {
            if (SpatialAudioManager.Instance != null)
            {
                SpatialAudioManager.Instance.SetMasterVolume(value);
            }
        }

        private void OnVideoVolumeChanged(float value)
        {
            if (SpatialAudioManager.Instance != null)
            {
                SpatialAudioManager.Instance.SetVideoVolume(value);
            }
        }

        private void OnSFXVolumeChanged(float value)
        {
            if (SpatialAudioManager.Instance != null)
            {
                SpatialAudioManager.Instance.SetSFXVolume(value);
            }
        }

        private void OnAmbientVolumeChanged(float value)
        {
            if (SpatialAudioManager.Instance != null)
            {
                SpatialAudioManager.Instance.SetAmbientVolume(value);
            }
        }

        private void OnLightsToggleClicked()
        {
            if (TheaterEnvironmentManager.Instance != null)
            {
                TheaterEnvironmentManager.Instance.ToggleLights();
            }
        }

        private void OnEnvironmentChanged(int index)
        {
            if (TheaterEnvironmentManager.Instance != null)
            {
                TheaterEnvironmentManager.Instance.SetTheaterEnvironment(index);
            }
        }

        private void OnNextSeatClicked()
        {
            // Move to next seat
            Debug.Log("[VR UI] Next seat requested");
        }

        private void OnPrevSeatClicked()
        {
            // Move to previous seat
            Debug.Log("[VR UI] Previous seat requested");
        }

        // UI Update Methods

        /// <summary>
        /// Update play/pause button text
        /// </summary>
        private void UpdatePlayPauseButtonText(string text)
        {
            if (playPauseButton != null)
            {
                TextMeshProUGUI buttonText = playPauseButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = text;
                }
            }
        }

        /// <summary>
        /// Update video progress display
        /// </summary>
        private void UpdateProgressDisplay(float progress, double currentTime, double duration)
        {
            if (progressSlider != null)
            {
                progressSlider.value = progress;
            }

            if (timeText != null)
            {
                string current = FormatTime(currentTime);
                string total = FormatTime(duration);
                timeText.text = $"{current} / {total}";
            }
        }

        /// <summary>
        /// Format time in MM:SS format
        /// </summary>
        private string FormatTime(double seconds)
        {
            int minutes = (int)(seconds / 60);
            int secs = (int)(seconds % 60);
            return $"{minutes:00}:{secs:00}";
        }

        // Panel Management

        /// <summary>
        /// Show main control panel
        /// </summary>
        public void ShowControlPanel()
        {
            HideAllPanels();
            if (mainControlPanel != null)
            {
                mainControlPanel.SetActive(true);
                isPanelVisible = true;
            }
        }

        /// <summary>
        /// Show video library panel
        /// </summary>
        public void ShowVideoLibrary()
        {
            HideAllPanels();
            if (videoLibraryPanel != null)
            {
                videoLibraryPanel.SetActive(true);
                isPanelVisible = true;
            }
        }

        /// <summary>
        /// Show settings panel
        /// </summary>
        public void ShowSettings()
        {
            HideAllPanels();
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
                isPanelVisible = true;
            }
        }

        /// <summary>
        /// Show volume panel
        /// </summary>
        public void ShowVolumePanel()
        {
            HideAllPanels();
            if (volumePanel != null)
            {
                volumePanel.SetActive(true);
                isPanelVisible = true;
            }
        }

        /// <summary>
        /// Hide all UI panels
        /// </summary>
        public void HideAllPanels()
        {
            if (mainControlPanel != null) mainControlPanel.SetActive(false);
            if (videoLibraryPanel != null) videoLibraryPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (volumePanel != null) volumePanel.SetActive(false);
            isPanelVisible = false;
        }

        /// <summary>
        /// Toggle UI visibility
        /// </summary>
        public void ToggleUI()
        {
            if (isPanelVisible)
            {
                HideAllPanels();
            }
            else
            {
                ShowControlPanel();
            }
        }

        private void Update()
        {
            // Update UI position to follow player if enabled
            if (followPlayer && isPanelVisible)
            {
                PositionUI();
            }

            // Update video progress
            if (VRVideoPlayer.Instance != null && VRVideoPlayer.Instance.IsPlaying())
            {
                float progress = VRVideoPlayer.Instance.GetProgress();
                double currentTime = VRVideoPlayer.Instance.GetCurrentTime();
                double duration = VRVideoPlayer.Instance.GetDuration();
                UpdateProgressDisplay(progress, currentTime, duration);
            }
        }

        /// <summary>
        /// Get UI panel visibility state
        /// </summary>
        public bool IsPanelVisible() => isPanelVisible;
    }
}
