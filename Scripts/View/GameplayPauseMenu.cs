using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace ArrowPuzzle.View
{
    /// <summary>
    /// Full-screen pause overlay on the gameplay HUD document. Does not change GameStateManager modals.
    /// Subscribe to <see cref="GameStateManager.PauseBonusLifeAdRequested"/> from your ads layer; on reward call
    /// <see cref="GameStateManager.NotifyPauseBonusLifeRewarded"/> / <see cref="GameStateManager.NotifyPauseBonusLifeFailed"/>.
    /// </summary>
    public class GameplayPauseMenu : MonoBehaviour
    {
        public static GameplayPauseMenu Instance;

        UIDocument _doc;
        VisualElement _pauseRoot;
        Button _watchBtn;
        Rect _lastSafeArea;
        Vector2Int _lastScreenSize;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            _doc = GetComponent<UIDocument>();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void Start()
        {
            if (_doc == null)
                return;

            RefreshSafeAreaIfNeeded(true);
            var pauseBtn = _doc.rootVisualElement.Q<Button>("PauseButton");
            if (pauseBtn != null)
                pauseBtn.clicked += ShowPause;
        }

        void Update()
        {
            RefreshSafeAreaIfNeeded();

            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            var gsm = GameStateManager.Instance;
            if (gsm != null && gsm.HasActiveModal)
                return;

            if (_pauseRoot != null && _pauseRoot.parent != null)
                HidePause();
            else
                ShowPause();
        }

        public void ShowPause()
        {
            var gsm = GameStateManager.Instance;
            if (gsm != null && gsm.HasActiveModal)
                return;

            if (_doc == null)
                return;

            if (_pauseRoot != null && _pauseRoot.parent != null)
                return;

            var asset = Resources.Load<VisualTreeAsset>("PausePanel");
            if (asset == null)
            {
                Debug.LogError("PausePanel UXML not found in Resources!");
                return;
            }

            var hudRoot = _doc.rootVisualElement;
            _pauseRoot = asset.Instantiate();
            hudRoot.Add(_pauseRoot);

            var closePauseBtn = _pauseRoot.Q<Button>("CloseButton");
            if (closePauseBtn != null)
                closePauseBtn.clicked += HidePause;

            var resumeBtn = _pauseRoot.Q<Button>("ResumeButton");
            if (resumeBtn != null)
                resumeBtn.clicked += HidePause;

            var menuBtn = _pauseRoot.Q<Button>("MainMenuButton");
            if (menuBtn != null)
            {
                menuBtn.clicked += GoToMainMenuFromPause;
            }

            _watchBtn = _pauseRoot.Q<Button>("WatchAdButton");
            if (_watchBtn != null)
            {
                _watchBtn.clicked += OnWatchAdClicked;
            }

            Time.timeScale = 0f;
        }

        void GoToMainMenuFromPause()
        {
            DismissPauseOverlay();
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        void OnWatchAdClicked()
        {
            if (_watchBtn != null)
                _watchBtn.SetEnabled(false);

            var gsm = GameStateManager.Instance;
            if (gsm != null)
                gsm.RequestPauseBonusLifeAd();
            else if (_watchBtn != null)
                _watchBtn.SetEnabled(true);
        }

        public void HidePause()
        {
            DismissPauseOverlay();
            Time.timeScale = 1f;
        }

        /// <summary>
        /// Removes the pause overlay without changing time scale (call before showing a game-state modal on the same frame).
        /// </summary>
        public void DismissPauseOverlay()
        {
            if (_pauseRoot == null)
                return;

            if (_watchBtn != null)
            {
                _watchBtn.clicked -= OnWatchAdClicked;
                _watchBtn = null;
            }

            _pauseRoot.RemoveFromHierarchy();
            _pauseRoot = null;
        }

        /// <summary>
        /// Re-enable the pause "watch ad" button after your ads SDK reports success or failure.
        /// </summary>
        public void OnPauseBonusAdCompleted(bool success)
        {
            if (_watchBtn != null)
                _watchBtn.SetEnabled(true);

            if (!success)
                return;

            // Lives are applied by GameStateManager.NotifyPauseBonusLifeRewarded; no extra UI here.
        }

        void RefreshSafeAreaIfNeeded(bool force = false)
        {
            if (_doc == null)
                return;

            Rect sa = Screen.safeArea;
            Vector2Int sz = new Vector2Int(Screen.width, Screen.height);
            if (!force && sa == _lastSafeArea && sz == _lastScreenSize)
                return;

            _lastSafeArea = sa;
            _lastScreenSize = sz;
            UIToolkitSafeArea.Apply(_doc.rootVisualElement);
        }
    }
}
