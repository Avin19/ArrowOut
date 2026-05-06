using ArrowPuzzle.Model;
using ArrowPuzzle.Presenter;
using ArrowPuzzle.View;
using System.Collections.Generic;
using UnityEngine;
using BannerUIManager = ArrowPuzzle.View.UIManager;

namespace ArrowPuzzle.Grid
{
    public class GridBoard : MonoBehaviour
    {
        public int gridSize = 5;
        public GameObject arrowPrefab;
        public float cellSize = 1f;

        [Header("Grid visuals")]
        [SerializeField] Color backdropColor = new Color(0.07f, 0.09f, 0.15f, 1f);
        [SerializeField] Color cellColorA = new Color(0.14f, 0.17f, 0.26f, 1f);
        [SerializeField] Color cellColorB = new Color(0.11f, 0.13f, 0.2f, 1f);
        [SerializeField] Color gridLineColor = new Color(0.42f, 0.52f, 0.72f, 0.65f);
        [SerializeField] float cellFillRatio = 0.94f;

        [Header("Camera framing")]
        [Tooltip("Centers the board under Main Camera and sizes orthographic height/width to fit the full grid.")]
        [SerializeField] bool fitMainCameraToGrid = true;
        [SerializeField] float cameraFitPadding = 1.04f;
        [Tooltip("Approximate fraction of the screen height covered by the top HUD (UI Toolkit overlay). Used so the grid fills the remaining area.")]
        [Range(0.05f, 0.45f)]
        [SerializeField] float hudTopScreenFraction = 0.22f;
        [Tooltip("Approximate fraction of the screen height covered by bottom controls + banner ads.")]
        [Range(0f, 0.45f)]
        [SerializeField] float hudBottomScreenFraction = 0.16f;
        [Tooltip("Small extra world-space Y offset after HUD framing (negative pulls the board slightly up on screen).")]
        [SerializeField] float cameraVerticalFineTuneWorld = 0f;

        [Header("Gameplay feel")]
        [Tooltip("Blocked taps inside this window do not remove additional lives.")]
        [SerializeField] float blockedLifePenaltyCooldown = 0.6f;
        [Tooltip("Seconds allowed between solved arrows to keep combo alive.")]
        [SerializeField] float comboWindowSeconds = 2f;
        [Tooltip("Every N combo streak grants one extra score multiplier step.")]
        [SerializeField] int comboStepSize = 3;

        private List<ArrowData> arrows = new List<ArrowData>();
        private List<Arrow> arrowInstances = new List<Arrow>();
        private ArrowSolver arrowSolver;
        readonly Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();
        static Sprite _unitSprite;
        int _lastFitScreenW = -1;
        int _lastFitScreenH = -1;
        float _lastBlockedPenaltyTime = -999f;
        float _lastSolveTime = -999f;
        int _solveStreak;
        int _blockedTapStreak;

        struct MoveRecord
        {
            public ArrowDirection Direction;
            public int X;
            public int Y;
            public int Length;
            public int ScorePoints;
        }

        public void GenerateSolvableGrid()
        {
            DestroyExistingArrows();
            arrows.Clear();
            arrowInstances.Clear();
            moveHistory.Clear();
            DestroyGridVisuals();

            // Calculate arrow count based on grid size
            int arrowCount = Mathf.Max(3, gridSize * gridSize / 4);

            // Generate solvable level
            var mapData = SolvableLevelGenerator.GenerateSolvableLevel(gridSize, arrowCount, 3);
            arrows = mapData.Arrows;

            BuildGridVisuals();

            // Instantiate arrow GameObjects
            foreach (var arrowData in arrows)
            {
                if (arrowPrefab != null)
                {
                    Vector3 position = new Vector3(arrowData.X * cellSize, arrowData.Y * cellSize, -0.02f);
                    var arrowObj = Instantiate(arrowPrefab, position, Quaternion.identity, transform);
                    var arrowComponent = arrowObj.GetComponent<Arrow>();
                    if (arrowComponent != null)
                    {
                        arrowComponent.Initialize(arrowData);
                        EnsureArrowDrawOrder(arrowComponent);
                        arrowComponent.FitAndCenterInCell(cellSize);
                        arrowInstances.Add(arrowComponent);
                    }
                }
            }

            // Initialize solver
            arrowSolver = new ArrowSolver(arrows, gridSize);

            FitMainCameraToGrid();

            Debug.Log($"Generated solvable level with {arrows.Count} arrows");
        }

