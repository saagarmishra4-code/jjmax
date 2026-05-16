using UnityEngine;
using System.Collections.Generic;

namespace VRMovieTheater.Environment
{
    /// <summary>
    /// Manages the virtual theater environment, including lighting, seating, and ambiance
    /// Provides multiple theater themes and customization options
    /// </summary>
    public class TheaterEnvironmentManager : MonoBehaviour
    {
        public static TheaterEnvironmentManager Instance { get; private set; }

        [Header("Theater Environments")]
        [SerializeField] private List<TheaterEnvironment> environments = new List<TheaterEnvironment>();
        [SerializeField] private int currentEnvironmentIndex = 0;

        [Header("Lighting")]
        [SerializeField] private Light[] theaterLights;
        [SerializeField] private float ambientLightIntensity = 0.1f;
        [SerializeField] private Color ambientLightColor = new Color(0.2f, 0.2f, 0.3f);

        [Header("Screen")]
        [SerializeField] private Transform screenTransform;
        [SerializeField] private float screenWidth = 16f;
        [SerializeField] private float screenHeight = 9f;
        [SerializeField] private float screenDistance = 10f;

        [Header("Seating")]
        [SerializeField] private Transform[] seatPositions;
        [SerializeField] private int currentSeatIndex = 0;

        [Header("Effects")]
        [SerializeField] private ParticleSystem dustParticles;
        [SerializeField] private AudioSource ambientAudio;
        [SerializeField] private AudioClip[] ambientSounds;

        private TheaterEnvironment currentEnvironment;
        private bool lightsOn = false;

        public enum TheaterTheme
        {
            ClassicCinema,      // Traditional movie theater
            ModernLuxury,       // High-end luxury cinema
            HomeTheater,        // Cozy home theater room
            IMAXStyle,          // Large format IMAX-style
            DriveIn,            // Outdoor drive-in theater
            SpaceTheater,       // Futuristic space environment
            BeachTheater        // Outdoor beach setting
        }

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
            InitializeTheater();
            SetTheaterEnvironment(currentEnvironmentIndex);
            ConfigureLighting(false); // Start with lights off (movie mode)
        }

        /// <summary>
        /// Initialize theater components
        /// </summary>
        private void InitializeTheater()
        {
            // Setup default environments if none are configured
            if (environments.Count == 0)
            {
                CreateDefaultEnvironments();
            }

            // Initialize ambient audio
            if (ambientAudio != null && ambientSounds.Length > 0)
            {
                ambientAudio.clip = ambientSounds[0];
                ambientAudio.loop = true;
                ambientAudio.volume = 0.2f;
                ambientAudio.Play();
            }

            Debug.Log("[Theater Environment] Theater initialized");
        }

        /// <summary>
        /// Create default theater environments
        /// </summary>
        private void CreateDefaultEnvironments()
        {
            // Classic Cinema
            environments.Add(new TheaterEnvironment
            {
                themeName = "Classic Cinema",
                theme = TheaterTheme.ClassicCinema,
                wallColor = new Color(0.3f, 0.15f, 0.15f),
                floorColor = new Color(0.2f, 0.1f, 0.1f),
                seatColor = new Color(0.6f, 0.1f, 0.1f),
                lightIntensity = 0.15f,
                lightColor = Color.yellow
            });

            // Modern Luxury
            environments.Add(new TheaterEnvironment
            {
                themeName = "Modern Luxury",
                theme = TheaterTheme.ModernLuxury,
                wallColor = new Color(0.1f, 0.1f, 0.15f),
                floorColor = new Color(0.05f, 0.05f, 0.08f),
                seatColor = new Color(0.8f, 0.8f, 0.85f),
                lightIntensity = 0.1f,
                lightColor = new Color(0.8f, 0.9f, 1f)
            });

            // Home Theater
            environments.Add(new TheaterEnvironment
            {
                themeName = "Home Theater",
                theme = TheaterTheme.HomeTheater,
                wallColor = new Color(0.4f, 0.35f, 0.3f),
                floorColor = new Color(0.3f, 0.25f, 0.2f),
                seatColor = new Color(0.5f, 0.4f, 0.3f),
                lightIntensity = 0.2f,
                lightColor = new Color(1f, 0.9f, 0.7f)
            });

            // IMAX Style
            environments.Add(new TheaterEnvironment
            {
                themeName = "IMAX Theater",
                theme = TheaterTheme.IMAXStyle,
                wallColor = new Color(0.1f, 0.1f, 0.1f),
                floorColor = new Color(0.05f, 0.05f, 0.05f),
                seatColor = new Color(0.2f, 0.2f, 0.2f),
                lightIntensity = 0.05f,
                lightColor = Color.white
            });

            Debug.Log($"[Theater Environment] Created {environments.Count} default environments");
        }

        /// <summary>
        /// Set active theater environment
        /// </summary>
        public void SetTheaterEnvironment(int index)
        {
            if (index < 0 || index >= environments.Count)
            {
                Debug.LogWarning($"[Theater Environment] Invalid environment index: {index}");
                return;
            }

            currentEnvironmentIndex = index;
            currentEnvironment = environments[index];

            ApplyEnvironment(currentEnvironment);

            Debug.Log($"[Theater Environment] Switched to: {currentEnvironment.themeName}");
        }

