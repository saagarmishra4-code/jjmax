using UnityEngine;
using UnityEditor;
using VRMovieTheater.Core;
using VRMovieTheater.Video;
using VRMovieTheater.Environment;
using VRMovieTheater.Audio;
using VRMovieTheater.UI;
using VRMovieTheater.VR;

namespace VRMovieTheater.Editor
{
    /// <summary>
    /// Unity Editor wizard to automatically setup VR Movie Theater scene
    /// Helps developers quickly create a functional theater scene
    /// </summary>
    public class VRTheaterSetupWizard : EditorWindow
    {
        private string theaterName = "My VR Theater";
        private bool createFloor = true;
        private bool createWalls = true;
        private bool createScreen = true;
        private bool createSeats = true;
        private bool createLighting = true;
        private bool createAudio = true;
        private bool createUI = true;
        private int numberOfSeats = 3;

        [MenuItem("VR Movie Theater/Setup Wizard")]
        public static void ShowWindow()
        {
            VRTheaterSetupWizard window = GetWindow<VRTheaterSetupWizard>("VR Theater Setup");
            window.minSize = new Vector2(400, 500);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("VR Movie Theater Setup Wizard", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "This wizard will automatically create a complete VR theater scene with all necessary components.",
                MessageType.Info
            );

            GUILayout.Space(20);

            // Theater Configuration
            GUILayout.Label("Theater Configuration", EditorStyles.boldLabel);
            theaterName = EditorGUILayout.TextField("Theater Name", theaterName);

            GUILayout.Space(10);

            // Components to Create
            GUILayout.Label("Components to Create", EditorStyles.boldLabel);
            createFloor = EditorGUILayout.Toggle("Theater Floor", createFloor);
            createWalls = EditorGUILayout.Toggle("Theater Walls", createWalls);
            createScreen = EditorGUILayout.Toggle("Movie Screen", createScreen);
            createSeats = EditorGUILayout.Toggle("Seating Positions", createSeats);
            createLighting = EditorGUILayout.Toggle("Lighting System", createLighting);
            createAudio = EditorGUILayout.Toggle("Audio System", createAudio);
            createUI = EditorGUILayout.Toggle("VR UI", createUI);

            if (createSeats)
            {
                numberOfSeats = EditorGUILayout.IntSlider("Number of Seats", numberOfSeats, 1, 10);
            }

            GUILayout.Space(20);

            // Action Buttons
            if (GUILayout.Button("Create Theater Scene", GUILayout.Height(40)))
            {
                CreateTheaterScene();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Setup XR Rig Only", GUILayout.Height(30)))
            {
                SetupXRRig();
            }

            if (GUILayout.Button("Setup Managers Only", GUILayout.Height(30)))
            {
                SetupManagers();
            }

            GUILayout.Space(20);

            EditorGUILayout.HelpBox(
                "Make sure you have XR Interaction Toolkit installed before proceeding.",
                MessageType.Warning
            );
        }

        /// <summary>
        /// Create complete theater scene
        /// </summary>
        private void CreateTheaterScene()
        {
            Debug.Log("[Setup Wizard] Creating VR Theater scene...");

            // Create parent object
            GameObject theater = new GameObject(theaterName);
            theater.transform.position = Vector3.zero;

            // Setup components
            if (createFloor) CreateFloor(theater.transform);
            if (createWalls) CreateWalls(theater.transform);
            if (createScreen) CreateScreen(theater.transform);
            if (createSeats) CreateSeats(theater.transform);
            if (createLighting) CreateLighting(theater.transform);

            // Setup XR
            SetupXRRig();

            // Setup managers
            SetupManagers();

            if (createAudio) SetupAudio();
            if (createUI) SetupVRUI();

            Debug.Log("[Setup Wizard] VR Theater scene created successfully!");
            EditorUtility.DisplayDialog("Success", "VR Theater scene created successfully!", "OK");
        }

        /// <summary>
        /// Create theater floor
        /// </summary>
        private void CreateFloor(Transform parent)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "TheaterFloor";
            floor.transform.SetParent(parent);
            floor.transform.position = new Vector3(0, 0, 0);
            floor.transform.localScale = new Vector3(20, 0.1f, 30);

            // Set material
            Material floorMat = new Material(Shader.Find("Standard"));
            floorMat.color = new Color(0.2f, 0.1f, 0.1f);
            floor.GetComponent<Renderer>().material = floorMat;

            Debug.Log("[Setup Wizard] Floor created");
        }

