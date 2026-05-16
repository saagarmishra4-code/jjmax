using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using System.Collections;
using System.Collections.Generic;

namespace VRMovieTheater.Core
{
    /// <summary>
    /// Central VR management system handling headset initialization, detection, and configuration
    /// Supports Oculus Quest, Pico, and other OpenXR compatible devices
    /// </summary>
    public class VRManager : MonoBehaviour
    {
        public static VRManager Instance { get; private set; }

        [Header("VR Settings")]
        [SerializeField] private bool autoInitializeVR = true;
        [SerializeField] private float targetFrameRate = 90f; // Quest 2/3 support 90Hz
        [SerializeField] private int eyeTextureResolutionScale = 1; // 1.0 = native, 1.2 = supersample

        [Header("Device Info")]
        [SerializeField] private string detectedDevice = "None";
        [SerializeField] private bool isVRActive = false;

        public enum VRDeviceType
        {
            Unknown,
            OculusQuest,
            OculusQuest2,
            OculusQuest3,
            PicoNeo3,
            Pico4,
            HTCVive,
            ValveIndex,
            Other
        }

        public VRDeviceType CurrentDevice { get; private set; } = VRDeviceType.Unknown;
        public bool IsVRReady { get; private set; } = false;

        // Events
        public event System.Action OnVRInitialized;
        public event System.Action OnVRDisconnected;

        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (autoInitializeVR)
            {
                StartCoroutine(InitializeVRSystem());
            }
        }

        /// <summary>
        /// Initialize VR subsystems and detect connected headset
        /// </summary>
        private IEnumerator InitializeVRSystem()
        {
            Debug.Log("[VR Manager] Initializing VR system...");

            // Initialize XR
            yield return XRGeneralSettings.Instance.Manager.InitializeLoader();

            if (XRGeneralSettings.Instance.Manager.activeLoader == null)
            {
                Debug.LogError("[VR Manager] Failed to initialize XR. No active loader found.");
                yield break;
            }

            // Start XR subsystems
            XRGeneralSettings.Instance.Manager.StartSubsystems();

            // Wait a frame for VR to fully initialize
            yield return new WaitForSeconds(0.5f);

            // Detect device
            DetectVRDevice();

            // Configure VR settings
            ConfigureVRSettings();

            IsVRReady = true;
            isVRActive = true;
            Debug.Log($"[VR Manager] VR initialized successfully. Device: {CurrentDevice}");

            OnVRInitialized?.Invoke();
        }

        /// <summary>
        /// Detect which VR headset is connected
        /// </summary>
        private void DetectVRDevice()
        {
            string deviceName = XRSettings.loadedDeviceName.ToLower();
            detectedDevice = XRSettings.loadedDeviceName;

            Debug.Log($"[VR Manager] Detected device: {deviceName}");

            if (deviceName.Contains("oculus") || deviceName.Contains("meta"))
            {
                // Check model via device model string
                string model = SystemInfo.deviceModel.ToLower();

                if (model.Contains("quest 3"))
                    CurrentDevice = VRDeviceType.OculusQuest3;
                else if (model.Contains("quest 2"))
                    CurrentDevice = VRDeviceType.OculusQuest2;
                else
                    CurrentDevice = VRDeviceType.OculusQuest;
            }
            else if (deviceName.Contains("pico"))
            {
                string model = SystemInfo.deviceModel.ToLower();

                if (model.Contains("pico 4"))
                    CurrentDevice = VRDeviceType.Pico4;
                else if (model.Contains("neo 3"))
                    CurrentDevice = VRDeviceType.PicoNeo3;
                else
                    CurrentDevice = VRDeviceType.Unknown;
            }
            else if (deviceName.Contains("vive"))
            {
                CurrentDevice = VRDeviceType.HTCVive;
            }
            else if (deviceName.Contains("index"))
            {
                CurrentDevice = VRDeviceType.ValveIndex;
            }
            else
            {
                CurrentDevice = VRDeviceType.Other;
            }
        }

