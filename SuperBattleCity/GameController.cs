using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Timers;
using System.Windows.Forms;
using SuperBattleCity;

namespace SuperBattleCity
{
    public class GameController
    {
        public PlayerTank PlayerTank { get; private set; }
        public List<EnemyTank> Enemies { get; private set; } // เปลี่ยนจาก array เป็น list เพื่อให้รองรับการเพิ่มทีละกลุ่ม
        public BattleField Field { get; private set; }
        public List<Bullet> Bullets { get; private set; }
        private int currentLevel; // ตัวแปรเก็บระดับปัจจุบัน
        private int maxEnemiesPerLevel; // จำนวนสูงสุดของศัตรูในแต่ละด่าน
        private int spawnedEnemiesCount; // จำนวนศัตรูที่เกิดขึ้นแล้วในด่านปัจจุบัน
        public bool isGameOver { get; private set; }
        private List<Item> items; // รายการของไอเทม
        private System.Timers.Timer itemSpawnTimer;
        private System.Timers.Timer shieldTimer;
        private Random random = new Random();
        private GameForm mainForm;
        private bool tankShieldActive;
        private System.Timers.Timer tankShieldTimer;
        private System.Timers.Timer enemySpawnTimer; // Timer สำหรับสุ่มศัตรูทุกๆ 3 คน
        private readonly object enemiesLock = new object();
        private System.Timers.Timer levelUpCooldownTimer;
        private bool isLevelUpCooldownActive;
        private const int LevelUpCooldownTime = 5000; // Cooldown duration in milliseconds (5 seconds);
        
        private SoundPlayer explosionSound;
        private SoundPlayer wallHitSound;
        private SoundPlayer breakSound;
        private SoundPlayer startSound;
        private SoundPlayer itemSound;

        public GameController(GameForm form)
        {
            mainForm = form;
            items = new List<Item>(); // กำหนดค่าเริ่มต้นให้ items
            Enemies = new List<EnemyTank>(); 
            explosionSound = new SoundPlayer(Properties.Resources.explosion);
            breakSound = new SoundPlayer(Properties.Resources._break);
            wallHitSound = new SoundPlayer(Properties.Resources.wallhit);
            startSound = new SoundPlayer(Properties.Resources.start);
            itemSound = new SoundPlayer(Properties.Resources.item);
            RestartGame(); // เริ่มเกมใหม่เมื่อสร้าง GameController

            // ตั้งค่า Timer ให้สุ่มไอเทมทุกๆ 1 นาที
            itemSpawnTimer = new System.Timers.Timer(5000); // ระบุชื่อ namespace แบบเต็ม
            itemSpawnTimer.Elapsed += (sender, e) => SpawnRandomItem();
            itemSpawnTimer.AutoReset = true;
            itemSpawnTimer.Start();
            enemySpawnTimer = new System.Timers.Timer(GetRandomSpawnInterval());
            enemySpawnTimer.Elapsed += (sender, e) => SpawnEnemyBatch(); // นี้จะเป็นการเรียกใช้ฟังก์ชันสุ่มศัตรูตาม Timer
            enemySpawnTimer.AutoReset = true; // ทำให้ Timer ทำงานซ้ำ
            enemySpawnTimer.Start();


        }

        private double GetRandomSpawnInterval()
        {
            Random random = new Random();
            return random.Next(10000, 16000); // สุ่มเวลาระหว่าง 45000 ms ถึง 60000 ms (45 ถึง 60 วินาที)
        }

