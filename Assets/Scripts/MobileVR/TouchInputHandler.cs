using UnityEngine;

namespace VRMovieTheater.MobileVR
{
    /// <summary>
    /// Handles touch input on mobile screen
    /// Allows tapping screen to trigger gaze selection
    /// Perfect for JioDive and Cardboard where user can tap the screen or use magnetic trigger
    /// </summary>
    public class TouchInputHandler : MonoBehaviour
    {
        public static TouchInputHandler Instance { get; private set; }

        [Header("Touch Settings")]
        [SerializeField] private bool enableTouchInput = true;
        [SerializeField] private float tapThreshold = 0.2f; // Max time for a tap
        [SerializeField] private float doubleTapThreshold = 0.3f;

        [Header("Magnetic Trigger (Cardboard)")]
        [SerializeField] private bool enableMagneticTrigger = true;

        [Header("Debug")]
        [SerializeField] private bool showTouchDebug = false;

        // Touch tracking
        private float touchStartTime = 0f;
        private Vector2 touchStartPosition = Vector2.zero;
        private int consecutiveTaps = 0;
        private float lastTapTime = 0f;

        // Events
        public event System.Action OnSingleTap;
        public event System.Action OnDoubleTap;
        public event System.Action OnLongPress;
        public event System.Action OnSwipeLeft;
        public event System.Action OnSwipeRight;
        public event System.Action OnSwipeUp;
        public event System.Action OnSwipeDown;
        public event System.Action OnMagneticTrigger;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (!enableTouchInput) return;

            ProcessTouchInput();
            CheckMagneticTrigger();
        }

        /// <summary>
        /// Process touch screen input
        /// </summary>
        private void ProcessTouchInput()
        {
            // Mouse input for Unity Editor testing
            #if UNITY_EDITOR
            ProcessMouseInput();
            #else
            ProcessMobileTouchInput();
            #endif
        }

        /// <summary>
        /// Process mobile touch input
        /// </summary>
        private void ProcessMobileTouchInput()
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        OnTouchBegan(touch.position);
                        break;

                    case TouchPhase.Moved:
                        OnTouchMoved(touch.position);
                        break;

                    case TouchPhase.Ended:
                        OnTouchEnded(touch.position);
                        break;

                    case TouchPhase.Canceled:
                        OnTouchCanceled();
                        break;
                }
            }
        }

        /// <summary>
        /// Process mouse input (for Editor testing)
        /// </summary>
        private void ProcessMouseInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                OnTouchBegan(Input.mousePosition);
            }
            else if (Input.GetMouseButton(0))
            {
                OnTouchMoved(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                OnTouchEnded(Input.mousePosition);
            }
        }

        /// <summary>
        /// Handle touch begin
        /// </summary>
        private void OnTouchBegan(Vector2 position)
        {
            touchStartTime = Time.time;
            touchStartPosition = position;

            if (showTouchDebug)
            {
                Debug.Log($"[Touch Input] Touch began at {position}");
            }
        }

        /// <summary>
        /// Handle touch moved
        /// </summary>
        private void OnTouchMoved(Vector2 position)
        {
            // Could implement swipe detection here
            float distance = Vector2.Distance(touchStartPosition, position);

            if (showTouchDebug)
            {
                Debug.Log($"[Touch Input] Touch moved {distance} pixels");
            }
        }

        /// <summary>
        /// Handle touch end
        /// </summary>
        private void OnTouchEnded(Vector2 position)
        {
            float touchDuration = Time.time - touchStartTime;
            float distance = Vector2.Distance(touchStartPosition, position);

            if (showTouchDebug)
            {
                Debug.Log($"[Touch Input] Touch ended. Duration: {touchDuration}s, Distance: {distance}px");
            }

            // Determine gesture type
            if (distance < 50f) // Minimal movement = tap or long press
            {
                if (touchDuration < tapThreshold)
                {
                    HandleTap();
                }
                else if (touchDuration > 1f)
                {
                    HandleLongPress();
                }
            }
            else // Significant movement = swipe
            {
                HandleSwipe(touchStartPosition, position);
            }
        }

        /// <summary>
        /// Handle touch canceled
        /// </summary>
        private void OnTouchCanceled()
        {
            touchStartTime = 0f;
            touchStartPosition = Vector2.zero;
        }

        /// <summary>
        /// Handle tap gesture
        /// </summary>
        private void HandleTap()
        {
            float timeSinceLastTap = Time.time - lastTapTime;

            if (timeSinceLastTap < doubleTapThreshold)
            {
                // Double tap
                consecutiveTaps++;
                if (consecutiveTaps >= 1)
                {
                    OnDoubleTap?.Invoke();
                    consecutiveTaps = 0;

                    if (showTouchDebug)
                    {
                        Debug.Log("[Touch Input] Double tap detected");
                    }
                }
            }
            else
            {
                // Single tap
                OnSingleTap?.Invoke();
                consecutiveTaps = 0;

                // Trigger gaze selection
                if (GazeInputController.Instance != null)
                {
                    GazeInputController.Instance.TriggerGazeActivation();
                }

                if (showTouchDebug)
                {
                    Debug.Log("[Touch Input] Single tap detected");
                }
            }

            lastTapTime = Time.time;
        }

        /// <summary>
        /// Handle long press gesture
        /// </summary>
        private void HandleLongPress()
        {
            OnLongPress?.Invoke();

            if (showTouchDebug)
            {
                Debug.Log("[Touch Input] Long press detected");
            }
        }

        /// <summary>
        /// Handle swipe gesture
        /// </summary>
        private void HandleSwipe(Vector2 start, Vector2 end)
        {
            Vector2 swipeVector = end - start;
            swipeVector.Normalize();

            // Determine swipe direction
            float angle = Mathf.Atan2(swipeVector.y, swipeVector.x) * Mathf.Rad2Deg;

            if (Mathf.Abs(angle) < 45f)
            {
                // Swipe right
                OnSwipeRight?.Invoke();
                if (showTouchDebug) Debug.Log("[Touch Input] Swipe right");
            }
            else if (Mathf.Abs(angle) > 135f)
            {
                // Swipe left
                OnSwipeLeft?.Invoke();
                if (showTouchDebug) Debug.Log("[Touch Input] Swipe left");
            }
            else if (angle > 0)
            {
                // Swipe up
                OnSwipeUp?.Invoke();
                if (showTouchDebug) Debug.Log("[Touch Input] Swipe up");
            }
            else
            {
                // Swipe down
                OnSwipeDown?.Invoke();
                if (showTouchDebug) Debug.Log("[Touch Input] Swipe down");
            }
        }

        /// <summary>
        /// Check for magnetic trigger (Cardboard button)
        /// </summary>
        private void CheckMagneticTrigger()
        {
            if (!enableMagneticTrigger) return;

            // Check for specific key codes that represent Cardboard magnetic trigger
            // Different devices may use different keys
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.JoystickButton0))
            {
                OnMagneticTrigger?.Invoke();

                // Trigger gaze selection
                if (GazeInputController.Instance != null)
                {
                    GazeInputController.Instance.TriggerGazeActivation();
                }

                if (showTouchDebug)
                {
                    Debug.Log("[Touch Input] Magnetic trigger activated");
                }
            }
        }

        /// <summary>
        /// Enable/disable touch input
        /// </summary>
        public void SetTouchEnabled(bool enabled)
        {
            enableTouchInput = enabled;
        }

        /// <summary>
        /// Show/hide touch debug
        /// </summary>
        public void SetDebugMode(bool debug)
        {
            showTouchDebug = debug;
        }
    }
}