        /// <summary>
        /// Configure VR-specific rendering and performance settings
        /// </summary>
        private void ConfigureVRSettings()
        {
            // Set target frame rate
            Application.targetFrameRate = (int)targetFrameRate;

            // Configure eye texture resolution (affects visual quality and performance)
            XRSettings.eyeTextureResolutionScale = eyeTextureResolutionScale;

            // Optimize for VR
            QualitySettings.vSyncCount = 0; // VSync is handled by VR runtime
            QualitySettings.maxQueuedFrames = 0; // Reduce latency

            // Device-specific optimizations
            switch (CurrentDevice)
            {
                case VRDeviceType.OculusQuest:
                case VRDeviceType.OculusQuest2:
                    // Quest 2: Mobile GPU, optimize for performance
                    XRSettings.eyeTextureResolutionScale = 1.0f;
                    QualitySettings.shadows = ShadowQuality.Disable;
                    break;

                case VRDeviceType.OculusQuest3:
                    // Quest 3: More powerful, can handle higher quality
                    XRSettings.eyeTextureResolutionScale = 1.2f;
                    QualitySettings.shadows = ShadowQuality.HardOnly;
                    break;

                case VRDeviceType.Pico4:
                    // Pico 4: Similar to Quest 2
                    XRSettings.eyeTextureResolutionScale = 1.0f;
                    QualitySettings.shadows = ShadowQuality.Disable;
                    break;

                case VRDeviceType.ValveIndex:
                case VRDeviceType.HTCVive:
                    // PC VR: Can handle higher quality
                    XRSettings.eyeTextureResolutionScale = 1.4f;
                    QualitySettings.shadows = ShadowQuality.All;
                    break;
            }

            Debug.Log($"[VR Manager] VR settings configured for {CurrentDevice}");
        }

        /// <summary>
        /// Get current VR refresh rate
        /// </summary>
        public float GetRefreshRate()
        {
            return XRDevice.refreshRate;
        }

        /// <summary>
        /// Check if VR headset is currently being worn
        /// </summary>
        public bool IsHeadsetOn()
        {
            return XRDevice.userPresence == UserPresenceState.Present;
        }

        /// <summary>
        /// Recenter VR tracking (useful for theater seating position)
        /// </summary>
        public void RecenterView()
        {
            InputTracking.Recenter();
            Debug.Log("[VR Manager] VR view recentered");
        }

        /// <summary>
        /// Get list of connected VR input devices
        /// </summary>
        public List<InputDevice> GetInputDevices()
        {
            List<InputDevice> devices = new List<InputDevice>();
            InputDevices.GetDevices(devices);
            return devices;
        }

        private void OnApplicationQuit()
        {
            StopVR();
        }

        /// <summary>
        /// Stop VR subsystems
        /// </summary>
        public void StopVR()
        {
            if (XRGeneralSettings.Instance != null && XRGeneralSettings.Instance.Manager != null)
            {
                XRGeneralSettings.Instance.Manager.StopSubsystems();
                XRGeneralSettings.Instance.Manager.DeinitializeLoader();
                Debug.Log("[VR Manager] VR subsystems stopped");
            }

            isVRActive = false;
            IsVRReady = false;
            OnVRDisconnected?.Invoke();
        }

        private void Update()
        {
            // Monitor VR connection status
            if (IsVRReady && !XRDevice.isPresent)
            {
                Debug.LogWarning("[VR Manager] VR device disconnected!");
                OnVRDisconnected?.Invoke();
                IsVRReady = false;
            }
        }

        /// <summary>
        /// Get device-specific performance tier (for adaptive quality)
        /// </summary>
        public enum PerformanceTier
        {
            Low,    // Quest 1, Pico Neo 3
            Medium, // Quest 2, Pico 4
            High,   // Quest 3
            Ultra   // PC VR (Index, Vive Pro)
        }

        public PerformanceTier GetPerformanceTier()
        {
            switch (CurrentDevice)
            {
                case VRDeviceType.OculusQuest:
                case VRDeviceType.PicoNeo3:
                    return PerformanceTier.Low;

                case VRDeviceType.OculusQuest2:
                case VRDeviceType.Pico4:
                    return PerformanceTier.Medium;

                case VRDeviceType.OculusQuest3:
                    return PerformanceTier.High;

                case VRDeviceType.ValveIndex:
                case VRDeviceType.HTCVive:
                    return PerformanceTier.Ultra;

                default:
                    return PerformanceTier.Medium;
            }
        }
    }
}