        /// <summary>
        /// Apply environment settings to the theater
        /// </summary>
        private void ApplyEnvironment(TheaterEnvironment env)
        {
            // Apply colors to theater materials
            ApplyTheaterColors(env);

            // Update lighting
            ambientLightIntensity = env.lightIntensity;
            ambientLightColor = env.lightColor;
            ConfigureLighting(lightsOn);

            // Apply special effects based on theme
            ApplyThemeEffects(env.theme);
        }

        /// <summary>
        /// Apply color scheme to theater materials
        /// </summary>
        private void ApplyTheaterColors(TheaterEnvironment env)
        {
            // Find and update wall materials
            GameObject walls = GameObject.Find("TheaterWalls");
            if (walls != null)
            {
                Renderer[] wallRenderers = walls.GetComponentsInChildren<Renderer>();
                foreach (var renderer in wallRenderers)
                {
                    renderer.material.color = env.wallColor;
                }
            }

            // Update floor
            GameObject floor = GameObject.Find("TheaterFloor");
            if (floor != null)
            {
                Renderer floorRenderer = floor.GetComponent<Renderer>();
                if (floorRenderer != null)
                {
                    floorRenderer.material.color = env.floorColor;
                }
            }

            // Update seats
            GameObject seats = GameObject.Find("TheaterSeats");
            if (seats != null)
            {
                Renderer[] seatRenderers = seats.GetComponentsInChildren<Renderer>();
                foreach (var renderer in seatRenderers)
                {
                    renderer.material.color = env.seatColor;
                }
            }
        }

        /// <summary>
        /// Apply theme-specific effects
        /// </summary>
        private void ApplyThemeEffects(TheaterTheme theme)
        {
            switch (theme)
            {
                case TheaterTheme.ClassicCinema:
                    // Enable dust particles for vintage feel
                    if (dustParticles != null)
                    {
                        dustParticles.Play();
                    }
                    break;

                case TheaterTheme.SpaceTheater:
                    // Could add stars, nebula effects, etc.
                    RenderSettings.skybox = null; // Set space skybox
                    break;

                case TheaterTheme.BeachTheater:
                    // Ocean sounds, breeze effects
                    if (ambientAudio != null && ambientSounds.Length > 1)
                    {
                        ambientAudio.clip = ambientSounds[1]; // Ocean sounds
                        ambientAudio.Play();
                    }
                    break;
            }
        }

        /// <summary>
        /// Configure theater lighting
        /// </summary>
        public void ConfigureLighting(bool turnOn)
        {
            lightsOn = turnOn;

            if (theaterLights != null && theaterLights.Length > 0)
            {
                foreach (var light in theaterLights)
                {
                    if (light != null)
                    {
                        if (turnOn)
                        {
                            light.intensity = 0.5f;
                            light.color = Color.white;
                        }
                        else
                        {
                            // Dim lights for movie viewing
                            light.intensity = ambientLightIntensity;
                            light.color = ambientLightColor;
                        }
                    }
                }
            }

            // Update ambient lighting
            RenderSettings.ambientLight = lightsOn ? Color.gray : ambientLightColor * ambientLightIntensity;

            Debug.Log($"[Theater Environment] Lights {(turnOn ? "ON" : "OFF")}");
        }

        /// <summary>
        /// Toggle theater lights
        /// </summary>
        public void ToggleLights()
        {
            ConfigureLighting(!lightsOn);
        }

        /// <summary>
        /// Move player to a specific seat
        /// </summary>
        public void ChangeSeat(int seatIndex)
        {
            if (seatPositions == null || seatIndex < 0 || seatIndex >= seatPositions.Length)
            {
                Debug.LogWarning($"[Theater Environment] Invalid seat index: {seatIndex}");
                return;
            }

            currentSeatIndex = seatIndex;
            Transform playerCamera = Camera.main.transform.parent;

            if (playerCamera != null)
            {
                playerCamera.position = seatPositions[seatIndex].position;
                playerCamera.rotation = seatPositions[seatIndex].rotation;
            }

            Debug.Log($"[Theater Environment] Moved to seat {seatIndex}");
        }

        /// <summary>
        /// Adjust screen size
        /// </summary>
        public void SetScreenSize(float width, float height)
        {
            screenWidth = width;
            screenHeight = height;

            if (screenTransform != null)
            {
                screenTransform.localScale = new Vector3(width, height, 0.1f);
            }

            Debug.Log($"[Theater Environment] Screen size set to {width}x{height}");
        }

        /// <summary>
        /// Adjust screen distance from viewer
        /// </summary>
        public void SetScreenDistance(float distance)
        {
            screenDistance = distance;

            if (screenTransform != null)
            {
                Vector3 pos = screenTransform.localPosition;
                pos.z = distance;
                screenTransform.localPosition = pos;
            }

            Debug.Log($"[Theater Environment] Screen distance set to {distance}m");
        }

        /// <summary>
        /// Get list of available environments
        /// </summary>
        public List<string> GetEnvironmentNames()
        {
            List<string> names = new List<string>();
            foreach (var env in environments)
            {
                names.Add(env.themeName);
            }
            return names;
        }

        /// <summary>
        /// Get current environment name
        /// </summary>
        public string GetCurrentEnvironmentName()
        {
            return currentEnvironment?.themeName ?? "None";
        }
    }

    /// <summary>
    /// Theater environment configuration
    /// </summary>
    [System.Serializable]
    public class TheaterEnvironment
    {
        public string themeName;
        public TheaterEnvironmentManager.TheaterTheme theme;
        public Color wallColor;
        public Color floorColor;
        public Color seatColor;
        public float lightIntensity;
        public Color lightColor;
    }
}
