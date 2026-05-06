using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using ArrowPuzzle.Model;
using ArrowPuzzle.Bootstrap;

namespace ArrowPuzzle.View
{
    public class MainMenuManager : MonoBehaviour
    {
        const int MaxSelectableLevels = 20;

        public static MainMenuManager Instance;
        private UIDocument mainMenuUIDocument;
        private UIDocument levelSelectUIDocument;
        private PlayerData playerData;
        VisualElement _settingsOverlay;

        const string PrefMusicEnabled = "ArrowSettings_Music";
        const string PrefSfxEnabled = "ArrowSettings_Sfx";
        Rect _lastSafeArea;
        Vector2Int _lastScreenSize;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            // Load player data
            playerData = new PlayerData();
            playerData.LoadData();

            if (GdprConsentManager.IsRequestInProgress)
            {
                var uiDoc = GetComponent<UIDocument>();
                if (uiDoc != null)
                    uiDoc.rootVisualElement.style.display = DisplayStyle.None;

                GdprConsentManager.ConsentFlowResolved += OnConsentFlowResolved;
                return;
            }

            ShowMainMenu();
        }

        void OnDestroy()
        {
            GdprConsentManager.ConsentFlowResolved -= OnConsentFlowResolved;
        }

        void Update()
        {
            RefreshSafeAreaIfNeeded();
        }

        void OnConsentFlowResolved()
        {
            GdprConsentManager.ConsentFlowResolved -= OnConsentFlowResolved;
            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc != null)
                uiDoc.rootVisualElement.style.display = DisplayStyle.Flex;

            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            CloseSettingsOverlay();
            AdMobManager.Instance?.ShowBanner();
            AdMobManager.Instance?.ShowNativeAdvanced();

