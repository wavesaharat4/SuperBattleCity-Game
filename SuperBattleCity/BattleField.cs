using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class BattleField
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Wall> Walls { get; private set; }
        public HeadQuarter Base { get; private set; }
        public event Action OnBaseDestroyed;

        public BattleField(int width, int height, int level)
        {
            Width = width;
            Height = height;

            CreateWalls(level); // สร้างกำแพงตามระดับ
            CreateHeadQuarter();
        }

        private void CreateWalls(int level)
        {
            Image destructibleWallImage = Properties.Resources.Bricks; // ใช้ภาพสำหรับกำแพงทำลายได้
            Image indestructibleWallImage = Properties.Resources.Iron; // ใช้ภาพสำหรับกำแพงไม่ทำลายได้

            Walls = new List<Wall>();

            // สร้างกำแพงล้อมรอบแผนที่
            for (int x = 0; x < Width; x += 32)
            {
                Walls.Add(new Wall(new Rectangle(x, 0, 32, 32), false, indestructibleWallImage)); // ด้านบน
                Walls.Add(new Wall(new Rectangle(x, Height - 32, 32, 32), false, indestructibleWallImage)); // ด้านล่าง
            }

            for (int y = 0; y < Height; y += 32)
            {
                Walls.Add(new Wall(new Rectangle(0, y, 32, 32), false, indestructibleWallImage)); // ด้านซ้าย
                Walls.Add(new Wall(new Rectangle(Width - 32, y, 32, 32), false, indestructibleWallImage)); // ด้านขวา
            }


            // กำหนดกำแพงและศัตรูตามระดับ
            switch (level)
            {
                case 1:
                    // สร้างกำแพงทำลายได้เรียงกันเป็นรูปสี่เหลี่ยม
                    for (int x = 64; x <= 320; x += 32)
                    {   
                        Walls.Add(new Wall(new Rectangle(x, 320, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 576, 32, 32), true, destructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 352; x <= 416; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 396, 32, 32), false, indestructibleWallImage)); // กำแพงทำลายไม่ได้ได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 492, 32, 32), false, indestructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 448; x <= 704 ; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 320, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 576, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int y = 128; y <= 256 ; y += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(256, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านซ้าย
                        Walls.Add(new Wall(new Rectangle(512, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านขวา
                    }
                    // เพิ่มกำแพงเพิ่มเติมตามต้องการ
                    break;
                case 2:
                    // เพิ่มกำแพงและศัตรูสำหรับด่าน 2
                    // สร้างกำแพงทำลายได้เรียงกันเป็นรูปสี่เหลี่ยม
                    for (int x = 64; x <= 320; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 320, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 576, 32, 32), true, destructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 288; x <= 488; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 396, 32, 32), false, indestructibleWallImage)); // กำแพงทำลายไม่ได้ได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 492, 32, 32), false, indestructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 320; x <= 448; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 396, 32, 32), false, indestructibleWallImage)); // กำแพงทำลายไม่ได้ได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 492, 32, 32), false, indestructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 448; x <= 704; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 320, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 576, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int y = 128; y <= 288; y += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(256, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านซ้าย
                        Walls.Add(new Wall(new Rectangle(512, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านขวา
                    }
                    for (int y = 352; y <= 552; y += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(256, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านซ้าย
                        Walls.Add(new Wall(new Rectangle(512, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านขวา
                    }
                    // เพิ่มกำแพงเพิ่มเติมตามต้องการ
                    break;

                case 3:
                    for (int x = 64; x <= 320; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 320, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวนอนแถวแรก
                        Walls.Add(new Wall(new Rectangle(x, 576, 32, 32), true, destructibleWallImage));  // กำแพงทำลายได้ที่แนวนอนแถว2
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 288; x <= 488; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 396, 32, 32), false, indestructibleWallImage)); // กำแพงทำลายไม่ได้ได้ที่แนวนอนแถวแรก
                        Walls.Add(new Wall(new Rectangle(x, 492, 32, 32), false, indestructibleWallImage));// กำแพงทำลายไม่ได้ได้ที่แนวนอนแถวสอง
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 32; x <= 128; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 396, 32, 32), false, indestructibleWallImage)); // กำแพงทำลายไม่ได้ได้ที่แนวฝั่งซ้ายแถวแรก
                        Walls.Add(new Wall(new Rectangle(x, 492, 32, 32), false, indestructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 640; x <= 736; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 396, 32, 32), false, indestructibleWallImage)); // กำแพงทำลายไม่ได้ได้ที่แนวฝั่งงขวาแถวแรก
                        Walls.Add(new Wall(new Rectangle(x, 492, 32, 32), false, indestructibleWallImage));
                        // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int x = 448; x <= 704; x += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(x, 320, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                        Walls.Add(new Wall(new Rectangle(x, 576, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่แนวกลาง
                    }
                    for (int y = 32; y <= 160; y += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(96, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านซ้าย
                        Walls.Add(new Wall(new Rectangle(672, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านขวา
                    }
                    for (int y = 128; y <= 288; y += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(256, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านซ้าย
                        Walls.Add(new Wall(new Rectangle(512, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านขวา
                    }
                    for (int y = 352; y <= 552; y += 32)
                    {
                        Walls.Add(new Wall(new Rectangle(256, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านซ้าย
                        Walls.Add(new Wall(new Rectangle(512, y, 32, 32), true, destructibleWallImage)); // กำแพงทำลายได้ที่ด้านขวา
                    }
                    // เพิ่มกำแพงเพิ่มเติมตามต้องการ
                    break;
            }
        }

        private void CreateHeadQuarter()
        {
            Image hqImage = Properties.Resources.HeadQuarter; // กำหนดภาพฐานทัพ
            Image destroyedHqImage = Properties.Resources.destroyedHqImage; // ใช้ชื่อภาพที่ถูกต้อง
            Point hqPosition = new Point(384, 704); // กำหนดตำแหน่งของฐานทัพ

            // สร้างอ็อบเจ็กต์ HeadQuarter โดยส่งพารามิเตอร์ทั้งหมด
            Base = new HeadQuarter(hqPosition, hqImage, destroyedHqImage);
            // กำหนดตำแหน่งของกำแพงพังได้ล้อมรอบฐานทัพ
            Image destructibleWallImage = Properties.Resources.Bricks;
            int hqX = hqPosition.X;
            int hqY = hqPosition.Y;

            // วางกำแพงพังได้ล้อมรอบฐานทัพ (ฐานทัพขนาด 40x40 และกำแพงขนาด 40x40)
            Walls.Add(new Wall(new Rectangle(hqX - 32, hqY - 32, 32, 32), true, destructibleWallImage)); // ซ้ายบน
            Walls.Add(new Wall(new Rectangle(hqX, hqY - 32, 32, 32), true, destructibleWallImage)); // บน
            Walls.Add(new Wall(new Rectangle(hqX + 32, hqY - 32, 32, 32), true, destructibleWallImage)); // ขวาบน

            Walls.Add(new Wall(new Rectangle(hqX - 32, hqY, 32, 32), true, destructibleWallImage)); // ซ้าย
            Walls.Add(new Wall(new Rectangle(hqX + 32, hqY, 32, 32), true, destructibleWallImage)); // ขวา

            Walls.Add(new Wall(new Rectangle(hqX - 32, hqY + 32, 32, 32), true, destructibleWallImage)); // ซ้ายล่าง
            Walls.Add(new Wall(new Rectangle(hqX, hqY + 32, 32, 32), true, destructibleWallImage)); // ล่าง
            Walls.Add(new Wall(new Rectangle(hqX + 32, hqY + 32, 32, 32), true, destructibleWallImage)); // ขวาล่าง
        }
        public void DrawWalls(Graphics g)
        {
            foreach (var wall in Walls)
            {
                // วาดภาพกำแพงตามลักษณะของกำแพง
                g.DrawImage(wall.WallImage, wall.Rectangle);
            }
            // วาดฐานทัพ
            if (Base != null)
            {
                Base.Draw(g);
                // ถ้าฐานทัพ HP <= 0 จะเรียกใช้เหตุการณ์
                if (Base.HP <= 0)
                {
                    OnBaseDestroyed?.Invoke(); // แจ้งว่าฐานถูกทำลาย
                }
            }
        }
        public void Draw(Graphics g)
        {
            DrawWalls(g);
        }

    }
}
