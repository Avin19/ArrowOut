# 🎮 Arrow Puzzle Game - Complete Recreation Guide

## 📋 Table of Contents
1. Project Setup
2. Folder Structure
3. Core Scripts
4. UI Setup
5. Scenes Configuration
6. Testing & Debugging
7. Build & Deployment

---

## 🚀 PART 1: PROJECT SETUP

### Step 1.1: Create New Unity Project
```
1. Open Unity Hub
2. Click "New Project"
3. Select "2D (Built-in Render Pipeline)"
4. Name: "ArrowPuzzle"
5. Location: Choose your workspace
6. Create Project
```

### Step 1.2: Set Project Settings
```
1. Edit > Project Settings
2. Player:
   - Company Name: Your Company
   - Product Name: Arrow Puzzle
   - Default Icon: (optional)
3. Graphics:
   - Aspect Ratio: 9:16 (mobile)
4. Quality:
   - Target Frame Rate: 60
```

### Step 1.3: Install Required Packages
```
1. Window > TextMesh Pro > Import TMP Essentials
2. Window > UI Toolkit > Import Editor Resources
3. (Optional) Window > Package Manager > Add DOTween
```

---

## 📁 PART 2: FOLDER STRUCTURE

### Step 2.1: Create Folder Hierarchy
```
Assets/
├── Scripts/
│   ├── Model/
│   │   ├── ArrowData.cs
│   │   ├── ArrowDirection.cs
│   │   ├── ArrowState.cs
│   │   ├── LevelData.cs
│   │   ├── MapData.cs
│   │   └── PlayerData.cs
│   ├── Grid/
│   │   ├── GridBoard.cs
│   │   ├── Arrow.cs
│   │   └── ArrowState.cs
│   ├── Presenter/
│   │   ├── LevelManager.cs
│   │   ├── GamePresenter.cs
│   │   ├── ArrowSolver.cs
│   │   ├── PowerUpSystem.cs
│   │   └── SolvableLevelGenerator.cs
│   ├── View/
│   │   ├── HUDView.cs
│   │   ├── GameStateManager.cs
│   │   └── MainMenuManager.cs
│   ├── Bootstrap/
│   │   └── GameManager.cs
│   ├── Testing/
│   │   ├── FeatureTestSuite.cs
│   │   └── TESTING_CHECKLIST.md
│   └── Editor/
│       ├── AutoAssignReferences.cs
│       └── FixArrowColliders.cs
├── Resources/
│   ├── HUD.uxml
│   ├── HUD.uss
│   ├── MainMenuPanel.uxml
│   ├── MainMenuPanel.uss
│   ├── VictoryPanel.uxml
│   ├── VictoryPanel.uss
│   ├── GameOverPanel.uxml
│   ├── GameOverPanel.uss
│   ├── LevelSelectPanel.uxml
│   └── LevelSelectPanel.uss
├── Scenes/
│   ├── MainMenu.unity
│   └── MainScene.unity
├── Prefabs/
│   └── Arrow.prefab
├── Sprites/
│   └── Arrow.png
└── ScriptableObjects/
    └── LevelDataAsset.asset
```

### Step 2.2: Create Folders in Unity
```
1. Right-click in Project window
2. Create Folder > Scripts
3. Repeat for: Model, Grid, Presenter, View, Bootstrap, Testing, Editor
4. Create Folder > Resources
5. Create Folder > Scenes
6. Create Folder > Prefabs
7. Create Folder > Sprites
8. Create Folder > ScriptableObjects
```

---

## 💻 PART 3: CORE SCRIPTS

### Step 3.1: Create Enums & Data Classes

**ArrowDirection.cs** (Scripts/Model/)
```csharp
namespace ArrowPuzzle.Model
{
    public enum ArrowDirection
    {
        Up,
        Down,
        Left,
        Right
    }
}
```

**ArrowState.cs** (Scripts/Model/)
```csharp
namespace ArrowPuzzle.Model
{
    public enum ArrowState
    {
        Idle,
        Moving,
        Solved
    }
}
```

