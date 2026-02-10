using System.Drawing;

namespace SuperBattleCity
{
    public class TankShield : Item
    {
        private Image tankShieldImage;

        public TankShield(Point position) : base(position) 
        {
            tankShieldImage = Properties.Resources.TankShield;
        }

        public override void Draw(Graphics g)
        {
            g.DrawImage(tankShieldImage, Position.X, Position.Y, Width, Height);
        }

        public override void ActivateEffect(GameController gameController)
        {
            gameController.ActivateTankShield(); // เรียกใช้ฟังก์ชันเพื่อเปิดใช้งานโล่รถถัง
        }
    }
}