        private void InitializeEnemies(int level)
        {
            // ตั้งค่า maxEnemiesPerLevel สำหรับแต่ละด่าน
            switch (level)
            {
                case 1: maxEnemiesPerLevel = 5; break;
                case 2: maxEnemiesPerLevel = 7; break;
                case 3: maxEnemiesPerLevel = 9; break;
                default: maxEnemiesPerLevel = 1; break;
            }

            // เริ่มนับจำนวนศัตรูที่เกิดในด่านปัจจุบันเป็น 0
            spawnedEnemiesCount = 0;
            Enemies.Clear(); // ล้างรายการศัตรูก่อนที่จะเริ่มใหม่
        }
        private void SpawnEnemyBatch()
        {
            lock (enemiesLock) // ใช้ lock เพื่อความปลอดภัยในการเข้าถึง
            {
                // ตรวจสอบว่ายังมีศัตรูที่ต้องสุ่มหรือไม่
                if (spawnedEnemiesCount >= maxEnemiesPerLevel)
                {
                    enemySpawnTimer.Stop(); // หยุด Timer เมื่อศัตรูครบตามจำนวนสูงสุด
                    return;
                }

                int enemiesToSpawn = Math.Min(3, maxEnemiesPerLevel - spawnedEnemiesCount); // สุ่มศัตรูทีละไม่เกิน 3 คน
                for (int i = 0; i < enemiesToSpawn; i++)
                {
                    Point randomPosition = GenerateRandomPosition();
                    EnemyLevel randomLevel = GetRandomEnemyLevel(); // Get a random difficulty level

                    // สร้างศัตรูใหม่และเพิ่มลงในรายการ Enemies
                    EnemyTank enemyTank = new EnemyTank(randomLevel, randomPosition, this);
                    Enemies.Add(enemyTank);
                    spawnedEnemiesCount++;
                }
            }
        }

        private EnemyLevel GetRandomEnemyLevel()
        {
            // สุ่มระดับความยากจาก enum ของ EnemyLevel
            Array levels = Enum.GetValues(typeof(EnemyLevel));
            return (EnemyLevel)levels.GetValue(random.Next(levels.Length));
        }

        private Point GenerateRandomPosition()
        {
            Point position;
            bool positionIsValid = false;
            do
            {
                position = new Point(random.Next(0, 800), random.Next(0, 800)); // สุ่มตำแหน่งเกิด
                positionIsValid = true;

                // ตรวจสอบการชนกับกำแพง
                Rectangle itemRect = new Rectangle(position, new Size(32, 32));
                foreach (var wall in Field.Walls)
                {
                    if (itemRect.IntersectsWith(wall.Rectangle))
                    {
                        positionIsValid = false;
                        break;
                    }
                }
            } while (!positionIsValid);

            return position;
        }

