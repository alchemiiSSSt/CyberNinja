using System;
using CyberNinjaGame.Controller;
using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class ControllerTests
    {
        private static AppModel NewApp()
        {
            var level = new Level("Тест", new[] { "P..E" }, new EnemySpec[0]);
            return new AppModel(new[] { level });
        }

        /// <summary>Контроллер, у которого уже идёт партия.</summary>
        private static GameController InGame(out AppModel app)
        {
            app = NewApp();
            var controller = new GameController(app);
            controller.SkipLoading();
            controller.Confirm();
            return controller;
        }

        [TestMethod]
        public void Constructor_WithNullModel_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new GameController(null));
        }

        [TestMethod]
        public void Tick_AdvancesLoadingUntilMainMenu()
        {
            AppModel app = NewApp();
            var controller = new GameController(app);

            for (int i = 0; i < AppModel.LoadingTicks; i++)
                controller.Tick();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
        }

        [TestMethod]
        public void SkipLoading_OpensMainMenu()
        {
            AppModel app = NewApp();
            var controller = new GameController(app);

            controller.SkipLoading();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
        }

        [TestMethod]
        public void Confirm_InMainMenu_StartsGame()
        {
            AppModel app;
            InGame(out app);

            Assert.AreEqual(AppScreen.Game, app.Screen);
            Assert.AreEqual(GameState.Playing, app.Game.State);
        }

        [TestMethod]
        public void Navigate_InGame_MovesPlayer()
        {
            AppModel app;
            GameController controller = InGame(out app);

            controller.Navigate(Direction.Right);

            Assert.AreEqual(new Position(1, 0), app.Game.Player.Position);
        }

        [TestMethod]
        public void Navigate_IntoWall_IsRejected()
        {
            AppModel app;
            GameController controller = InGame(out app);

            controller.Navigate(Direction.Left);

            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
            Assert.AreEqual(0, app.Game.TurnCount);
        }

        [TestMethod]
        public void Wait_InGame_PassesTheTurn()
        {
            AppModel app;
            GameController controller = InGame(out app);

            controller.Wait();

            Assert.AreEqual(1, app.Game.TurnCount);
        }

        [TestMethod]
        public void Back_InGame_OpensPauseMenu()
        {
            AppModel app;
            GameController controller = InGame(out app);

            controller.Back();
            Assert.AreEqual(GameState.Paused, app.Game.State);

            controller.Back();
            Assert.AreEqual(GameState.Playing, app.Game.State);
        }

        [TestMethod]
        public void Restart_InGame_ResetsLevel()
        {
            AppModel app;
            GameController controller = InGame(out app);
            controller.Navigate(Direction.Right);

            controller.Restart();

            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
            Assert.AreEqual(0, app.Game.TurnCount);
        }
    }
}
