using System;
using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class MenuModelTests
    {
        private static MenuModel ThreeItems()
        {
            return new MenuModel("Тест", new[]
            {
                new MenuEntry("Один", MenuAction.Play),
                new MenuEntry("Два", MenuAction.Help),
                new MenuEntry("Три", MenuAction.Exit)
            });
        }

        [TestMethod]
        public void NewMenu_StartsOnFirstEntry()
        {
            MenuModel menu = ThreeItems();

            Assert.AreEqual(0, menu.SelectedIndex);
            Assert.AreEqual("Один", menu.Selected.Text);
            Assert.AreEqual("Тест", menu.Title);
        }

        [TestMethod]
        public void MoveDown_GoesToNextAndWrapsAround()
        {
            MenuModel menu = ThreeItems();

            menu.MoveDown();
            Assert.AreEqual(1, menu.SelectedIndex);
            menu.MoveDown();
            menu.MoveDown();

            Assert.AreEqual(0, menu.SelectedIndex);
        }

        [TestMethod]
        public void MoveUp_FromFirstWrapsToLast()
        {
            MenuModel menu = ThreeItems();

            menu.MoveUp();

            Assert.AreEqual(2, menu.SelectedIndex);
            Assert.AreEqual(MenuAction.Exit, menu.Selected.Action);
        }

        [TestMethod]
        public void Select_ClampsToRange()
        {
            MenuModel menu = ThreeItems();

            menu.Select(99);
            Assert.AreEqual(2, menu.SelectedIndex);

            menu.Select(-5);
            Assert.AreEqual(0, menu.SelectedIndex);
        }

        [TestMethod]
        public void EmptyMenu_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new MenuModel("Пусто", new MenuEntry[0]));
        }

        [TestMethod]
        public void NullEntries_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new MenuModel("Пусто", null));
        }

        [TestMethod]
        public void MenuEntry_KeepsItsData()
        {
            var entry = new MenuEntry("Уровень 2", MenuAction.StartLevel, 1, false);

            Assert.AreEqual("Уровень 2", entry.Text);
            Assert.AreEqual(MenuAction.StartLevel, entry.Action);
            Assert.AreEqual(1, entry.Argument);
            Assert.IsFalse(entry.Enabled);
        }
    }
}
