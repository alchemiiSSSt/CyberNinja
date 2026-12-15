using System.Drawing;
using System.Windows.Forms;
using CyberNinjaGame.Model;

namespace CyberNinjaGame.View
{
    /// <summary>Вся отрисовка. Процедурные спрайты, Модель не меняется.</summary>
    public partial class MainForm
    {
        private static readonly Color BackgroundColor = Color.FromArgb(18, 18, 24);

        // Кэш для наших спрайтов (рисуются один раз)
        private static Bitmap _spriteWall;
        private static Bitmap _spriteFloor;
        private static Bitmap _spriteChip;
        private static Bitmap _spriteExitOpen;
        private static Bitmap _spriteExitClosed;
        private static Bitmap _spritePlayer;
        private static Bitmap _spriteEnemyNormal;
        private static Bitmap _spriteEnemyFast;
        private static Bitmap _spriteEnemyStationary;

        // Кисти для визуализации зрения
        private static readonly SolidBrush PatrolVisionBrush = new SolidBrush(Color.FromArgb(70, 255, 170, 0));
        private static readonly SolidBrush ChaseVisionBrush = new SolidBrush(Color.FromArgb(100, 255, 40, 40));

        // UI
        private static readonly SolidBrush OverlayBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
        private static readonly SolidBrush TextBrush = new SolidBrush(Color.White);
        private static readonly SolidBrush DimTextBrush = new SolidBrush(Color.FromArgb(150, 155, 175));
        private static readonly SolidBrush AccentBrush = new SolidBrush(Color.FromArgb(0, 220, 255));
        private static readonly SolidBrush DisabledBrush = new SolidBrush(Color.FromArgb(100, 102, 118));
        private static readonly SolidBrush WinBrush = new SolidBrush(Color.FromArgb(60, 220, 130));
        private static readonly SolidBrush LoseBrush = new SolidBrush(Color.FromArgb(240, 70, 80));
        private static readonly SolidBrush BarBackBrush = new SolidBrush(Color.FromArgb(40, 42, 56));
        private static readonly Pen BarPen = new Pen(Color.FromArgb(0, 220, 255), 2f);
        private static readonly Pen BackdropGridPen = new Pen(Color.FromArgb(26, 28, 38));

        private static readonly Font HudFont = new Font("Consolas", 11f);
        private static readonly Font BigTitleFont = new Font("Consolas", 54f, FontStyle.Bold);
        private static readonly Font SubtitleFont = new Font("Consolas", 18f);
        private static readonly Font MenuTitleFont = new Font("Consolas", 32f, FontStyle.Bold);
        private static readonly Font MenuFont = new Font("Consolas", 22f);
        private static readonly Font BodyFont = new Font("Consolas", 14f);
        private static readonly Font SmallFont = new Font("Consolas", 12f);

        private const int MenuItemHeight = 48;

        // ================= ИНИЦИАЛИЗАЦИЯ СПРАЙТОВ =================
        static MainForm()
        {
            InitializeSprites();
        }

        private static void InitializeSprites()
        {
            int size = 32;

            // 1. Пол
            _spriteFloor = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteFloor))
            {
                g.Clear(Color.FromArgb(30, 32, 44));
                using (Pen p = new Pen(Color.FromArgb(40, 42, 56), 1))
                    g.DrawRectangle(p, 0, 0, size - 1, size - 1);
            }

