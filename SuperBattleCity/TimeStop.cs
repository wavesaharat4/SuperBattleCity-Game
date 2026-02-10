using System.Drawing;

namespace SuperBattleCity
{
    public class TimeStop : Item
    {
        private Image timeStopImage;

        public TimeStop(Point position) : base(position)
        {
            timeStopImage = Properties.Resources.TimeStop;
        }

        public override void Draw(Graphics g)
        {
            g.DrawImage(timeStopImage, Position.X, Position.Y, Width, Height);
        }

        public override void ActivateEffect(GameController gameController)
        {
            gameController.StopAllEnemies();
        }
    }
}
