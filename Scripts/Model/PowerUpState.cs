namespace ArrowPuzzle.Model
{
    public enum PowerUpType { None, MultipleSolve }
    public class PowerUpState
    {
        public PowerUpType Type;
        public bool IsActive;
        public PowerUpState(PowerUpType type)
        {
            Type = type;
            IsActive = false;
        }
    }
}
