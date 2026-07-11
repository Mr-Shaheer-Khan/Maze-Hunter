using System.Drawing;
using MazeHunter.Utilities;

namespace MazeHunter.Models
{
    public class Enemy : GameObject, IDamageable
    {
        private int _lives;
        private int _patrolMin;
        private int _patrolMax;
        private bool _movingHorizontal;
        private int _direction;
        private int _fireCounter;

        public int TileCol { get; set; }
        public int TileRow { get; set; }
        public int PatrolMinTile { get; set; }
        public int PatrolMaxTile { get; set; }
        public Color BodyColor { get; set; }

        public int PatrolMin
        {
            get { return _patrolMin; }
            set { _patrolMin = value; }
        }
        public int PatrolMax
        {
            get { return _patrolMax; }
            set { _patrolMax = value; }
        }

        public int Lives => _lives;
        public int FireCounter { get { return _fireCounter; } set { _fireCounter = value; } }
        public bool MovingHorizontal => _movingHorizontal;
        public int Direction => _direction;
        public int BulletVelX => _movingHorizontal ? _direction : 1;
        public int BulletVelY => 0;

        public Enemy(int x, int y, int patrolMin, int patrolMax, bool movingHorizontal)
            : base(x, y)
        {
            _lives = Constants.EnemyMaxLives;
            _patrolMin = patrolMin;
            _patrolMax = patrolMax;
            _movingHorizontal = movingHorizontal;
            _direction = 1;
            _fireCounter = 0;
            BodyColor = System.Drawing.Color.OrangeRed;
        }

        public override void Update()
        {
            if (!IsAlive) return;

            if (_movingHorizontal)
            {
                X += _direction * Constants.EnemySpeed;
                if (X >= _patrolMax) _direction = -1;
                if (X <= _patrolMin) _direction = 1;
            }
            else
            {
                Y += _direction * Constants.EnemySpeed;
                if (Y >= _patrolMax) _direction = -1;
                if (Y <= _patrolMin) _direction = 1;
            }

            _fireCounter++;
            SyncPosition();
        }

        public void TakeDamage()
        {
            _lives--;
            if (_lives <= 0)
            {
                IsAlive = false;
                if (Picture != null) Picture.Visible = false;
            }
        }

        public bool IsDead() => _lives <= 0;

        public bool ShouldFire()
        {
            if (_fireCounter >= Constants.EnemyFireInterval)
            {
                _fireCounter = 0;
                return true;
            }
            return false;
        }
    }
}
