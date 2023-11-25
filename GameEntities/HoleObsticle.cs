using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class HoleObsticle : Entity
    {
        private static Level1Layout level1Layout;
        private LevelBuilder levelData;
        private int[,] map;
        private int rows;
        private int columns;
        private Tiles edge;
        private Vector2 origin;
        public HoleObsticle(Level1Layout existingLevel1Layout)
        {
            level1Layout = existingLevel1Layout; // Creates a blank array for the tiles
            levelData = level1Layout.GetLevelBuilderInstance(); 
            map = level1Layout.GetMap();
            rows = level1Layout.rows;
            columns = level1Layout.columns;
            edge = levelData.Edge;
            origin = new Vector2();
            map = GenerateWater();
        }
        public int[,] GenerateWater()
        {
            levelData.PlaceEntity(25, 1, 10);
            levelData.PlaceEntity( 25, 2, 10);
            levelData.PlaceEntity( 25, 3, 10);
            levelData.PlaceEntity( 25, 4, 10);
            levelData.PlaceEntity( 25, 5, 10);
            levelData.PlaceEntity( 26, 5, 0);
            levelData.PlaceEntity(27, 5, 0);
            levelData.PlaceEntity(28, 5, 0);

            return map;
        }
        public override void BeginDraw()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    Rectangle destRec = new Rectangle(x * edge.FrameWidth * 2, y * edge.FrameHeight * 2, edge.FrameWidth * 2, edge.FrameHeight * 2);
                    
                    if (map[y, x] == 10) // Render wall texture on the right
                    {
                        Raylib.DrawTexturePro(edge.tile, edge.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                }
            }
        }
    }
}
