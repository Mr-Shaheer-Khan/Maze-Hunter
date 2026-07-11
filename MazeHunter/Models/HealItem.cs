namespace MazeHunter.Models
{
    public class HealItem : GameObject
    {
        private bool _collected;

        public int TileCol { get; set; }
        public int TileRow { get; set; }

        public bool Collected => _collected;

        public HealItem(int x, int y) : base(x, y)
        {
            _collected = false;
        }

        public override void Update() { }

        public void Collect()
        {
            _collected = true;
            IsAlive = false;
            if (Picture != null) Picture.Visible = false;
        }
    }
}
