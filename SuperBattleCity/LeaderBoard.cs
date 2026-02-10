using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SuperBattleCity
{
    public partial class LeaderBoard : Form
    {
        private HighScoreManager highScoreManager;
        private GameController gameController;

        public LeaderBoard()
        {
            InitializeComponent();
            highScoreManager = new HighScoreManager();
            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            var highScores = highScoreManager.LoadHighScores();
            listViewLeaderboard.Items.Clear(); // ล้างรายการก่อนแสดงใหม่
            foreach (var entry in highScores)
            {
                ListViewItem item = new ListViewItem(entry.PlayerName);
                item.SubItems.Add(entry.Score.ToString()); // ใช้ Score ที่ถูกต้อง
                listViewLeaderboard.Items.Add(item);
            }
        }
        private static readonly string highscoreFilePath = "Highscore.txt";

        public static void AddPlayer(string playerName, int score)
        {
            // โหลดคะแนนจากไฟล์
            List<(string Name, int Score)> scores = LoadScores();

            // เพิ่มผู้เล่นใหม่ในลิสต์
            scores.Add((playerName, score));

            // จัดเรียงลำดับคะแนนสูงสุด 5 อันดับแรก
            scores = scores.OrderByDescending(s => s.Score).Take(5).ToList();

            // บันทึกคะแนนกลับไปยังไฟล์
            SaveScores(scores);
        }

        public static List<(string Name, int Score)> LoadScores()
        {
            List<(string Name, int Score)> scores = new List<(string Name, int Score)>();

            if (File.Exists(highscoreFilePath))
            {
                var lines = File.ReadAllLines(highscoreFilePath);
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                    {
                        scores.Add((parts[0], score));
                    }
                }
            }

            return scores;
        }

        private static void SaveScores(List<(string Name, int Score)> scores)
        {
            var lines = scores.Select(s => $"{s.Name},{s.Score}");
            File.WriteAllLines(highscoreFilePath, lines);
        }

    }
}
