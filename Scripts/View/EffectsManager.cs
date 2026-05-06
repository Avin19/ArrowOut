using UnityEngine;

namespace ArrowPuzzle.View
{
    public class EffectsManager : MonoBehaviour
    {
        public static EffectsManager Instance;
        public ParticleSystem powerUpEffect;

        void Awake()
        {
            Instance = this;
        }

        public void PlayPowerUpEffect(Vector3? position = null)
        {
            if (powerUpEffect != null)
            {
                if (position.HasValue)
                {
                    powerUpEffect.transform.position = position.Value;
                }
                powerUpEffect.Play();
            }
        }
    }
}
