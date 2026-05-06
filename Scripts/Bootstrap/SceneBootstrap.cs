using UnityEngine;
using ArrowPuzzle.Grid;
using ArrowPuzzle.View;

namespace ArrowPuzzle.Bootstrap
{
    public class SceneBootstrap : MonoBehaviour
    {
        public GameObject gridBoardPrefab;
        public GameObject hudPrefab;
        void Awake()
        {
            // Instantiate grid board
            var gridObj = Instantiate(gridBoardPrefab, Vector3.zero, Quaternion.identity);
            gridObj.name = "GridBoard";
            // Instantiate HUD
            var hudObj = Instantiate(hudPrefab);
            hudObj.name = "HUD";
        }
    }
}
