using UnityEngine;

namespace ArrowPuzzle.View
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;
        public HUDView hudView;

        void Awake()
        {
            Instance = this;
        }

        public void ShowMessageBanner(string message)
        {
            if (hudView != null)
                hudView.ShowPowerUpBanner(message);
        }

        public void HideMessageBanner()
        {
            if (hudView != null)
                hudView.HidePowerUpBanner();
        }

    }
}
