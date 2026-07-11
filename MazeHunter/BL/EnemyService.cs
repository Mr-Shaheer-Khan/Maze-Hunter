using System.Collections.Generic;
using System.Windows.Forms;
using MazeHunter.Models;
using MazeHunter.Utilities;

namespace MazeHunter.BL
{
    public class EnemyService
    {
        private List<Enemy> _enemies;

        public EnemyService(List<Enemy> enemies)
        {
            _enemies = enemies;
        }

        public void UpdateEnemies(List<Panel> walls)
        {
            foreach (Enemy e in _enemies)
            {
                if (!e.IsAlive) continue;

                int oldX = e.X, oldY = e.Y;
                e.Update();

                int w = e.Picture != null ? e.Picture.Width : Constants.TileSize;
                int h = e.Picture != null ? e.Picture.Height : Constants.TileSize;
                System.Drawing.Rectangle nb = new System.Drawing.Rectangle(e.X, e.Y, w - 4, h - 4);

                if (CollisionHelper.WouldCollideWithWall(nb, walls))
                {
                    e.X = oldX;
                    e.Y = oldY;
                    e.SyncPosition();
                }
            }
        }

        // All enemy bullets are Horizontal
        public List<Bullet> GenerateEnemyBullets()
        {
            List<Bullet> newBullets = new List<Bullet>();

            foreach (Enemy e in _enemies)
            {
                if (!e.IsAlive) continue;
                if (!e.ShouldFire()) continue;

                int bx, by;
                int pbW = e.Picture != null ? e.Picture.Width : Constants.TileSize;
                int pbH = e.Picture != null ? e.Picture.Height : Constants.TileSize;

                by = e.Y + pbH / 2 - 4;

                if (e.BulletVelX > 0)
                    bx = e.X + pbW;
                else
                    bx = e.X - 8;

                Bullet b = new Bullet(bx, by, e.BulletVelX, 0, false);
                newBullets.Add(b);
            }

            return newBullets;
        }

        public bool AllEnemiesDead()
        {
            foreach (Enemy e in _enemies)
                if (e.IsAlive) return false;
            return true;
        }
    }
}
