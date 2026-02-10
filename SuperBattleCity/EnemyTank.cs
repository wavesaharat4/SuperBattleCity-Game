using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Timers;

namespace SuperBattleCity
{
    public enum EnemyLevel
    {
        Easy,
        Medium,
        Hard,
        Boss
    }

    public class EnemyTank
    {
        public int HP { get; private set; }
        public int ATK { get; private set; }
        public Point Position { get; set; }
        private Random random = new Random();
        private int speed;
        private bool isStopped;
        private System.Timers.Timer movementStopTimer;
        public int Direction { get; set; }
        private int changeDirectionInterval = 100;
        private int tickCounter = 0;

        private List<Bullet> bullets = new List<Bullet>();
        private int shootCooldown = 80;
        private int shootCounter = 0;
        public int Width { get; set; } = 28;
        public int Height { get; set; } = 28;

        private Image[] enemyTankImages;

        private SoundPlayer explosionSound;

        // เปลี่ยนให้รับ GameController เข้ามาใน Constructor
        private GameController gameController;

        public EnemyTank(EnemyLevel level, Point startPosition, GameController controller)
        {
            explosionSound = new SoundPlayer(Properties.Resources.explosion);
            Position = startPosition;
            speed = 2;
            gameController = controller;

            // เลือกรูปภาพรถถังศัตรูตามระดับ
            enemyTankImages = GetEnemyTankImages(level);

            Direction = random.Next(0, 4);
            SetEnemyAttributes(level);
        }

        private Image[] GetEnemyTankImages(EnemyLevel level)
        {
            switch (level)
            {
                case EnemyLevel.Easy:
                    return new Image[]
                    {
                    Properties.Resources.EnemyTankUp,
                    Properties.Resources.EnemyTankRight,
                    Properties.Resources.EnemyTankDown,
                    Properties.Resources.EnemyTankLeft
                    };
                case EnemyLevel.Medium:
                    return new Image[]
                    {
                    Properties.Resources.EnemyTank2Up,
                    Properties.Resources.EnemyTank2Right,
                    Properties.Resources.EnemyTank2Down,
                    Properties.Resources.EnemyTank2Left
                    };
                case EnemyLevel.Hard:
                    return new Image[]
                    {
                    Properties.Resources.EnemyTank3Up,
                    Properties.Resources.EnemyTank3Right,
                    Properties.Resources.EnemyTank3Down,
                    Properties.Resources.EnemyTank3Left
                    };
                case EnemyLevel.Boss:
                    return new Image[]
                    {
                    Properties.Resources.EnemyTank4Up,
                    Properties.Resources.EnemyTank4Right,
                    Properties.Resources.EnemyTank4Down,
                    Properties.Resources.EnemyTank4Left
                    };
                default:
                    throw new ArgumentOutOfRangeException(nameof(level), level, null);
            }
        }

        public void SetEnemyAttributes(EnemyLevel level)
        {
            switch (level)
            {
                case EnemyLevel.Easy:
                    HP = 1;
                    ATK = 1;
                    break;
                case EnemyLevel.Medium:
                    HP = 3;
                    ATK = 2;
                    break;
                case EnemyLevel.Hard:
                    HP = 5;
                    ATK = 3;
                    break;
                case EnemyLevel.Boss:
                    HP = 7;
                    ATK = 4;
                    break;
            }
        }

        // เพิ่มการอัปเดตคะแนนหรือเรียกใช้งานจาก GameController
        public void Draw(Graphics g)
        {
            g.DrawImage(enemyTankImages[Direction], Position.X, Position.Y, Width, Height);
            foreach (var bullet in bullets)
            {
                bullet.Draw(g);
            }
        }