**ArrowData.cs** (Scripts/Model/)
```csharp
using UnityEngine;

namespace ArrowPuzzle.Model
{
    public class ArrowData
    {
        public ArrowDirection Direction;
        public ArrowState State;
        public int X;
        public int Y;
        public int Length;

        public ArrowData(ArrowDirection direction, int x, int y, int length = 1)
        {
            Direction = direction;
            State = ArrowState.Idle;
            X = x;
            Y = y;
            Length = Mathf.Max(1, length);
        }
    }
}
```

**LevelData.cs** (Scripts/Model/)
```csharp
namespace ArrowPuzzle.Model
{
    public class LevelData
    {
        public int levelNumber;
        public int gridSize;
        public float arrowDensity;
        public int lives;

        public LevelData(int number, int size, float density, int livesCount)
        {
            levelNumber = number;
            gridSize = size;
            arrowDensity = density;
            lives = livesCount;
        }
    }
}
```

**MapData.cs** (Scripts/Model/)
```csharp
using System.Collections.Generic;

namespace ArrowPuzzle.Model
{
    public class MapData
    {
        public int GridSize;
        public List<ArrowData> Arrows;

        public MapData(int gridSize)
        {
            GridSize = gridSize;
            Arrows = new List<ArrowData>();
        }
    }
}
```

**PlayerData.cs** (Scripts/Model/)
```csharp
using UnityEngine;

namespace ArrowPuzzle.Model
{
    public class PlayerData
    {
        public int currentLevel = 1;
        public int highestLevelReached = 1;
        public int totalScore = 0;

        private const string CURRENT_LEVEL_KEY = "PlayerCurrentLevel";
        private const string HIGHEST_LEVEL_KEY = "PlayerHighestLevel";
        private const string TOTAL_SCORE_KEY = "PlayerTotalScore";

        public void SaveData()
        {
            PlayerPrefs.SetInt(CURRENT_LEVEL_KEY, currentLevel);
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, highestLevelReached);
            PlayerPrefs.SetInt(TOTAL_SCORE_KEY, totalScore);
            PlayerPrefs.Save();
        }

        public void LoadData()
        {
            currentLevel = PlayerPrefs.GetInt(CURRENT_LEVEL_KEY, 1);
            highestLevelReached = PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);
            totalScore = PlayerPrefs.GetInt(TOTAL_SCORE_KEY, 0);
        }
    }
}
```

### Step 3.2: Create Grid System Scripts

**Arrow.cs** (Scripts/Grid/)
```csharp
using UnityEngine;
using ArrowPuzzle.Model;

namespace ArrowPuzzle.Grid
{
    public class Arrow : MonoBehaviour
    {
        public ArrowData arrowData;
        private GridBoard gridBoard;
        private SpriteRenderer spriteRenderer;

        void Awake()
        {
            gridBoard = GetComponentInParent<GridBoard>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Initialize(ArrowData data)
        {
            arrowData = data;
            UpdateVisuals();
        }

        void UpdateVisuals()
        {
            // Rotate based on direction
            float rotation = arrowData.Direction switch
            {
                ArrowDirection.Up => 0,
                ArrowDirection.Down => 180,
                ArrowDirection.Left => 90,
                ArrowDirection.Right => 270,
                _ => 0
            };
            transform.rotation = Quaternion.Euler(0, 0, rotation);

            // Scale based on length
            transform.localScale = Vector3.one * (0.8f + arrowData.Length * 0.2f);
        }

        void OnMouseDown()
        {
            TryExit();
        }

        void TryExit()
        {
            if (gridBoard != null)
            {
                bool success = gridBoard.TryMoveArrow(this);
                if (!success)
                {
                    gridBoard.OnPathBlocked();
                }
            }
        }
    }
}
```

