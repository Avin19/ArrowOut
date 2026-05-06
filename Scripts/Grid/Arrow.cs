using System.Collections;
using UnityEngine;
using ArrowPuzzle.Model;

namespace ArrowPuzzle.Grid
{
    public class Arrow : MonoBehaviour
    {
        public ArrowData arrowData;
        private SpriteRenderer spriteRenderer;
        private Collider2D arrowCollider;
        private GridBoard gridBoard;
        Coroutine _blockedFeedbackRoutine;
        Coroutine _hintRoutine;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            arrowCollider = GetComponent<Collider2D>();
            gridBoard = GetComponentInParent<GridBoard>();

            var box = arrowCollider as BoxCollider2D;
            if (box != null)
                box.size = new Vector2(11f, 11f);
        }

        public void Initialize(ArrowData data)
        {
            arrowData = data;
            UpdateVisuals();
        }

        /// <summary>
        /// Shrinks the arrow so it fits inside a cell and aligns rendered bounds with the cell center (handles sprites whose pivot isn’t the visual center).
        /// </summary>
        public void FitAndCenterInCell(float cellSize, float fillRatio = 0.82f)
        {
            if (spriteRenderer == null || spriteRenderer.sprite == null || gridBoard == null)
                return;

            Bounds wb = spriteRenderer.bounds;
            float maxExt = Mathf.Max(wb.extents.x, wb.extents.y);
            float halfAllow = cellSize * Mathf.Clamp(fillRatio, 0.3f, 1f) * 0.5f;
            if (maxExt > Mathf.Epsilon && maxExt > halfAllow)
                transform.localScale *= halfAllow / maxExt;

            Vector3 cellCenterWorld = gridBoard.transform.TransformPoint(
                new Vector3(arrowData.X * cellSize, arrowData.Y * cellSize, transform.localPosition.z));

            wb = spriteRenderer.bounds;
            transform.position += cellCenterWorld - wb.center;
        }

        void UpdateVisuals()
        {
            // Rotate based on direction
            switch (arrowData.Direction)
            {
                case ArrowDirection.Up:
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                    break;
                case ArrowDirection.Down:
                    transform.rotation = Quaternion.Euler(0, 0, 180);
                    break;
                case ArrowDirection.Left:
                    transform.rotation = Quaternion.Euler(0, 0, 90);
                    break;
                case ArrowDirection.Right:
                    transform.rotation = Quaternion.Euler(0, 0, -90);
                    break;
            }

            // Scale based on length (visual feedback)
            float scale = 0.8f + (arrowData.Length * 0.2f);
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        public void Solve()
        {
            arrowData.State = ArrowState.Solved;
            int cellsToEdge = CountCellsAlongExitRay();
            StartCoroutine(SolveAnimation(cellsToEdge));
        }

        int CountCellsAlongExitRay()
        {
            int g = gridBoard != null ? gridBoard.gridSize : 8;
            Vector2Int step = DirectionToVector2Int(arrowData.Direction);
            Vector2Int check = new Vector2Int(arrowData.X, arrowData.Y) + step;
            int n = 0;
            while (check.x >= 0 && check.x < g && check.y >= 0 && check.y < g)
            {
                n++;
                check += step;
            }

            return n;
        }

        static Vector2Int DirectionToVector2Int(ArrowDirection d)
        {
            switch (d)
            {
                case ArrowDirection.Up: return Vector2Int.up;
                case ArrowDirection.Down: return Vector2Int.down;
                case ArrowDirection.Left: return Vector2Int.left;
                case ArrowDirection.Right: return Vector2Int.right;
                default: return Vector2Int.zero;
            }
        }

        IEnumerator SolveAnimation(int cellsAlongPath)
        {
            float cs = gridBoard != null ? gridBoard.cellSize : 1f;
            float overshoot = cs * 0.45f;
            float travel = Mathf.Max(cs * 0.35f, cellsAlongPath * cs + overshoot);

            float duration = Mathf.Clamp(0.28f + 0.055f * Mathf.Max(1, cellsAlongPath), 0.35f, 1.75f);
            float elapsed = 0f;
            Vector3 startPos = transform.position;
            Vector3 endPos = startPos + (Vector3)GetDirectionVector() * travel;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
                yield return null;
            }

            Destroy(gameObject);
        }

        Vector2 GetDirectionVector()
        {
            switch (arrowData.Direction)
            {
                case ArrowDirection.Up: return Vector2.up;
                case ArrowDirection.Down: return Vector2.down;
                case ArrowDirection.Left: return Vector2.left;
                case ArrowDirection.Right: return Vector2.right;
                default: return Vector2.zero;
            }
        }

        void OnMouseDown()
        {
            if (arrowData.State == ArrowState.Idle && gridBoard != null)
            {
                TryExit();
            }
        }

        public void TryExit()
        {
            if (gridBoard != null)
            {
                bool success = gridBoard.TryMoveArrow(this);
                if (success)
                {
                    Solve();
                }
                else
                {
                    if (_blockedFeedbackRoutine != null)
                        StopCoroutine(_blockedFeedbackRoutine);
                    _blockedFeedbackRoutine = StartCoroutine(BlockedTapFeedback());

                    Debug.Log($"Arrow at ({arrowData.X}, {arrowData.Y}) blocked — path not clear.");
                    gridBoard.OnPathBlocked();
                }
            }
        }

        IEnumerator BlockedTapFeedback()
        {
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(1f, 0.55f, 0.15f);
            yield return new WaitForSeconds(0.22f);
            if (spriteRenderer != null && arrowData.State == ArrowState.Idle)
                spriteRenderer.color = Color.white;
            _blockedFeedbackRoutine = null;
        }

        public void PlayHintPulse(float duration = 0.45f)
        {
            if (_hintRoutine != null)
                StopCoroutine(_hintRoutine);
            _hintRoutine = StartCoroutine(HintPulse(duration));
        }

        IEnumerator HintPulse(float duration)
        {
            if (spriteRenderer == null)
                yield break;

            Color baseColor = spriteRenderer.color;
            Color hintColor = new Color(0.45f, 0.85f, 1f, 1f);
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.PingPong(t * 6f, 1f);
                spriteRenderer.color = Color.Lerp(baseColor, hintColor, p);
                yield return null;
            }
            spriteRenderer.color = baseColor;
            _hintRoutine = null;
        }
    }
}
