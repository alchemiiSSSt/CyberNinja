using System;

namespace CyberNinjaGame.Model
{
    public struct Position : IEquatable<Position>
    {
        public int X { get; }
        public int Y { get; }

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Position Move(Direction direction)
        {
            Position delta = direction.ToDelta();
            return new Position(X + delta.X, Y + delta.Y);
        }

        public bool Equals(Position other)
        {
            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            return obj is Position && Equals((Position)obj);
        }

        public override int GetHashCode()
        {
            unchecked { return (X * 397) ^ Y; }
        }

        public static bool operator ==(Position a, Position b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(Position a, Position b)
        {
            return !a.Equals(b);
        }

        public override string ToString()
        {
            return "(" + X + ", " + Y + ")";
        }
    }
}
