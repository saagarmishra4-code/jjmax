using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;

namespace VRMovieTheater.VR
{
    /// <summary>
    /// Handles VR controller input for both hand controllers and gaze-based interaction
    /// Supports Oculus Touch, Pico controllers, and other XR input devices
    /// </summary>
    public class VRInputController : MonoBehaviour
    {
        public static VRInputController Instance { get; private set; }

        [Header("Controller References")]
        [SerializeField] private XRRayInteractor leftHandRay;
        [SerializeField] private XRRayInteractor rightHandRay;
        [SerializeField] private LineRenderer leftHandLine;
        [SerializeField] private LineRenderer rightHandLine;

        [Header("Input Settings")]
        [SerializeField] private bool enableGazeControl = true;
        [SerializeField] private float gazeActivationTime = 2f;
        [SerializeField] private LayerMask interactableLayer;

        [Header("Haptic Feedback")]
        [SerializeField] private float hapticIntensity = 0.5f;
        [SerializeField] private float hapticDuration = 0.1f;

        // Input devices
        private InputDevice leftController;
        private InputDevice rightController;
        private InputDevice headset;

        // Gaze control
        private GameObject currentGazeTarget;
        private float gazeTimer = 0f;

        // Events
        public event System.Action<bool> OnMenuButtonPressed;
        public event System.Action<Vector2> OnThumbstickMoved;
        public event System.Action OnTriggerPressed;
        public event System.Action OnGripPressed;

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
            InitializeInputDevices();
            SetupRayInteractors();
        }

        /// <summary>
        /// Initialize VR input devices (controllers and headset)
        /// </summary>
        private void InitializeInputDevices()
        {
            List<InputDevice> devices = new List<InputDevice>();

            // Get left controller
            InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
            if (devices.Count > 0)
            {
                leftController = devices[0];
                Debug.Log($"[VR Input] Left controller connected: {leftController.name}");
            }

            // Get right controller
            devices.Clear();
            InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
            if (devices.Count > 0)
            {
                rightController = devices[0];
                Debug.Log($"[VR Input] Right controller connected: {rightController.name}");
            }

            // Get headset
            devices.Clear();
            InputDevices.GetDevicesAtXRNode(XRNode.Head, devices);
            if (devices.Count > 0)
            {
                headset = devices[0];
                Debug.Log($"[VR Input] Headset connected: {headset.name}");
            }
        }

        /// <summary>
        /// Setup ray interactors for pointing at UI elements
        /// </summary>
        private void SetupRayInteractors()
        {
            if (leftHandLine != null)
            {
                leftHandLine.startWidth = 0.005f;
                leftHandLine.endWidth = 0.005f;
                leftHandLine.material = new Material(Shader.Find("Sprites/Default"));
                leftHandLine.startColor = new Color(1f, 1f, 1f, 0.5f);
                leftHandLine.endColor = new Color(1f, 1f, 1f, 0.1f);
            }

            if (rightHandLine != null)
            {
                rightHandLine.startWidth = 0.005f;
                rightHandLine.endWidth = 0.005f;
                rightHandLine.material = new Material(Shader.Find("Sprites/Default"));
                rightHandLine.startColor = new Color(1f, 1f, 1f, 0.5f);
                rightHandLine.endColor = new Color(1f, 1f, 1f, 0.1f);
            }
        }

        private void Update()
        {
            // Check for device connection changes
            if (!leftController.isValid || !rightController.isValid)
            {
                InitializeInputDevices();
            }

            // Process controller input
            ProcessLeftControllerInput();
            ProcessRightControllerInput();

            // Process gaze control if enabled
            if (enableGazeControl)
            {
                ProcessGazeInput();
            }

            // Update ray visuals
            UpdateRayVisuals();
        }

        /// <summary>
        /// Process left controller button input
        /// </summary>
        private void ProcessLeftControllerInput()
        {
            if (!leftController.isValid) return;

            // Thumbstick input (for UI navigation)
            if (leftController.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 thumbstick))
            {
                if (thumbstick.magnitude > 0.1f)
                {
                    OnThumbstickMoved?.Invoke(thumbstick);
                }
            }

            // Menu button (for opening/closing menus)
            if (leftController.TryGetFeatureValue(CommonUsages.menuButton, out bool menuButton))
            {
                if (menuButton)
                {
                    OnMenuButtonPressed?.Invoke(true);
                }
            }