            // Load main menu UI
            var uiAsset = Resources.Load<VisualTreeAsset>("MainMenuPanel");
            if (uiAsset == null)
            {
                Debug.LogError("MainMenuPanel not found in Resources!");
                return;
            }

            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null)
            {
                Debug.LogError("UIDocument not found on MainMenuManager!");
                return;
            }

            var root = uiDoc.rootVisualElement;
            RefreshSafeAreaIfNeeded(true);
            root.Clear();
            uiAsset.CloneTree(root);

            // Update subtitle with current level
            var subtitleLabel = root.Q<Label>("SubtitleLabel");
            if (subtitleLabel != null && playerData != null)
            {
                subtitleLabel.text = $"Continue · Level {playerData.currentLevel}";
            }

            var playBtn = root.Q<Button>("PlayButton");
            if (playBtn != null)
            {
                playBtn.clicked += () => StartGame(playerData.currentLevel);
            }

            var levelSelectBtn = root.Q<Button>("LevelSelectButton");
            if (levelSelectBtn != null)
            {
                levelSelectBtn.clicked += ShowLevelSelect;
            }

            var challengeBtn = root.Q<Button>("ChallengeButton");
            if (challengeBtn != null)
            {
                challengeBtn.clicked += StartChallengeMode;
            }

            var gearBtn = root.Q<Button>("SettingsGearButton");
            if (gearBtn != null)
                gearBtn.clicked += ShowSettings;

            var arrowBackdrop = GetComponent<MainMenuArrowBackdrop>();
            if (arrowBackdrop != null)
                arrowBackdrop.Setup(root);
        }

        void CloseSettingsOverlay()
        {
            if (_settingsOverlay == null)
                return;
            _settingsOverlay.RemoveFromHierarchy();
            _settingsOverlay = null;
        }

        void ShowSettings()
        {
            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null)
            {
                Debug.LogError("UIDocument not found on MainMenuManager!");
                return;
            }

            CloseSettingsOverlay();

            var asset = Resources.Load<VisualTreeAsset>("SettingsPanel");
            if (asset == null)
            {
                Debug.LogError("SettingsPanel not found in Resources!");
                return;
            }

            var root = uiDoc.rootVisualElement;
            _settingsOverlay = asset.Instantiate();
            root.Add(_settingsOverlay);

            var settingsClose = _settingsOverlay.Q<Button>("CloseButton");
            if (settingsClose != null)
                settingsClose.clicked += CloseSettingsOverlay;

            WireSettingsToggles(_settingsOverlay);
        }

        void WireSettingsToggles(VisualElement panelRoot)
        {
            var musicToggle = panelRoot.Q<Toggle>("MusicToggle");
            if (musicToggle != null)
            {
                musicToggle.SetValueWithoutNotify(PlayerPrefs.GetInt(PrefMusicEnabled, 1) != 0);
                musicToggle.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetInt(PrefMusicEnabled, evt.newValue ? 1 : 0);
                    PlayerPrefs.Save();
                });
            }

            var sfxToggle = panelRoot.Q<Toggle>("SfxToggle");
            if (sfxToggle != null)
            {
                sfxToggle.SetValueWithoutNotify(PlayerPrefs.GetInt(PrefSfxEnabled, 1) != 0);
                sfxToggle.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetInt(PrefSfxEnabled, evt.newValue ? 1 : 0);
                    PlayerPrefs.Save();
                });
            }
        }

        void StartChallengeMode()
        {
            Time.timeScale = 1f;
            AdMobManager.Instance?.HideBanner();
            AdMobManager.Instance?.HideNativeAdvanced();
            GameSession.QueueChallengeMode(GameSession.DefaultChallengeGridSize);
            SceneManager.LoadScene("MainScene");
        }

        public void ShowLevelSelect()
        {
            CloseSettingsOverlay();
            AdMobManager.Instance?.ShowNativeAdvanced();

            var uiAsset = Resources.Load<VisualTreeAsset>("LevelSelectPanel");
            if (uiAsset == null)
            {
                Debug.LogError("LevelSelectPanel not found in Resources!");
                return;
            }

            var backdrop = GetComponent<MainMenuArrowBackdrop>();
            if (backdrop != null)
                backdrop.ClearBackdrop();

            var root = GetComponent<UIDocument>().rootVisualElement;
            RefreshSafeAreaIfNeeded(true);
            root.Clear();
            uiAsset.CloneTree(root);

            if (playerData == null)
            {
                playerData = new PlayerData();
                playerData.LoadData();
            }
            else
            {
                playerData.LoadData();
            }

            var subtitleLabel = root.Q<Label>("SubtitleLabel");
            if (subtitleLabel != null)
                subtitleLabel.text = "Tap any unlocked stage";

            var progressChip = root.Q<Label>("ProgressChip");
            if (progressChip != null)
                progressChip.text = $"Unlocked · {Mathf.Min(playerData.highestLevelReached, MaxSelectableLevels)} / {MaxSelectableLevels}";

            var resumeChip = root.Q<Label>("ResumeChip");
            if (resumeChip != null)
                resumeChip.text = $"Continue · {Mathf.Clamp(playerData.currentLevel, 1, MaxSelectableLevels)}";

            var levelGrid = root.Q<VisualElement>("LevelGrid");
            var backBtn = root.Q<Button>("BackButton");

            for (int i = 1; i <= MaxSelectableLevels; i++)
            {
                int levelIndex = i;
                bool unlocked = i <= playerData.highestLevelReached;

                var levelBtn = new Button { text = i.ToString() };
                levelBtn.AddToClassList("level-button");

                if (!unlocked)
                {
                    levelBtn.AddToClassList("level-button-locked");
                    levelBtn.SetEnabled(false);
                }
                else
                {
                    bool completed = i < playerData.currentLevel;
                    levelBtn.AddToClassList(completed ? "level-button-completed" : "level-button-unlocked");
                    if (i == playerData.currentLevel)
                        levelBtn.AddToClassList("level-button-current");

                    levelBtn.clicked += () => StartGame(levelIndex);
                }

                levelGrid.Add(levelBtn);
            }

            backBtn.clicked += () => ShowMainMenu();
        }

        void StartGame(int levelNumber)
        {
            Time.timeScale = 1f;
            AdMobManager.Instance?.HideBanner();
            AdMobManager.Instance?.HideNativeAdvanced();
            if (playerData == null)
            {
                playerData = new PlayerData();
                playerData.LoadData();
            }
            playerData.currentLevel = levelNumber;
            playerData.SaveData();
            SceneManager.LoadScene("MainScene");
        }

        void QuitGame()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        void RefreshSafeAreaIfNeeded(bool force = false)
        {
            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null)
                return;

            Rect sa = Screen.safeArea;
            Vector2Int sz = new Vector2Int(Screen.width, Screen.height);
            if (!force && sa == _lastSafeArea && sz == _lastScreenSize)
                return;

            _lastSafeArea = sa;
            _lastScreenSize = sz;
            UIToolkitSafeArea.Apply(uiDoc.rootVisualElement);
        }
    }
}
