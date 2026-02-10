using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SuperBattleCity
{
    public class HighScoreManager
    {
        private static readonly string filePath = "Highscore.txt";

        public List<HighScoreEntry> LoadHighScores()
        {
            var highScores = new List<HighScoreEntry>();
            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                    {
                        highScores.Add(new HighScoreEntry(parts[0], score));
                    }
                }
            }
            return highScores.OrderByDescending(entry => entry.Score).Take(5).ToList();
        }

        public void SaveHighScores(List<HighScoreEntry> highScores)
        {
            var lines = highScores.Select(entry => $"{entry.PlayerName},{entry.Score}");
            File.WriteAllLines(filePath, lines);
        }

        public void AddHighScore(string playerName, int score)
        {
            var highScores = LoadHighScores();
            highScores.Add(new HighScoreEntry(playerName, score));
            highScores = highScores.OrderByDescending(entry => entry.Score).Take(5).ToList();
            SaveHighScores(highScores);
        }
    }
}
