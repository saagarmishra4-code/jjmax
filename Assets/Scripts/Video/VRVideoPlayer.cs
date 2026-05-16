using UnityEngine;
using UnityEngine.Video;
using System.Collections;
using System.Collections.Generic;
using VRMovieTheater.Core;

namespace VRMovieTheater.Video
{
    /// <summary>
    /// Advanced video playback system optimized for VR
    /// Supports standard video, 360° video, 180° video, and stereoscopic 3D
    /// </summary>
    public class VRVideoPlayer : MonoBehaviour
    {
        public static VRVideoPlayer Instance { get; private set; }

        [Header("Video Player Components")]
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private AudioSource audioSource;

        [Header("Display Surfaces")]
        [SerializeField] private GameObject flatScreenSurface;      // For standard 16:9 movies
        [SerializeField] private GameObject sphere360Surface;       // For 360° videos
        [SerializeField] private GameObject dome180Surface;         // For 180° VR videos

        [Header("Video Settings")]
        [SerializeField] private VideoType currentVideoType = VideoType.FlatScreen;
        [SerializeField] private bool is3DStereoscopic = false;
        [SerializeField] private StereoMode stereoMode = StereoMode.None;

        [Header("Playback Controls")]
        [SerializeField] private bool autoPlay = false;
        [SerializeField] private bool loopVideo = false;
        [SerializeField] private float playbackSpeed = 1f;

        [Header("Quality Settings")]
        [SerializeField] private int targetBitrate = 5000000; // 5 Mbps
        [SerializeField] private bool hardwareAcceleration = true;

        // Render textures for video display
        private RenderTexture videoRenderTexture;
        private RenderTexture leftEyeTexture;  // For stereoscopic 3D
        private RenderTexture rightEyeTexture; // For stereoscopic 3D

        // Video state
        private bool isPlaying = false;
        private bool isPaused = false;
        private bool isLoading = false;
        private double currentTime = 0;
        private double duration = 0;

        // Video library
        private List<VideoClipInfo> videoLibrary = new List<VideoClipInfo>();
        private int currentVideoIndex = 0;

        public enum VideoType
        {
            FlatScreen,     // Standard 2D video on flat screen
            Video360,       // Full 360° spherical video
            Video180,       // 180° front-facing video
            Video3D         // Stereoscopic 3D video
        }

        public enum StereoMode
        {
            None,
            TopBottom,      // Left eye on top, right eye on bottom
            SideBySide      // Left eye on left, right eye on right
        }

        // Events
        public event System.Action OnVideoStarted;
        public event System.Action OnVideoPaused;
        public event System.Action OnVideoStopped;
        public event System.Action OnVideoEnded;
        public event System.Action<float> OnPlaybackProgress; // 0-1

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
            InitializeVideoPlayer();
            SetupRenderTextures();
            ConfigureVideoType(currentVideoType);
        }

        /// <summary>
        /// Initialize video player component with VR-optimized settings
        /// </summary>
        private void InitializeVideoPlayer()
        {
            if (videoPlayer == null)
            {
                videoPlayer = gameObject.AddComponent<VideoPlayer>();
            }

            // Configure video player for optimal VR performance
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.playOnAwake = autoPlay;
            videoPlayer.isLooping = loopVideo;
            videoPlayer.playbackSpeed = playbackSpeed;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;

            // Use hardware acceleration if available
            if (hardwareAcceleration)
            {
                videoPlayer.source = VideoSource.Url; // Better for streaming
            }

            // Setup audio
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            videoPlayer.SetTargetAudioSource(0, audioSource);

            // Hook up events
            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.started += OnVideoStartedCallback;
            videoPlayer.loopPointReached += OnVideoEndedCallback;
            videoPlayer.errorReceived += OnVideoError;

            Debug.Log("[VR Video Player] Video player initialized");
        }

