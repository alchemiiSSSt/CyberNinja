using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberNinjaGame.Model
{
    public enum MenuAction
    {
        Play,
        SelectLevel,
        Help,
        Exit,
        Resume,
        Restart,
        NextLevel,
        ToMainMenu,
        StartLevel
    }

    public class MenuEntry
    {
        public string Text { get; private set; }
        public MenuAction Action { get; private set; }

        public int Argument { get; private set; }

        public bool Enabled { get; private set; }

        public MenuEntry(string text, MenuAction action, int argument = 0, bool enabled = true)
        {
            Text = text;
            Action = action;
            Argument = argument;
            Enabled = enabled;
        }
    }

    public class MenuModel
    {
        private readonly List<MenuEntry> _entries;

        public string Title { get; private set; }
        public IReadOnlyList<MenuEntry> Entries { get { return _entries; } }
        public int SelectedIndex { get; private set; }

        public MenuEntry Selected
        {
            get { return _entries[SelectedIndex]; }
        }

        public MenuModel(string title, IEnumerable<MenuEntry> entries, int selectedIndex = 0)
        {
            if (entries == null)
                throw new ArgumentNullException("entries");

            _entries = entries.ToList();
            if (_entries.Count == 0)
                throw new ArgumentException("В меню должен быть хотя бы один пункт.");

            Title = title;
            Select(selectedIndex);
        }

        public void MoveUp()
        {
            SelectedIndex = (SelectedIndex - 1 + _entries.Count) % _entries.Count;
        }

        public void MoveDown()
        {
            SelectedIndex = (SelectedIndex + 1) % _entries.Count;
        }

        public void Select(int index)
        {
            SelectedIndex = Math.Max(0, Math.Min(index, _entries.Count - 1));
        }
    }
}
