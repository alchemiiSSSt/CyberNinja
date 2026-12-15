using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberNinjaGame.Model
{
    public class Enemy
    {
        private readonly Position[] _waypoints;
        private int _waypointIndex;
        private int _waypointStep = 1;
        private Position _lastKnown;
        private int _alertLeft;
        private EnemyKind _kind;

        public Position Position { get; private set; }
        public Direction Facing { get; private set; }
        public EnemyMode Mode { get; private set; }
        public EnemyKind Kind { get { return _kind; } }

        public int VisionRange
        {
            get { return _kind == EnemyKind.Fast ? 2 : 4; }
        }

        public const int AlertMemory = 3;

        public Enemy(EnemySpec spec)
        {
            _kind = spec.Kind;
            _waypoints = spec.Waypoints.ToArray();
            Position = _waypoints[0];
            Facing = spec.Facing == Direction.None ? Direction.Down : spec.Facing;
            Mode = EnemyMode.Patrol;
        }

        public bool IsInVisionCone(Position target)
        {
            Position forward = Facing.ToDelta();
            Position side = SideVector(forward);

            int dx = target.X - Position.X;
            int dy = target.Y - Position.Y;
            int ahead = dx * forward.X + dy * forward.Y;
            int across = Math.Abs(dx * side.X + dy * side.Y);

            return ahead >= 1 && ahead <= VisionRange && across <= ahead / 2;
        }

        public bool CanSee(GameModel model, Position target)
        {
            return IsInVisionCone(target) && model.HasLineOfSight(Position, target);
        }

        public IEnumerable<Position> GetVisibleCells(GameModel model)
        {
            Position forward = Facing.ToDelta();
            Position side = SideVector(forward);

            for (int ahead = 1; ahead <= VisionRange; ahead++)
            {
                for (int across = -(ahead / 2); across <= ahead / 2; across++)
                {
                    var cell = new Position(
                        Position.X + forward.X * ahead + side.X * across,
                        Position.Y + forward.Y * ahead + side.Y * across);

                    if (model.IsWalkable(cell) && model.HasLineOfSight(Position, cell))
                        yield return cell;
                }
            }
        }

        public void TakeTurn(GameModel model)
        {
            if (_kind == EnemyKind.Fast)
            {
                TakeSingleStep(model);
                if (model.State != GameState.Lost)
                    TakeSingleStep(model);
            }
            else
            {
                TakeSingleStep(model);
            }
        }

        private void TakeSingleStep(GameModel model)
        {
            bool seesPlayer = Notice(model);

            if (!seesPlayer && Mode == EnemyMode.Chase)
            {
                _alertLeft--;
                if (_alertLeft <= 0)
                    Mode = EnemyMode.Patrol;
            }

            Position target = Mode == EnemyMode.Chase ? _lastKnown : NextPatrolTarget();
            StepToward(model, target);

            Notice(model);
        }

        private bool Notice(GameModel model)
        {
            Position playerPosition = model.Player.Position;
            if (!CanSee(model, playerPosition))
                return false;

            Mode = EnemyMode.Chase;
            _lastKnown = playerPosition;
            _alertLeft = AlertMemory;
            return true;
        }

        private Position NextPatrolTarget()
        {
            if (_kind == EnemyKind.Stationary)
                return Position; 

            if (_waypoints.Length > 1 && Position == _waypoints[_waypointIndex])
            {
                int next = _waypointIndex + _waypointStep;
                if (next < 0 || next >= _waypoints.Length)
                {
                    _waypointStep = -_waypointStep;
                    next = _waypointIndex + _waypointStep;
                }
                _waypointIndex = next;
            }
            return _waypoints[_waypointIndex];
        }

        private void StepToward(GameModel model, Position target)
        {
            if (Position == target)
                return;

            Position? next = Pathfinder.NextStep(model, Position, target);
            if (!next.HasValue || model.IsEnemyAt(next.Value, this))
                return;

            Facing = DirectionBetween(Position, next.Value);
            Position = next.Value;
        }

        private static Direction DirectionBetween(Position origin, Position destination)
        {
            if (destination.X > origin.X) return Direction.Right;
            if (destination.X < origin.X) return Direction.Left;
            if (destination.Y > origin.Y) return Direction.Down;
            return Direction.Up;
        }

        private static Position SideVector(Position forward)
        {
            return forward.Y != 0 ? new Position(1, 0) : new Position(0, 1);
        }
    }
}