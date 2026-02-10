using SuperBattleCity;
using System.Drawing;

public class Bullet
{

    public Point Position { get; set; }
    public int Direction { get; private set; } // 0: ขึ้น, 1: ขวา, 2: ลง, 3: ซ้าย
    public int Speed { get; set; } = 5; // ความเร็วในการเคลื่อนที่
    public int Width { get; private set; } = 10; // ขนาดของกระสุน
    public int Height { get; private set; } = 10; // ขนาดของกระสุน
    private Image bulletImage;
    
    public Bullet(Point startPosition, int direction)
    {
        bulletImage = SuperBattleCity.Properties.Resources.Bullet;
        Position = startPosition;
        Direction = direction;
        
    }

    public void Move()
    {
        // เคลื่อนที่กระสุนตามทิศทาง
        switch (Direction)
        {
            case 0: Position = new Point(Position.X, Position.Y - Speed); break; // ขึ้น
            case 1: Position = new Point(Position.X + Speed, Position.Y); break; // ขวา
            case 2: Position = new Point(Position.X, Position.Y + Speed); break; // ลง
            case 3: Position = new Point(Position.X - Speed, Position.Y); break; // ซ้าย
        }
    }
    public void Draw(Graphics g)
    {   // บันทึกสถานะการแปลงของ Graphics
        g.TranslateTransform(Position.X + 5, Position.Y + 5); // ศูนย์กลางภาพกระสุน
        switch (Direction)
        {
            case 0: g.RotateTransform(0); break;   // ขึ้น
            case 1: g.RotateTransform(90); break;  // ขวา
            case 2: g.RotateTransform(180); break; // ลง
            case 3: g.RotateTransform(270); break; // ซ้าย
        }

        g.DrawImage(bulletImage, -5, -5, 10, 10); // วาดภาพกระสุนโดยปรับขนาดเป็น 10x10
        g.ResetTransform(); // คืนค่าการแปลงของ Graphics หลังวาดภาพ;
    }
    public Rectangle GetRectangle()
    {
        return new Rectangle(Position.X, Position.Y, 10, 10); // ขนาดกระสุน
    }

    public bool CheckCollision(Wall wall)
    {
        return wall.Rectangle.IntersectsWith(GetRectangle());
    }
    public bool CheckCollision(EnemyTank enemy)
    {
        if (enemy == null) return false;

        Rectangle enemyRect = new Rectangle(enemy.Position, new Size(40, 40)); // กำหนดขนาดของ EnemyTank
        Rectangle bulletRect = new Rectangle(Position, new Size(10, 10)); // ขนาดของกระสุน

        return bulletRect.IntersectsWith(enemyRect);
    }
    public bool CheckCollision(Bullet otherBullet)
    {
        Rectangle thisRect = new Rectangle(Position.X, Position.Y, Width, Height);
        Rectangle otherRect = new Rectangle(otherBullet.Position.X, otherBullet.Position.Y, otherBullet.Width, otherBullet.Height);
        return thisRect.IntersectsWith(otherRect);
    }
    public bool CheckCollision(PlayerTank player)
    {
        Rectangle playerRect = new Rectangle(player.Position, new Size(player.Width, player.Height));
        return this.Rectangle.IntersectsWith(playerRect); // ตรวจสอบการชนกับผู้เล่น
    }
    public bool CheckCollision(HeadQuarter headQuarter)
    {
        // ตรวจสอบว่า headQuarter ไม่เป็น null
        if (headQuarter == null)
        {
            return false; // ถ้าเป็น null คืนค่า false ไม่ทำการตรวจสอบ
        }

        // สร้าง Rectangle ของฐาน โดยใช้ตำแหน่งและขนาดของฐาน
        Rectangle headQTRect = new Rectangle(headQuarter.Position, new Size(headQuarter.Width, headQuarter.Height));

        // สร้าง Rectangle ของกระสุน โดยใช้ตำแหน่งและขนาดของกระสุน
        Rectangle bulletRect = new Rectangle(Position, new Size(10, 10)); // ขนาดของกระสุน

        // ตรวจสอบการชน
        return bulletRect.IntersectsWith(headQTRect);
    }

    // พร็อพเพอร์ตี้สำหรับ Rectangle ของกระสุน
    public Rectangle Rectangle
    {
        get { return new Rectangle(Position, new Size(Width, Height)); }
    }
}
