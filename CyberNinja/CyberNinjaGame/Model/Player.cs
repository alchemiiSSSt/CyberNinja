namespace CyberNinjaGame.Model
{
    public class Player
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public Position Position
        {
            get { return new Position(X, Y); }
        }

        public Player(int startX, int startY)
        {
            X = startX;
            Y = startY;
        }

        public void MoveTo(Position position)
        {
            X = position.X;
            Y = position.Y;
        }
    }
}
