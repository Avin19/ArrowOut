using System.Collections.Generic;
using ArrowPuzzle.Model;
using ArrowPuzzle.View;

namespace ArrowPuzzle.Presenter
{
    public class ArrowManager
    {
        public List<ArrowData> Arrows { get; private set; }
        public ArrowManager(List<ArrowData> arrows)
        {
            Arrows = arrows;
        }
        public List<ArrowData> GetSolvableArrows()
        {
            // Placeholder for actual solvability logic
            return Arrows.FindAll(a => a.State == ArrowState.Idle);
        }
    }
}