**GridBoard.cs** (Scripts/Grid/)
```csharp
using ArrowPuzzle.Model;
using ArrowPuzzle.Presenter;
using ArrowPuzzle.View;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Grid
{
    public class GridBoard : MonoBehaviour
    {
        public int gridSize = 5;
        public GameObject arrowPrefab;
        public float cellSize = 1f;
        private List<ArrowData> arrows = new List<ArrowData>();
        private List<Arrow> arrowInstances = new List<Arrow>();
        private ArrowSolver arrowSolver;

        void Start()
        {
            GenerateSolvableGrid();
        }

        public void GenerateSolvableGrid()
        {
            arrows.Clear();
            arrowInstances.Clear();

            int arrowCount = Mathf.Max(3, gridSize * gridSize / 4);
            var mapData = SolvableLevelGenerator.GenerateSolvableLevel(gridSize, arrowCount, 3);
            arrows = mapData.Arrows;

            foreach (var arrowData in arrows)
            {
                if (arrowPrefab != null)
                {
                    Vector3 position = new Vector3(arrowData.X * cellSize, arrowData.Y * cellSize, 0);
                    var arrowObj = Instantiate(arrowPrefab, position, Quaternion.identity, transform);
                    var arrowComponent = arrowObj.GetComponent<Arrow>();
                    if (arrowComponent != null)
                    {
                        arrowComponent.Initialize(arrowData);
                        arrowInstances.Add(arrowComponent);
                    }
                }
            }

            arrowSolver = new ArrowSolver(arrows, gridSize);
            Debug.Log($"Generated solvable level with {arrows.Count} arrows");
        }

        public bool TryMoveArrow(Arrow arrow)
        {
            if (arrowSolver == null)
                return false;

            bool success = arrowSolver.TryMoveArrow(arrow.arrowData);
            if (success)
            {
                arrowInstances.Remove(arrow);

                int scorePoints = 10 * arrow.arrowData.Length;
                var levelManager = FindObjectOfType<LevelManager>();
                if (levelManager != null)
                {
                    levelManager.AddScore(scorePoints);

                    var hudView = FindObjectOfType<HUDView>();
                    if (hudView != null)
                    {
                        hudView.SetScore(levelManager.GetCurrentScore());
                    }
                }

                if (arrows.Count == 0)
                {
                    if (levelManager != null)
                    {
                        StartCoroutine(DelayedVictoryCheck(levelManager, 0.7f));
                    }
                }
            }
            return success;
        }

        System.Collections.IEnumerator DelayedVictoryCheck(LevelManager levelManager, float delay)
        {
            yield return new WaitForSeconds(delay);
            levelManager.CheckVictory();
        }

        public List<ArrowData> GetSolvableArrows()
        {
            if (arrowSolver == null)
                return new List<ArrowData>();
            return arrowSolver.GetSolvableArrows();
        }

        public List<ArrowData> GetArrows() => arrows;
        public List<Arrow> GetArrowInstances() => arrowInstances;

        public void OnPathBlocked()
        {
            var levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.LoseLife();
            }
        }
    }
}
```

### Step 3.3: Create Presenter Scripts

**ArrowSolver.cs** (Scripts/Presenter/)
```csharp
using ArrowPuzzle.Model;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Presenter
{
    public class ArrowSolver
    {
        private List<ArrowData> arrows;
        private int gridSize;

        public ArrowSolver(List<ArrowData> arrowList, int size)
        {
            arrows = arrowList;
            gridSize = size;
        }

        public bool CanArrowExit(int x, int y, ArrowDirection direction, int length)
        {
            Vector2Int dir = GetDirectionVector(direction);

            for (int i = 1; i <= length; i++)
            {
                Vector2Int checkPos = new Vector2Int(x, y) + (dir * i);

                if (!IsWithinGrid(checkPos, gridSize))
                    continue;

                if (arrows.Exists(a => a.X == checkPos.x && a.Y == checkPos.y))
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryMoveArrow(ArrowData arrow)
        {
            if (CanArrowExit(arrow.X, arrow.Y, arrow.Direction, arrow.Length))
            {
                arrows.Remove(arrow);
                return true;
            }
            return false;
        }

        public List<ArrowData> GetSolvableArrows()
        {
            List<ArrowData> solvable = new List<ArrowData>();
            foreach (var arrow in arrows)
            {
                if (CanArrowExit(arrow.X, arrow.Y, arrow.Direction, arrow.Length))
                {
                    solvable.Add(arrow);
                }
            }
            return solvable;
        }

        static bool IsWithinGrid(Vector2Int pos, int gridSize)
        {
            return pos.x >= 0 && pos.x < gridSize && pos.y >= 0 && pos.y < gridSize;
        }

        static Vector2Int GetDirectionVector(ArrowDirection direction)
        {
            return direction switch
            {
                ArrowDirection.Up => Vector2Int.up,
                ArrowDirection.Down => Vector2Int.down,
                ArrowDirection.Left => Vector2Int.left,
                ArrowDirection.Right => Vector2Int.right,
                _ => Vector2Int.zero
            };
        }
    }
}
```