        /// <summary>
        /// Create theater walls
        /// </summary>
        private void CreateWalls(Transform parent)
        {
            GameObject walls = new GameObject("TheaterWalls");
            walls.transform.SetParent(parent);

            Material wallMat = new Material(Shader.Find("Standard"));
            wallMat.color = new Color(0.3f, 0.15f, 0.15f);

            // Back wall
            CreateWall("BackWall", new Vector3(0, 5, 15), new Vector3(20, 10, 0.2f), walls.transform, wallMat);
            // Front wall (behind viewer)
            CreateWall("FrontWall", new Vector3(0, 5, -15), new Vector3(20, 10, 0.2f), walls.transform, wallMat);
            // Left wall
            CreateWall("LeftWall", new Vector3(-10, 5, 0), new Vector3(0.2f, 10, 30), walls.transform, wallMat);
            // Right wall
            CreateWall("RightWall", new Vector3(10, 5, 0), new Vector3(0.2f, 10, 30), walls.transform, wallMat);
            // Ceiling
            CreateWall("Ceiling", new Vector3(0, 10, 0), new Vector3(20, 0.2f, 30), walls.transform, wallMat);

            Debug.Log("[Setup Wizard] Walls created");
        }

        private void CreateWall(string name, Vector3 position, Vector3 scale, Transform parent, Material material)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.SetParent(parent);
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().material = material;
        }

        /// <summary>
        /// Create movie screen
        /// </summary>
        private void CreateScreen(Transform parent)
        {
            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screen.name = "MovieScreen";
            screen.transform.SetParent(parent);
            screen.transform.position = new Vector3(0, 4, 10);
            screen.transform.rotation = Quaternion.Euler(0, 180, 0);
            screen.transform.localScale = new Vector3(16, 9, 1);

            // Set material
            Material screenMat = new Material(Shader.Find("Unlit/Texture"));
            screenMat.color = Color.white;
            screen.GetComponent<Renderer>().material = screenMat;

            // Add audio source for video
            AudioSource audioSource = screen.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1.0f;
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 50f;

            Debug.Log("[Setup Wizard] Movie screen created");
        }

        /// <summary>
        /// Create seating positions
        /// </summary>
        private void CreateSeats(Transform parent)
        {
            GameObject seatsParent = new GameObject("SeatPositions");
            seatsParent.transform.SetParent(parent);

            float spacing = 2f;
            float startZ = -spacing * (numberOfSeats - 1) / 2f;

            for (int i = 0; i < numberOfSeats; i++)
            {
                GameObject seat = new GameObject($"Seat_{i}");
                seat.transform.SetParent(seatsParent.transform);
                seat.transform.position = new Vector3(0, 1.6f, startZ + (i * spacing));
                seat.transform.rotation = Quaternion.Euler(0, 0, 0);
                seat.tag = "Seat";
            }

            Debug.Log($"[Setup Wizard] {numberOfSeats} seats created");
        }

        /// <summary>
        /// Create lighting system
        /// </summary>
        private void CreateLighting(Transform parent)
        {
            GameObject lightingParent = new GameObject("TheaterLighting");
            lightingParent.transform.SetParent(parent);

            // Main directional light
            GameObject dirLight = new GameObject("DirectionalLight");
            dirLight.transform.SetParent(lightingParent.transform);
            Light dirLightComp = dirLight.AddComponent<Light>();
            dirLightComp.type = LightType.Directional;
            dirLightComp.intensity = 0.1f;
            dirLightComp.color = new Color(1f, 0.9f, 0.8f);

            // Ceiling lights
            for (int i = 0; i < 3; i++)
            {
                GameObject pointLight = new GameObject($"CeilingLight_{i}");
                pointLight.transform.SetParent(lightingParent.transform);
                pointLight.transform.position = new Vector3(-6 + (i * 6), 9, 0);

                Light light = pointLight.AddComponent<Light>();
                light.type = LightType.Point;
                light.intensity = 0.3f;
                light.range = 15f;
                light.color = new Color(1f, 0.9f, 0.7f);
            }

            Debug.Log("[Setup Wizard] Lighting created");
        }

