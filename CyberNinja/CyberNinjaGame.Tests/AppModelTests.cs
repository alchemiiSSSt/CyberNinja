using System;
using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class AppModelTests
    {
        // уровень, который проходится за два шага вправо: чип, потом выход
        private static Level Winnable(string name = "Лёгкий")
        {
            return new Level(name, new[] { "PCE" }, new EnemySpec[0]);
        }

        // уровень, где первый же шаг вправо ведёт на охранника
        private static Level Deadly()
        {
            return new Level("Ловушка", new[] { "P..E" }, new[] { new EnemySpec(Direction.Right, new Position(1, 0)) });
        }

        private static AppModel InMenu(params Level[] levels)
        {
            var app = new AppModel(levels);
            app.SkipLoading();
            return app;
        }

        private static void Win(AppModel app)
        {
            app.Navigate(Direction.Right);
            app.Navigate(Direction.Right);
        }

        private static void OpenLevelSelect(AppModel app)
        {
            app.Navigate(Direction.Down);
            app.Confirm();
        }

        // ---------- загрузка ----------

        [TestMethod]
        public void NewApp_StartsOnLoadingScreen()
        {
            var app = new AppModel(new[] { Winnable() });

            Assert.AreEqual(AppScreen.Loading, app.Screen);
            Assert.AreEqual(0.0, app.LoadingProgress, 0.0001);
            Assert.IsNull(app.Game);
            Assert.AreEqual(1, app.UnlockedLevels);
        }

        [TestMethod]
        public void Ticks_FillProgressAndOpenMainMenu()
        {
            var app = new AppModel(new[] { Winnable() });

            for (int i = 0; i < AppModel.LoadingTicks - 1; i++)
                app.Tick();
            Assert.AreEqual(AppScreen.Loading, app.Screen);
            Assert.IsTrue(app.LoadingProgress > 0.9 && app.LoadingProgress < 1.0);

            app.Tick();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            Assert.AreEqual(1.0, app.LoadingProgress, 0.0001);
        }

        [TestMethod]
        public void AnyCommand_SkipsLoadingAndIsConsumed()
        {
            Action<AppModel>[] commands =
            {
                a => a.Navigate(Direction.Down),
                a => a.Confirm(),
                a => a.Wait(),
                a => a.Back(),
                a => a.Restart(),
                a => a.SkipLoading()
            };

            foreach (Action<AppModel> command in commands)
            {
                var app = new AppModel(new[] { Winnable() });

                command(app);

                // команда только пропустила загрузку: игра не началась, курсор не сдвинулся
                Assert.AreEqual(AppScreen.MainMenu, app.Screen);
                Assert.AreEqual(0, app.MainMenu.SelectedIndex);
            }
        }

        [TestMethod]
        public void Tick_DoesNothingOutsideLoading()
        {
            AppModel app = InMenu(Winnable());

            app.Tick();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
        }

        // ---------- главное меню ----------

        [TestMethod]
        public void MainMenu_CursorWrapsAround()
        {
            AppModel app = InMenu(Winnable());

            app.Navigate(Direction.Up);

            Assert.AreEqual(MenuAction.Exit, app.MainMenu.Selected.Action);
        }

        [TestMethod]
        public void MainMenu_IgnoresLeftAndRight()
        {
            AppModel app = InMenu(Winnable());

            app.Navigate(Direction.Left);
            app.Navigate(Direction.Right);

            Assert.AreEqual(0, app.MainMenu.SelectedIndex);
        }

        [TestMethod]
        public void ExitEntry_RequestsExit()
        {
            AppModel app = InMenu(Winnable());
            Assert.IsFalse(app.ExitRequested);

            app.Navigate(Direction.Up);
            app.Confirm();

            Assert.IsTrue(app.ExitRequested);
        }

        [TestMethod]
        public void Help_OpensAndClosesWithBackAndConfirm()
        {
            AppModel app = InMenu(Winnable());
            app.Navigate(Direction.Down);
            app.Navigate(Direction.Down);

            app.Confirm();
            Assert.AreEqual(AppScreen.Help, app.Screen);
            app.Back();
            Assert.AreEqual(AppScreen.MainMenu, app.Screen);

            app.Confirm();
            Assert.AreEqual(AppScreen.Help, app.Screen);
            app.Confirm();
            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
        }

        [TestMethod]
        public void Back_InMainMenu_DoesNothing()
        {
            AppModel app = InMenu(Winnable());

            app.Back();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            Assert.IsFalse(app.ExitRequested);
        }

        [TestMethod]
        public void Restart_InMenu_DoesNothing()
        {
            AppModel app = InMenu(Winnable());

            app.Restart();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            Assert.IsNull(app.Game);
        }

        // ---------- запуск игры ----------

        [TestMethod]
        public void Play_StartsFirstLevel()
        {
            AppModel app = InMenu(Winnable("Первый"), Winnable("Второй"));

            app.Confirm();

            Assert.AreEqual(AppScreen.Game, app.Screen);
            Assert.IsNotNull(app.Game);
            Assert.AreEqual(0, app.CurrentLevelIndex);
            Assert.AreEqual("Первый", app.CurrentLevel.Name);
            Assert.AreEqual(GameState.Playing, app.Game.State);
        }

        [TestMethod]
        public void Play_AfterWinningFirstLevel_StartsTheNextOne()
        {
            AppModel app = InMenu(Winnable(), Winnable(), Winnable());
            app.Confirm();
            Win(app);
            app.Back();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            app.Confirm();

            Assert.AreEqual(1, app.CurrentLevelIndex);
        }

        [TestMethod]
        public void DefaultApp_UsesCatalogLevels()
        {
            var app = new AppModel();

            Assert.AreEqual(3, app.LevelCount);
            Assert.AreEqual(32, app.FieldWidth);
            Assert.AreEqual(20, app.FieldHeight);
        }

        [TestMethod]
        public void Constructor_WithoutLevels_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new AppModel(new Level[0]));
            Assert.ThrowsException<ArgumentException>(() => new AppModel(null));
        }

        // ---------- выбор уровня ----------

        [TestMethod]
        public void LevelSelect_OpensAndGoesBack()
        {
            AppModel app = InMenu(Winnable(), Winnable(), Winnable());

            OpenLevelSelect(app);
            Assert.AreEqual(AppScreen.LevelSelect, app.Screen);

            app.Back();
            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
        }

        [TestMethod]
        public void LevelSelect_LockedLevelsAreMarkedAndDoNotStart()
        {
            AppModel app = InMenu(Winnable(), Winnable(), Winnable());
            OpenLevelSelect(app);

            Assert.IsTrue(app.LevelMenu.Entries[0].Enabled);
            Assert.IsFalse(app.LevelMenu.Entries[1].Enabled);
            StringAssert.Contains(app.LevelMenu.Entries[1].Text, "закрыт");

            app.Navigate(Direction.Down);
            app.Confirm();

            Assert.AreEqual(AppScreen.LevelSelect, app.Screen);
            Assert.IsNull(app.Game);
        }

        [TestMethod]
        public void LevelSelect_StartsChosenUnlockedLevel()
        {
            AppModel app = InMenu(Winnable("Первый"), Winnable(), Winnable());
            OpenLevelSelect(app);

            app.Confirm();

            Assert.AreEqual(AppScreen.Game, app.Screen);
            Assert.AreEqual(0, app.CurrentLevelIndex);
        }

        [TestMethod]
        public void LevelSelect_BackEntryReturnsToMainMenu()
        {
            AppModel app = InMenu(Winnable(), Winnable(), Winnable());
            OpenLevelSelect(app);

            app.Navigate(Direction.Up);
            Assert.AreEqual(3, app.LevelMenu.SelectedIndex);
            app.Confirm();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
        }

        [TestMethod]
        public void WinningLevel_UnlocksNextOne_AndProgressSurvivesMenu()
        {
            AppModel app = InMenu(Winnable(), Winnable(), Winnable());
            app.Confirm();
            Win(app);

            Assert.AreEqual(2, app.UnlockedLevels);

            app.Back();
            OpenLevelSelect(app);

            Assert.IsTrue(app.LevelMenu.Entries[1].Enabled);
            Assert.IsFalse(app.LevelMenu.Entries[2].Enabled);
        }

        // ---------- в игре ----------

        [TestMethod]
        public void InGame_ArrowsMoveThePlayer()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();

            app.Navigate(Direction.Right);

            Assert.AreEqual(new Position(1, 0), app.Game.Player.Position);
        }

        [TestMethod]
        public void InGame_SpacePassesTheTurn()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();

            app.Wait();

            Assert.AreEqual(1, app.Game.TurnCount);
            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
        }

        [TestMethod]
        public void Pause_OpensMenu_AndArrowsMoveCursorNotPlayer()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();

            app.Back();

            Assert.AreEqual(GameState.Paused, app.Game.State);
            Assert.AreSame(app.PauseMenu, app.ActiveMenu);

            app.Navigate(Direction.Down);
            app.Navigate(Direction.Right);

            Assert.AreEqual(1, app.PauseMenu.SelectedIndex);
            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
        }

        [TestMethod]
        public void Pause_EscapeAgainResumes()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();

            app.Back();
            app.Back();

            Assert.AreEqual(GameState.Playing, app.Game.State);
            Assert.IsNull(app.ActiveMenu);
        }

        [TestMethod]
        public void PauseMenu_ResumeEntry_Resumes()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            app.Back();

            app.Confirm();

            Assert.AreEqual(GameState.Playing, app.Game.State);
        }

        [TestMethod]
        public void PauseMenu_RestartEntry_RestartsLevel()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            app.Navigate(Direction.Right);
            app.Back();

            app.Navigate(Direction.Down);
            app.Confirm();

            Assert.AreEqual(GameState.Playing, app.Game.State);
            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
            Assert.AreEqual(0, app.Game.TurnCount);
        }

        [TestMethod]
        public void PauseMenu_ToMainMenuEntry_LeavesGame()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            app.Back();

            app.Navigate(Direction.Down);
            app.Navigate(Direction.Down);
            app.Confirm();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            Assert.IsNull(app.Game);
        }

        [TestMethod]
        public void PauseMenu_CursorStartsOnFirstEntryEachTime()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            app.Back();
            app.Navigate(Direction.Down);
            app.Back();

            app.Back();

            Assert.AreEqual(0, app.PauseMenu.SelectedIndex);
        }

        [TestMethod]
        public void RestartKey_RestartsLevelInTheMiddleOfGame()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            app.Navigate(Direction.Right);

            app.Restart();

            Assert.AreEqual(0, app.Game.TurnCount);
            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
        }

        // ---------- победа ----------

        [TestMethod]
        public void Victory_ShowsWinMenuWithNextLevelFirst()
        {
            AppModel app = InMenu(Winnable("Первый"), Winnable("Второй"));
            app.Confirm();

            Win(app);

            Assert.AreEqual(GameState.Won, app.Game.State);
            Assert.AreSame(app.WinMenu, app.ActiveMenu);
            Assert.AreEqual(MenuAction.NextLevel, app.WinMenu.Entries[0].Action);

            app.Confirm();

            Assert.AreEqual(1, app.CurrentLevelIndex);
            Assert.AreEqual(GameState.Playing, app.Game.State);
            Assert.AreEqual(new Position(0, 0), app.Game.Player.Position);
        }

        [TestMethod]
        public void Victory_OnLastLevel_HasNoNextLevelEntry()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();

            Win(app);

            Assert.AreEqual(MenuAction.Restart, app.WinMenu.Entries[0].Action);
            Assert.AreEqual(1, app.UnlockedLevels);
        }

        [TestMethod]
        public void Victory_EscapeGoesToMainMenu()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            Win(app);

            app.Back();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            Assert.IsNull(app.Game);
        }

        [TestMethod]
        public void Victory_RestartEntryPlaysAgain()
        {
            AppModel app = InMenu(Winnable());
            app.Confirm();
            Win(app);

            app.Confirm();

            Assert.AreEqual(GameState.Playing, app.Game.State);
            Assert.AreEqual(0, app.Game.TurnCount);
        }

        // ---------- поражение ----------

        [TestMethod]
        public void Defeat_ShowsLoseMenu_AndRestartWorks()
        {
            AppModel app = InMenu(Deadly());
            app.Confirm();

            app.Navigate(Direction.Right);

            Assert.AreEqual(GameState.Lost, app.Game.State);
            Assert.AreSame(app.LoseMenu, app.ActiveMenu);
            Assert.AreEqual(MenuAction.Restart, app.LoseMenu.Entries[0].Action);

            app.Confirm();

            Assert.AreEqual(GameState.Playing, app.Game.State);
            Assert.AreEqual(0, app.Game.TurnCount);
        }

        [TestMethod]
        public void Defeat_ArrowsMoveCursorNotPlayer()
        {
            AppModel app = InMenu(Deadly());
            app.Confirm();
            app.Navigate(Direction.Right);
            Position where = app.Game.Player.Position;

            app.Navigate(Direction.Down);
            app.Navigate(Direction.Left);

            Assert.AreEqual(1, app.LoseMenu.SelectedIndex);
            Assert.AreEqual(where, app.Game.Player.Position);
        }

        [TestMethod]
        public void Defeat_EscapeGoesToMainMenu()
        {
            AppModel app = InMenu(Deadly());
            app.Confirm();
            app.Navigate(Direction.Right);

            app.Back();

            Assert.AreEqual(AppScreen.MainMenu, app.Screen);
            Assert.IsNull(app.Game);
        }

        [TestMethod]
        public void Defeat_DoesNotUnlockNextLevel()
        {
            AppModel app = InMenu(Deadly(), Winnable());
            app.Confirm();

            app.Navigate(Direction.Right);

            Assert.AreEqual(1, app.UnlockedLevels);
        }
    }
}