        public void Move(PlayerTank playerTank, List<Wall> walls)
        {
            if (isStopped) return;
            if (tickCounter >= changeDirectionInterval)
            {
                Direction = random.Next(0, 4);
                tickCounter = 0;
            }

            int newX = Position.X;
            int newY = Position.Y;

            switch (Direction)
            {
                case 0: newY -= speed; break;
                case 1: newX += speed; break;
                case 2: newY += speed; break;
                case 3: newX -= speed; break;
            }

            Rectangle newTankRectangle = new Rectangle(newX, newY, Width, Height);

            foreach (var wall in walls)
            {
                if (newTankRectangle.IntersectsWith(wall.Rectangle))
                {
                    Direction = random.Next(0, 4);
                    return;
                }
            }

            newX = Math.Max(0, Math.Min(800 - 40, newX));
            newY = Math.Max(0, Math.Min(800 - 40, newY));

            Position = new Point(newX, newY);

            if (Position.X <= 0 || Position.X >= 800 - 32 || Position.Y <= 0 || Position.Y >= 800 - 32)
            {
                Direction = random.Next(0, 4);
            }

            tickCounter++;

            if (shootCounter >= shootCooldown)
            {
                Shoot();
                shootCounter = 0;
            }
            shootCounter++;
        }

        private void Shoot()
        {
            
            Point bulletStartPosition;
            switch (Direction)
            {
                case 0:
                    bulletStartPosition = new Point(Position.X + Width / 2 - 5, Position.Y - 5);
                    break;
                case 1:
                    bulletStartPosition = new Point(Position.X + Width + 5, Position.Y + Height / 2 - 5);
                    break;
                case 2:
                    bulletStartPosition = new Point(Position.X + Width / 2 - 5, Position.Y + Height + 5);
                    break;
                case 3:
                    bulletStartPosition = new Point(Position.X - 5, Position.Y + Height / 2 - 5);
                    break;
                default:
                    bulletStartPosition = Position;
                    break;
            }
            bullets.Add(new Bullet(bulletStartPosition, Direction));
        }

        public void UpdateBullets(List<Wall> walls, List<Bullet> PlayerBullets, PlayerTank playerTank, HeadQuarter headQuarter,GameController gameController)
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Move();

                bool bulletHitWall = false;
                for (int j = walls.Count - 1; j >= 0; j--)
                {
                    if (bullets[i].CheckCollision(walls[j]))
                    {
                        bullets.RemoveAt(i);
                        bulletHitWall = true;
                        if (walls[j].IsDestructible)
                        {
                            walls.RemoveAt(j);
                        }
                        break;
                    }
                }

                if (bulletHitWall) continue;

                if (bullets[i].CheckCollision(playerTank))
                {   explosionSound.Play();
                    playerTank.TakeDamage(ATK);
                    bullets.RemoveAt(i);
                    if (playerTank.HP <= 0)
                    {
                        playerTank.Die();
                    }
                    break;
                }

                if (headQuarter != null && bullets[i].CheckCollision(headQuarter))
                {
                    bullets.RemoveAt(i);
                    headQuarter.TakeDamage(ATK);

                    if (headQuarter.HP <= 0)
                    {
                        gameController.HandleGameOver();
                        headQuarter = null;
                    }

                    break;
                }

                for (int k = PlayerBullets.Count - 1; k >= 0; k--)
                {
                    if (bullets[i].CheckCollision(PlayerBullets[k]))
                    {
                        bullets.RemoveAt(i);
                        PlayerBullets.RemoveAt(k);
                        break;
                    }
                }
            }
        }

        public void TakeDamage(int damage)
        {
            HP -= damage;

            if (HP <= 0)
            {  
                StopMovement(1000);
            }
        }



        public void StopMovement(int duration)
        {
            isStopped = true;

            movementStopTimer = new Timer(duration);
            movementStopTimer.Elapsed += (sender, e) => ResumeMovement();
            movementStopTimer.AutoReset = false;
            movementStopTimer.Start();
        }

        private void ResumeMovement()
        {
            isStopped = false;
            movementStopTimer.Stop();
        }
    }
}