**SolvableLevelGenerator.cs** (Scripts/Presenter/)
```csharp
using ArrowPuzzle.Model;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Presenter
{
    public class SolvableLevelGenerator
    {
        public static MapData GenerateSolvableLevel(int gridSize, int arrowCount, int maxLength = 3)
        {
            MapData mapData = new MapData(gridSize);
            HashSet<(int, int)> usedPositions = new HashSet<(int, int)>();

            for (int i = 0; i < arrowCount; i++)
            {
                ArrowData arrow = GenerateSolvableArrow(gridSize, maxLength, usedPositions);
                if (arrow != null)
                {
                    mapData.Arrows.Add(arrow);
                    usedPositions.Add((arrow.X, arrow.Y));
                }
            }

            return mapData;
        }

        static ArrowData GenerateSolvableArrow(int gridSize, int maxLength, HashSet<(int, int)> usedPositions)
        {
            int attempts = 0;
            while (attempts < 50)
            {
                int x = Random.Range(0, gridSize);
                int y = Random.Range(0, gridSize);

                if (usedPositions.Contains((x, y)))
                {
                    attempts++;
                    continue;
                }

                ArrowDirection direction = (ArrowDirection)Random.Range(0, 4);
                int length = Random.Range(1, maxLength + 1);

                if (CanArrowExit(x, y, direction, length, gridSize, usedPositions))
                {
                    return new ArrowData(direction, x, y, length);
                }

                attempts++;
            }

            return null;
        }

        static bool CanArrowExit(int x, int y, ArrowDirection direction, int length, int gridSize, HashSet<(int, int)> usedPositions)
        {
            Vector2Int dir = GetDirectionVector(direction);

            for (int i = 1; i <= length; i++)
            {
                Vector2Int checkPos = new Vector2Int(x, y) + (dir * i);

                if (!IsWithinGrid(checkPos, gridSize))
                    continue;

                if (usedPositions.Contains((checkPos.x, checkPos.y)))
                {
                    return false;
                }
            }

            return true;
        }

        static bool IsWithinGrid(Vector2Int pos, int gridSize)
        {
            return pos.x >= 0 && pos.x < gridSize && pos.y >= 0 && pos.y < gridSize;
        }

        static Vector2Int GetDirectionVector(ArrowDirection direction)
        {
            return direction switch
            {
                ArrowDirection.Up => Vector2Int.up,
                ArrowDirection.Down => Vector2Int.down,
                ArrowDirection.Left => Vector2Int.left,
                ArrowDirection.Right => Vector2Int.right,
                _ => Vector2Int.zero
            };
        }
    }
}
```

