using System.Drawing;

namespace SuperBattleCity
{
    public class StarUpgrade : Item
    {
        private Image starUpgradeImage;
        public StarUpgrade(Point position) : base(position) 
        { 
            starUpgradeImage = Properties.Resources.StarUpgrade;
        }

        public override void Draw(Graphics g)
        {
            // วาดไอเทม
            g.DrawImage(starUpgradeImage, Position.X, Position.Y, Width, Height);
        }

        public override void ActivateEffect(GameController gameController)
        {
            gameController.UpgradePlayerTank(); // เรียกฟังก์ชันที่อัปเกรดรถถัง
        }
    }
}
