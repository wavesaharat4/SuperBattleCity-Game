using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{   
    public class HQShield : Item
    {
        private Image hqimage;
        public HQShield(Point position) : base(position) 
        { 
            hqimage = Properties.Resources.HQShield;
        }

        public override void Draw(Graphics g)
        {
            // วาดไอเทม
            g.DrawImage(hqimage, Position.X, Position.Y, Width, Height);
        }

        public override void ActivateEffect(GameController gameController)
        {
            gameController.ActivateBaseShield(); // เปิดใช้งานโล่ป้องกัน
        }
    }
}
