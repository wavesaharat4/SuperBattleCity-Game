using System;
using System.Drawing;

namespace SuperBattleCity
{
    public abstract class Item
    {
        public Point Position { get; private set; }
        public int Width { get; set; } = 32;
        public int Height { get; set; } = 32;
        protected int timeRemaining; // เก็บเวลาที่เหลืออยู่
        protected const int Lifetime = 15000; // ระยะเวลา 15 วินาที

        protected Item(Point position)
        {
            Position = position;
            timeRemaining = Lifetime; // กำหนดเวลาที่เหลือให้เท่ากับ Lifetime
        }

        public abstract void Draw(Graphics g);

        public virtual void Update(int deltaTime)
        {
            timeRemaining -= deltaTime; // ลดเวลาเมื่อมีการอัปเดต
        }

        public bool IsExpired()
        {
            return timeRemaining <= 0; // ตรวจสอบว่าไอเทมหมดอายุหรือไม่
        }

        // เพิ่มฟังก์ชัน ActivateEffect
        public abstract void ActivateEffect(GameController gameController);
    }
}