            // Grip button
            if (leftController.TryGetFeatureValue(CommonUsages.gripButton, out bool gripButton))
            {
                if (gripButton)
                {
                    OnGripPressed?.Invoke();
                }
            }
        }

        /// <summary>
        /// Process right controller button input
        /// </summary>
        private void ProcessRightControllerInput()
        {
            if (!rightController.isValid) return;

            // Trigger button (primary interaction)
            if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerButton))
            {
                if (triggerButton)
                {
                    OnTriggerPressed?.Invoke();
                }
            }

            // Thumbstick input
            if (rightController.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 thumbstick))
            {
                if (thumbstick.magnitude > 0.1f)
                {
                    OnThumbstickMoved?.Invoke(thumbstick);
                }
            }
        }

        /// <summary>
        /// Process gaze-based selection (for hands-free control)
        /// </summary>
        private void ProcessGazeInput()
        {
            Ray gazeRay = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(gazeRay, out hit, 10f, interactableLayer))
            {
                GameObject hitObject = hit.collider.gameObject;

                if (hitObject == currentGazeTarget)
                {
                    gazeTimer += Time.deltaTime;

                    if (gazeTimer >= gazeActivationTime)
                    {
                        // Activate the object being gazed at
                        ActivateGazeTarget(hitObject);
                        gazeTimer = 0f;
                    }
                }
                else
                {
                    currentGazeTarget = hitObject;
                    gazeTimer = 0f;
                }
            }
            else
            {
                currentGazeTarget = null;
                gazeTimer = 0f;
            }
        }

        /// <summary>
        /// Activate an object via gaze selection
        /// </summary>
        private void ActivateGazeTarget(GameObject target)
        {
            // Send message to the object or execute interface
            var interactable = target.GetComponent<IVRInteractable>();
            if (interactable != null)
            {
                interactable.OnGazeActivate();
            }

            TriggerHapticFeedback(rightController, hapticIntensity, hapticDuration);
        }

        /// <summary>
        /// Update visual representation of controller rays
        /// </summary>
        private void UpdateRayVisuals()
        {
            if (leftHandRay != null && leftHandLine != null)
            {
                UpdateRayLine(leftHandRay, leftHandLine);
            }

            if (rightHandRay != null && rightHandLine != null)
            {
                UpdateRayLine(rightHandRay, rightHandLine);
            }
        }

        private void UpdateRayLine(XRRayInteractor rayInteractor, LineRenderer lineRenderer)
        {
            if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
            {
                lineRenderer.SetPosition(0, rayInteractor.transform.position);
                lineRenderer.SetPosition(1, hit.point);
                lineRenderer.enabled = true;
            }
            else
            {
                lineRenderer.enabled = false;
            }
        }

        /// <summary>
        /// Trigger haptic feedback on a controller
        /// </summary>
        public void TriggerHapticFeedback(InputDevice device, float intensity = 0.5f, float duration = 0.1f)
        {
            if (device.isValid)
            {
                HapticCapabilities capabilities;
                if (device.TryGetHapticCapabilities(out capabilities))
                {
                    if (capabilities.supportsImpulse)
                    {
                        device.SendHapticImpulse(0, intensity, duration);
                    }
                }
            }
        }

        /// <summary>
        /// Get controller position
        /// </summary>
        public bool GetControllerPosition(XRNode node, out Vector3 position)
        {
            InputDevice device = node == XRNode.LeftHand ? leftController : rightController;
            return device.TryGetFeatureValue(CommonUsages.devicePosition, out position);
        }

        /// <summary>
        /// Get controller rotation
        /// </summary>
        public bool GetControllerRotation(XRNode node, out Quaternion rotation)
        {
            InputDevice device = node == XRNode.LeftHand ? leftController : rightController;
            return device.TryGetFeatureValue(CommonUsages.deviceRotation, out rotation);
        }

        /// <summary>
        /// Check if trigger is being held
        /// </summary>
        public float GetTriggerValue(XRNode node)
        {
            InputDevice device = node == XRNode.LeftHand ? leftController : rightController;
            device.TryGetFeatureValue(CommonUsages.trigger, out float value);
            return value;
        }

        /// <summary>
        /// Check if grip is being held
        /// </summary>
        public float GetGripValue(XRNode node)
        {
            InputDevice device = node == XRNode.LeftHand ? leftController : rightController;
            device.TryGetFeatureValue(CommonUsages.grip, out float value);
            return value;
        }
    }

    /// <summary>
    /// Interface for VR interactable objects
    /// </summary>
    public interface IVRInteractable
    {
        void OnGazeActivate();
        void OnControllerSelect();
        void OnControllerHover();
    }
}
