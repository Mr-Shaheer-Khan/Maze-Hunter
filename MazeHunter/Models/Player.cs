using MazeHunter.Utilities;

namespace MazeHunter.Models
{
    public class Player : GameObject, IDamageable
    {
        private int _lives;
        private int _directionX;
        private int _directionY;
        private int _lastHorizontalDirection;

        public int TileCol { get; set; }
        public int TileRow { get; set; }

        public int Lives
        {
            get { return _lives; }
            private set
            {
                if (value < 0) _lives = 0;
                else if (value > Constants.PlayerMaxLives) _lives = Constants.PlayerMaxLives;
                else _lives = value;
            }
        }

        public int DirectionX
        {
            get { return _directionX; }
            set { _directionX = value; }
        }

        public int DirectionY
        {
            get { return _directionY; }
            set { _directionY = value; }
        }

        public int LastHorizontalDirection
        {
            get { return _lastHorizontalDirection; }
            set { _lastHorizontalDirection = value; }
        }

        public Player(int x, int y) : base(x, y)
        {
            _lives = Constants.PlayerMaxLives;
            _directionX = 0;
            _directionY = 0;
            _lastHorizontalDirection = 1;
        }

        public override void Update()
        {
            X += _directionX * Constants.PlayerSpeed;
            Y += _directionY * Constants.PlayerSpeed;
            SyncPosition();
        }

        public void TakeDamage()
        {
            Lives--;
            if (Lives <= 0) IsAlive = false;
        }

        public bool IsDead() => _lives <= 0;

        public void Heal()
        {
            if (_lives < Constants.PlayerMaxLives) Lives++;
        }
    }
}
