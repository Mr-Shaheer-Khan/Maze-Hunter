using System.Collections.Generic;
using System.Windows.Forms;
using MazeHunter.Models;
using MazeHunter.Utilities;

namespace MazeHunter.BL
{
    public class PlayerService
    {
        private Player _player;

        public PlayerService(Player player)
        {
            _player = player;
        }

        // WASD input
        public void HandleInput(bool wPressed, bool sPressed, bool aPressed, bool dPressed)
        {
            _player.DirectionX = 0;
            _player.DirectionY = 0;

            if (aPressed) _player.DirectionX = -1;
            if (dPressed) _player.DirectionX = 1;
            if (wPressed) _player.DirectionY = -1;
            if (sPressed) _player.DirectionY = 1;
        }

        public Bullet CreateBullet()
        {
            int bx = _player.X + (_player.Picture != null ? _player.Picture.Width / 2 - 4 : 0);
            int by = _player.Y + (_player.Picture != null ? _player.Picture.Height / 2 - 4 : 0);

            // Determines horizontal fire direction
            int velX = _player.LastHorizontalDirection;
            if (velX == 0) velX = 1;

            return new Bullet(bx, by, velX, 0, true);
        }

        // Move player with wall check
        public bool TryMove(List<System.Windows.Forms.Panel> walls)
        {
            int newX = _player.X + _player.DirectionX * Constants.PlayerSpeed;
            int newY = _player.Y + _player.DirectionY * Constants.PlayerSpeed;

            int w = _player.Picture != null ? _player.Picture.Width : Constants.TileSize;
            int h = _player.Picture != null ? _player.Picture.Height : Constants.TileSize;

            System.Drawing.Rectangle newBounds = new System.Drawing.Rectangle(newX, newY, w - 4, h - 4);

            if (CollisionHelper.WouldCollideWithWall(newBounds, walls))
                return false;

            _player.X = newX;
            _player.Y = newY;

            if (_player.DirectionX != 0)
                _player.LastHorizontalDirection = _player.DirectionX;

            _player.SyncPosition();
            return true;
        }
    }
}
