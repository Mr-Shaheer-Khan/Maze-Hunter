namespace MazeHunter.Utilities
{
    public static class Constants
    {
        // Initializes all values/constants
        public const int TileSize = 40;
        public const int PlayerSpeed = 5;
        public const int EnemySpeed = 2;
        public const int BulletSpeed = 8;
        public const int PlayerMaxLives = 5;
        public const int EnemyMaxLives = 3;
        public const int GameTimerInterval = 30;
        public const int EnemyFireInterval = 50;

        public const int MazeCols = 20;
        public const int MazeRows = 19;
        public const int HudHeight = 40;

        public const int BaseWidth = TileSize * MazeCols;
        public const int BaseHeight = TileSize * MazeRows + HudHeight;
    }
}