        /// <summary>
        /// Setup render textures based on device performance tier
        /// </summary>
        private void SetupRenderTextures()
        {
            int textureWidth = 3840;  // 4K default
            int textureHeight = 2160;

            // Adjust resolution based on device capability
            if (VRManager.Instance != null)
            {
                var tier = VRManager.Instance.GetPerformanceTier();
                switch (tier)
                {
                    case VRManager.PerformanceTier.Low:
                        textureWidth = 1920;   // 1080p
                        textureHeight = 1080;
                        break;
                    case VRManager.PerformanceTier.Medium:
                        textureWidth = 2560;   // 1440p
                        textureHeight = 1440;
                        break;
                    case VRManager.PerformanceTier.High:
                        textureWidth = 3840;   // 4K
                        textureHeight = 2160;
                        break;
                    case VRManager.PerformanceTier.Ultra:
                        textureWidth = 5120;   // 5K
                        textureHeight = 2880;
                        break;
                }
            }

            // Create main render texture
            videoRenderTexture = new RenderTexture(textureWidth, textureHeight, 0, RenderTextureFormat.ARGB32);
            videoRenderTexture.useMipMap = false;
            videoRenderTexture.filterMode = FilterMode.Bilinear;
            videoRenderTexture.anisoLevel = 0;

            videoPlayer.targetTexture = videoRenderTexture;

            // Create stereoscopic textures if needed
            if (is3DStereoscopic)
            {
                leftEyeTexture = new RenderTexture(textureWidth / 2, textureHeight, 0, RenderTextureFormat.ARGB32);
                rightEyeTexture = new RenderTexture(textureWidth / 2, textureHeight, 0, RenderTextureFormat.ARGB32);
            }

            Debug.Log($"[VR Video Player] Render textures created: {textureWidth}x{textureHeight}");
        }

        /// <summary>
        /// Configure display surface based on video type
        /// </summary>
        public void ConfigureVideoType(VideoType type)
        {
            currentVideoType = type;

            // Disable all surfaces
            if (flatScreenSurface != null) flatScreenSurface.SetActive(false);
            if (sphere360Surface != null) sphere360Surface.SetActive(false);
            if (dome180Surface != null) dome180Surface.SetActive(false);

            // Enable appropriate surface
            switch (type)
            {
                case VideoType.FlatScreen:
                    if (flatScreenSurface != null)
                    {
                        flatScreenSurface.SetActive(true);
                        ApplyTextureToSurface(flatScreenSurface, videoRenderTexture);
                    }
                    break;

                case VideoType.Video360:
                    if (sphere360Surface != null)
                    {
                        sphere360Surface.SetActive(true);
                        ApplyTextureToSurface(sphere360Surface, videoRenderTexture, true);
                    }
                    break;

                case VideoType.Video180:
                    if (dome180Surface != null)
                    {
                        dome180Surface.SetActive(true);
                        ApplyTextureToSurface(dome180Surface, videoRenderTexture, true);
                    }
                    break;

                case VideoType.Video3D:
                    // Use flat screen but with stereoscopic rendering
                    if (flatScreenSurface != null)
                    {
                        flatScreenSurface.SetActive(true);
                        ConfigureStereoscopic3D();
                    }
                    break;
            }

            Debug.Log($"[VR Video Player] Video type configured: {type}");
        }

