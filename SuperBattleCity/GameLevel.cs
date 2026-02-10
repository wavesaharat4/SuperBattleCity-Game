using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class GameLevel
    {
        public int LevelNumber { get; private set; }
        public int EnemyCount { get; private set; }
        public int BrickWallCount { get; private set; }
        public int MetalWallCount { get; private set; }
        public List<Point> BrickWallPositions { get; private set; }
        public List<Point> MetalWallPositions { get; private set; }

        public GameLevel(int levelNumber, int enemyCount, int brickWallCount, int metalWallCount)
        {
            LevelNumber = levelNumber;
            EnemyCount = enemyCount;
            BrickWallCount = brickWallCount;
            MetalWallCount = metalWallCount;
            BrickWallPositions = new List<Point>();
            MetalWallPositions = new List<Point>();
        }

        public void GenerateWalls()
        {
            // เพิ่มการสร้างกำแพงที่มีตำแหน่งสุ่ม
            Random random = new Random();
            for (int i = 0; i < BrickWallCount; i++)
            {
                Point position;
                do
                {
                    position = new Point(random.Next(25), random.Next(25));
                } while (BrickWallPositions.Contains(position) || MetalWallPositions.Contains(position));
                BrickWallPositions.Add(position);
            }

            for (int i = 0; i < MetalWallCount; i++)
            {
                Point position;
                do
                {
                    position = new Point(random.Next(25), random.Next(25));
                } while (MetalWallPositions.Contains(position) || BrickWallPositions.Contains(position));
                MetalWallPositions.Add(position);
            }
        }
    }

}
