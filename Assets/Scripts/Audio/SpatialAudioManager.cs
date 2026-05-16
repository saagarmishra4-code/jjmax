using UnityEngine;
using UnityEngine.Audio;

namespace VRMovieTheater.Audio
{
    /// <summary>
    /// Manages spatial audio for immersive VR experience
    /// Implements 3D audio positioning, reverb zones, and audio optimization
    /// </summary>
    public class SpatialAudioManager : MonoBehaviour
    {
        public static SpatialAudioManager Instance { get; private set; }

        [Header("Audio Mixer")]
        [SerializeField] private AudioMixerGroup masterMixer;
        [SerializeField] private AudioMixerGroup musicMixer;
        [SerializeField] private AudioMixerGroup sfxMixer;
        [SerializeField] private AudioMixerGroup ambientMixer;

        [Header("Theater Acoustics")]
        [SerializeField] private AudioReverbZone theaterReverbZone;
        [SerializeField] private AudioReverbPreset theaterReverbPreset = AudioReverbPreset.Auditorium;

        [Header("Spatial Audio Settings")]
        [SerializeField] private float dopplerLevel = 1.0f;
        [SerializeField] private float spatialBlend = 1.0f; // 1.0 = full 3D
        [SerializeField] private float minDistance = 1f;
        [SerializeField] private float maxDistance = 500f;

        [Header("Volume Settings")]
        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float videoVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float ambientVolume = 0.3f;

        // Audio sources
        private AudioSource videoAudioSource;
        private AudioSource ambientAudioSource;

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
            InitializeSpatialAudio();
            SetupTheaterAcoustics();
        }

        /// <summary>
        /// Initialize spatial audio system
        /// </summary>
        private void InitializeSpatialAudio()
        {
            // Configure global audio settings for VR
            AudioConfiguration config = AudioSettings.GetConfiguration();
            config.dspBufferSize = 512; // Balance between latency and performance
            AudioSettings.Reset(config);

            // Set 3D audio spatializer (Unity's built-in or platform-specific)
            AudioSettings.Reset(AudioSettings.GetConfiguration());

            Debug.Log("[Spatial Audio] Spatial audio system initialized");
        }

        /// <summary>
        /// Setup theater-specific acoustics and reverb
        /// </summary>
        private void SetupTheaterAcoustics()
        {
            if (theaterReverbZone == null)
            {
                // Create reverb zone for the theater
                GameObject reverbObj = new GameObject("TheaterReverbZone");
                reverbObj.transform.position = Vector3.zero;
                theaterReverbZone = reverbObj.AddComponent<AudioReverbZone>();
            }

            // Configure reverb for theater ambiance
            theaterReverbZone.reverbPreset = theaterReverbPreset;
            theaterReverbZone.minDistance = 5f;
            theaterReverbZone.maxDistance = 50f;

            // Custom reverb settings for cinema feel
            if (theaterReverbPreset == AudioReverbPreset.User)
            {
                theaterReverbZone.room = -1000;
                theaterReverbZone.roomHF = -200;
                theaterReverbZone.roomLF = 0;
                theaterReverbZone.decayTime = 2.5f;
                theaterReverbZone.decayHFRatio = 0.8f;
                theaterReverbZone.reflections = -100;
                theaterReverbZone.reflectionsDelay = 0.02f;
                theaterReverbZone.reverb = 200;
                theaterReverbZone.reverbDelay = 0.03f;
                theaterReverbZone.diffusion = 100f;
                theaterReverbZone.density = 100f;
                theaterReverbZone.hfReference = 5000f;
            }

            Debug.Log("[Spatial Audio] Theater acoustics configured");
        }

        /// <summary>
        /// Configure audio source for spatial 3D sound
        /// </summary>
        public AudioSource ConfigureAudioSource(GameObject obj, AudioClip clip, bool loop = false, bool playOnAwake = false)
        {
            AudioSource source = obj.GetComponent<AudioSource>();
            if (source == null)
            {
                source = obj.AddComponent<AudioSource>();
            }

            // Configure for 3D spatial audio
            source.clip = clip;
            source.loop = loop;
            source.playOnAwake = playOnAwake;
            source.spatialBlend = spatialBlend;
            source.dopplerLevel = dopplerLevel;
            source.minDistance = minDistance;
            source.maxDistance = maxDistance;
            source.rolloffMode = AudioRolloffMode.Logarithmic;

            // Enable spatialization
            source.spatialize = true;
            source.spatializePostEffects = false;

            return source;
        }