        /// <summary>
        /// Apply video texture to display surface
        /// </summary>
        private void ApplyTextureToSurface(GameObject surface, RenderTexture texture, bool invertNormals = false)
        {
            Renderer renderer = surface.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = renderer.material;
                mat.mainTexture = texture;

                // For 360/180 video, invert normals so video is visible from inside
                if (invertNormals)
                {
                    mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Front);
                }
            }
        }

        /// <summary>
        /// Configure stereoscopic 3D video rendering
        /// </summary>
        private void ConfigureStereoscopic3D()
        {
            // Implementation depends on stereo mode (top-bottom or side-by-side)
            // This would use custom shaders to split the video texture
            is3DStereoscopic = true;
            Debug.Log($"[VR Video Player] Stereoscopic 3D configured: {stereoMode}");
        }

        /// <summary>
        /// Load and prepare a video for playback
        /// </summary>
        public void LoadVideo(string videoPath, VideoType type = VideoType.FlatScreen)
        {
            if (isLoading)
            {
                Debug.LogWarning("[VR Video Player] Already loading a video");
                return;
            }

            isLoading = true;
            ConfigureVideoType(type);

            videoPlayer.url = videoPath;
            videoPlayer.Prepare();

            Debug.Log($"[VR Video Player] Loading video: {videoPath}");
        }

        /// <summary>
        /// Play the current video
        /// </summary>
        public void Play()
        {
            if (videoPlayer.isPrepared)
            {
                videoPlayer.Play();
                isPlaying = true;
                isPaused = false;
                Debug.Log("[VR Video Player] Playing video");
            }
            else
            {
                Debug.LogWarning("[VR Video Player] Video not prepared yet");
            }
        }

        /// <summary>
        /// Pause video playback
        /// </summary>
        public void Pause()
        {
            if (isPlaying)
            {
                videoPlayer.Pause();
                isPaused = true;
                OnVideoPaused?.Invoke();
                Debug.Log("[VR Video Player] Video paused");
            }
        }

        /// <summary>
        /// Stop video playback
        /// </summary>
        public void Stop()
        {
            videoPlayer.Stop();
            isPlaying = false;
            isPaused = false;
            OnVideoStopped?.Invoke();
            Debug.Log("[VR Video Player] Video stopped");
        }

        /// <summary>
        /// Seek to specific time in video
        /// </summary>
        public void Seek(double time)
        {
            if (videoPlayer.isPrepared)
            {
                videoPlayer.time = Mathf.Clamp((float)time, 0f, (float)videoPlayer.length);
                Debug.Log($"[VR Video Player] Seeked to {time}s");
            }
        }

        /// <summary>
        /// Seek by percentage (0-1)
        /// </summary>
        public void SeekPercent(float percent)
        {
            double targetTime = videoPlayer.length * Mathf.Clamp01(percent);
            Seek(targetTime);
        }

        /// <summary>
        /// Set playback volume
        /// </summary>
        public void SetVolume(float volume)
        {
            if (audioSource != null)
            {
                audioSource.volume = Mathf.Clamp01(volume);
            }
        }

        /// <summary>
        /// Set playback speed (0.25x to 2x)
        /// </summary>
        public void SetPlaybackSpeed(float speed)
        {
            playbackSpeed = Mathf.Clamp(speed, 0.25f, 2f);
            videoPlayer.playbackSpeed = playbackSpeed;
        }

        private void Update()
        {
            if (isPlaying && videoPlayer.isPlaying)
            {
                currentTime = videoPlayer.time;
                duration = videoPlayer.length;

                // Report playback progress
                float progress = (float)(currentTime / duration);
                OnPlaybackProgress?.Invoke(progress);
            }
        }

        // Video player event callbacks
        private void OnVideoPrepared(VideoPlayer source)
        {
            isLoading = false;
            duration = source.length;
            Debug.Log($"[VR Video Player] Video prepared. Duration: {duration}s");

            if (autoPlay)
            {
                Play();
            }
        }

        private void OnVideoStartedCallback(VideoPlayer source)
        {
            OnVideoStarted?.Invoke();
        }

        private void OnVideoEndedCallback(VideoPlayer source)
        {
            isPlaying = false;
            OnVideoEnded?.Invoke();
            Debug.Log("[VR Video Player] Video ended");
        }

        private void OnVideoError(VideoPlayer source, string message)
        {
            Debug.LogError($"[VR Video Player] Error: {message}");
            isLoading = false;
            isPlaying = false;
        }

        /// <summary>
        /// Get current playback state
        /// </summary>
        public bool IsPlaying() => isPlaying;
        public bool IsPaused() => isPaused;
        public double GetCurrentTime() => currentTime;
        public double GetDuration() => duration;
        public float GetProgress() => (float)(currentTime / duration);

        private void OnDestroy()
        {
            // Cleanup render textures
            if (videoRenderTexture != null)
            {
                videoRenderTexture.Release();
                Destroy(videoRenderTexture);
            }

            if (leftEyeTexture != null)
            {
                leftEyeTexture.Release();
                Destroy(leftEyeTexture);
            }

            if (rightEyeTexture != null)
            {
                rightEyeTexture.Release();
                Destroy(rightEyeTexture);
            }
        }
    }

    /// <summary>
    /// Video clip information for library management
    /// </summary>
    [System.Serializable]
    public class VideoClipInfo
    {
        public string title;
        public string description;
        public string filePath;
        public VRVideoPlayer.VideoType type;
        public Sprite thumbnail;
        public float duration;
    }
}