            // 2. Стена
            _spriteWall = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteWall))
            {
                g.Clear(Color.FromArgb(70, 76, 104));
                using (Pen p = new Pen(Color.FromArgb(50, 54, 74), 3))
                    g.DrawRectangle(p, 1, 1, size - 3, size - 3);
            }

            // 3. Чип
            _spriteChip = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteChip))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.Gold, 8, 8, 16, 16);
                g.FillRectangle(Brushes.DarkGoldenrod, 10, 10, 12, 12);
                using (Pen p = new Pen(Color.FromArgb(255, 215, 0), 2))
                {
                    g.DrawLine(p, 8, 12, 4, 12); g.DrawLine(p, 8, 20, 4, 20);
                    g.DrawLine(p, 24, 12, 28, 12); g.DrawLine(p, 24, 20, 28, 20);
                }
            }

            // 4. Выход (Открыт/Закрыт)
            _spriteExitOpen = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteExitOpen))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.MediumSeaGreen, 4, 4, 24, 24);
                g.FillRectangle(Brushes.LightGreen, 8, 8, 16, 16);
            }
            _spriteExitClosed = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteExitClosed))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.IndianRed, 4, 4, 24, 24);
                g.FillRectangle(Brushes.DarkRed, 8, 8, 16, 16);
            }

            // 5. Игрок (Ниндзя)
            _spritePlayer = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spritePlayer))
            {
                g.Clear(Color.Transparent);
                // Тело
                g.FillRectangle(Brushes.DarkSlateGray, 8, 10, 16, 18);
                // Голова
                g.FillEllipse(Brushes.DarkSlateGray, 8, 4, 16, 14);
                // Повязка
                g.FillRectangle(Brushes.Cyan, 6, 8, 20, 6);
                // Глаза
                g.FillRectangle(Brushes.White, 11, 10, 4, 2);
                g.FillRectangle(Brushes.White, 17, 10, 4, 2);
            }

            // 6. Обычный враг
            _spriteEnemyNormal = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteEnemyNormal))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.Crimson, 8, 8, 16, 20);
                g.FillEllipse(Brushes.Firebrick, 10, 4, 12, 12);
                // Фонарик
                g.FillRectangle(Brushes.White, 14, 8, 4, 4);
            }

            // 7. Быстрый враг (Желтый)
            _spriteEnemyFast = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteEnemyFast))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.Goldenrod, 10, 10, 12, 16); // Худой
                g.FillEllipse(Brushes.Gold, 11, 6, 10, 10);
                g.FillRectangle(Brushes.White, 15, 10, 2, 2); // Один глаз
            }

            // 8. Стоящий враг (Фиолетовый, камера)
            _spriteEnemyStationary = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(_spriteEnemyStationary))
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.MediumPurple, 6, 12, 20, 16); // Широкий низ
                g.FillEllipse(Brushes.Purple, 10, 2, 12, 12); // Купол
                g.FillEllipse(Brushes.White, 12, 4, 8, 8); // Большой глаз
                g.FillEllipse(Brushes.Black, 14, 6, 4, 4); // Зрачок
            }
        }

        // ================= ОТРИСОВКА =================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            switch (_app.Screen)
            {
                case AppScreen.Loading:
                    DrawLoading(g);
                    break;
                case AppScreen.MainMenu:
                    DrawMainMenu(g);
                    break;
                case AppScreen.LevelSelect:
                    DrawLevelSelect(g);
                    break;
                case AppScreen.Help:
                    DrawHelp(g);
                    break;
                case AppScreen.Game:
                    DrawGame(g);
                    break;
            }
        }

        private void DrawBackdrop(Graphics g)
        {
            g.Clear(BackgroundColor);
            for (int x = 0; x < ClientSize.Width; x += CellSize)
                g.DrawLine(BackdropGridPen, x, 0, x, ClientSize.Height);
            for (int y = 0; y < ClientSize.Height; y += CellSize)
                g.DrawLine(BackdropGridPen, 0, y, ClientSize.Width, y);
        }

        private void DrawCentered(Graphics g, string text, Font font, Brush brush, float y)
        {
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                var area = new RectangleF(0, y - 40, ClientSize.Width, 80);
                g.DrawString(text, font, brush, area, format);
            }
        }

        private void DrawMenu(Graphics g, MenuModel menu, float firstItemY)
        {
            for (int i = 0; i < menu.Entries.Count; i++)
            {
                MenuEntry entry = menu.Entries[i];
                bool selected = i == menu.SelectedIndex;

                Brush brush = !entry.Enabled ? DisabledBrush : (selected ? AccentBrush : TextBrush);
                string text = selected ? "> " + entry.Text + " <" : entry.Text;
                DrawCentered(g, text, MenuFont, brush, firstItemY + i * MenuItemHeight);
            }
        }

        private void DrawLoading(Graphics g)
        {
            DrawBackdrop(g);
            DrawCentered(g, "CYBER-NINJA", BigTitleFont, AccentBrush, 200);
            DrawCentered(g, "S T E A L T H   P R O T O C O L", SubtitleFont, TextBrush, 270);

            double progress = _app.LoadingProgress;
            var bar = new Rectangle((ClientSize.Width - 400) / 2, 380, 400, 20);
            g.FillRectangle(BarBackBrush, bar);
            g.FillRectangle(AccentBrush, bar.X, bar.Y, (int)(bar.Width * progress), bar.Height);
            g.DrawRectangle(BarPen, bar);

            string status = progress < 0.35 ? "Запуск систем..." : (progress < 0.7 ? "Загрузка уровней..." : (progress < 1.0 ? "Отключение камер..." : "Готово"));
            DrawCentered(g, status, BodyFont, DimTextBrush, 430);
            DrawCentered(g, "Нажмите любую клавишу, чтобы пропустить", SmallFont, DimTextBrush, 610);
        }

        private void DrawMainMenu(Graphics g)
        {
            DrawBackdrop(g);
            DrawCentered(g, "CYBER-NINJA", BigTitleFont, AccentBrush, 140);
            DrawCentered(g, "S T E A L T H   P R O T O C O L", SubtitleFont, TextBrush, 210);
            DrawMenu(g, _app.MainMenu, 330);
            DrawCentered(g, "Стрелки / WASD - выбор, Enter - подтвердить", SmallFont, DimTextBrush, 620);
        }

        private void DrawLevelSelect(Graphics g)
        {
            DrawBackdrop(g);
            DrawCentered(g, _app.LevelMenu.Title, MenuTitleFont, AccentBrush, 110);
            DrawMenu(g, _app.LevelMenu, 230);

            MenuEntry selected = _app.LevelMenu.Selected;
            if (selected.Action == MenuAction.StartLevel)
            {
                Level level = _app.GetLevel(selected.Argument);
                string info = string.Format("Охранников: {0}    Чипов: {1}", level.Enemies.Count, level.ChipCount);
                DrawCentered(g, info, BodyFont, DimTextBrush, 500);
            }
            DrawCentered(g, "Уровень открывается после прохождения предыдущего", SmallFont, DimTextBrush, 570);
            DrawCentered(g, "Esc - назад", SmallFont, DimTextBrush, 610);
        }

        private static readonly string[] HelpLines =
        {
            "Цель: собрать все чипы и дойти до выхода.",
            "Пока не собраны все чипы, выход закрыт (красный).",
            "",
            "Игра пошаговая: один твой шаг - один шаг каждого охранника.",
            "Охранник видит конусом перед собой, стены закрывают обзор.",
            "Заметил - гонится за тобой. Догнал - игра окончена.",
            "Спрячься за угол: потеряв тебя, он вернётся на маршрут.",
            "",
            "WASD / стрелки - шаг        Пробел - пропустить ход",
            "Esc - пауза                 R - начать уровень заново",
            "Enter - выбрать пункт меню"
        };

        private void DrawHelp(Graphics g)
        {
            DrawBackdrop(g);
            DrawCentered(g, "КАК ИГРАТЬ", MenuTitleFont, AccentBrush, 90);
            float y = 170;
            foreach (string line in HelpLines)
            {
                g.DrawString(line, BodyFont, TextBrush, 130, y);
                y += 34;
            }
            DrawCentered(g, "Esc или Enter - назад", SmallFont, DimTextBrush, 610);
        }

        private void DrawGame(Graphics g)
        {
            GameModel game = _app.Game;
            g.Clear(BackgroundColor);
            DrawHud(g, game);
            DrawTiles(g, game);
            DrawChips(g, game);
            DrawVision(g, game);
            DrawEnemies(g, game);
            DrawPlayer(g, game);

            MenuModel menu = _app.ActiveMenu;
            if (menu != null)
                DrawGameMenu(g, game, menu);
        }

        private static Rectangle CellRect(Position position)
        {
            return new Rectangle(position.X * CellSize, HudHeight + position.Y * CellSize, CellSize, CellSize);
        }

        private void DrawHud(Graphics g, GameModel game)
        {
            string text = string.Format(
                "Ур.{0}: {1}   Чипы: {2}/{3}   Ход: {4}   Пробел - ждать, Esc - пауза, R - заново",
                _app.CurrentLevelIndex + 1, _app.CurrentLevel.Name,
                game.CollectedChips, game.TotalChips, game.TurnCount);
            g.DrawString(text, HudFont, TextBrush, 8, 7);
        }

        private void DrawTiles(Graphics g, GameModel game)
        {
            for (int y = 0; y < game.Height; y++)
            {
                for (int x = 0; x < game.Width; x++)
                {
                    var position = new Position(x, y);
                    Rectangle rect = CellRect(position);

                    if (game.IsWall(position))
                        g.DrawImage(_spriteWall, rect);
                    else
                        g.DrawImage(_spriteFloor, rect);
                }
            }

            Rectangle exit = CellRect(game.ExitPosition);
            g.DrawImage(game.ExitOpen ? _spriteExitOpen : _spriteExitClosed, exit);
        }

        private void DrawChips(Graphics g, GameModel game)
        {
            foreach (Position chip in game.Chips)
            {
                g.DrawImage(_spriteChip, CellRect(chip));
            }
        }

        private void DrawVision(Graphics g, GameModel game)
        {
            foreach (Enemy enemy in game.Enemies)
            {
                SolidBrush brush = enemy.Mode == EnemyMode.Chase ? ChaseVisionBrush : PatrolVisionBrush;
                foreach (Position cell in enemy.GetVisibleCells(game))
                    g.FillRectangle(brush, CellRect(cell));
            }
        }

        private void DrawEnemies(Graphics g, GameModel game)
        {
            foreach (Enemy enemy in game.Enemies)
            {
                Rectangle body = CellRect(enemy.Position);

                if (enemy.Kind == EnemyKind.Fast)
                    g.DrawImage(_spriteEnemyFast, body);
                else if (enemy.Kind == EnemyKind.Stationary)
                    g.DrawImage(_spriteEnemyStationary, body);
                else
                    g.DrawImage(_spriteEnemyNormal, body);
            }
        }

        private void DrawPlayer(Graphics g, GameModel game)
        {
            g.DrawImage(_spritePlayer, CellRect(game.Player.Position));
        }

        private void DrawGameMenu(Graphics g, GameModel game, MenuModel menu)
        {
            g.FillRectangle(OverlayBrush, 0, 0, ClientSize.Width, ClientSize.Height);
            Brush titleBrush = TextBrush;
            string subtitle = _app.CurrentLevel.Name;

            if (game.State == GameState.Won) { titleBrush = WinBrush; subtitle = "Ходов: " + game.TurnCount; }
            else if (game.State == GameState.Lost) { titleBrush = LoseBrush; subtitle = "Охрана вас заметила"; }

            DrawCentered(g, menu.Title, MenuTitleFont, titleBrush, 200);
            DrawCentered(g, subtitle, BodyFont, DimTextBrush, 255);
            DrawMenu(g, menu, 340);
        }
    }
}
