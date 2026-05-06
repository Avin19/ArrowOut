using UnityEngine;

namespace ArrowPuzzle.Model
{
    public enum ArrowDirection { Up, Down, Left, Right }
    public enum ArrowState { Idle, Selected, Solved }
    public class ArrowData
    {
        public ArrowDirection Direction;
        public ArrowState State;
        public int X;
        public int Y;
        public int Length;

        public ArrowData(ArrowDirection direction, int x, int y, int length = 1)
        {
            Direction = direction;
            State = ArrowState.Idle;
            X = x;
            Y = y;
            Length = Mathf.Max(1, length);
        }
    }
}
