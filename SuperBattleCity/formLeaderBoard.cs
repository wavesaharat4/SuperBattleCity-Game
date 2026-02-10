using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class formLeaderBoard : Form
    {
        string playername;
        string totalScore;
        GameController controller;
        public formLeaderBoard()
        {
            controller = new GameController();
            InitializeComponent();
            playername = formMainMenu.playerName;
            totalScore = controller.GetScore().ToString();
            if (!string.IsNullOrEmpty(totalScore))
            {
                if (int.TryParse(totalScore, out int scoreVal))
                {
                    LoadScores();
                }
            }

            DisplayTopScores();
        }

        private void LoadScores()
        {
            if (File.Exists("highscore.txt"))
            {
                try
                {
                    Dictionary<string, int> scores = new Dictionary<string, int>();
                    string[] lines = File.ReadAllLines("highscore.txt");
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 2)
                        {
                            string playerName = parts[0].Trim();
                            int playerScore = int.Parse(parts[1].Trim());
                            if (scores.ContainsKey(playerName))
                            {
                                if (playerScore > scores[playerName])
                                {
                                    scores[playerName] = playerScore;
                                }
                            }
                            else
                            {
                                scores.Add(playerName, playerScore);
                            }
                        }
                    }
                    var sortedScores = scores.OrderByDescending(pair => pair.Value);
                    int count = 1;
                    foreach (var pair in sortedScores.Take(5))
                    {
                        listBoxLead.Items.Add(count + ". " + pair.Key + " : " + pair.Value);
                        count++;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading leaderboard: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Leaderboard file not found.");
            }
        }

        private void DisplayTopScores()
        {
            List<string> displayScores = new List<string>();
            if (File.Exists("highscore.txt"))
            {
                foreach (var line in File.ReadAllLines("highscore.txt"))
                {
                    var parts = line.Split(' ');
                    if (parts.Length == 2)
                    {
                        var name = Decrypt(parts[0]);
                        var score = Decrypt(parts[1]);
                        displayScores.Add($"Name: {name}   :  {score}");
                    }
                }
            }

            listBoxLead.Text = string.Join(Environment.NewLine, displayScores);
        }

        private string Encrypt(string input)
        {
            return new string(input.Select(c => (char)(c + 11)).ToArray());
        }

        private string Decrypt(string output)
        {
            return new string(output.Select(c => (char)(c - 11)).ToArray());
        }

        private void buttonMainMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            formMainMenu formMain = new formMainMenu();
            formMain.Show();
        }
    }
}