**LevelManager.cs** (Scripts/Presenter/)
```csharp
using ArrowPuzzle.Model;
using ArrowPuzzle.View;
using ArrowPuzzle.Grid;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPuzzle.Presenter
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance;
        public LevelDataAsset levelDataAsset;
        private PlayerData playerData;

        private int currentLevel = 1;
        private LevelData currentLevelData;
        private int currentLives;
        private int currentScore;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            playerData = new PlayerData();
            playerData.LoadData();
            currentLevel = playerData.currentLevel;

            LoadLevel(currentLevel);
        }

        public void LoadLevel(int levelNumber)
        {
            if (levelDataAsset == null)
            {
                Debug.LogError("LevelDataAsset not assigned!");
                return;
            }

            currentLevelData = levelDataAsset.GetLevel(levelNumber);
            if (currentLevelData == null)
            {
                currentLevelData = new LevelData(levelNumber, 5, 0.6f, 5);
            }

            currentLevel = levelNumber;
            currentLives = currentLevelData.lives;
            currentScore = 0;

            Debug.Log($"Loaded Level {currentLevel}");
        }

        public void LoseLife()
        {
            currentLives--;
            Debug.Log($"Life lost! Remaining: {currentLives}");

            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                hudView.SetLives(currentLives);
            }

            if (currentLives <= 0)
            {
                GameOver();
            }
        }

        public void AddScore(int points)
        {
            currentScore += points;
        }

        public void CompleteLevel()
        {
            Debug.Log($"Level {currentLevel} completed!");

            if (playerData != null)
            {
                playerData.currentLevel = currentLevel + 1;
                playerData.totalScore += currentScore;
                if (currentLevel + 1 > playerData.highestLevelReached)
                {
                    playerData.highestLevelReached = currentLevel + 1;
                }
                playerData.SaveData();

                currentLevel = playerData.currentLevel;
            }

            LoadLevel(currentLevel);

            var gridBoard = FindObjectOfType<GridBoard>();
            if (gridBoard != null)
            {
                gridBoard.GenerateSolvableGrid();
            }

            var hudView = FindObjectOfType<HUDView>();
            if (hudView != null)
            {
                hudView.SetLevel(playerData != null ? playerData.currentLevel : currentLevel);
                hudView.SetLives(currentLives);
                hudView.SetScore(0);
            }
        }

        void GameOver()
        {
            Debug.Log($"Game Over! Score: {currentScore}");
            var gameStateManager = FindObjectOfType<GameStateManager>();
            if (gameStateManager != null)
            {
                gameStateManager.ShowGameOver(currentScore, currentLevel);
            }
        }

        public void CheckVictory()
        {
            var gridBoard = FindObjectOfType<GridBoard>();
            if (gridBoard != null && gridBoard.GetArrows().Count == 0)
            {
                int minutes = (int)(Time.timeSinceLevelLoad / 60f);
                int seconds = (int)(Time.timeSinceLevelLoad % 60f);
                string timeStr = $"{minutes:D2}:{seconds:D2}";

                var gameStateManager = FindObjectOfType<GameStateManager>();
                if (gameStateManager != null)
                {
                    gameStateManager.ShowVictory(currentScore, currentLives, timeStr);
                }
            }
        }

        public int GetCurrentLevel() => currentLevel;
        public int GetCurrentLives() => currentLives;
        public int GetCurrentScore() => currentScore;
        public LevelData GetCurrentLevelData() => currentLevelData;
    }
}
```

---

## 🎨 PART 4: UI SETUP

### Step 4.1: Create UXML Files

**HUD.uxml** (Resources/)
```xml
<ui:UXML xmlns:ui="UnityEngine.UIElements">
    <ui:Style src="HUD.uss" />
    <ui:VisualElement name="HUDRoot">
        <ui:VisualElement name="TopBar">
            <ui:Label name="LevelLabel" text="Level 1" />
            <ui:Label name="LivesLabel" text="❤️ x5" />
        </ui:VisualElement>
        <ui:VisualElement name="ScoreSection">
            <ui:Label name="ScoreLabel" text="Score: 0" />
            <ui:Label name="TimerLabel" text="Time: 00:00" />
        </ui:VisualElement>
    </ui:VisualElement>
    <ui:Label name="PowerUpBanner" />
</ui:UXML>
```

**HUD.uss** (Resources/)
```css
:root {
    --primary-color: rgb(255, 255, 255);
    --accent-color: rgb(255, 200, 0);
    --background-color: rgba(0, 0, 0, 0.6);
    --text-size-large: 24px;
    --text-size-medium: 18px;
}

#HUDRoot {
    flex-direction: column;
    align-items: stretch;
    justify-content: flex-start;
    width: 100%;
    height: auto;
    padding: 12px 16px;
    background-color: var(--background-color);
    position: absolute;
    top: 0;
    left: 0;
}

#TopBar {
    flex-direction: row;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 8px;
    padding-bottom: 8px;
    border-bottom-width: 2px;
    border-bottom-color: var(--accent-color);
}

#LevelLabel {
    font-size: var(--text-size-large);
    font-weight: bold;
    color: var(--primary-color);
    -unity-text-align: middle-left;
}

#LivesLabel {
    font-size: var(--text-size-large);
    color: rgb(255, 100, 100);
    -unity-text-align: middle-right;
    font-weight: bold;
}

#ScoreSection {
    flex-direction: row;
    justify-content: space-between;
    align-items: center;
    padding: 4px 0;
}

#ScoreLabel {
    font-size: var(--text-size-medium);
    color: var(--primary-color);
    -unity-text-align: middle-left;
}

#TimerLabel {
    font-size: var(--text-size-medium);
    color: var(--primary-color);
    -unity-text-align: middle-right;
}
```

