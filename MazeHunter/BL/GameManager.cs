using System.Collections.Generic;
using System.Windows.Forms;
using MazeHunter.Models;
using MazeHunter.DL;

namespace MazeHunter.BL
{
    public class GameManager
    {
        public Player Player { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public List<Bullet> Bullets { get; private set; }
        public List<HealItem> HealItems { get; private set; }

        public PlayerService PlayerService { get; private set; }
        public EnemyService EnemyService { get; private set; }

        private GameRepository _repo;
        public int Score { get; set; }

        public GameManager()
        {
            Player = new Player(40, 40);
            Enemies = new List<Enemy>();
            Bullets = new List<Bullet>();
            HealItems = new List<HealItem>();
            _repo = new GameRepository();
            Score = 0;
        }

        public void InitializeServices()
        {
            PlayerService = new PlayerService(Player);
            EnemyService = new EnemyService(Enemies);
        }

        public void AddEnemy(Enemy e)
        {
            Enemies.Add(e);
        }

        public void AddHealItem(HealItem h)
        {
            HealItems.Add(h);
        }

        public void SaveScore()
        {
            _repo.SaveHighScore(Score);
        }

        public int GetHighScore()
        {
            return _repo.LoadHighScore();
        }
    }
}
