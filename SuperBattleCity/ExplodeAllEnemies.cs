using System.Drawing;

namespace SuperBattleCity
{
    public class ExplodeAllEnemies : Item
    {
        private Image explodeImage;
        public ExplodeAllEnemies(Point position) : base(position) 
        {
            explodeImage = Properties.Resources.Explode;
        }

        public override void Draw(Graphics g)
        {
            g.DrawImage(explodeImage, Position.X, Position.Y, Width, Height);
        }

        public override void ActivateEffect(GameController gameController)
        {
            gameController.DestroyAllEnemies();
        }
    }
}
