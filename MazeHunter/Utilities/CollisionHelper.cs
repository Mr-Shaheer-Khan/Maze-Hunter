using System.Drawing;
using System.Windows.Forms;

namespace MazeHunter.Utilities
{
    public static class CollisionHelper
    {
        // Checks if two PictureBoxes overlap
        public static bool IsColliding(PictureBox a, PictureBox b)
        {
            return a.Bounds.IntersectsWith(b.Bounds);
        }

        // Checks if a PictureBox overlaps a Rectangle
        public static bool IsCollidingWithRect(PictureBox pb, Rectangle rect)
        {
            return pb.Bounds.IntersectsWith(rect);
        }

        // Checks if a Rectangle would collide with any wall panel in a list
        public static bool WouldCollideWithWall(Rectangle newBounds, System.Collections.Generic.List<Panel> walls)
        {
            foreach (Panel wall in walls)
            {
                if (newBounds.IntersectsWith(wall.Bounds))
                    return true;
            }
            return false;
        }
    }
}
