using UnityEngine;
using UnityEngine.XR;
using System.Collections;

namespace VRMovieTheater.MobileVR
{
    /// <summary>
    /// Mobile VR Manager for smartphone-based VR headsets (JioDive, Cardboard, etc.)
    /// Handles gyroscope-based head tracking and mobile VR initialization
    /// </summary>
    public class MobileVRManager : MonoBehaviour
    {
        public static MobileVRManager Instance { get; private set; }

        [Header("Mobile VR Settings")]
        [SerializeField] private bool enableGyroscope = true;
        [SerializeField] private float gyroSensitivity = 1.0f;
        [SerializeField] private bool enableCardboardMode = true;

        [Header("Display Settings")]
        [SerializeField] private bool splitScreenStereo = true;
        [SerializeField] private float stereoSeparation = 0.064f; // 64mm average IPD
        [SerializeField] private int targetFrameRate = 60;

        [Header("Device Info")]
        [SerializeField] private string deviceModel;
        [SerializeField] private bool gyroAvailable = false;

        // Camera references
        private Camera mainCamera;
        private Camera leftEyeCamera;
        private Camera rightEyeCamera;

        // Gyroscope
        private Gyroscope gyro;
        private Quaternion baseRotation;
        private bool isVRActive = false;

        // Device detection
        public enum MobileVRDevice
        {
            JioDive,
            GoogleCardboard,
            SamsungGearVR,
            DaydreamView,
            Generic
        }

        public MobileVRDevice CurrentDevice { get; private set; } = MobileVRDevice.Generic;

        // Events
        public event System.Action OnVRInitialized;
        public event System.Action OnVRFailed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            StartCoroutine(InitializeMobileVR());
        }

        /// <summary>
        /// Initialize mobile VR system
        /// </summary>
        private IEnumerator InitializeMobileVR()
        {
            Debug.Log("[Mobile VR] Initializing mobile VR for phone-based headset...");

            // Detect device
            DetectDevice();

            // Configure display
            ConfigureDisplay();

            // Initialize gyroscope
            if (enableGyroscope)
            {
                InitializeGyroscope();
            }

            // Setup stereo cameras
            if (splitScreenStereo)
            {
                SetupStereoCameras();
            }

            yield return new WaitForSeconds(0.5f);

            isVRActive = true;
            Debug.Log($"[Mobile VR] Initialized for {CurrentDevice}");

            OnVRInitialized?.Invoke();
        }

        /// <summary>
        /// Detect which mobile VR device is being used
        /// </summary>
        private void DetectDevice()
        {
            deviceModel = SystemInfo.deviceModel;
            Debug.Log($"[Mobile VR] Device: {deviceModel}");

            // Simple detection based on device model
            string model = deviceModel.ToLower();

            if (model.Contains("jio"))
                CurrentDevice = MobileVRDevice.JioDive;
            else if (model.Contains("samsung"))
                CurrentDevice = MobileVRDevice.SamsungGearVR;
            else if (model.Contains("google"))
                CurrentDevice = MobileVRDevice.GoogleCardboard;
            else
                CurrentDevice = MobileVRDevice.Generic;
        }

        /// <summary>
        /// Configure display settings for VR
        /// </summary>
        private void ConfigureDisplay()
        {
            // Set target frame rate
            Application.targetFrameRate = targetFrameRate;

            // Disable screen dimming
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            // Lock to landscape orientation
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            Screen.autorotateToPortrait = false;

            // Set full screen
            Screen.fullScreen = true;

            Debug.Log($"[Mobile VR] Display configured: {Screen.width}x{Screen.height} @ {targetFrameRate}fps");
        }

        /// <summary>
        /// Initialize gyroscope for head tracking
        /// </summary>
        private void InitializeGyroscope()
        {
            if (SystemInfo.supportsGyroscope)
            {
                gyro = Input.gyro;
                gyro.enabled = true;
                gyro.updateInterval = 0.0167f; // ~60Hz

                // Store base rotation
                baseRotation = Quaternion.Euler(90f, 0f, 0f);

                gyroAvailable = true;
                Debug.Log("[Mobile VR] Gyroscope initialized");
            }
            else
            {
                Debug.LogWarning("[Mobile VR] Gyroscope not available on this device!");
                gyroAvailable = false;
                OnVRFailed?.Invoke();
            }
        }

        /// <summary>
        /// Setup stereo cameras for split-screen VR
        /// </summary>
        private void SetupStereoCameras()
        {
            // Find main camera
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("[Mobile VR] No main camera found!");
                return;
            }

            // Create left eye camera
            GameObject leftEyeObj = new GameObject("LeftEyeCamera");
            leftEyeObj.transform.SetParent(mainCamera.transform);
            leftEyeObj.transform.localPosition = new Vector3(-stereoSeparation / 2f, 0, 0);
            leftEyeObj.transform.localRotation = Quaternion.identity;

