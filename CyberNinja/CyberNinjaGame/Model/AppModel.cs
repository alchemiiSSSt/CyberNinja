using System;
using System.Collections.Generic;

namespace CyberNinjaGame.Model
{
    public enum AppScreen
    {
        Loading,
        MainMenu,
        LevelSelect,
        Help,
        Game
    }


    public class AppModel
    {
        public const int LoadingTicks = 60;

        private readonly IReadOnlyList<Level> _levels;
        private int _loadingTick;
        private bool _resultHandled;

        public AppScreen Screen { get; private set; }

        public GameModel Game { get; private set; }

        public int CurrentLevelIndex { get; private set; }

        public int UnlockedLevels { get; private set; }

        public bool ExitRequested { get; private set; }

        public MenuModel MainMenu { get; private set; }
        public MenuModel LevelMenu { get; private set; }
        public MenuModel PauseMenu { get; private set; }
        public MenuModel WinMenu { get; private set; }
        public MenuModel LoseMenu { get; private set; }

        public AppModel() : this(LevelCatalog.CreateAll())
        {
        }

        public AppModel(IReadOnlyList<Level> levels)
        {
            if (levels == null || levels.Count == 0)
                throw new ArgumentException("Нужен хотя бы один уровень.");

            _levels = levels;
            UnlockedLevels = 4;
            Screen = AppScreen.Loading;

            MainMenu = new MenuModel("CYBER-NINJA", new[]
            {
                new MenuEntry("Играть", MenuAction.Play),
                new MenuEntry("Выбор уровня", MenuAction.SelectLevel),
                new MenuEntry("Как играть", MenuAction.Help),
                new MenuEntry("Выход", MenuAction.Exit)
            });

            PauseMenu = new MenuModel("ПАУЗА", new[]
            {
                new MenuEntry("Продолжить", MenuAction.Resume),
                new MenuEntry("Заново", MenuAction.Restart),
                new MenuEntry("В главное меню", MenuAction.ToMainMenu)
            });

            LoseMenu = new MenuModel("ВАС ПОЙМАЛИ", new[]
            {
                new MenuEntry("Заново", MenuAction.Restart),
                new MenuEntry("В главное меню", MenuAction.ToMainMenu)
            });

            WinMenu = BuildWinMenu();
            LevelMenu = BuildLevelMenu(0);
        }

        // ---------- данные для отрисовки ----------

        public int LevelCount
        {
            get { return _levels.Count; }
        }

        public int FieldWidth
        {
            get { return _levels[0].Width; }
        }

        public int FieldHeight
        {
            get { return _levels[0].Height; }
        }

        public Level CurrentLevel
        {
            get { return _levels[CurrentLevelIndex]; }
        }

        public bool HasNextLevel
        {
            get { return CurrentLevelIndex + 1 < _levels.Count; }
        }

        public double LoadingProgress
        {
            get { return (double)_loadingTick / LoadingTicks; }
        }

        public Level GetLevel(int index)
        {
            return _levels[index];
        }

        public bool IsLevelUnlocked(int index)
        {
            return index >= 0 && index < UnlockedLevels;
        }

        public MenuModel ActiveMenu
        {
            get
            {
                switch (Screen)
                {
                    case AppScreen.MainMenu:
                        return MainMenu;
                    case AppScreen.LevelSelect:
                        return LevelMenu;
                    case AppScreen.Game:
                        if (Game == null) return null;
                        if (Game.State == GameState.Paused) return PauseMenu;
                        if (Game.State == GameState.Won) return WinMenu;
                        if (Game.State == GameState.Lost) return LoseMenu;
                        return null;
                    default:
                        return null;
                }
            }
        }

        // ---------- команды ----------

        public void Tick()
        {
            if (Screen != AppScreen.Loading)
                return;

            _loadingTick++;
            if (_loadingTick >= LoadingTicks)
                SkipLoading();
        }

        public void SkipLoading()
        {
            if (Screen != AppScreen.Loading)
                return;

            _loadingTick = LoadingTicks;
            Screen = AppScreen.MainMenu;
        }

       
        public void Navigate(Direction direction)
        {
            if (SkipLoadingIfNeeded())
                return;

            if (IsGamePlaying())
            {
                Game.TryMovePlayer(direction);
                AfterGameAction();
                return;
            }

            MenuModel menu = ActiveMenu;
            if (menu == null)
                return;

            if (direction == Direction.Up)
                menu.MoveUp();
            else if (direction == Direction.Down)
                menu.MoveDown();
        }

        public void Confirm()
        {
            if (SkipLoadingIfNeeded())
                return;

            ConfirmSelection();
        }

        public void Wait()
        {
            if (SkipLoadingIfNeeded())
                return;

            if (IsGamePlaying())
            {
                Game.TryWait();
                AfterGameAction();
                return;
            }

            ConfirmSelection();
        }

