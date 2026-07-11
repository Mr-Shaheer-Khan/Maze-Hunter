using System;
using System.Drawing;
using System.Windows.Forms;

namespace MazeHunter.Models
{
    // Abstract base class for all game objects
    public abstract class GameObject
    {
        // Encapsulation
        private int _x;
        private int _y;
        private bool _isAlive;

        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public bool IsAlive
        {
            get { return _isAlive; }
            set { _isAlive = value; }
        }

        public PictureBox Picture { get; set; }

        public GameObject(int x, int y)
        {
            _x = x;
            _y = y;
            _isAlive = true;
        }

        // Abstraction + Polymorphism
        public abstract void Update();

        public virtual void SyncPosition()
        {
            if (Picture != null)
            {
                Picture.Left = _x;
                Picture.Top = _y;
            }
        }
    }
}
