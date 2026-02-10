using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class formMainMenu : Form
    {
        public static string playerName = "";
        private SoundPlayer button;
        public formMainMenu()
        {
            InitializeComponent();
            button = new SoundPlayer(Properties.Resources.Click);
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            button.Play();
            string playerName = Interaction.InputBox("Please enter your name:", "Enter Name", "");
            if (!string.IsNullOrWhiteSpace(playerName))
            {

                StartGame(playerName);
            }
            else
            {
                MessageBox.Show("Please enter a valid name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void StartGame(string playerName)
        {
            GameForm gameForm = new GameForm(playerName);
            gameForm.Show();
            this.Hide();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            button.Play();
            Application.Exit();
        }

        private void buttonLead_Click(object sender, EventArgs e)
        {
            button.Play();
            formLeaderBoard formLeaderBoard = new formLeaderBoard();
            formLeaderBoard.Show();
            this.Hide();
        }

        private void formMainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
