using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace VRMovieTheater.MobileVR
{
    /// <summary>
    /// Gaze-based input controller for mobile VR
    /// Allows interaction with UI using head gaze (looking at buttons)
    /// Perfect for JioDive and Cardboard where there are no controllers
    /// </summary>
    public class GazeInputController : MonoBehaviour
    {
        public static GazeInputController Instance { get; private set; }

        [Header("Gaze Settings")]
        [SerializeField] private float gazeActivationTime = 2f;
        [SerializeField] private float maxGazeDistance = 10f;
        [SerializeField] private LayerMask interactableLayer;

        [Header("Visual Feedback")]
        [SerializeField] private GameObject gazeReticle;
        [SerializeField] private Image gazeProgressIndicator;
        [SerializeField] private Color progressColor = Color.white;
        [SerializeField] private float reticleDistance = 2f;

        [Header("Audio Feedback")]
        [SerializeField] private AudioClip gazeStartSound;
        [SerializeField] private AudioClip gazeSelectSound;
        [SerializeField] private AudioSource audioSource;

        // Gaze tracking
        private GameObject currentGazeTarget;
        private float currentGazeTime = 0f;
        private bool isGazing = false;

        // Camera
        private Camera vrCamera;

        // Events
        public event System.Action<GameObject> OnGazeEnter;
        public event System.Action<GameObject> OnGazeExit;
        public event System.Action<GameObject> OnGazeSelect;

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
            vrCamera = Camera.main;

            if (vrCamera == null)
            {
                Debug.LogError("[Gaze Input] No main camera found!");
                return;
            }

            SetupGazeReticle();
            SetupAudioSource();
        }

        /// <summary>
        /// Setup gaze reticle (crosshair in center of view)
        /// </summary>
        private void SetupGazeReticle()
        {
            if (gazeReticle == null)
            {
                // Create simple reticle
                gazeReticle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                gazeReticle.name = "GazeReticle";
                gazeReticle.transform.localScale = Vector3.one * 0.05f;

                // Make it unlit and transparent
                Renderer renderer = gazeReticle.GetComponent<Renderer>();
                Material mat = new Material(Shader.Find("Unlit/Color"));
                mat.color = new Color(1, 1, 1, 0.5f);
                renderer.material = mat;

                // Remove collider
                Destroy(gazeReticle.GetComponent<Collider>());
            }

            // Setup progress indicator
            if (gazeProgressIndicator == null && gazeReticle != null)
            {
                // Create canvas for progress ring
                GameObject canvasObj = new GameObject("ProgressCanvas");
                canvasObj.transform.SetParent(gazeReticle.transform);
                canvasObj.transform.localPosition = Vector3.zero;
                canvasObj.transform.localScale = Vector3.one * 0.01f;

                Canvas canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;

                // Create progress image
                GameObject progressObj = new GameObject("ProgressIndicator");
                progressObj.transform.SetParent(canvasObj.transform);

                gazeProgressIndicator = progressObj.AddComponent<Image>();
                gazeProgressIndicator.type = Image.Type.Filled;
                gazeProgressIndicator.fillMethod = Image.FillMethod.Radial360;
                gazeProgressIndicator.fillOrigin = (int)Image.Origin360.Top;
                gazeProgressIndicator.fillAmount = 0;
                gazeProgressIndicator.color = progressColor;

                RectTransform rect = progressObj.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(100, 100);
                rect.localPosition = Vector3.zero;
            }
        }

        /// <summary>
        /// Setup audio source for feedback
        /// </summary>
        private void SetupAudioSource()
        {
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0; // 2D sound
            }
        }

        private void Update()
        {
            UpdateGazeReticlePosition();
            ProcessGazeInput();
        }

        /// <summary>
        /// Update reticle position to always be in front of camera
        /// </summary>
        private void UpdateGazeReticlePosition()
        {
            if (gazeReticle != null && vrCamera != null)
            {
                Vector3 forward = vrCamera.transform.forward;
                gazeReticle.transform.position = vrCamera.transform.position + forward * reticleDistance;
                gazeReticle.transform.rotation = Quaternion.LookRotation(forward);
            }
        }

        /// <summary>
        /// Process gaze input by raycasting from camera
        /// </summary>
        private void ProcessGazeInput()
        {
            if (vrCamera == null) return;

            Ray gazeRay = new Ray(vrCamera.transform.position, vrCamera.transform.forward);
            RaycastHit hit;

            // Check what we're looking at
            if (Physics.Raycast(gazeRay, out hit, maxGazeDistance, interactableLayer))
            {
                GameObject hitObject = hit.collider.gameObject;

                // New object being gazed at
                if (hitObject != currentGazeTarget)
                {
                    // Exit previous target
                    if (currentGazeTarget != null)
                    {
                        OnGazeExitTarget();
                    }

                    // Enter new target
                    currentGazeTarget = hitObject;
                    currentGazeTime = 0f;
                    isGazing = true;

                    OnGazeEnter?.Invoke(hitObject);
                    PlaySound(gazeStartSound);

                    // Highlight if it's a button
                    HighlightButton(hitObject, true);
                }
                else
                {
                    // Continue gazing at same object
                    currentGazeTime += Time.deltaTime;

                    // Update progress indicator
                    if (gazeProgressIndicator != null)
                    {
                        gazeProgressIndicator.fillAmount = currentGazeTime / gazeActivationTime;
                    }

                    // Activate after gaze time threshold
                    if (currentGazeTime >= gazeActivationTime)
                    {
                        ActivateGazeTarget(hitObject);
                        currentGazeTime = 0f;
                    }
                }
            }
            else
            {
                // Not looking at anything
                if (currentGazeTarget != null)
                {
                    OnGazeExitTarget();
                }
            }
        }

        /// <summary>
        /// Handle exiting from a gaze target
        /// </summary>
        private void OnGazeExitTarget()
        {
            OnGazeExit?.Invoke(currentGazeTarget);
            HighlightButton(currentGazeTarget, false);

            currentGazeTarget = null;
            currentGazeTime = 0f;
            isGazing = false;

            if (gazeProgressIndicator != null)
            {
                gazeProgressIndicator.fillAmount = 0;
            }
        }

        /// <summary>
        /// Activate the gazed object (click it)
        /// </summary>
        private void ActivateGazeTarget(GameObject target)
        {
            OnGazeSelect?.Invoke(target);
            PlaySound(gazeSelectSound);

            // Try to click button if it is one
            Button button = target.GetComponent<Button>();
            if (button != null && button.interactable)
            {
                button.onClick.Invoke();
                Debug.Log($"[Gaze Input] Activated button: {target.name}");
            }

            // Check for custom interactable interface
            IGazeInteractable interactable = target.GetComponent<IGazeInteractable>();
            if (interactable != null)
            {
                interactable.OnGazeActivate();
            }

            // Visual feedback
            FlashReticle();
        }

        /// <summary>
        /// Highlight button when gazed at
        /// </summary>
        private void HighlightButton(GameObject target, bool highlight)
        {
            Button button = target.GetComponent<Button>();
            if (button != null)
            {
                ColorBlock colors = button.colors;
                button.targetGraphic.color = highlight ? colors.highlightedColor : colors.normalColor;
            }
        }

        /// <summary>
        /// Flash reticle for feedback
        /// </summary>
        private void FlashReticle()
        {
            if (gazeReticle != null)
            {
                StartCoroutine(FlashReticleCoroutine());
            }
        }

        private System.Collections.IEnumerator FlashReticleCoroutine()
        {
            Renderer renderer = gazeReticle.GetComponent<Renderer>();
            if (renderer != null)
            {
                Color original = renderer.material.color;
                renderer.material.color = Color.green;
                yield return new WaitForSeconds(0.1f);
                renderer.material.color = original;
            }
        }

        /// <summary>
        /// Play audio feedback
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// Manual trigger activation (for physical button/touch)
        /// </summary>
        public void TriggerGazeActivation()
        {
            if (currentGazeTarget != null)
            {
                ActivateGazeTarget(currentGazeTarget);
            }
        }

        /// <summary>
        /// Enable/disable gaze input
        /// </summary>
        public void SetGazeEnabled(bool enabled)
        {
            this.enabled = enabled;

            if (gazeReticle != null)
            {
                gazeReticle.SetActive(enabled);
            }
        }

        /// <summary>
        /// Set gaze activation time
        /// </summary>
        public void SetActivationTime(float time)
        {
            gazeActivationTime = Mathf.Max(0.5f, time);
        }

        /// <summary>
        /// Get current gaze target
        /// </summary>
        public GameObject GetCurrentGazeTarget() => currentGazeTarget;

        /// <summary>
        /// Check if currently gazing at something
        /// </summary>
        public bool IsGazing() => isGazing;
    }

    /// <summary>
    /// Interface for objects that can be activated by gaze
    /// </summary>
    public interface IGazeInteractable
    {
        void OnGazeActivate();
    }
}
