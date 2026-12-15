using CyberNinjaGame.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberNinjaGame.Tests
{
    [TestClass]
    public class PathfinderTests
    {
        [TestMethod]
        public void NextStep_InOpenRoom_GoesTowardGoal()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Position? step = Pathfinder.NextStep(model, new Position(1, 2), new Position(4, 2));

            Assert.AreEqual(new Position(2, 2), step);
        }

        [TestMethod]
        public void NextStep_GoesAroundWall()
        {
            GameModel model = TestHelpers.Build(new[]
            {
                "#####",
                "#P#E#",
                "#...#",
                "#####"
            });

            Position? step = Pathfinder.NextStep(model, new Position(1, 1), new Position(3, 1));

            Assert.AreEqual(new Position(1, 2), step);
        }

        [TestMethod]
        public void NextStep_ToUnreachableCell_ReturnsNull()
        {
            GameModel model = TestHelpers.Build(new[]
            {
                "#####",
                "#P#E#",
                "#####"
            });

            Assert.IsNull(Pathfinder.NextStep(model, new Position(1, 1), new Position(3, 1)));
        }

        [TestMethod]
        public void NextStep_WhenAlreadyThere_ReturnsNull()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Assert.IsNull(Pathfinder.NextStep(model, new Position(2, 2), new Position(2, 2)));
        }

        [TestMethod]
        public void NextStep_ToWall_ReturnsNull()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Assert.IsNull(Pathfinder.NextStep(model, new Position(2, 2), new Position(0, 0)));
        }

        [TestMethod]
        public void NextStep_ToAdjacentCell_ReturnsThatCell()
        {
            GameModel model = TestHelpers.Build(TestHelpers.OpenRoom());

            Assert.AreEqual(new Position(3, 2), Pathfinder.NextStep(model, new Position(2, 2), new Position(3, 2)));
        }
    }
}