        public void UpdateGame()
        {
            // โค้ดอัปเดตเกมอื่น ๆ
            int level = currentLevel;
            int playerHp = PlayerTank.HP; // ดึงค่า HP ของผู้เล่น
            int playerCount = PlayerTank.TankCount;
            int enemyCount = Enemies.Count(enemy => enemy != null); // นับจำนวนศัตรูที่เหลืออยู่
            int maxEnemy = maxEnemiesPerLevel;
            int atk = PlayerTank.ATK;
            mainForm.UpdateGameInfo(level, playerHp, playerCount, enemyCount, maxEnemy, atk); // อัปเดตข้อมูลไปยังฟอร์ม

            // อัปเดตการเคลื่อนที่ของรถถังศัตรู
            foreach (var enemy in Enemies)
            {
                if (enemy != null)
                {
                    enemy.Move(PlayerTank, Field.Walls);
                    enemy.UpdateBullets(Field.Walls, PlayerTank.Bullets, PlayerTank, Field.Base, this);
                }
            }

            PlayerTank.UpdateBullets();
            CheckAllEnemiesDefeated();
            CheckItemCollision();

            if (PlayerTank.IsGameOver())
            {
                HandleGameOver(); // เรียกใช้ฟังก์ชันจัดการเกมจบ
                return;
            }

            List<Bullet> bulletsToRemove = new List<Bullet>();

            for (int i = PlayerTank.Bullets.Count - 1; i >= 0; i--)
            {
                // ลบกระสุนที่ออกนอกสนาม
                if (PlayerTank.Bullets[i].Position.Y < 0 || PlayerTank.Bullets[i].CheckCollision(Field.Base))
                {
                    if (PlayerTank.Bullets[i].CheckCollision(Field.Base))
                    {
                        Field.Base.TakeDamage(PlayerTank.ATK);
                        if (Field.Base.HP <= 0)
                        {
                            explosionSound.Play();
                            HandleGameOver(); // เรียกฟังก์ชันจัดการเกมจบ
                        }
                    }

                    bulletsToRemove.Add(PlayerTank.Bullets[i]); // เพิ่มกระสุนที่จะลบ
                    PlayerTank.Bullets.RemoveAt(i);
                }
                else
                {
                    // ตรวจสอบการชนกับกำแพง
                    for (int j = Field.Walls.Count - 1; j >= 0; j--)
                    {
                        if (PlayerTank.Bullets[i].CheckCollision(Field.Walls[j]))
                        {
                            wallHitSound.Play();
                            bulletsToRemove.Add(PlayerTank.Bullets[i]); // เพิ่มกระสุนที่จะลบ
                            PlayerTank.Bullets.RemoveAt(i);
                            if (Field.Walls[j].IsDestructible)
                            {
                                breakSound.Play();
                                Field.Walls.RemoveAt(j); // ลบกำแพงที่ถูกทำลาย
                            }
                            break; // ออกจากลูปเพื่อไม่ให้มีการตรวจสอบต่อ
                        }
                    }
                }
            }

            // ลบกระสุนที่ต้องการลบ
            foreach (var bullet in bulletsToRemove)
            {
                PlayerTank.Bullets.Remove(bullet);
            }

            List<EnemyTank> enemiesToRemove = new List<EnemyTank>(); // ลิสต์สำหรับเก็บศัตรูที่จะลบ

            // ตรวจสอบการชนกับศัตรู
            for (int i = PlayerTank.Bullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = PlayerTank.Bullets[i];
                for (int j = 0; j < Enemies.Count; j++)
                {
                    EnemyTank tenemy = Enemies[j];

                    if (tenemy != null && bullet.CheckCollision(tenemy))
                    {
                        // ลด HP ของศัตรูตามพลังโจมตีของกระสุน         
                        tenemy.TakeDamage(PlayerTank.ATK);
                        explosionSound.Play();
                        // ถ้า HP เหลือ 0 หรือน้อยกว่า จะทำลายศัตรู
                        if (tenemy.HP <= 0)
                        {
                            AddScore(1);
                            enemiesToRemove.Add(tenemy); // เพิ่มศัตรูที่จะลบ
                        }

                        // ลบกระสุนออกจากรายการเมื่อชนกับศัตรูแล้ว
                        PlayerTank.Bullets.RemoveAt(i);
                        break; // ออกจากลูปหลังจากชนแล้ว
                    }
                }
            }

            // ลบศัตรูที่ต้องการลบ
            foreach (var enemy in enemiesToRemove)
            {
                Enemies.Remove(enemy);
            }

            // ตรวจสอบว่าศัตรูทั้งหมดถูกทำลายแล้วหรือไม่
            CheckAllEnemiesDefeated();

            for (int i = items.Count - 1; i >= 0; i--)
            {
                items[i].Update(16); // สมมติว่าการอัปเดตแต่ละครั้งใช้เวลา 16 มิลลิวินาที
                if (items[i].IsExpired())
                {
                    items.RemoveAt(i); // ลบไอเทมที่หมดอายุ
                }
            }
        }

        private void CheckAllEnemiesDefeated()
        {
            // ตรวจสอบว่าศัตรูทั้งหมดถูกทำลายหรือยัง
            if (Enemies.All(enemy => enemy == null) && spawnedEnemiesCount == maxEnemiesPerLevel)
            {
                if (currentLevel == 3)
                {
                    mainForm.ShowVictory();
                }
                else
                {
                    GoToNextLevel(); // เรียกใช้ฟังก์ชันเพื่อเริ่มคูลดาวน์
                }
            }
        }