        public void Back()
        {
            if (SkipLoadingIfNeeded())
                return;

            switch (Screen)
            {
                case AppScreen.LevelSelect:
                case AppScreen.Help:
                    Screen = AppScreen.MainMenu;
                    break;

                case AppScreen.Game:
                    if (Game.State == GameState.Playing)
                    {
                        Game.TogglePause();
                        PauseMenu.Select(0);
                    }
                    else if (Game.State == GameState.Paused)
                    {
                        Game.TogglePause();
                    }
                    else
                    {
                        GoToMainMenu();
                    }
                    break;
            }
        }

        public void Restart()
        {
            if (SkipLoadingIfNeeded())
                return;

            if (Screen == AppScreen.Game)
                RestartLevel();
        }

        // ---------- внутренности ----------

        private bool SkipLoadingIfNeeded()
        {
            if (Screen != AppScreen.Loading)
                return false;

            SkipLoading();
            return true;
        }

        private bool IsGamePlaying()
        {
            return Screen == AppScreen.Game && Game != null && Game.State == GameState.Playing;
        }

        private void ConfirmSelection()
        {
            if (Screen == AppScreen.Help)
            {
                Screen = AppScreen.MainMenu;
                return;
            }

            MenuModel menu = ActiveMenu;
            if (menu == null)
                return;

            MenuEntry entry = menu.Selected;
            if (!entry.Enabled)
                return;

            Execute(entry);
        }

        private void Execute(MenuEntry entry)
        {
            switch (entry.Action)
            {
                case MenuAction.Play:
                    StartLevel(UnlockedLevels - 1);
                    break;
                case MenuAction.SelectLevel:
                    Screen = AppScreen.LevelSelect;
                    break;
                case MenuAction.Help:
                    Screen = AppScreen.Help;
                    break;
                case MenuAction.Exit:
                    ExitRequested = true;
                    break;
                case MenuAction.Resume:
                    if (Game != null && Game.State == GameState.Paused)
                        Game.TogglePause();
                    break;
                case MenuAction.Restart:
                    RestartLevel();
                    break;
                case MenuAction.NextLevel:
                    StartLevel(CurrentLevelIndex + 1);
                    break;
                case MenuAction.ToMainMenu:
                    GoToMainMenu();
                    break;
                case MenuAction.StartLevel:
                    StartLevel(entry.Argument);
                    break;
            }
        }

        private void StartLevel(int index)
        {
            if (!IsLevelUnlocked(index) || index >= _levels.Count)
                return;

            CurrentLevelIndex = index;
            Game = new GameModel(_levels[index]);
            _resultHandled = false;
            PauseMenu.Select(0);
            Screen = AppScreen.Game;
        }

        private void RestartLevel()
        {
            if (Game == null)
                return;

            Game.Reset();
            _resultHandled = false;
            PauseMenu.Select(0);
        }

        private void GoToMainMenu()
        {
            Game = null;
            Screen = AppScreen.MainMenu;
        }

        private void AfterGameAction()
        {
            if (_resultHandled || Game == null)
                return;

            if (Game.State == GameState.Won)
            {
                _resultHandled = true;
                UnlockedLevels = Math.Max(UnlockedLevels, Math.Min(CurrentLevelIndex + 2, _levels.Count));
                LevelMenu = BuildLevelMenu(LevelMenu.SelectedIndex);
                WinMenu = BuildWinMenu();
            }
            else if (Game.State == GameState.Lost)
            {
                _resultHandled = true;
                LoseMenu.Select(0);
            }
        }

        private MenuModel BuildWinMenu()
        {
            var entries = new List<MenuEntry>();
            if (HasNextLevel)
                entries.Add(new MenuEntry("Следующий уровень", MenuAction.NextLevel));
            entries.Add(new MenuEntry("Заново", MenuAction.Restart));
            entries.Add(new MenuEntry("В главное меню", MenuAction.ToMainMenu));

            return new MenuModel("УРОВЕНЬ ПРОЙДЕН", entries);
        }

        private MenuModel BuildLevelMenu(int selectedIndex)
        {
            var entries = new List<MenuEntry>();
            for (int i = 0; i < _levels.Count; i++)
            {
                bool unlocked = IsLevelUnlocked(i);
                string text = (i + 1) + ". " + _levels[i].Name + (unlocked ? "" : "  [закрыт]");
                entries.Add(new MenuEntry(text, MenuAction.StartLevel, i, unlocked));
            }
            entries.Add(new MenuEntry("Назад", MenuAction.ToMainMenu));

            return new MenuModel("ВЫБОР УРОВНЯ", entries, selectedIndex);
        }
    }
}
