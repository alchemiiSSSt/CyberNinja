using System.Collections.Generic;

namespace CyberNinjaGame.Model
{
    public static class Pathfinder
    {
        private static readonly Direction[] Directions =
        {
            Direction.Up, Direction.Down, Direction.Left, Direction.Right
        };

        public static Position? NextStep(GameModel model, Position start, Position goal)
        {
            if (start == goal || !model.IsWalkable(goal))
                return null;

            var visited = new bool[model.Width, model.Height];
            var previous = new Position[model.Width, model.Height];
            var queue = new Queue<Position>();

            visited[start.X, start.Y] = true;
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                Position current = queue.Dequeue();
                if (current == goal)
                    break;

                foreach (Direction direction in Directions)
                {
                    Position next = current.Move(direction);
                    if (!model.IsWalkable(next) || visited[next.X, next.Y])
                        continue;

                    visited[next.X, next.Y] = true;
                    previous[next.X, next.Y] = current;
                    queue.Enqueue(next);
                }
            }

            if (!visited[goal.X, goal.Y])
                return null;

            Position step = goal;
            while (previous[step.X, step.Y] != start)
                step = previous[step.X, step.Y];
            return step;
        }
    }
}
