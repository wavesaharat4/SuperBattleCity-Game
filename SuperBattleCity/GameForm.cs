using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Media;

namespace SuperBattleCity
{
    public partial class GameForm : Form
    {
        private Label gameLabel;
        private Label levelLabel;
        private Label playerTankHpLabel;
        private Label playerCountLabel;
        private Label enemyCountLabel;
        private Label maxEnemyCountLabel;
        private Label playerATKLabel;
        private Label gameOverLabel;
        private Label victoryLabel;
        private Button restartButton;
        private Button mainMenuButton;
        private GameController gameController;
        private Timer gameTimer;
        private int tankSpeed = 2;
        private bool isShooting = false;
        public int score = 0;
        private string playerName;
        private SoundPlayer startSound;
        private SoundPlayer gameOverSound;
        private SoundPlayer victorySound;

        public GameForm(string playername)
        {
            InitializeComponent();
            InitializeGame();
            InitializeGameOverUI();
            InitializeVictoryUI(); // เรียกใช้งาน UI สำหรับการชนะ
            this.ClientSize = new Size(1300, 800); // ขนาดพื้นที่การเล่น
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // ป้องกันไม่ให้ปรับขนาดฟอร์ม
            this.StartPosition = FormStartPosition.CenterScreen;
            playerName = playername;
            startSound = new SoundPlayer(Properties.Resources.start);
            gameOverSound = new SoundPlayer(Properties.Resources.gameover);
            victorySound = new SoundPlayer(Properties.Resources.victory);
        }
        private void InitializeGameInfoUI()
        {
            // แสดงระดับปัจจุบัน
            gameLabel = new Label
            {
                Font = new Font("Jokerman", 32, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(800, 10) // ตำแหน่งที่แสดง
            };
            Controls.Add(gameLabel);

            levelLabel = new Label
            {
                Font = new Font("Jokerman", 24, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(810, 90) // ตำแหน่งที่แสดง
            };
            Controls.Add(levelLabel);

            // แสดง HP ของรถถังผู้เล่น
            playerTankHpLabel = new Label
            {
                Font = new Font("Jokerman", 24, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(810, 150) // ตำแหน่งที่แสดง
            };
            Controls.Add(playerTankHpLabel);

            playerCountLabel = new Label
            {
                Font = new Font("Jokerman", 24, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(810, 210) // ตำแหน่งที่แสดง
            };
            Controls.Add(playerCountLabel);

            // แสดงจำนวนรถถังศัตรู
            enemyCountLabel = new Label
            {
                Font = new Font("Jokerman", 24, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(810, 270) // ตำแหน่งที่แสดง
            };
            Controls.Add(enemyCountLabel);

            maxEnemyCountLabel = new Label
            {
                Font = new Font("Jokerman", 24, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(810, 330) // ตำแหน่งที่แสดง
            };
            Controls.Add(maxEnemyCountLabel);

            playerATKLabel = new Label
            {
                Font = new Font("Jokerman", 24, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(810, 390) // ตำแหน่งที่แสดง
            };
            Controls.Add(playerATKLabel);

            mainMenuButton = new Button
            {
                Text = "Menu",
                Font = new Font("Bauhaus 93", 26),
                Size = new Size(150, 80),
                Location = new Point(950, 700), // ปรับตำแหน่งให้เหมาะสม
                BackColor = Color.YellowGreen, // เปลี่ยนสีพื้นหลังของปุ่ม
                ForeColor = Color.White, // เปลี่ยนสีข้อความในปุ่มเป็นสีน้ำเงิน
                FlatStyle =  FlatStyle.Popup
            };
            mainMenuButton.Click += MainMenuButton_Click; // เชื่อมต่อเหตุการณ์คลิกของปุ่ม
            Controls.Add(mainMenuButton); // เพิ่มปุ่มลงใน Controls ของฟอร์ม
        }
        public void UpdateGameInfo(int level, int playerHp, int playerCount, int enemyCount, int maxEnemy, int atk)
        {
            gameLabel.Text = "SUPER BATTLE CITY";
            levelLabel.Text = $"Level: {level}";
            playerCountLabel.Text = $"Tanks Left: {playerCount}";
            playerTankHpLabel.Text = $"Player HP: {playerHp}";
            enemyCountLabel.Text = $"Enemies Left: {enemyCount}";
            maxEnemyCountLabel.Text = $"All Enemies : {maxEnemy}";
            playerATKLabel.Text = $"Player ATK : {atk}";

        }

        private void InitializeVictoryUI()
        {
            
            // สร้าง Label สำหรับแสดง "Victory"
            victoryLabel = new Label
            {
                Text = "Congratulations!\n       You Win!",
                Font = new Font("Jokerman", 60, FontStyle.Bold),
                ForeColor = Color.Green,
                AutoSize = true,
                Visible = false, // ซ่อนเมื่อเริ่มเกม
                Location = new Point(32, 300) // ตำแหน่งที่แสดง
            };
            Controls.Add(victoryLabel); // เพิ่ม Label ลงใน Controls ของฟอร์ม
        }

        private void InitializeGameOverUI()
        {
            
            // สร้าง Label สำหรับแสดง "Game Over"
            gameOverLabel = new Label
            {
                Text = "Game Over",
                Font = new Font("Jokerman", 85, FontStyle.Bold),
                ForeColor = Color.Red,
                AutoSize = true,
                Visible = false, // ซ่อนเมื่อเริ่มเกม
                Location = new Point(50, 300) // ตำแหน่งที่แสดง
            };
            Controls.Add(gameOverLabel); // เพิ่ม Label ลงใน Controls ของฟอร์ม

            // สร้างปุ่ม Restart
            restartButton = new Button
            {
                Text = "Restart",
                Font = new Font("Bauhaus 93", 18),
                Size = new Size(100, 80),
                Location = new Point(820, 700), // ปรับตำแหน่งให้เหมาะสม
                Visible = false, // ซ่อนเมื่อเริ่มเกม
                BackColor = Color.YellowGreen, // เปลี่ยนสีพื้นหลังของปุ่ม
                ForeColor = Color.White,// เปลี่ยนสีข้อความในปุ่มเป็นสีน้ำเงิน
                FlatStyle = FlatStyle.Popup
            };

            restartButton.Click += RestartButton_Click; // เชื่อมต่อเหตุการณ์คลิกของปุ่ม
            Controls.Add(restartButton); // เพิ่มปุ่มลงใน Controls ของฟอร์ม
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            if (gameOverLabel.Visible || victoryLabel.Visible) // ตรวจสอบสถานะก่อนทำการรีสตาร์ท
            {
                RestartGame(); // เรียกใช้ฟังก์ชันเพื่อเริ่มเกมใหม่
            }
        }

        private void RestartGame()
        {
            gameTimer.Start();
            ResetGameUI(); // รีเซ็ต UI ของเกม
            gameController = new GameController(this); // สร้าง GameController ใหม่
        }
        private void MainMenuButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            gameTimer.Stop();
            gameController.HandleGameOver();
            formMainMenu mainForm = new formMainMenu();
            mainForm.Show();
        }

        public void ResetGameUI() // เปลี่ยนเป็น public
        {
            if (gameOverLabel != null) // ตรวจสอบว่า gameOverLabel ไม่เป็น null
            {
                gameOverLabel.Visible = false; // ซ่อน Label "Game Over"
            }

            if (restartButton != null) // ตรวจสอบว่า restartButton ไม่เป็น null
            {
                restartButton.Visible = false; // ซ่อนปุ่ม Restart
            }

            if (victoryLabel != null) // ตรวจสอบว่า victoryLabel ไม่เป็น null
            {
                victoryLabel.Visible = false; // ซ่อน Label "Victory"
            }
        }


        public void ShowGameOver()
        {
            SaveHighscore();
            gameOverSound.Play();
            gameOverLabel.Visible = true; // แสดง Label "Game Over"
            restartButton.Visible = true; // แสดงปุ่ม Restart
            gameTimer.Stop();
            

            this.Refresh();  // บังคับให้ฟอร์มอัปเดต UI
        }

        public void ShowVictory()
        {
            SaveHighscore();
            victorySound.Play();
            victoryLabel.Visible = true; // แสดง Label "Victory"
            restartButton.Visible = true; // แสดงปุ่ม Restart
            gameTimer.Stop();
            this.Refresh(); // บังคับให้ฟอร์มอัปเดต UI
        }

        private void InitializeGame()
        {
            InitializeGameInfoUI(); // เรียกใช้งาน UI แสดงข้อมูลเกม
            gameController = new GameController(this);
            gameController.PlayerTank.GameOverEvent += OnGameOver; // เชื่อมต่อ event

            gameTimer = new Timer();
            gameTimer.Interval = 20; // อัปเดตทุก 20 มิลลิวินาที
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += GameForm_KeyDown;
            this.KeyUp += GameForm_KeyUp;
        }

        private void OnGameOver()
        {
            ShowGameOver(); // เรียกใช้ฟังก์ชันที่แสดง UI เกมจบ
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            // เช็คสถานะว่าเกมกำลังเล่นอยู่หรือไม่
            if (gameOverLabel.Visible || victoryLabel.Visible) // ถ้าเกมจบหรือชนะ ให้ไม่ทำอะไร
            {
                return;
            }

            int dx = 0, dy = 0;
            switch (e.KeyCode)
            {
                case Keys.W: dy = -tankSpeed ; break;
                case Keys.S: dy = tankSpeed; break;
                case Keys.A: dx = -tankSpeed; break;
                case Keys.D: dx = tankSpeed; break;
                case Keys.Space:
                    // เช็คสถานะการยิง
                    if (!isShooting)
                    {
                        isShooting = true; // ตั้งค่าสถานะการยิงเป็น true
                        gameController.PlayerTank.Shoot(); // เรียกใช้การยิงกระสุน
                        e.Handled = true;
                    }
                    break;
                case Keys.X: gameController.DestroyAllEnemies(); break;
                case Keys.K: gameController.StopAllEnemies(); break;
                case Keys.F: gameController.ActivateBaseShield(); break;
                case Keys.U: gameController.UpgradePlayerTank(); break;
                case Keys.T: gameController.ActivateTankShield(); break;
            }
            gameController.PlayerTank.Move(dx, dy, gameController.Field.Walls);
            this.Invalidate(); // ขอให้หน้าจอรีเฟรช
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            gameController.UpdateGame();
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (gameController != null)
            {
                gameController.DrawGame(e.Graphics); // วาดเกม
            }
            var score = gameController.GetScore();
            e.Graphics.DrawString($"Score: {score}", new Font("Jokerman", 24), Brushes.Red, new PointF(1100, 90));
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                isShooting = false; // ปล่อยปุ่ม Spacebar จะยกเลิกการยิง
            }
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
        private void SaveHighscore()
        {
            try
            {
                string playerData =  playerName + ", " + gameController.GetScore().ToString();
                File.AppendAllText("highscore.txt", playerData + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving highscore: " + ex.Message);
            }
        }
    }
}
