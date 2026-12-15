using CyberNinjaGame.Model;

namespace CyberNinjaGame.Tests
{
    internal static class TestHelpers
    {
        public static GameModel Build(string[] map, params EnemySpec[] enemies)
        {
            return new GameModel(new Level(map, enemies));
        }

        /// <summary>
        /// Коридор, где игрок заперт за стеной (x = 2) и охранники его не видят:
        /// удобно проверять патруль и ходы охранников, не боясь погони.
        /// </summary>
        public static string[] HiddenPlayerCorridor()
        {
            return new[]
            {
                "############",
                "#P#.......E#",
                "############"
            };
        }

        public static string[] OpenRoom()
        {
            return new[]
            {
                "###########",
                "#.........#",
                "#P.......E#",
                "#.........#",
                "###########"
            };
        }
    }
}
