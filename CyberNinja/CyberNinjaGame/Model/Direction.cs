namespace CyberNinjaGame.Model
{
    public enum Direction
    {
        None,
        Up,
        Down,
        Left,
        Right
    }

    public static class DirectionExtensions
    {
        public static Position ToDelta(this Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: return new Position(0, -1);
                case Direction.Down: return new Position(0, 1);
                case Direction.Left: return new Position(-1, 0);
                case Direction.Right: return new Position(1, 0);
                default: return new Position(0, 0);
            }
        }
    }
}
