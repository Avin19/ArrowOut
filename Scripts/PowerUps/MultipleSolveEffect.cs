using System.Collections;
using UnityEngine;

namespace ArrowPuzzle.PowerUps
{
    public class MultipleSolveEffect : MonoBehaviour
    {
        public GameObject glowEffectPrefab;
        public float glowDuration = 0.5f;
        public void PlayGlowEffect(Transform arrowTransform)
        {
            var effect = Instantiate(glowEffectPrefab, arrowTransform.position, Quaternion.identity);
            Destroy(effect, glowDuration);
        }
    }
}