### Step 4.2: Create View Scripts

**HUDView.cs** (Scripts/View/)
```csharp
using UnityEngine;
using UnityEngine.UIElements;

namespace ArrowPuzzle.View
{
    public class HUDView : MonoBehaviour
    {
        public UIDocument uiDocument;
        private Label scoreLabel;
        private Label timerLabel;
        private Label levelLabel;
        private Label livesLabel;

        void Awake()
        {
            if (uiDocument == null)
            {
                uiDocument = GetComponent<UIDocument>();
            }

            if (uiDocument == null)
            {
                Debug.LogError("UIDocument not found!");
                return;
            }

            var root = uiDocument.rootVisualElement;
            scoreLabel = root.Q<Label>("ScoreLabel");
            timerLabel = root.Q<Label>("TimerLabel");
            levelLabel = root.Q<Label>("LevelLabel");
            livesLabel = root.Q<Label>("LivesLabel");
        }

        public void SetScore(int score)
        {
            if (scoreLabel != null)
                scoreLabel.text = $"Score: {score}";
        }

        public void SetTimer(string time)
        {
            if (timerLabel != null)
                timerLabel.text = $"Time: {time}";
        }

        public void SetLevel(int level)
        {
            if (levelLabel != null)
                levelLabel.text = $"Level {level}";
        }

        public void SetLives(int lives)
        {
            if (livesLabel != null)
                livesLabel.text = $"❤️ x{lives}";
        }
    }
}
```

**GameStateManager.cs** (Scripts/View/)
```csharp
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using ArrowPuzzle.Presenter;

namespace ArrowPuzzle.View
{
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance;
        private UIDocument uiDocument;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            uiDocument = GetComponent<UIDocument>();
        }

        public void ShowGameOver(int finalScore, int levelReached)
        {
            if (uiDocument == null)
                return;

            var gameOverAsset = Resources.Load<VisualTreeAsset>("GameOverPanel");
            if (gameOverAsset == null)
            {
                Debug.LogError("GameOverPanel not found!");
                return;
            }

            var root = uiDocument.rootVisualElement;
            root.Clear();
            gameOverAsset.CloneTree(root);

            root.Q<Label>("FinalScoreLabel").text = $"Final Score: {finalScore}";
            root.Q<Label>("LevelReachedLabel").text = $"Level Reached: {levelReached}";

            var restartBtn = root.Q<Button>("RestartButton");
            var menuBtn = root.Q<Button>("MainMenuButton");

            restartBtn.clicked += () => RestartLevel();
            menuBtn.clicked += () => GoToMainMenu();

            Time.timeScale = 0f;
        }

        public void ShowVictory(int score, int remainingLives, string time)
        {
            if (uiDocument == null)
                return;

            var victoryAsset = Resources.Load<VisualTreeAsset>("VictoryPanel");
            if (victoryAsset == null)
            {
                Debug.LogError("VictoryPanel not found!");
                return;
            }

            var root = uiDocument.rootVisualElement;
            root.Clear();
            victoryAsset.CloneTree(root);

            root.Q<Label>("FinalScoreLabel").text = $"Score: {score}";
            root.Q<Label>("RemainingLivesLabel").text = $"Lives Remaining: {remainingLives}";
            root.Q<Label>("TimeLabel").text = $"Time: {time}";

            var nextBtn = root.Q<Button>("NextLevelButton");
            var menuBtn = root.Q<Button>("MainMenuButton");

            nextBtn.clicked += () => NextLevel();
            menuBtn.clicked += () => GoToMainMenu();

            Time.timeScale = 0f;
        }

        void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        void NextLevel()
        {
            Time.timeScale = 1f;

            if (uiDocument != null)
            {
                uiDocument.rootVisualElement.Clear();
            }

            var levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.CompleteLevel();
            }
        }

        void GoToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
```

