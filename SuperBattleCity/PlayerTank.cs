using SuperBattleCity.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class PlayerTank
    {
        public int HP { get; set; } = 5;
        public int MaxHP { get; set; }
        public int ATK { get; private set; } = 1;
        public int TankCount { get; private set; } = 2;
        public Point Position { get; set; }
        public int Direction { get; set; } // 0: ขึ้น, 1: ขวา, 2: ลง, 3: ซ้าย
        public int Width { get; set; } = 28; // กำหนดค่าขนาดของรถถัง
        public int Height { get; set; } = 28;
        public List<Bullet> Bullets { get; private set; } = new List<Bullet>();
        public event Action GameOverEvent;

        // ตัวแปร cooldown เพื่อควบคุมความถี่ในการยิง
        private int shootCooldown = 750; // 750 มิลลิวินาที
        private DateTime lastShootTime = DateTime.MinValue; // เวลาในการยิงครั้งล่าสุด
        private bool canUpgrade = true; // ตัวแปรเช็คว่าสามารถอัปเกรดได้หรือไม่
        private int upgradeCooldown = 500; // ดีเลย์ 5 วินาที
        private DateTime lastUpgradeTime; // เวลาอัปเกรดครั้งล่าสุด
        public bool isInvincible = false; // สถานะอมตะ
        private DateTime invincibilityStartTime; // เวลาเริ่มต้นอมตะ
        private int invincibilityDuration = 10000; // เวลาอมตะ 10 วินาที


        private Image[] tankImages;
        private Image[] tankActivateShield;
        private SoundPlayer shootSound;

        public PlayerTank()
        {   
            MaxHP = HP;
            shootSound = new SoundPlayer(Properties.Resources.shoot);
            tankImages = new Image[]
            {
            Properties.Resources.TankUp,    // ภาพรถถังไปทางขึ้น
            Properties.Resources.TankRight, // ภาพรถถังไปทางขวา
            Properties.Resources.TankDown,  // ภาพรถถังไปทางลง
            Properties.Resources.TankLeft,// ภาพรถถังไปทางซ้าย
            };
            tankActivateShield = new Image[]
            {
            Properties.Resources.TankShieldUp,    // ภาพรถถังไปทางขึ้น
            Properties.Resources.TankShieldRight, // ภาพรถถังไปทางขวา
            Properties.Resources.TankShieldDown,  // ภาพรถถังไปทางลง
            Properties.Resources.TankShieldLeft,// ภาพรถถังไปทางซ้าย
            };
            Direction = 0; // เริ่มต้นที่ทิศขึ้น
        }
        public void Move(int dx, int dy, List<Wall> walls)
        {
            
            int newX = Position.X + dx;
            int newY = Position.Y + dy;

            // เช็คทิศทางเพื่อเปลี่ยนทิศทาง
            if (dy < 0) Direction = 0; // ขึ้น
            else if (dx > 0) Direction = 1; // ขวา
            else if (dy > 0) Direction = 2; // ลง
            else if (dx < 0) Direction = 3; // ซ้าย

            // สร้าง Rectangle ใหม่ที่ตำแหน่งใหม่
            Rectangle newTankRectangle = new Rectangle(newX, newY, Width, Height);

            // ตรวจสอบการชนกับกำแพง
            foreach (var wall in walls)
            {
                if (newTankRectangle.IntersectsWith(wall.Rectangle))
                {
                    // ถ้าชนกำแพง ไม่ให้เคลื่อนที่
                    return;
                }
            }

            // จำกัดการเคลื่อนที่ของรถถังให้อยู่ในสนาม
            newX = Math.Max(0, Math.Min(800 - 32, newX));
            newY = Math.Max(0, Math.Min(800 - 32, newY));

            Position = new Point(newX, newY);
        }
        public void Draw(Graphics g)
        {
            // ตรวจสอบว่ารถถังอยู่ในสถานะอมตะหรือไม่
            Image currentTankImage = isInvincible ? tankActivateShield[Direction] : tankImages[Direction];
            g.DrawImage(currentTankImage, Position.X, Position.Y, Width, Height); // วาดภาพรถถัง
            foreach (var bullet in Bullets)
            {
                bullet.Draw(g); // เรียกใช้การวาดกระสุน 
            }
        }
        public void Shoot()
        {
            // ตรวจสอบ cooldown ว่าสามารถยิงกระสุนใหม่ได้หรือไม่
            if ((DateTime.Now - lastShootTime).TotalMilliseconds >= shootCooldown)
            {
                lastShootTime = DateTime.Now; // ตั้งเวลาใหม่หลังการยิงกระสุน

                Point bulletStartPosition;
                shootSound.Play();
                // คำนวณตำแหน่งเริ่มต้นของกระสุนให้ตรงกลางของรถถัง ขึ้นกับทิศทาง
                switch (Direction)
                {
                    case 0: // ขึ้น
                        bulletStartPosition = new Point(Position.X + Width / 2 -5 , Position.Y - 5);
                        break;
                    case 1: // ขวา
                        bulletStartPosition = new Point(Position.X + Width + 5, Position.Y + Height / 2 - 5);
                        break;
                    case 2: // ลง
                        bulletStartPosition = new Point(Position.X + Width / 2 - 5, Position.Y + Height + 5);
                        break;
                    case 3: // ซ้าย
                        bulletStartPosition = new Point(Position.X - 5, Position.Y + Height / 2 - 5);
                        break;
                    default:
                        bulletStartPosition = Position;
                        break;
                }

                Bullet bullet = new Bullet(bulletStartPosition, Direction); // สร้างกระสุนใหม่
                Bullets.Add(bullet); // เพิ่มกระสุนลงในรายการ
            }
        }

        public void UpdateBullets()
        {
            for (int i = Bullets.Count - 1; i >= 0; i--)
            {
                Bullets[i].Move(); // เคลื่อนที่กระสุน

                // ลบกระสุนที่ออกนอกหน้าจอทันทีที่ออกไปด้านนอกขอบเขต
                if (Bullets[i].Position.X < 0 || Bullets[i].Position.X > 800 || Bullets[i].Position.Y < 0 || Bullets[i].Position.Y > 800)
                {
                    Bullets.RemoveAt(i);
                }
            }
        }

        public void Upgrade()
        {
            if (canUpgrade)
            {
                HP += 1; // เพิ่มเลือด 1
                MaxHP += 1; // เพิ่มค่า MaxHP 1
                ATK += 1; // เพิ่มค่า ATK 1

                canUpgrade = false; // ปิดการอัปเกรดชั่วคราว
                lastUpgradeTime = DateTime.Now; // บันทึกเวลาการอัปเกรด

                // สร้าง Timer ใหม่
                System.Timers.Timer upgradeTimer = new System.Timers.Timer(upgradeCooldown);
                upgradeTimer.Elapsed += (sender, e) => ResetUpgrade();
                upgradeTimer.AutoReset = false; // ให้ทำงานแค่ครั้งเดียว
                upgradeTimer.Start();
            }
        }

        private void ResetUpgrade()
        {
            canUpgrade = true; // เปิดใช้งานการอัปเกรดอีกครั้ง
        }

        public void TakeDamage(int damage)
        {
            if (!isInvincible) // ถ้าไม่อมตะ
            {
                HP -= damage; // ลด HP
                if (HP <= 0)
                {   Position = new Point(240, 720);
                    Die();
                }
            }
        }

        public void Die()
        {
            TankCount -= 1; // ลดจำนวนรถถัง
            
            HP = MaxHP;
            if (TankCount <= 0)
            {
                HP = 0;
                TankCount = 0;
            }
            if (IsGameOver())
            {
                GameOverEvent?.Invoke(); // ตรวจสอบว่ามีผู้ฟังหรือไม่ก่อนเรียกใช้
            }
        }

        public bool IsGameOver()
        {
            return TankCount <= 0; // ถ้า HP หรือ TankCount เท่ากับ 0 ถือว่าเกมจบ
        }
    }
}