        /// <summary>
        /// Setup video audio source with theater acoustics
        /// </summary>
        public void SetupVideoAudioSource(AudioSource source)
        {
            if (source == null) return;

            videoAudioSource = source;

            // Video should come from the screen position
            source.spatialBlend = 1.0f; // Full 3D
            source.minDistance = 5f;
            source.maxDistance = 100f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.volume = videoVolume;

            // Apply audio mixer
            if (musicMixer != null)
            {
                source.outputAudioMixerGroup = musicMixer;
            }

            // Enable reverb for cinema acoustics
            source.reverbZoneMix = 1.0f;

            Debug.Log("[Spatial Audio] Video audio source configured");
        }

        /// <summary>
        /// Setup ambient audio (theater sounds, etc.)
        /// </summary>
        public void SetupAmbientAudio(AudioSource source)
        {
            if (source == null) return;

            ambientAudioSource = source;

            // Ambient should be more omnidirectional
            source.spatialBlend = 0.3f; // Mostly 2D
            source.volume = ambientVolume;
            source.loop = true;

            // Apply audio mixer
            if (ambientMixer != null)
            {
                source.outputAudioMixerGroup = ambientMixer;
            }

            Debug.Log("[Spatial Audio] Ambient audio source configured");
        }

        /// <summary>
        /// Play 3D sound effect at position
        /// </summary>
        public void PlaySoundAtPosition(AudioClip clip, Vector3 position, float volume = 1f)
        {
            GameObject tempObj = new GameObject("TempAudio");
            tempObj.transform.position = position;

            AudioSource source = ConfigureAudioSource(tempObj, clip, false, true);
            source.volume = volume * sfxVolume;

            if (sfxMixer != null)
            {
                source.outputAudioMixerGroup = sfxMixer;
            }

            source.Play();

            // Destroy after playing
            Destroy(tempObj, clip.length);
        }

        /// <summary>
        /// Set master volume
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = masterVolume;

            if (masterMixer != null)
            {
                masterMixer.audioMixer.SetFloat("MasterVolume", VolumeToDecibels(masterVolume));
            }
        }

        /// <summary>
        /// Set video/music volume
        /// </summary>
        public void SetVideoVolume(float volume)
        {
            videoVolume = Mathf.Clamp01(volume);

            if (videoAudioSource != null)
            {
                videoAudioSource.volume = videoVolume;
            }

            if (musicMixer != null)
            {
                musicMixer.audioMixer.SetFloat("MusicVolume", VolumeToDecibels(videoVolume));
            }
        }

        /// <summary>
        /// Set SFX volume
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);

            if (sfxMixer != null)
            {
                sfxMixer.audioMixer.SetFloat("SFXVolume", VolumeToDecibels(sfxVolume));
            }
        }

        /// <summary>
        /// Set ambient volume
        /// </summary>
        public void SetAmbientVolume(float volume)
        {
            ambientVolume = Mathf.Clamp01(volume);

            if (ambientAudioSource != null)
            {
                ambientAudioSource.volume = ambientVolume;
            }

            if (ambientMixer != null)
            {
                ambientMixer.audioMixer.SetFloat("AmbientVolume", VolumeToDecibels(ambientVolume));
            }
        }

        /// <summary>
        /// Convert linear volume (0-1) to decibels for audio mixer
        /// </summary>
        private float VolumeToDecibels(float volume)
        {
            if (volume <= 0f) return -80f;
            return Mathf.Log10(volume) * 20f;
        }

        /// <summary>
        /// Enable/disable theater reverb
        /// </summary>
        public void SetTheaterReverb(bool enabled)
        {
            if (theaterReverbZone != null)
            {
                theaterReverbZone.enabled = enabled;
            }
        }

        /// <summary>
        /// Change theater acoustics preset
        /// </summary>
        public void SetReverbPreset(AudioReverbPreset preset)
        {
            theaterReverbPreset = preset;
            if (theaterReverbZone != null)
            {
                theaterReverbZone.reverbPreset = preset;
            }
        }

        /// <summary>
        /// Mute/unmute all audio
        /// </summary>
        public void SetMute(bool mute)
        {
            AudioListener.pause = mute;
        }

        // Getter methods
        public float GetMasterVolume() => masterVolume;
        public float GetVideoVolume() => videoVolume;
        public float GetSFXVolume() => sfxVolume;
        public float GetAmbientVolume() => ambientVolume;
    }
}