        void LateUpdate()
        {
            if (!fitMainCameraToGrid || !Application.isPlaying)
                return;
            if (Screen.width == _lastFitScreenW && Screen.height == _lastFitScreenH)
                return;
            FitMainCameraToGrid();
        }

        void Update()
        {
            if (!Application.isPlaying || Time.timeScale <= 0f)
                return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                    TryHandlePointer(touch.position);
                return;
            }

            if (Input.GetMouseButtonDown(0))
                TryHandlePointer(Input.mousePosition);
        }

        void TryHandlePointer(Vector2 screenPosition)
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;

            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -cam.transform.position.z));
            Collider2D[] hits = Physics2D.OverlapPointAll(world);
            if (hits == null || hits.Length == 0)
                return;

            Arrow bestArrow = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null)
                    continue;

                Arrow arrow = hit.GetComponent<Arrow>();
                if (arrow == null)
                    arrow = hit.GetComponentInParent<Arrow>();
                if (arrow == null || arrow.arrowData == null || arrow.arrowData.State != ArrowState.Idle)
                    continue;

                float d = Vector2.SqrMagnitude((Vector2)arrow.transform.position - (Vector2)world);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    bestArrow = arrow;
                }
            }

            if (bestArrow != null)
                bestArrow.TryExit();
        }

        /// <summary>
        /// Centers grid centroid at world origin and adjusts <see cref="Camera.main"/> orthographic size
        /// so the whole board fits the current screen aspect ratio.
        /// </summary>
        public void FitMainCameraToGrid()
        {
            if (!fitMainCameraToGrid)
                return;

            Camera cam = Camera.main;
            if (cam == null || !cam.orthographic)
                return;

            cam.rect = new Rect(0f, 0f, 1f, 1f);

            float mid = (gridSize - 1) * cellSize * 0.5f;
            Vector3 p = transform.localPosition;
            transform.localPosition = new Vector3(-mid, -mid, p.z);

            float span = gridSize * cellSize * Mathf.Max(1f, cameraFitPadding);
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            float hudFrac = Mathf.Clamp01(hudTopScreenFraction);
            float bottomFrac = Mathf.Clamp01(hudBottomScreenFraction);
            float playHeightFrac = Mathf.Max(0.05f, 1f - hudFrac - bottomFrac);

            float orthoFitPlayArea = span / (2f * playHeightFrac);
            float orthoFitWidth = span / (2f * Mathf.Max(0.01f, aspect));
            cam.orthographicSize = Mathf.Max(orthoFitPlayArea, orthoFitWidth) * cameraFitPadding;

            // Center the board inside the remaining play area between top and bottom UI regions.
            float camY = cam.orthographicSize * (hudFrac - bottomFrac) + cameraVerticalFineTuneWorld;
            cam.transform.position = new Vector3(0f, camY, cam.transform.position.z);

            _lastFitScreenW = Screen.width;
            _lastFitScreenH = Screen.height;
        }

        void DestroyExistingArrows()
        {
            var existing = GetComponentsInChildren<Arrow>(true);
            foreach (var a in existing)
            {
                if (a != null)
                    Destroy(a.gameObject);
            }
        }

        void DestroyGridVisuals()
        {
            Transform holder = transform.Find("GridVisuals");
            if (holder != null)
                Destroy(holder.gameObject);
        }

        static Sprite UnitSprite()
        {
            if (_unitSprite == null)
            {
                var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };
                tex.SetPixel(0, 0, Color.white);
                tex.Apply();
                _unitSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            }
            return _unitSprite;
        }

        void BuildGridVisuals()
        {
            var root = new GameObject("GridVisuals").transform;
            root.SetParent(transform, false);
            root.SetAsFirstSibling();

            float span = gridSize * cellSize;
            float mid = (gridSize - 1) * cellSize * 0.5f;

            // Panel filling grid extents — gaps between cells read as grid lines
            var backing = new GameObject("GridBackdrop");
            backing.transform.SetParent(root, false);
            backing.transform.localPosition = new Vector3(mid, mid, 0.04f);
            var backdropSr = backing.AddComponent<SpriteRenderer>();
            backdropSr.sprite = UnitSprite();
            backdropSr.color = backdropColor;
            backdropSr.sortingOrder = -40;

            float insetSurface = Mathf.Clamp(cellSize * 0.08f, 0.03f, 0.12f);
            backing.transform.localScale = new Vector3(span + insetSurface * 2f, span + insetSurface * 2f, 1f);

            float tileScale = cellSize * Mathf.Clamp(cellFillRatio, 0.8f, 0.99f);

            for (int y = 0; y < gridSize; y++)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    var cell = new GameObject($"Cell_{x}_{y}");
                    cell.transform.SetParent(root, false);
                    cell.transform.localPosition = new Vector3(x * cellSize, y * cellSize, 0.03f);

                    var sr = cell.AddComponent<SpriteRenderer>();
                    sr.sprite = UnitSprite();
                    sr.color = ((x + y) & 1) == 0 ? cellColorA : cellColorB;
                    sr.sortingOrder = -30;

                    cell.transform.localScale = new Vector3(tileScale, tileScale, 1f);
                }
            }

            BuildGridLineMesh(root, mid);
        }

        void BuildGridLineMesh(Transform parent, float gridMid)
        {
            float edgeLo = -0.5f * cellSize;
            float edgeHi = (gridSize - 0.5f) * cellSize;

            var verts = new List<Vector3>();
            var indices = new List<int>();

            void AddSegment(Vector3 a, Vector3 b)
            {
                int i = verts.Count;
                verts.Add(a);
                verts.Add(b);
                indices.Add(i);
                indices.Add(i + 1);
            }

            for (int k = 0; k <= gridSize; k++)
            {
                float xv = (-0.5f + k) * cellSize;
                AddSegment(new Vector3(xv, edgeLo, -0.01f), new Vector3(xv, edgeHi, -0.01f));
            }

            for (int k = 0; k <= gridSize; k++)
            {
                float yv = (-0.5f + k) * cellSize;
                AddSegment(new Vector3(edgeLo, yv, -0.01f), new Vector3(edgeHi, yv, -0.01f));
            }

            var mesh = new Mesh
            {
                vertices = ShiftVertsTowardsOrigin(verts.ToArray(), gridMid)
            };
            mesh.SetIndices(indices.ToArray(), MeshTopology.Lines, 0);
            mesh.RecalculateBounds();

            var lineGo = new GameObject("GridLines");
            lineGo.transform.SetParent(parent, false);
            lineGo.transform.localPosition = new Vector3(gridMid, gridMid, 0f);

            var mf = lineGo.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;

            var mr = lineGo.AddComponent<MeshRenderer>();
            Shader sh = Shader.Find("Unlit/Color");
            if (sh == null)
                sh = Shader.Find("Sprites/Default");
            var mat = new Material(sh);
            mat.color = gridLineColor;
            mr.sharedMaterial = mat;
            mr.sortingOrder = -25;
        }

        static Vector3[] ShiftVertsTowardsOrigin(Vector3[] source, float offset)
        {
            var shifted = new Vector3[source.Length];
            var delta = new Vector3(offset, offset, 0f);
            for (int i = 0; i < source.Length; i++)
                shifted[i] = source[i] - delta;
            return shifted;
        }

        static void EnsureArrowDrawOrder(Arrow arrow)
        {
            foreach (var sr in arrow.GetComponentsInChildren<SpriteRenderer>(true))
            {
                sr.sortingOrder = 10;
            }
        }

        public void GenerateGrid(float arrowDensity)
        {
            // Legacy method - now uses solvable generation
            GenerateSolvableGrid();
        }

        public bool TryMoveArrow(Arrow arrow)
        {
            if (arrowSolver == null)
                return false;

            bool success = arrowSolver.TryMoveArrow(arrow.arrowData);
            if (success)
            {
                AdvanceComboOnSolve();
                arrowInstances.Remove(arrow);

                int basePoints = 10 * arrow.arrowData.Length; // Longer arrows worth more
                int multiplier = GetCurrentComboMultiplier();
                int scorePoints = basePoints * multiplier;
                moveHistory.Push(new MoveRecord
                {
                    Direction = arrow.arrowData.Direction,
                    X = arrow.arrowData.X,
                    Y = arrow.arrowData.Y,
                    Length = arrow.arrowData.Length,
                    ScorePoints = scorePoints
                });
                var levelManager = FindObjectOfType<LevelManager>();
                if (levelManager != null)
                {
                    levelManager.AddScore(scorePoints);

                    // Update HUD score
                    var hudView = FindObjectOfType<HUDView>();
                    if (hudView != null)
                    {
                        hudView.SetScore(levelManager.GetCurrentScore());
                    }
                }


                // Check if all arrows are solved
                if (arrows.Count == 0)
                {
                    if (levelManager != null)
                    {
                        // Delay victory check to allow last arrow animation to complete
                        StartCoroutine(DelayedVictoryCheck(levelManager, 0.7f));
                    }
                }
            }
            return success;
        }

        void AdvanceComboOnSolve()
        {
            if (Time.time - _lastSolveTime <= Mathf.Max(0.2f, comboWindowSeconds))
                _solveStreak++;
            else
                _solveStreak = 1;

            _lastSolveTime = Time.time;
            _blockedTapStreak = 0;
        }

        int GetCurrentComboMultiplier()
        {
            int stepSize = Mathf.Max(2, comboStepSize);
            int bonusSteps = _solveStreak > 1 ? (_solveStreak - 1) / stepSize : 0;
            return Mathf.Clamp(1 + bonusSteps, 1, 4);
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

        public void OnPathBlocked()
        {
            _solveStreak = 0;
            _blockedTapStreak++;



            if (Time.time - _lastBlockedPenaltyTime < Mathf.Max(0.1f, blockedLifePenaltyCooldown))
                return;

            _lastBlockedPenaltyTime = Time.time;

            // Notify LevelManager to reduce lives
            var levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.LoseLife();
            }
        }

        public List<ArrowData> GetArrows() => arrows;
        public List<Arrow> GetArrowInstances() => arrowInstances;
        public bool CanUndo => moveHistory.Count > 0;

        public bool TryUndoLastMove()
        {
            if (moveHistory.Count == 0 || arrowPrefab == null)
                return false;

            var rec = moveHistory.Pop();
            var restored = new ArrowData(rec.Direction, rec.X, rec.Y, rec.Length);
            restored.State = ArrowState.Idle;
            arrows.Add(restored);

            Vector3 position = new Vector3(restored.X * cellSize, restored.Y * cellSize, -0.02f);
            var arrowObj = Instantiate(arrowPrefab, position, Quaternion.identity, transform);
            var arrowComponent = arrowObj.GetComponent<Arrow>();
            if (arrowComponent != null)
            {
                arrowComponent.Initialize(restored);
                EnsureArrowDrawOrder(arrowComponent);
                arrowComponent.FitAndCenterInCell(cellSize);
                arrowInstances.Add(arrowComponent);
            }

            arrowSolver = new ArrowSolver(arrows, gridSize);

            var levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.AddScore(-rec.ScorePoints);
                var hudView = FindObjectOfType<HUDView>();
                if (hudView != null)
                    hudView.SetScore(levelManager.GetCurrentScore());
            }

            return true;
        }

        public bool ShowHint()
        {
            var solvable = GetSolvableArrows();
            if (solvable == null || solvable.Count == 0)
                return false;

            var targetData = solvable[0];
            var targetArrow = arrowInstances.Find(a => a != null && a.arrowData == targetData);
            if (targetArrow == null)
                return false;

            targetArrow.PlayHintPulse();
            return true;
        }



    }
}