            leftEyeCamera = leftEyeObj.AddComponent<Camera>();
            leftEyeCamera.CopyFrom(mainCamera);
            leftEyeCamera.rect = new Rect(0, 0, 0.5f, 1); // Left half of screen
            leftEyeCamera.depth = mainCamera.depth + 1;

            // Create right eye camera
            GameObject rightEyeObj = new GameObject("RightEyeCamera");
            rightEyeObj.transform.SetParent(mainCamera.transform);
            rightEyeObj.transform.localPosition = new Vector3(stereoSeparation / 2f, 0, 0);
            rightEyeObj.transform.localRotation = Quaternion.identity;

            rightEyeCamera = rightEyeObj.AddComponent<Camera>();
            rightEyeCamera.CopyFrom(mainCamera);
            rightEyeCamera.rect = new Rect(0.5f, 0, 0.5f, 1); // Right half of screen
            rightEyeCamera.depth = mainCamera.depth + 2;

            // Disable main camera rendering
            mainCamera.enabled = false;

            Debug.Log("[Mobile VR] Stereo cameras setup complete");
        }

        private void Update()
        {
            if (isVRActive && gyroAvailable && enableGyroscope)
            {
                ApplyGyroRotation();
            }
        }

        /// <summary>
        /// Apply gyroscope rotation to camera
        /// </summary>
        private void ApplyGyroRotation()
        {
            if (gyro == null || !gyro.enabled) return;

            // Get gyro rotation
            Quaternion gyroRotation = new Quaternion(
                gyro.attitude.x,
                gyro.attitude.y,
                -gyro.attitude.z,
                -gyro.attitude.w
            );

            // Apply base rotation and sensitivity
            Quaternion rotation = baseRotation * gyroRotation;

            if (mainCamera != null)
            {
                mainCamera.transform.localRotation = Quaternion.Slerp(
                    mainCamera.transform.localRotation,
                    rotation,
                    gyroSensitivity
                );
            }
        }

        /// <summary>
        /// Recenter view (reset gyroscope)
        /// </summary>
        public void RecenterView()
        {
            if (mainCamera != null)
            {
                mainCamera.transform.localRotation = Quaternion.identity;
                baseRotation = Quaternion.Euler(90f, 0f, 0f);
            }
            Debug.Log("[Mobile VR] View recentered");
        }

        /// <summary>
        /// Toggle stereo mode on/off
        /// </summary>
        public void ToggleStereoMode(bool enable)
        {
            splitScreenStereo = enable;

            if (enable)
            {
                if (leftEyeCamera != null) leftEyeCamera.enabled = true;
                if (rightEyeCamera != null) rightEyeCamera.enabled = true;
                if (mainCamera != null) mainCamera.enabled = false;
            }
            else
            {
                if (leftEyeCamera != null) leftEyeCamera.enabled = false;
                if (rightEyeCamera != null) rightEyeCamera.enabled = false;
                if (mainCamera != null) mainCamera.enabled = true;
            }

            Debug.Log($"[Mobile VR] Stereo mode: {(enable ? "ON" : "OFF")}");
        }

        /// <summary>
        /// Adjust stereo separation (IPD)
        /// </summary>
        public void SetStereoSeparation(float separation)
        {
            stereoSeparation = separation;

            if (leftEyeCamera != null)
            {
                leftEyeCamera.transform.localPosition = new Vector3(-separation / 2f, 0, 0);
            }

            if (rightEyeCamera != null)
            {
                rightEyeCamera.transform.localPosition = new Vector3(separation / 2f, 0, 0);
            }

            Debug.Log($"[Mobile VR] IPD set to: {separation * 1000}mm");
        }

        /// <summary>
        /// Check if VR is active
        /// </summary>
        public bool IsVRActive() => isVRActive;

        /// <summary>
        /// Check if gyroscope is available
        /// </summary>
        public bool IsGyroAvailable() => gyroAvailable;

        /// <summary>
        /// Get current device model
        /// </summary>
        public string GetDeviceModel() => deviceModel;

        /// <summary>
        /// Set gyroscope sensitivity
        /// </summary>
        public void SetGyroSensitivity(float sensitivity)
        {
            gyroSensitivity = Mathf.Clamp(sensitivity, 0.1f, 2.0f);
        }

        private void OnApplicationPause(bool pause)
        {
            if (!pause && gyro != null)
            {
                // Re-enable gyroscope when app resumes
                gyro.enabled = true;
            }
        }

        private void OnDestroy()
        {
            // Re-enable screen dimming
            Screen.sleepTimeout = SleepTimeout.SystemSetting;

            // Disable gyroscope
            if (gyro != null)
            {
                gyro.enabled = false;
            }
        }
    }
}
