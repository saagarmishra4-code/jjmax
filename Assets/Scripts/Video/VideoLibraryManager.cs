using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace VRMovieTheater.Video
{
    /// <summary>
    /// Manages a library of video clips with metadata, thumbnails, and categories
    /// Supports loading from Resources, StreamingAssets, or external paths
    /// </summary>
    public class VideoLibraryManager : MonoBehaviour
    {
        public static VideoLibraryManager Instance { get; private set; }

        [Header("Library Settings")]
        [SerializeField] private string videoLibraryPath = "Videos";
        [SerializeField] private bool autoScanOnStart = true;
        [SerializeField] private bool loadFromStreamingAssets = true;

        [Header("Video Library")]
        [SerializeField] private List<VideoClipInfo> videoLibrary = new List<VideoClipInfo>();

        [Header("Categories")]
        [SerializeField] private List<string> categories = new List<string>
        {
            "Movies",
            "Documentaries",
            "Music Videos",
            "360° Videos",
            "VR Experiences",
            "Other"
        };

        private int currentVideoIndex = 0;
        private string currentCategory = "All";

        // Events
        public event System.Action<VideoClipInfo> OnVideoSelected;
        public event System.Action OnLibraryUpdated;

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
            if (autoScanOnStart)
            {
                ScanVideoLibrary();
            }
        }

        /// <summary>
        /// Scan for video files in the library path
        /// </summary>
        public void ScanVideoLibrary()
        {
            Debug.Log("[Video Library] Scanning for videos...");

            videoLibrary.Clear();

            // Scan StreamingAssets folder
            if (loadFromStreamingAssets)
            {
                ScanStreamingAssets();
            }

            // Scan Resources folder
            ScanResources();

            // Sort by title
            videoLibrary = videoLibrary.OrderBy(v => v.title).ToList();

            Debug.Log($"[Video Library] Found {videoLibrary.Count} videos");

            OnLibraryUpdated?.Invoke();
        }

        /// <summary>
        /// Scan StreamingAssets folder for videos
        /// </summary>
        private void ScanStreamingAssets()
        {
            string path = Path.Combine(Application.streamingAssetsPath, videoLibraryPath);

            if (!Directory.Exists(path))
            {
                Debug.LogWarning($"[Video Library] StreamingAssets path not found: {path}");
                return;
            }

            string[] videoExtensions = { ".mp4", ".mov", ".avi", ".mkv", ".webm" };
            string[] files = Directory.GetFiles(path);

            foreach (string file in files)
            {
                string extension = Path.GetExtension(file).ToLower();

                if (videoExtensions.Contains(extension))
                {
                    AddVideoToLibrary(file, Path.GetFileNameWithoutExtension(file));
                }
            }
        }

        /// <summary>
        /// Scan Resources folder for video clips
        /// </summary>
        private void ScanResources()
        {
            VideoClip[] clips = Resources.LoadAll<VideoClip>(videoLibraryPath);

            foreach (VideoClip clip in clips)
            {
                AddVideoToLibrary(clip);
            }
        }

        /// <summary>
        /// Add video from file path
        /// </summary>
        private void AddVideoToLibrary(string filePath, string title)
        {
            VideoClipInfo info = new VideoClipInfo
            {
                title = title,
                filePath = filePath,
                type = VRVideoPlayer.VideoType.FlatScreen,
                description = "",
                category = DetermineCategory(title),
                addedDate = System.DateTime.Now,
                duration = 0 // Will be determined when video is loaded
            };

            videoLibrary.Add(info);
        }

        /// <summary>
        /// Add video from VideoClip resource
        /// </summary>
        private void AddVideoToLibrary(VideoClip clip)
        {
            VideoClipInfo info = new VideoClipInfo
            {
                title = clip.name,
                filePath = $"Videos/{clip.name}",
                type = VRVideoPlayer.VideoType.FlatScreen,
                description = "",
                category = DetermineCategory(clip.name),
                addedDate = System.DateTime.Now,
                duration = (float)clip.length
            };

            videoLibrary.Add(info);
        }

        /// <summary>
        /// Manually add a video to the library
        /// </summary>
        public void AddVideo(VideoClipInfo videoInfo)
        {
            videoLibrary.Add(videoInfo);
            OnLibraryUpdated?.Invoke();
            Debug.Log($"[Video Library] Added: {videoInfo.title}");
        }

        /// <summary>
        /// Remove a video from the library
        /// </summary>
        public void RemoveVideo(int index)
        {
            if (index >= 0 && index < videoLibrary.Count)
            {
                string title = videoLibrary[index].title;
                videoLibrary.RemoveAt(index);
                OnLibraryUpdated?.Invoke();
                Debug.Log($"[Video Library] Removed: {title}");
            }
        }

        /// <summary>
        /// Get all videos in the library
        /// </summary>
        public List<VideoClipInfo> GetAllVideos()
        {
            return new List<VideoClipInfo>(videoLibrary);
        }

        /// <summary>
        /// Get videos by category
        /// </summary>
        public List<VideoClipInfo> GetVideosByCategory(string category)
        {
            if (category == "All")
                return GetAllVideos();

            return videoLibrary.Where(v => v.category == category).ToList();
        }

        /// <summary>
        /// Get video by index
        /// </summary>
        public VideoClipInfo GetVideo(int index)
        {
            if (index >= 0 && index < videoLibrary.Count)
            {
                return videoLibrary[index];
            }
            return null;
        }

        /// <summary>
        /// Get current video
        /// </summary>
        public VideoClipInfo GetCurrentVideo()
        {
            return GetVideo(currentVideoIndex);
        }

        /// <summary>
        /// Play video by index
        /// </summary>
        public void PlayVideo(int index)
        {
            if (index >= 0 && index < videoLibrary.Count)
            {
                currentVideoIndex = index;
                VideoClipInfo video = videoLibrary[index];

                if (VRVideoPlayer.Instance != null)
                {
                    VRVideoPlayer.Instance.LoadVideo(video.filePath, video.type);
                    VRVideoPlayer.Instance.Play();
                }

                OnVideoSelected?.Invoke(video);
                Debug.Log($"[Video Library] Playing: {video.title}");
            }
        }

        /// <summary>
        /// Play next video in library
        /// </summary>
        public void PlayNext()
        {
            currentVideoIndex++;
            if (currentVideoIndex >= videoLibrary.Count)
            {
                currentVideoIndex = 0; // Loop to beginning
            }

            PlayVideo(currentVideoIndex);
        }

        /// <summary>
        /// Play previous video in library
        /// </summary>
        public void PlayPrevious()
        {
            currentVideoIndex--;
            if (currentVideoIndex < 0)
            {
                currentVideoIndex = videoLibrary.Count - 1; // Loop to end
            }

            PlayVideo(currentVideoIndex);
        }

        /// <summary>
        /// Search videos by title
        /// </summary>
        public List<VideoClipInfo> SearchVideos(string searchTerm)
        {
            string search = searchTerm.ToLower();
            return videoLibrary.Where(v =>
                v.title.ToLower().Contains(search) ||
                v.description.ToLower().Contains(search)
            ).ToList();
        }

        /// <summary>
        /// Get all available categories
        /// </summary>
        public List<string> GetCategories()
        {
            return new List<string> { "All" }.Concat(categories).ToList();
        }

        /// <summary>
        /// Determine category from video title
        /// </summary>
        private string DetermineCategory(string title)
        {
            string lowerTitle = title.ToLower();

            if (lowerTitle.Contains("360") || lowerTitle.Contains("vr"))
                return "VR Experiences";
            else if (lowerTitle.Contains("music"))
                return "Music Videos";
            else if (lowerTitle.Contains("documentary") || lowerTitle.Contains("doc"))
                return "Documentaries";
            else
                return "Movies";
        }

        /// <summary>
        /// Set category filter
        /// </summary>
        public void SetCategoryFilter(string category)
        {
            currentCategory = category;
            OnLibraryUpdated?.Invoke();
        }

        /// <summary>
        /// Export library to JSON
        /// </summary>
        public string ExportLibraryToJSON()
        {
            VideoLibraryData data = new VideoLibraryData
            {
                videos = videoLibrary
            };

            return JsonUtility.ToJson(data, true);
        }

        /// <summary>
        /// Import library from JSON
        /// </summary>
        public void ImportLibraryFromJSON(string json)
        {
            VideoLibraryData data = JsonUtility.FromJson<VideoLibraryData>(json);
            videoLibrary = data.videos;
            OnLibraryUpdated?.Invoke();
            Debug.Log($"[Video Library] Imported {videoLibrary.Count} videos");
        }

        /// <summary>
        /// Save library to persistent data
        /// </summary>
        public void SaveLibrary()
        {
            string json = ExportLibraryToJSON();
            string path = Path.Combine(Application.persistentDataPath, "video_library.json");
            File.WriteAllText(path, json);
            Debug.Log($"[Video Library] Saved to: {path}");
        }

        /// <summary>
        /// Load library from persistent data
        /// </summary>
        public void LoadLibrary()
        {
            string path = Path.Combine(Application.persistentDataPath, "video_library.json");

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                ImportLibraryFromJSON(json);
                Debug.Log($"[Video Library] Loaded from: {path}");
            }
            else
            {
                Debug.LogWarning("[Video Library] No saved library found");
            }
        }

        /// <summary>
        /// Get video count
        /// </summary>
        public int GetVideoCount()
        {
            return videoLibrary.Count;
        }

        /// <summary>
        /// Clear library
        /// </summary>
        public void ClearLibrary()
        {
            videoLibrary.Clear();
            OnLibraryUpdated?.Invoke();
            Debug.Log("[Video Library] Library cleared");
        }
    }

    /// <summary>
    /// Serializable library data for JSON export/import
    /// </summary>
    [System.Serializable]
    public class VideoLibraryData
    {
        public List<VideoClipInfo> videos;
    }
}