        /// <summary>
        /// Setup XR Rig
        /// </summary>
        private void SetupXRRig()
        {
            // Check if XR Rig already exists
            if (FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.XROrigin>() != null)
            {
                Debug.Log("[Setup Wizard] XR Rig already exists");
                return;
            }

            Debug.Log("[Setup Wizard] Please add XR Origin (Action-based) from GameObject > XR menu");
            EditorUtility.DisplayDialog("XR Rig Setup",
                "Please manually add XR Origin:\n\n" +
                "1. Right-click in Hierarchy\n" +
                "2. Select XR > XR Origin (Action-based)\n\n" +
                "This creates the VR camera and controllers.",
                "OK");
        }

        /// <summary>
        /// Setup manager scripts
        /// </summary>
        private void SetupManagers()
        {
            GameObject managers = new GameObject("--- VR Theater Managers ---");

            // VR Manager
            if (!FindObjectOfType<VRManager>())
            {
                GameObject vrManager = new GameObject("VRManager");
                vrManager.transform.SetParent(managers.transform);
                vrManager.AddComponent<VRManager>();
            }

            // Scene Setup
            if (!FindObjectOfType<SceneSetup>())
            {
                GameObject sceneSetup = new GameObject("SceneSetup");
                sceneSetup.transform.SetParent(managers.transform);
                sceneSetup.AddComponent<SceneSetup>();
            }

            // Video Player
            if (!FindObjectOfType<VRVideoPlayer>())
            {
                GameObject videoPlayer = new GameObject("VRVideoPlayer");
                videoPlayer.transform.SetParent(managers.transform);
                videoPlayer.AddComponent<VRVideoPlayer>();
            }

            // Environment Manager
            if (!FindObjectOfType<TheaterEnvironmentManager>())
            {
                GameObject envManager = new GameObject("TheaterEnvironmentManager");
                envManager.transform.SetParent(managers.transform);
                envManager.AddComponent<TheaterEnvironmentManager>();
            }

            // Performance Optimizer
            if (!FindObjectOfType<PerformanceOptimizer>())
            {
                GameObject perfOptimizer = new GameObject("PerformanceOptimizer");
                perfOptimizer.transform.SetParent(managers.transform);
                perfOptimizer.AddComponent<PerformanceOptimizer>();
            }

            // Video Library Manager
            if (!FindObjectOfType<VideoLibraryManager>())
            {
                GameObject libraryManager = new GameObject("VideoLibraryManager");
                libraryManager.transform.SetParent(managers.transform);
                libraryManager.AddComponent<VideoLibraryManager>();
            }

            Debug.Log("[Setup Wizard] Managers created");
        }

        /// <summary>
        /// Setup audio system
        /// </summary>
        private void SetupAudio()
        {
            if (!FindObjectOfType<SpatialAudioManager>())
            {
                GameObject audioManager = new GameObject("SpatialAudioManager");
                audioManager.AddComponent<SpatialAudioManager>();
                Debug.Log("[Setup Wizard] Audio manager created");
            }
        }

        /// <summary>
        /// Setup VR UI
        /// </summary>
        private void SetupVRUI()
        {
            Debug.Log("[Setup Wizard] VR UI setup requires manual Canvas creation");
            EditorUtility.DisplayDialog("VR UI Setup",
                "To setup VR UI:\n\n" +
                "1. Create Canvas (UI > Canvas)\n" +
                "2. Set Render Mode to World Space\n" +
                "3. Position in front of player (0, 1.5, 2)\n" +
                "4. Set Scale to (0.001, 0.001, 0.001)\n" +
                "5. Add VRUIController script\n" +
                "6. Add Tracked Device Graphic Raycaster",
                "OK");
        }
    }
}
