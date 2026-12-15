using System;
using System.Collections.Generic;

namespace CyberNinjaGame.Model
{

    public class GameModel
    {
        private readonly Level _level;
        private readonly HashSet<Position> _chips = new HashSet<Position>();
        private readonly List<Enemy> _enemies = new List<Enemy>();
        private bool[,] _walls;

        public int Width { get { return _level.Width; } }
        public int Height { get { return _level.Height; } }

        public Player Player { get; private set; }
        public Position StartPosition { get; private set; }
        public Position ExitPosition { get; private set; }

        public IReadOnlyList<Enemy> Enemies { get { return _enemies; } }
        public IEnumerable<Position> Chips { get { return _chips; } }

        public int TotalChips { get; private set; }
        public int CollectedChips { get { return TotalChips - _chips.Count; } }

        public bool ExitOpen { get { return _chips.Count == 0; } }

        public int TurnCount { get; private set; }
        public GameState State { get; private set; }

        public GameModel(Level level)
        {
            if (level == null)
                throw new ArgumentNullException("level");

            _level = level;
            Reset();
        }

        public void Reset()
        {
            _walls = new bool[Width, Height];
            _chips.Clear();
            _enemies.Clear();

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    switch (_level.TileAt(x, y))
                    {
                        case Level.WallTile:
                            _walls[x, y] = true;
                            break;
                        case Level.ChipTile:
                            _chips.Add(new Position(x, y));
                            break;
                        case Level.PlayerTile:
                            StartPosition = new Position(x, y);
                            break;
                        case Level.ExitTile:
                            ExitPosition = new Position(x, y);
                            break;
                    }
                }
            }

            Player = new Player(StartPosition.X, StartPosition.Y);

            foreach (EnemySpec spec in _level.Enemies)
                _enemies.Add(new Enemy(spec));

            TotalChips = _chips.Count;
            TurnCount = 0;
            State = GameState.Playing;
        }

        public bool IsInside(Position position)
        {
            return position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;
        }

        public bool IsWall(Position position)
        {
            return !IsInside(position) || _walls[position.X, position.Y];
        }

        public bool IsWalkable(Position position)
        {
            return !IsWall(position);
        }

        public bool HasChipAt(Position position)
        {
            return _chips.Contains(position);
        }

        public Enemy EnemyAt(Position position)
        {
            return FindEnemy(position, null);
        }

        public bool IsEnemyAt(Position position, Enemy except)
        {
            return FindEnemy(position, except) != null;
        }

        public bool HasLineOfSight(Position a, Position b)
        {
            int x = a.X;
            int y = a.Y;
            int dx = Math.Abs(b.X - a.X);
            int dy = Math.Abs(b.Y - a.Y);
            int stepX = a.X < b.X ? 1 : -1;
            int stepY = a.Y < b.Y ? 1 : -1;
            int error = dx - dy;

            while (true)
            {
                var current = new Position(x, y);
                if (current != a && current != b && IsWall(current))
                    return false;
                if (current == b)
                    return true;

                int doubled = 2 * error;
                if (doubled > -dy)
                {
                    error -= dy;
                    x += stepX;
                }
                if (doubled < dx)
                {
                    error += dx;
                    y += stepY;
                }
            }
        }

  
        public bool TryMovePlayer(Direction direction)
        {
            if (State != GameState.Playing || direction == Direction.None)
                return false;

            Position target = Player.Position.Move(direction);
            if (!IsWalkable(target))
                return false;

            Player.MoveTo(target);
            _chips.Remove(target);

            FinishPlayerTurn();
            return true;
        }

        public bool TryWait()
        {
            if (State != GameState.Playing)
                return false;

            FinishPlayerTurn();
            return true;
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
                State = GameState.Paused;
            else if (State == GameState.Paused)
                State = GameState.Playing;
        }

        private void FinishPlayerTurn()
        {
            TurnCount++;

            if (IsEnemyAt(Player.Position, null))
            {
                State = GameState.Lost;
                return;
            }

            if (Player.Position == ExitPosition && ExitOpen)
            {
                State = GameState.Won;
                return;
            }

            foreach (Enemy enemy in _enemies)
            {
                enemy.TakeTurn(this);
                if (enemy.Position == Player.Position)
                {
                    State = GameState.Lost;
                    return;
                }
            }
        }

        private Enemy FindEnemy(Position position, Enemy except)
        {
            foreach (Enemy enemy in _enemies)
            {
                if (enemy != except && enemy.Position == position)
                    return enemy;
            }
            return null;
        }
    }
}
