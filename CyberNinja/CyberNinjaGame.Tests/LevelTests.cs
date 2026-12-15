using System;
using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class LevelTests
    {
        [TestMethod]
        public void Size_ComesFromMap()
        {
            var level = new Level(new[] { "#####", "#P.E#", "#####" }, new EnemySpec[0]);

            Assert.AreEqual(5, level.Width);
            Assert.AreEqual(3, level.Height);
        }

        [TestMethod]
        public void NonRectangularMap_Throws()
        {
            Assert.ThrowsException<ArgumentException>(
                () => new Level(new[] { "#####", "#P.E#", "####" }, new EnemySpec[0]));
        }

        [TestMethod]
        public void MapWithoutPlayer_Throws()
        {
            Assert.ThrowsException<ArgumentException>(
                () => new Level(new[] { "#####", "#..E#", "#####" }, new EnemySpec[0]));
        }

        [TestMethod]
        public void MapWithTwoPlayers_Throws()
        {
            Assert.ThrowsException<ArgumentException>(
                () => new Level(new[] { "#####", "#PPE#", "#####" }, new EnemySpec[0]));
        }

        [TestMethod]
        public void MapWithoutExit_Throws()
        {
            Assert.ThrowsException<ArgumentException>(
                () => new Level(new[] { "#####", "#P..#", "#####" }, new EnemySpec[0]));
        }

        [TestMethod]
        public void EnemyWaypointInWall_Throws()
        {
            var spec = new EnemySpec(Direction.Right, new Position(0, 0));

            Assert.ThrowsException<ArgumentException>(
                () => new Level(new[] { "#####", "#P.E#", "#####" }, new[] { spec }));
        }

        [TestMethod]
        public void EnemyWaypointOutsideMap_Throws()
        {
            var spec = new EnemySpec(Direction.Right, new Position(2, 1), new Position(9, 9));

            Assert.ThrowsException<ArgumentException>(
                () => new Level(new[] { "#####", "#P.E#", "#####" }, new[] { spec }));
        }

        [TestMethod]
        public void EnemySpec_WithoutWaypoints_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new EnemySpec(Direction.Down));
        }

        [TestMethod]
        public void ChipCount_CountsChipTiles()
        {
            var level = new Level(new[] { "######", "#PCCE#", "######" }, new EnemySpec[0]);

            Assert.AreEqual(2, level.ChipCount);
        }

        [TestMethod]
        public void Name_IsStored_AndHasDefault()
        {
            var named = new Level("Склад", new[] { "#####", "#P.E#", "#####" }, new EnemySpec[0]);
            var unnamed = new Level(new[] { "#####", "#P.E#", "#####" }, new EnemySpec[0]);

            Assert.AreEqual("Склад", named.Name);
            Assert.IsFalse(string.IsNullOrEmpty(unnamed.Name));
        }
    }
}
