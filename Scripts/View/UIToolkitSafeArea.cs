using UnityEngine;
using UnityEngine.UIElements;

namespace ArrowPuzzle.View
{
    /// <summary>
    /// Applies device safe-area paddings to a UI Toolkit root element.
    /// </summary>
    public static class UIToolkitSafeArea
    {
        public static void Apply(VisualElement root, float extraTop = 0f, float extraBottom = 0f)
        {
            if (root == null)
                return;

            Rect sa = Screen.safeArea;
            float left = sa.xMin;
            float right = Mathf.Max(0f, Screen.width - sa.xMax);
            float top = Mathf.Max(0f, Screen.height - sa.yMax) + Mathf.Max(0f, extraTop);
            float bottom = sa.yMin + Mathf.Max(0f, extraBottom);

            root.style.paddingLeft = left;
            root.style.paddingRight = right;
            root.style.paddingTop = top;
            root.style.paddingBottom = bottom;
        }
    }
}
