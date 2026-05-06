using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ArrowPuzzle.View
{
    /// <summary>
    /// Ambient animated arrows behind the main-menu UI (UI Toolkit layer).
    /// </summary>
    public class MainMenuArrowBackdrop : MonoBehaviour
    {
        [SerializeField] int arrowCount = 30;
        [SerializeField] float minSpeed = 0.045f;
        [SerializeField] float maxSpeed = 0.11f;
        [SerializeField] float offscreenMargin = 0.14f;
        [Tooltip("Arrow sprite forward-axis correction. Use 180 to flip if arrows look backwards.")]
        [SerializeField] float spriteForwardAngleOffset = 90f;

        VisualElement _layer;
        Sprite _sprite;
        readonly List<Flyer> _flyers = new List<Flyer>();

        struct Flyer
        {
            public VisualElement El;
            public Vector2 Pos;
            public Vector2 Vel;
            public float RotDeg;
            public float SizePct;
        }

        /// <summary>Call before replacing the UIDocument tree (e.g. level select) so flyers don’t reference destroyed elements.</summary>
        public void ClearBackdrop()
        {
            Teardown();
        }

        public void Setup(VisualElement menuRoot)
        {
            Teardown();

            if (menuRoot == null)
                return;

            _layer = menuRoot.Q<VisualElement>("ArrowBackdrop");
            if (_layer == null)
                return;

            _sprite = Resources.Load<Sprite>("Arrows");
            if (_sprite == null)
            {
                Debug.LogWarning("MainMenuArrowBackdrop: ArrowTexture sprite not found in Resources.");
                return;
            }

            for (int i = 0; i < arrowCount; i++)
            {
                SpawnFlyer();
            }
        }

        void Teardown()
        {
            _flyers.Clear();
            if (_layer != null)
            {
                _layer.Clear();
                _layer = null;
            }
        }

        void OnDisable()
        {
            Teardown();
        }

        void Update()
        {
            if (_layer == null || _sprite == null || _flyers.Count == 0)
                return;

            float dt = Time.deltaTime;
            for (int i = 0; i < _flyers.Count; i++)
            {
                var f = _flyers[i];
                f.Pos += f.Vel * dt;

                if (IsOutside(ref f))
                    Respawn(ref f);

                Apply(ref f);
                _flyers[i] = f;
            }
        }

        bool IsOutside(ref Flyer f)
        {
            float m = offscreenMargin;
            return f.Pos.x < -m || f.Pos.x > 1f + m || f.Pos.y < -m || f.Pos.y > 1f + m;
        }

        void SpawnFlyer()
        {
            var ve = new VisualElement();
            ve.AddToClassList("menu-floating-arrow");
            ve.pickingMode = PickingMode.Ignore;
            ve.style.position = Position.Absolute;
            ve.style.backgroundImage = new StyleBackground(_sprite);
            ve.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
            ve.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            ve.style.opacity = Random.Range(0.18f, 0.42f);
            ve.style.unityBackgroundImageTintColor = new Color(0.55f, 0.92f, 1f, 1f);

            float sizePct = Random.Range(11f, 20f);
            ve.style.width = Length.Percent(sizePct);
            ve.style.height = Length.Percent(sizePct);

            SpawnOnRandomEdge(out Vector2 pos, out Vector2 vel);
            float rot = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg + spriteForwardAngleOffset;

            var f = new Flyer
            {
                El = ve,
                Pos = pos,
                Vel = vel,
                RotDeg = rot,
                SizePct = sizePct
            };

            Apply(ref f);
            _flyers.Add(f);
            _layer.Add(ve);
        }

        void Respawn(ref Flyer f)
        {
            SpawnOnRandomEdge(out f.Pos, out f.Vel);
            f.RotDeg = Mathf.Atan2(f.Vel.y, f.Vel.x) * Mathf.Rad2Deg + spriteForwardAngleOffset;
            f.SizePct = Random.Range(11f, 20f);
            f.El.style.width = Length.Percent(f.SizePct);
            f.El.style.height = Length.Percent(f.SizePct);
            f.El.style.opacity = Random.Range(0.18f, 0.42f);
        }

        void SpawnOnRandomEdge(out Vector2 pos, out Vector2 vel)
        {
            float m = offscreenMargin;
            float u = Random.Range(0f, 1f);
            float s = Random.Range(minSpeed, maxSpeed);

            switch (Random.Range(0, 4))
            {
                case 0:
                    pos = new Vector2(-m, u);
                    vel = new Vector2(s, 0f);
                    break;
                case 1:
                    pos = new Vector2(1f + m, u);
                    vel = new Vector2(-s, 0f);
                    break;
                case 2:
                    pos = new Vector2(u, -m);
                    vel = new Vector2(0f, s);
                    break;
                default:
                    pos = new Vector2(u, 1f + m);
                    vel = new Vector2(0f, -s);
                    break;
            }
        }

        void Apply(ref Flyer f)
        {
            float half = f.SizePct * 0.5f;
            f.El.style.left = Length.Percent(f.Pos.x * 100f - half);
            f.El.style.top = Length.Percent(f.Pos.y * 100f - half);
            f.El.style.rotate = new StyleRotate(new Rotate(new Angle(f.RotDeg)));
        }
    }
}