        private void GoToNextLevel()
        {
            if (levelUpCooldownTimer != null)
            {
                levelUpCooldownTimer.Stop(); // Stop Timer if it's running
                levelUpCooldownTimer.Dispose(); // Release Timer resources
            }

            currentLevel++; // Increase level
            Field = new BattleField(800, 800, currentLevel); // Create new battlefield for next level

            // Reset player tank attributes
            PlayerTank.HP = PlayerTank.MaxHP; // Reset player tank HP
            PlayerTank.Position = new Point(240, 720); // Reset player tank position
            PlayerTank.Bullets.Clear(); // Clear existing bullets

            InitializeEnemies(currentLevel); // Create new enemies for the next level
            items.Clear();

            // Start cooldown after leveling up
            isLevelUpCooldownActive = true; // Set cooldown status
            enemySpawnTimer.Stop(); // Stop enemy spawning during cooldown

            // Start a timer for cooldown duration
            levelUpCooldownTimer = new System.Timers.Timer(LevelUpCooldownTime);
            levelUpCooldownTimer.Elapsed += (sender, e) => EndLevelUpCooldown();
            levelUpCooldownTimer.AutoReset = false; // Only trigger once
            levelUpCooldownTimer.Start();

            // Immediately spawn the first batch of enemies like in level 1
            SpawnEnemyBatch();
        }

        private void EndLevelUpCooldown()
        {
            isLevelUpCooldownActive = false; // Reset cooldown status
            enemySpawnTimer.Start(); // Restart enemy spawning
        }


        public void DrawGame(Graphics g)
        {
            Field.Draw(g);
            PlayerTank.Draw(g);

            List<EnemyTank> enemiesCopy;
            lock (enemiesLock) // ใช้ lock ที่นี่เพื่อป้องกันการเข้าถึงที่ไม่ปลอดภัย
            {
                enemiesCopy = new List<EnemyTank>(Enemies); // สร้างสำเนาของรายการศัตรู
            }

            // วาดศัตรู
            foreach (var enemy in enemiesCopy)
            {
                if (enemy != null)
                {
                    enemy.Draw(g);
                }
            }

            // วาดกระสุน
            foreach (var bullet in PlayerTank.Bullets)
            {
                bullet.Draw(g);
            }

            // วาดไอเทม
            foreach (var item in items)
            {
                item.Draw(g); // วาดไอเทมทั่วไป
            }
        }

        public void HandleGameOver()
        {
            if (!isGameOver)
            {
                isGameOver = true; // ตั้งค่าสถานะว่าเกมจบ
                PlayerTank.Die(); // เรียกใช้ Die() เพื่อจัดการการตาย
                mainForm.ShowGameOver(); // แสดง UI เกมจบ
            }
        }

        public void RestartGame()
        {
            isGameOver = false;
            currentLevel = 1;
            startSound.Play();
            Field = new BattleField(800, 800, currentLevel); // สร้างสนามใหม่
            PlayerTank = new PlayerTank { Position = new Point(240, 720) }; // สร้าง PlayerTank ใหม่
            InitializeEnemies(currentLevel); // สร้างศัตรูใหม่
            Bullets = new List<Bullet>(); // ล้างกระสุนทั้งหมด
            PlayerTank.Bullets.Clear();
            mainForm.ResetGameUI(); // รีเซ็ต UI ของเกม (เช่น ซ่อนข้อความ Game Over)
            Enemies.Clear();
            SpawnEnemyBatch();
        }
        private void CheckItemCollision()
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                Rectangle playerRect = new Rectangle(PlayerTank.Position, new Size(PlayerTank.Width, PlayerTank.Height));
                Rectangle itemRect = new Rectangle(items[i].Position, new Size(items[i].Width, items[i].Height));

