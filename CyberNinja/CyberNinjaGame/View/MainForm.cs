using System;
using System.Drawing;
using System.Windows.Forms;
using CyberNinjaGame.Controller;
using CyberNinjaGame.Model;

namespace CyberNinjaGame.View
{
    /// <summary>
    /// View: ловит клавиши, передаёт их Контроллеру и рисует то, что лежит в Модели.
    /// Игровой логики здесь нет. Рисование вынесено в MainForm.Drawing.cs.
    /// </summary>
    public partial class MainForm : Form
    {
        private const int CellSize = 32;
        private const int HudHeight = 32;
        private const int TimerIntervalMs = 30;

        private readonly AppModel _app;
        private readonly GameController _controller;
        private readonly System.Windows.Forms.Timer _timer;

        public MainForm()
        {
            InitializeComponent();

            _app = new AppModel();
            _controller = new GameController(_app);

            // размер окна следует из размера уровней
            ClientSize = new Size(_app.FieldWidth * CellSize, _app.FieldHeight * CellSize + HudHeight);

            DoubleBuffered = true;
            KeyPreview = true;

            // таймер нужен только загрузочному экрану, потом он выключается
            _timer = new System.Windows.Forms.Timer(components);
            _timer.Interval = TimerIntervalMs;
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            _controller.Tick();
            Invalidate();

            if (_app.Screen != AppScreen.Loading)
                _timer.Stop();
        }

        // ---------- ввод: только клавиатура ----------

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    _controller.Navigate(Direction.Up);
                    break;
                case Keys.Down:
                case Keys.S:
                    _controller.Navigate(Direction.Down);
                    break;
                case Keys.Left:
                case Keys.A:
                    _controller.Navigate(Direction.Left);
                    break;
                case Keys.Right:
                case Keys.D:
                    _controller.Navigate(Direction.Right);
                    break;
                case Keys.Enter:
                    _controller.Confirm();
                    break;
                case Keys.Space:
                    _controller.Wait();
                    break;
                case Keys.Escape:
                    _controller.Back();
                    break;
                case Keys.R:
                    _controller.Restart();
                    break;
                default:
                    // на загрузочном экране пропускает любая клавиша
                    if (_app.Screen != AppScreen.Loading)
                        return;
                    _controller.SkipLoading();
                    break;
            }

            e.Handled = true;

            if (_app.ExitRequested)
            {
                Close();
                return;
            }

            Invalidate();
        }
    }
}
