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
