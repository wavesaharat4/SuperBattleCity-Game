using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class Wall
    {
        public Rectangle Rectangle { get; private set; }
        public bool IsDestructible { get; private set; }
        public Image WallImage { get; set; }
        public Wall(Rectangle rectangle, bool isDestructible, Image wallImage)
        {
            Rectangle = rectangle;
            IsDestructible = isDestructible;
            WallImage = wallImage; // ตั้งค่าภาพกำแพง
        }
    }
}
