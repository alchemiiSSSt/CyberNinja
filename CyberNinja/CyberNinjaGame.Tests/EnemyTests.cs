using System.Collections.Generic;
using System.Linq;
using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class EnemyTests
    {
        // ---------- патруль ----------

        [TestMethod]
        public void Patrol_WalksBackAndForthBetweenWaypoints()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.HiddenPlayerCorridor(),
                new EnemySpec(Direction.Right, new Position(3, 1), new Position(6, 1)));

            var xs = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                model.TryWait();
                xs.Add(model.Enemies[0].Position.X);
            }

            CollectionAssert.AreEqual(new[] { 4, 5, 6, 5, 4, 3, 4, 5 }, xs);
            Assert.AreEqual(EnemyMode.Patrol, model.Enemies[0].Mode);
            Assert.AreEqual(GameState.Playing, model.State);
        }

        [TestMethod]
        public void Patrol_GuardFacesWhereItWalks()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.HiddenPlayerCorridor(),
                new EnemySpec(Direction.Right, new Position(3, 1), new Position(6, 1)));

            for (int i = 0; i < 4; i++)
                model.TryWait();

            Assert.AreEqual(Direction.Left, model.Enemies[0].Facing);
        }

        [TestMethod]
        public void Patrol_WithSingleWaypoint_StandsStill()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.HiddenPlayerCorridor(),
                new EnemySpec(Direction.Right, new Position(5, 1)));

            model.TryWait();
            model.TryWait();

            Assert.AreEqual(new Position(5, 1), model.Enemies[0].Position);
        }

        [TestMethod]
        public void Guards_DoNotStandInTheSameCell()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.HiddenPlayerCorridor(),
                new EnemySpec(Direction.Right, new Position(3, 1), new Position(9, 1)),
                new EnemySpec(Direction.Left, new Position(4, 1)));

            model.TryWait();

            Assert.AreEqual(new Position(3, 1), model.Enemies[0].Position);
            Assert.AreEqual(new Position(4, 1), model.Enemies[1].Position);
        }

        // ---------- конус зрения ----------

        private static Enemy GuardAt(int x, int y, Direction facing)
        {
            GameModel model = TestHelpers.Build(
                new[]
                {
                    "P.........E",
                    "...........",
                    "...........",
                    "...........",
                    "..........."
                },
                new EnemySpec(facing, new Position(x, y)));
            return model.Enemies[0];
        }

        [TestMethod]
        public void Cone_CoversFourCellsAheadAndWidensWithDistance()
        {
            Enemy guard = GuardAt(5, 2, Direction.Right);

            Assert.IsTrue(guard.IsInVisionCone(new Position(6, 2)));
            Assert.IsTrue(guard.IsInVisionCone(new Position(9, 2)));
            Assert.IsFalse(guard.IsInVisionCone(new Position(10, 2)));

            Assert.IsFalse(guard.IsInVisionCone(new Position(6, 3)));
            Assert.IsTrue(guard.IsInVisionCone(new Position(7, 3)));
            Assert.IsFalse(guard.IsInVisionCone(new Position(7, 4)));
            Assert.IsTrue(guard.IsInVisionCone(new Position(9, 4)));
            Assert.IsFalse(guard.IsInVisionCone(new Position(9, 5)));
        }

        [TestMethod]
        public void Cone_DoesNotCoverCellsBehindOrUnderTheGuard()
        {
            Enemy guard = GuardAt(5, 2, Direction.Right);

            Assert.IsFalse(guard.IsInVisionCone(new Position(4, 2)));
            Assert.IsFalse(guard.IsInVisionCone(new Position(5, 2)));
            Assert.IsFalse(guard.IsInVisionCone(new Position(1, 2)));
        }

        [TestMethod]
        public void Cone_FollowsFacingDirection()
        {
            Enemy left = GuardAt(5, 2, Direction.Left);
            Assert.IsTrue(left.IsInVisionCone(new Position(3, 2)));
            Assert.IsFalse(left.IsInVisionCone(new Position(7, 2)));

            Enemy up = GuardAt(5, 3, Direction.Up);
            Assert.IsTrue(up.IsInVisionCone(new Position(5, 1)));
            Assert.IsFalse(up.IsInVisionCone(new Position(5, 4)));

            Enemy down = GuardAt(5, 0, Direction.Down);
            Assert.IsTrue(down.IsInVisionCone(new Position(5, 3)));
            Assert.IsFalse(down.IsInVisionCone(new Position(5, 0)));
        }

        [TestMethod]
        public void VisibleCells_InOpenRoom_Are12()
        {
            GameModel model = TestHelpers.Build(
                new[]
                {
                    "P.........E",
                    "...........",
                    "...........",
                    "...........",
                    "..........."
                },
                new EnemySpec(Direction.Right, new Position(5, 2)));

            List<Position> cells = model.Enemies[0].GetVisibleCells(model).ToList();

            Assert.AreEqual(12, cells.Count);
            Assert.IsTrue(cells.Contains(new Position(6, 2)));
            Assert.IsTrue(cells.Contains(new Position(9, 0)));
            Assert.IsTrue(cells.Contains(new Position(9, 4)));
        }

        [TestMethod]
        public void Wall_BlocksVisionAndIsNotVisibleItself()
        {
            GameModel model = TestHelpers.Build(
                new[]
                {
                    "###########",
                    "#P.......E#",
                    "#...#.....#",
                    "###########"
                },
                new EnemySpec(Direction.Right, new Position(2, 2)));
            Enemy guard = model.Enemies[0];

            Assert.IsTrue(guard.CanSee(model, new Position(3, 2)));
            Assert.IsFalse(guard.CanSee(model, new Position(5, 2)));

            List<Position> cells = guard.GetVisibleCells(model).ToList();
            Assert.IsTrue(cells.Contains(new Position(3, 2)));
            Assert.IsFalse(cells.Contains(new Position(4, 2)));
            Assert.IsFalse(cells.Contains(new Position(5, 2)));
        }

        // ---------- погоня ----------

        [TestMethod]
        public void GuardSeesPlayerInCone_StartsChasing()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.OpenRoom(),
                new EnemySpec(Direction.Left, new Position(6, 2)));
            Enemy guard = model.Enemies[0];

            Assert.IsFalse(guard.CanSee(model, model.Player.Position));
            Assert.AreEqual(EnemyMode.Patrol, guard.Mode);

            model.TryMovePlayer(Direction.Right);

            Assert.AreEqual(EnemyMode.Chase, guard.Mode);
            Assert.AreEqual(new Position(5, 2), guard.Position);
        }

        [TestMethod]
        public void GuardBehindPlayer_DoesNotNoticeHim()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.OpenRoom(),
                new EnemySpec(Direction.Right, new Position(3, 2), new Position(8, 1)));

            Assert.IsFalse(model.Enemies[0].CanSee(model, model.Player.Position));
        }

        [TestMethod]
        public void LostPlayer_GuardGivesUpAndReturnsToPatrol()
        {
            // Игрок убегает по коридору, сворачивает в боковой тупик и пережидает там.
            GameModel model = TestHelpers.Build(
                new[]
                {
                    "#########",
                    "#...P...#",
                    "#######.#",
                    "#######.#",
                    "#E#######"
                },
                new EnemySpec(Direction.Right, new Position(1, 1)));
            Enemy guard = model.Enemies[0];

            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Down);
            model.TryMovePlayer(Direction.Down);

            Assert.AreEqual(GameState.Playing, model.State);
            Assert.AreEqual(EnemyMode.Chase, guard.Mode);

            model.TryWait();
            model.TryWait();

            Assert.AreEqual(EnemyMode.Patrol, guard.Mode);

            for (int i = 0; i < 6; i++)
                model.TryWait();

            Assert.AreEqual(new Position(1, 1), guard.Position);
            Assert.AreEqual(GameState.Playing, model.State);
        }

        [TestMethod]
        public void Chase_ReachesPlayerCaughtInDeadEnd()
        {
            GameModel model = TestHelpers.Build(
                new[] { "#########", "#P.....E#", "#########" },
                new EnemySpec(Direction.Left, new Position(5, 1)));

            for (int i = 0; i < 4 && model.State == GameState.Playing; i++)
                model.TryWait();

            Assert.AreEqual(GameState.Lost, model.State);
        }
    }
}
