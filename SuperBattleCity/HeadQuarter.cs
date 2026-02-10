using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class HeadQuarter
    {
        public bool IsProtected { get; private set; }
        public Point Position { get; private set; }
        public int Width { get; private set; } = 32; // ขนาดของฐานทัพ (สามารถปรับได้)
        public int Height { get; private set; } = 32;
        public int HP { get; set; } = 1; // พลังชีวิตของฐานทัพ
        public Image HQImage { get; private set; }
        public Image shieldImage;
        public Image DestroyedHQImage { get; private set; } // ภาพฐานที่ถูกทำลาย

        // ฟิลด์ Rectangle
        public Rectangle Rectangle => new Rectangle(Position.X, Position.Y, Width, Height);

        public HeadQuarter(Point position, Image hqImage, Image destroyedHqImage)
        {
            Position = position;
            HQImage = hqImage;
            DestroyedHQImage = destroyedHqImage;
        }

        public void TakeDamage(int damage)
        {
            if (IsProtected) return; // ไม่รับความเสียหายถ้าเปิดโล่ป้องกันไว้

            HP -= damage;
            if (HP <= 0)
            {
                HP = 0;
                HQImage = DestroyedHQImage; // เปลี่ยนภาพเป็นฐานที่ถูกทำลาย
                                            // เพิ่มโค้ดจัดการเมื่อฐานถูกทำลาย (ถ้าต้องการ)
            }
        }

        public void Draw(Graphics g)
        {
            g.DrawImage(HQImage, Rectangle);
        }

        public void ActivateShield()
        {
            IsProtected = true;
            HQImage = Properties.Resources.HeadQuarterActivateShield;
        }

        public void DeactivateShield()
        {
            IsProtected = false;
            HQImage = Properties.Resources.HeadQuarter;
        }
    }

}