**MainMenuManager.cs** (Scripts/View/)
```csharp
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using ArrowPuzzle.Model;

namespace ArrowPuzzle.View
{
    public class MainMenuManager : MonoBehaviour
    {
        public static MainMenuManager Instance;
        private PlayerData playerData;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            playerData = new PlayerData();
            playerData.LoadData();

            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            var uiAsset = Resources.Load<VisualTreeAsset>("MainMenuPanel");
            if (uiAsset == null)
            {
                Debug.LogError("MainMenuPanel not found!");
                return;
            }

            var uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null)
            {
                Debug.LogError("UIDocument not found!");
                return;
            }

            var root = uiDoc.rootVisualElement;
            root.Clear();
            uiAsset.CloneTree(root);

            var subtitleLabel = root.Q<Label>("SubtitleLabel");
            if (subtitleLabel != null && playerData != null)
            {
                subtitleLabel.text = $"Level {playerData.currentLevel}";
            }

            var playBtn = root.Q<Button>("PlayButton");
            if (playBtn != null)
            {
                playBtn.clicked += () => StartGame(playerData.currentLevel);
            }
        }

        void StartGame(int levelNumber)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainScene");
        }
    }
}
```

---

## 🎬 PART 5: SCENE SETUP

### Step 5.1: Create MainScene

```
1. File > New Scene
2. Save as "MainScene" in Assets/Scenes/
3. Create empty GameObject "GameManager"
4. Add GameManager.cs script
5. Create empty GameObject "GridBoard"
6. Add GridBoard.cs script
7. Create empty GameObject "HUD"
8. Add HUDView.cs script
9. Add UIDocument component to HUD
10. Create empty GameObject "GameStateManager"
11. Add GameStateManager.cs script
12. Add UIDocument component
13. Create empty GameObject "LevelManager"
14. Add LevelManager.cs script
15. Create empty GameObject "MainCamera"
16. Set as Main Camera
```

### Step 5.2: Create MainMenu Scene

```
1. File > New Scene
2. Save as "MainMenu" in Assets/Scenes/
3. Create empty GameObject "MainMenuManager"
4. Add MainMenuManager.cs script
5. Add UIDocument component
6. Create empty GameObject "MainCamera"
7. Set as Main Camera
```

### Step 5.3: Add to Build Settings

```
1. File > Build Settings
2. Drag MainMenu scene to index 0
3. Drag MainScene to index 1
4. Close Build Settings
```

---

## 🎯 PART 6: TESTING

### Step 6.1: Create Test Scene

```
1. Add FeatureTestSuite.cs to MainScene
2. Play game
3. Check Console for test results
4. All tests should pass ✅
```

### Step 6.2: Manual Testing

```
1. Play MainMenu scene
2. Click Play button
3. Solve arrows by clicking them
4. Verify score increases
5. Lose lives by clicking blocked arrows
6. Complete level to see victory panel
7. Click Next Level to progress
8. Verify data persists on restart
```

---

## 🚀 PART 7: BUILD & DEPLOYMENT

### Step 7.1: Build for Android

```
1. File > Build Settings
2. Switch Platform to Android
3. Player Settings:
   - Company: Your Company
   - Product Name: Arrow Puzzle
   - Version: 1.0
4. Build APK
```

### Step 7.2: Play Store Submission

```
1. Create Google Play Developer account
2. Create app listing
3. Upload APK
4. Add screenshots & description
5. Submit for review
```

---

## ✅ COMPLETION CHECKLIST

- [ ] All folders created
- [ ] All scripts created and working
- [ ] UI files created (UXML + USS)
- [ ] Scenes created and configured
- [ ] Arrow prefab created
- [ ] LevelDataAsset created
- [ ] All tests passing
- [ ] Game playable from start to finish
- [ ] Data persists between sessions
- [ ] Ready for Play Store

---

**Congratulations! You've successfully recreated the Arrow Puzzle Game!** 🎉

For questions or issues, refer to the TESTING_CHECKLIST.md file.
