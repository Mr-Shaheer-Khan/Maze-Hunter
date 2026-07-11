using System.IO;

namespace MazeHunter.DL
{
    // saves / stores high score (file handling used)
    public class GameRepository
    {
        private string _filePath = "highscore.txt";

        public int LoadHighScore()
        {
            if (File.Exists(_filePath))
            {
                string content = File.ReadAllText(_filePath);
                if (int.TryParse(content, out int score))
                    return score;
            }
            return 0;
        }

        public void SaveHighScore(int score)
        {
            int current = LoadHighScore();
            if (score > current)
                File.WriteAllText(_filePath, score.ToString());
        }
    }
}