                if (itemRect.IntersectsWith(playerRect))
                {
                    itemSound.Play();
                    items[i].ActivateEffect(this); // เรียกใช้งาน ActivateEffect ของไอเทม

                    items.RemoveAt(i); // ลบไอเทมออกเมื่อเก็บแล้ว
                }
            }
        }




        private void SpawnRandomItem()
        {
            ItemType randomType = (ItemType)random.Next(0, Enum.GetValues(typeof(ItemType)).Length);
            Point randomPosition;

            // สุ่มตำแหน่งใหม่จนกว่าจะไม่ชนกับกำแพง
            bool positionIsValid = false;
            do
            {
                randomPosition = new Point(random.Next(0, 800), random.Next(0, 800)); // สุ่มตำแหน่งเกิด
                positionIsValid = true;

                // ตรวจสอบการชนกับกำแพง
                Rectangle itemRect = new Rectangle(randomPosition, new Size(32, 32));
                foreach (var wall in Field.Walls)
                {
                    if (itemRect.IntersectsWith(wall.Rectangle))
                    {
                        positionIsValid = false;
                        break;
                    }
                }
            } while (!positionIsValid);

            Item newItem;
            switch (randomType)
            {
                case ItemType.StarUpgrade:
                    newItem = new StarUpgrade(randomPosition);
                    break;
                case ItemType.BaseShield:
                    newItem = new HQShield(randomPosition);
                    break;
                case ItemType.TimeStop:
                    newItem = new TimeStop(randomPosition);
                    break;
                case ItemType.ExplodeAllEnemies:
                    newItem = new ExplodeAllEnemies(randomPosition);
                    break;
                case ItemType.TankShield: // เพิ่มที่นี่
                    newItem = new TankShield(randomPosition);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            items.Add(newItem);
        }



        public void ActivateBaseShield()
        {
            if (Field.Base == null)
            {
                Console.WriteLine("Error: HeadQuarter is null.");
                return; // ออกจากฟังก์ชันหาก HQ เป็น null
            }

            Field.Base.ActivateShield(); // เปิดใช้งานโล่ป้องกันใน HQ

            // ตั้งค่า Timer สำหรับการปิดโล่หลังจาก 10 วินาที
            shieldTimer = new System.Timers.Timer(10000); // ตั้งเวลา 10 วินาที (10000 มิลลิวินาที)
            shieldTimer.Elapsed += (sender, e) => DeactivateBaseShield();
            shieldTimer.AutoReset = false; // ให้ Timer ทำงานแค่ครั้งเดียว
            shieldTimer.Start();
        }

        // ฟังก์ชันปิดโล่ HQ
        private void DeactivateBaseShield()
        {
            Field.Base.DeactivateShield(); // ปิดการใช้งานโล่ป้องกันใน HQ
            shieldTimer.Stop(); // หยุด Timer
        }

        public void DestroyAllEnemies()
        {
            for (int i = 0; i < Enemies.Count; i++)
            {
                Enemies[i] = null;
            }
        }

        public void StopAllEnemies()
        {
            foreach (var enemy in Enemies)
            {
                if (enemy != null)
                {
                    enemy.StopMovement(5000);
                }
            }
        }
        public void UpgradePlayerTank()
        {
            PlayerTank.Upgrade();
        }
        public void ActivateTankShield()
        {
            if (tankShieldActive)
                return; // ถ้าโล่รถถังเปิดใช้งานอยู่แล้ว ให้ไม่ทำอะไร

            tankShieldActive = true; // ตั้งค่าความเป็นอมตะ
            PlayerTank.isInvincible = true; // ตั้งค่ารถถังให้เป็นอมตะ

            // ตั้งค่า Timer สำหรับการปิดโล่หลังจาก 10 วินาที
            tankShieldTimer = new System.Timers.Timer(10000); // ตั้งเวลา 10 วินาที
            tankShieldTimer.Elapsed += (sender, e) => DeactivateTankShield();
            tankShieldTimer.AutoReset = false; // ให้ Timer ทำงานแค่ครั้งเดียว
            tankShieldTimer.Start();
        }

        private void DeactivateTankShield()
        {
            tankShieldActive = false; // ตั้งค่าความเป็นอมตะให้เป็น false
            PlayerTank.isInvincible = false; // ทำให้รถถังกลับมาเป็นปกติ
        }
        private int Score; // คะแนนของผู้เล่น

        public GameController()
        {
            Score = 0; // เริ่มต้นคะแนนเป็น 0
        }

        // ฟังก์ชันเพิ่มคะแนน
        public void AddScore(int points)
        {
            Score += points; // เพิ่มคะแนน
        }

        // ฟังก์ชันเพื่อดึงคะแนนของผู้เล่น
        public int GetScore()
        {
            return Score;
        }

    }
}