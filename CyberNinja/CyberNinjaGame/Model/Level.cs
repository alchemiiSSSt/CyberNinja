using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberNinjaGame.Model
{
    public enum EnemyKind
    {
        Normal,
        Fast,
        Stationary
    }

    public class EnemySpec
    {
        public Direction Facing { get; private set; }
        public IReadOnlyList<Position> Waypoints { get; private set; }
        public EnemyKind Kind { get; private set; }

        public Position Start
        {
            get { return Waypoints[0]; }
        }

        public EnemySpec(Direction facing, params Position[] waypoints)
            : this(EnemyKind.Normal, facing, waypoints)
        {
        }

        public EnemySpec(EnemyKind kind, Direction facing, params Position[] waypoints)
        {
            if (waypoints == null || waypoints.Length == 0)
                throw new ArgumentException("У охранника должна быть хотя бы одна точка маршрута.");

            Kind = kind;
            Facing = facing;
            Waypoints = (Position[])waypoints.Clone();
        }
    }

    public class Level
    {
        public const char WallTile = '#';
        public const char FloorTile = '.';
        public const char PlayerTile = 'P';
        public const char ChipTile = 'C';
        public const char ExitTile = 'E';

        private readonly string[] _map;

        public string Name { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public IReadOnlyList<EnemySpec> Enemies { get; private set; }

        public Level(string[] map, IEnumerable<EnemySpec> enemies)
            : this("Без названия", map, enemies)
        {
        }

        public Level(string name, string[] map, IEnumerable<EnemySpec> enemies)
        {
            Name = name ?? "Без названия";

            if (map == null || map.Length == 0)
                throw new ArgumentException("Карта пустая.");

            Width = map[0].Length;
            Height = map.Length;

            if (Width == 0 || map.Any(row => row.Length != Width))
                throw new ArgumentException("Все строки карты должны быть одной длины.");

            if (CountTiles(map, PlayerTile) != 1)
                throw new ArgumentException("На карте должен быть ровно один старт игрока (P).");

            if (CountTiles(map, ExitTile) != 1)
                throw new ArgumentException("На карте должен быть ровно один выход (E).");

            _map = (string[])map.Clone();
            Enemies = (enemies ?? Enumerable.Empty<EnemySpec>()).ToList();

            foreach (EnemySpec spec in Enemies)
            {
                foreach (Position waypoint in spec.Waypoints)
                {
                    if (!IsInside(waypoint) || TileAt(waypoint.X, waypoint.Y) == WallTile)
                        throw new ArgumentException("Точка маршрута " + waypoint + " вне карты или в стене.");
                }
            }
        }

        public int ChipCount
        {
            get { return CountTiles(_map, ChipTile); }
        }

        public char TileAt(int x, int y)
        {
            return _map[y][x];
        }

        private bool IsInside(Position position)
        {
            return position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;
        }

        private static int CountTiles(string[] map, char tile)
        {
            return map.Sum(row => row.Count(c => c == tile));
        }
    }
}