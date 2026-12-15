using System;
using CyberNinjaGame.Model;

namespace CyberNinjaGame.Controller
{
  
    public class GameController
    {
        private readonly AppModel _app;

        public GameController(AppModel app)
        {
            if (app == null)
                throw new ArgumentNullException("app");

            _app = app;
        }

        public AppModel App
        {
            get { return _app; }
        }

        public void Tick()
        {
            _app.Tick();
        }

        public void SkipLoading()
        {
            _app.SkipLoading();
        }

        public void Navigate(Direction direction)
        {
            _app.Navigate(direction);
        }

        public void Confirm()
        {
            _app.Confirm();
        }

        public void Wait()
        {
            _app.Wait();
        }

        public void Back()
        {
            _app.Back();
        }

        public void Restart()
        {
            _app.Restart();
        }
    }
}
