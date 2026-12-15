using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class PositionAndDirectionTests
    {
        [TestMethod]
        public void Positions_WithSameCoordinates_AreEqual()
        {
            Assert.AreEqual(new Position(3, 4), new Position(3, 4));
            Assert.IsTrue(new Position(3, 4) == new Position(3, 4));
            Assert.IsTrue(new Position(3, 4) != new Position(4, 3));
            Assert.AreEqual(new Position(3, 4).GetHashCode(), new Position(3, 4).GetHashCode());
        }

        [TestMethod]
        public void Move_ShiftsByOneCell()
        {
            var p = new Position(5, 5);

            Assert.AreEqual(new Position(5, 4), p.Move(Direction.Up));
            Assert.AreEqual(new Position(5, 6), p.Move(Direction.Down));
            Assert.AreEqual(new Position(4, 5), p.Move(Direction.Left));
            Assert.AreEqual(new Position(6, 5), p.Move(Direction.Right));
            Assert.AreEqual(p, p.Move(Direction.None));
        }

        [TestMethod]
        public void Player_MoveTo_ChangesCoordinates()
        {
            var player = new Player(1, 1);
            player.MoveTo(new Position(4, 7));

            Assert.AreEqual(4, player.X);
            Assert.AreEqual(7, player.Y);
            Assert.AreEqual(new Position(4, 7), player.Position);
        }
    }
}
