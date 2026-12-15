using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class GameModelTests
    {
        [TestMethod]
        public void NewGame_PlayerStandsOnStart_StateIsPlaying()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Assert.AreEqual(new Position(1, 2), model.Player.Position);
            Assert.AreEqual(GameState.Playing, model.State);
            Assert.AreEqual(0, model.TurnCount);
        }

        [TestMethod]
        public void Move_ToFreeCell_ChangesPositionAndCountsTurn()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            bool moved = model.TryMovePlayer(Direction.Right);

            Assert.IsTrue(moved);
            Assert.AreEqual(new Position(2, 2), model.Player.Position);
            Assert.AreEqual(1, model.TurnCount);
        }

        [TestMethod]
        public void Move_IntoWall_IsRejectedAndTurnIsNotSpent()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());
            model.TryMovePlayer(Direction.Up);
            model.TryMovePlayer(Direction.Up);

            Assert.AreEqual(new Position(1, 1), model.Player.Position);
            Assert.AreEqual(1, model.TurnCount);
        }

        [TestMethod]
        public void Move_BeyondFieldBorder_IsRejected()
        {
            GameModel model = TestHelpers.Build(new[] { "PCE" });

            Assert.IsFalse(model.TryMovePlayer(Direction.Left));
            Assert.IsFalse(model.TryMovePlayer(Direction.Up));
            Assert.IsFalse(model.TryMovePlayer(Direction.Down));
            Assert.AreEqual(new Position(0, 0), model.Player.Position);
        }

        [TestMethod]
        public void Move_WithDirectionNone_DoesNothing()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Assert.IsFalse(model.TryMovePlayer(Direction.None));
            Assert.AreEqual(0, model.TurnCount);
        }

        [TestMethod]
        public void StepOnChip_CollectsIt()
        {
            GameModel model = TestHelpers.Build(new[] { "PC.E" });

            Assert.AreEqual(1, model.TotalChips);
            model.TryMovePlayer(Direction.Right);

            Assert.AreEqual(1, model.CollectedChips);
            Assert.IsFalse(model.HasChipAt(new Position(1, 0)));
            Assert.IsTrue(model.ExitOpen);
        }

        [TestMethod]
        public void Exit_StaysClosedUntilAllChipsAreCollected()
        {
            // P E C : выход стоит раньше чипа
            GameModel model = TestHelpers.Build(new[] { "PEC" });

            model.TryMovePlayer(Direction.Right);
            Assert.AreEqual(GameState.Playing, model.State);
            Assert.IsFalse(model.ExitOpen);

            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Left);
            Assert.AreEqual(GameState.Won, model.State);
        }

        [TestMethod]
        public void ReachingOpenExit_WinsTheGame()
        {
            GameModel model = TestHelpers.Build(new[] { "PCE" });

            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Right);

            Assert.AreEqual(GameState.Won, model.State);
            Assert.AreEqual(2, model.TurnCount);
        }

        [TestMethod]
        public void AfterVictory_MovesAreIgnored()
        {
            GameModel model = TestHelpers.Build(new[] { "PCE." });
            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Right);

            Assert.IsFalse(model.TryMovePlayer(Direction.Right));
            Assert.IsFalse(model.TryWait());
            Assert.AreEqual(new Position(2, 0), model.Player.Position);
        }

        [TestMethod]
        public void Pause_BlocksMovesUntilResumed()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            model.TogglePause();
            Assert.AreEqual(GameState.Paused, model.State);
            Assert.IsFalse(model.TryMovePlayer(Direction.Right));
            Assert.AreEqual(new Position(1, 2), model.Player.Position);

            model.TogglePause();
            Assert.AreEqual(GameState.Playing, model.State);
            Assert.IsTrue(model.TryMovePlayer(Direction.Right));
        }

        [TestMethod]
        public void Pause_DoesNotMoveGuards()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.HiddenPlayerCorridor(),
                new EnemySpec(Direction.Right, new Position(3, 1), new Position(6, 1)));

            model.TogglePause();
            model.TryWait();

            Assert.AreEqual(new Position(3, 1), model.Enemies[0].Position);
        }

        [TestMethod]
        public void Pause_DoesNothingAfterGameOver()
        {
            GameModel model = TestHelpers.Build(new[] { "PCE" });
            model.TryMovePlayer(Direction.Right);
            model.TryMovePlayer(Direction.Right);

            model.TogglePause();

            Assert.AreEqual(GameState.Won, model.State);
        }

        [TestMethod]
        public void Reset_RestoresStartState()
        {
            GameModel model = TestHelpers.Build(
                new[] { "############", "#PC.......E#", "############" },
                new EnemySpec(Direction.Left, new Position(9, 1), new Position(6, 1)));
            model.TryMovePlayer(Direction.Right);
            model.TryWait();

            model.Reset();

            Assert.AreEqual(new Position(1, 1), model.Player.Position);
            Assert.AreEqual(0, model.CollectedChips);
            Assert.IsTrue(model.HasChipAt(new Position(2, 1)));
            Assert.AreEqual(0, model.TurnCount);
            Assert.AreEqual(GameState.Playing, model.State);
            Assert.AreEqual(new Position(9, 1), model.Enemies[0].Position);
        }

        [TestMethod]
        public void Wait_SpendsTurnAndGuardsMove()
        {
            GameModel model = TestHelpers.Build(
                TestHelpers.HiddenPlayerCorridor(),
                new EnemySpec(Direction.Right, new Position(3, 1), new Position(6, 1)));

            Assert.IsTrue(model.TryWait());

            Assert.AreEqual(1, model.TurnCount);
            Assert.AreEqual(new Position(1, 1), model.Player.Position);
            Assert.AreEqual(new Position(4, 1), model.Enemies[0].Position);
        }

        // ---------- синхронные ходы ----------

        [TestMethod]
        public void GuardsMove_RightAfterPlayerStep()
        {
            GameModel model = TestHelpers.Build(
                new[] { "###########", "#P.......E#", "###########" },
                new EnemySpec(Direction.Left, new Position(8, 1), new Position(6, 1)));

            model.TryMovePlayer(Direction.Right);

            Assert.AreEqual(new Position(2, 1), model.Player.Position);
            Assert.AreEqual(new Position(7, 1), model.Enemies[0].Position);
        }

        [TestMethod]
        public void RejectedMove_DoesNotMoveGuards()
        {
            GameModel model = TestHelpers.Build(
                new[] { "###########", "#P.......E#", "###########" },
                new EnemySpec(Direction.Left, new Position(8, 1), new Position(6, 1)));

            model.TryMovePlayer(Direction.Up);

            Assert.AreEqual(new Position(8, 1), model.Enemies[0].Position);
        }

        [TestMethod]
        public void SteppingOntoGuard_LosesTheGame()
        {
            GameModel model = TestHelpers.Build(
                new[] { "P..E" },
                new EnemySpec(Direction.Right, new Position(1, 0)));

            model.TryMovePlayer(Direction.Right);

            Assert.AreEqual(GameState.Lost, model.State);
        }

        [TestMethod]
        public void GuardCatchingPlayer_LosesTheGame()
        {
            GameModel model = TestHelpers.Build(
                new[] { "P.....E" },
                new EnemySpec(Direction.Left, new Position(3, 0)));

            model.TryWait();
            Assert.AreEqual(GameState.Playing, model.State);
            model.TryWait();
            Assert.AreEqual(GameState.Playing, model.State);
            model.TryWait();

            Assert.AreEqual(GameState.Lost, model.State);
        }

        [TestMethod]
        public void AfterDefeat_MovesAreIgnored()
        {
            GameModel model = TestHelpers.Build(
                new[] { "P..E" },
                new EnemySpec(Direction.Right, new Position(1, 0)));
            model.TryMovePlayer(Direction.Right);

            Assert.IsFalse(model.TryMovePlayer(Direction.Left));
            Assert.AreEqual(GameState.Lost, model.State);
        }

        [TestMethod]
        public void HasLineOfSight_IsBlockedByWall()
        {
            GameModel model = TestHelpers.Build(new[] { "#####", "#P#E#", "#####" });

            Assert.IsFalse(model.HasLineOfSight(new Position(1, 1), new Position(3, 1)));
        }

        [TestMethod]
        public void HasLineOfSight_IsClearInOpenRoom()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Assert.IsTrue(model.HasLineOfSight(new Position(1, 1), new Position(9, 3)));
        }
    }
}
