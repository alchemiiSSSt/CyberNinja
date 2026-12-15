using System.Collections.Generic;
using System.Linq;
using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    /// <summary>Проверяем сами уровни игры: размер, достижимость чипов и выхода, честный старт.</summary>
    [TestClass]
    public class LevelCatalogTests
    {
        private static IReadOnlyList<Level> Levels()
        {
            return LevelCatalog.CreateAll();
        }

        [TestMethod]
        public void Catalog_HasThreeLevelsWithUniqueNames()
        {
            IReadOnlyList<Level> levels = Levels();

            Assert.AreEqual(3, levels.Count);
            Assert.AreEqual(3, levels.Select(l => l.Name).Distinct().Count());
            Assert.IsTrue(levels.All(l => !string.IsNullOrWhiteSpace(l.Name)));
        }

        [TestMethod]
        public void AllLevels_HaveTheSameBigSize()
        {
            // окно одно на все уровни, поэтому размер обязан совпадать
            foreach (Level level in Levels())
            {
                Assert.AreEqual(32, level.Width, level.Name);
                Assert.AreEqual(20, level.Height, level.Name);
                Assert.IsTrue(level.Width * level.Height >= 3 * 15 * 11, level.Name);
            }
        }

        [TestMethod]
        public void Levels_BecomeHarder()
        {
            IReadOnlyList<Level> levels = Levels();

            Assert.AreEqual(2, levels[0].Enemies.Count);
            Assert.AreEqual(5, levels[0].ChipCount);
            Assert.AreEqual(4, levels[1].Enemies.Count);
            Assert.AreEqual(9, levels[1].ChipCount);
            Assert.AreEqual(5, levels[2].Enemies.Count);
            Assert.AreEqual(8, levels[2].ChipCount);
        }

        [TestMethod]
        public void AllLevels_ChipsAndExitAreReachable()
        {
            foreach (Level level in Levels())
            {
                var model = new GameModel(level);

                foreach (Position chip in model.Chips)
                    Assert.IsNotNull(Pathfinder.NextStep(model, model.StartPosition, chip), level.Name + ": чип " + chip);

                Assert.IsNotNull(Pathfinder.NextStep(model, model.StartPosition, model.ExitPosition), level.Name + ": выход");
            }
        }

        [TestMethod]
        public void AllLevels_NobodySeesPlayerAtStart()
        {
            foreach (Level level in Levels())
            {
                var model = new GameModel(level);

                foreach (Enemy enemy in model.Enemies)
                    Assert.IsFalse(enemy.CanSee(model, model.Player.Position), level.Name);
            }
        }

        [TestMethod]
        public void AllLevels_GuardsStartOnFloorInPatrolMode()
        {
            foreach (Level level in Levels())
            {
                var model = new GameModel(level);

                foreach (Enemy enemy in model.Enemies)
                {
                    Assert.IsTrue(model.IsWalkable(enemy.Position), level.Name);
                    Assert.AreNotEqual(model.StartPosition, enemy.Position, level.Name);
                    Assert.AreEqual(EnemyMode.Patrol, enemy.Mode, level.Name);
                }
            }
        }

        [TestMethod]
        public void AllLevels_GuardsDoNotStartInTheSameCell()
        {
            foreach (Level level in Levels())
            {
                var model = new GameModel(level);

                int distinct = model.Enemies.Select(e => e.Position).Distinct().Count();
                Assert.AreEqual(model.Enemies.Count, distinct, level.Name);
            }
        }
    }
}
