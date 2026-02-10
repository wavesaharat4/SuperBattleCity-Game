using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class HighScoreEntry
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }

        public HighScoreEntry(string playerName, int score)
        {
            PlayerName = playerName;
            Score = score;
        }
    }
}
