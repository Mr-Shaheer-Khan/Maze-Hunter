using MazeHunter.Utilities;

namespace MazeHunter.Models
{
    // Bullet inherits from GameObject (Polymorphism)
    public class Bullet : GameObject
    {
        private int _velX;
        private int _velY;
        private bool _isPlayerBullet;

        public bool IsPlayerBullet
        {
            get { return _isPlayerBullet; }
        }

        public Bullet(int x, int y, int velX, int velY, bool isPlayerBullet)
            : base(x, y)
        {
            _velX = velX;
            _velY = velY;
            _isPlayerBullet = isPlayerBullet;
        }

        public override void Update()
        {
            X += _velX * Constants.BulletSpeed;
            Y += _velY * Constants.BulletSpeed;
            SyncPosition();
        }
    }
}
