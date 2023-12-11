using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class Walls : Entity
    {
        private int Rows;
        private int Columns;
        private LevelBuilder levelBuilder;
        private int[,] textureMap;
        private Tiles Wall;
        public Tiles WallLeftAddon { get; private set; }
        public Tiles WallRightAddon { get; private set; }
        public Tiles WallTopAddon { get; private set; }
        public Tiles WallDownAddon { get; private set; }
        public Vector2 origin;

        public Walls(int [,] TextureMap)
        {
            this.textureMap = TextureMap;
            TextureManager.LoadMTexture("Wall", @"Objects\wall_left.png", new Vector2(14, 12), 2);
            Rows = textureMap.GetLength(0);
            Columns = textureMap.GetLength(1);
            Wall = new Tiles(@"\Objects\wall_left.png");
            WallLeftAddon = new Tiles(@"\Objects\wall_edge_mid_left.png");
            WallRightAddon = new Tiles(@"\Objects\wall_edge_mid_right.png");
            WallTopAddon = new Tiles(@"\Objects\wall_top_addon.png");
            WallDownAddon = new Tiles(@"\Objects\wall_bottom_addon.png");
            Hitbox.Set(Wall.FrameWidth, Wall.FrameHeight);

        }

        public override void BeginDraw()
        {
            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                {
                    Rectangle destRec = new Rectangle(x * Wall.FrameWidth * 2, y * Wall.FrameHeight * 2, Wall.FrameWidth * 2, Wall.FrameHeight * 2);

                    if (textureMap[y, x] == 2 || textureMap[y, x] == 1 || textureMap[y, x] == 3 || textureMap[y, x] == 4 || textureMap[y, x] == -1) // Render wall texture on the right
                    {
                        Raylib.DrawTexturePro(Wall.tile, Wall.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        if (textureMap[y, x] == 2) // Render wall texture on the right
                        {
                            Raylib.DrawTexturePro(WallRightAddon.tile, WallRightAddon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        }
                        else if (textureMap[y, x] == 1) // Render wall texture on the left
                        {
                            Raylib.DrawTexturePro(WallLeftAddon.tile, WallLeftAddon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        }
                        if (textureMap[y, x] == 1 && textureMap[y, x + 1] == 3 && (textureMap[y + 1, x] == 1 || textureMap[y + 1, x] == -1) || textureMap[y, x] == 2 && (textureMap[y, x - 1] == 3 || textureMap[y, x - 1] == -1) && textureMap[y, x + 1] == 0 || textureMap[y, x] == 3 || (textureMap[y, x + 1] == 3 && textureMap[y, x] == -1 && textureMap[y, x - 1] < 5 && x > 0))
                        {
                            Raylib.DrawTexturePro(WallTopAddon.tile, WallTopAddon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        }
                        else if (textureMap[y, x] == 1 && textureMap[y, x + 1] == 4 && (textureMap[y - 1, x] == 1 || textureMap[y - 1, x] == -1) && y > 0 || textureMap[y, x] == 2 && (textureMap[y, x - 1] == 4 || textureMap[y + 1, x] == 0) && textureMap[y, x + 1] == 0 || textureMap[y, x] == 4 || (textureMap[y, x + 1] == 4 && textureMap[y, x] == -1 && textureMap[y, x - 1] < 5 && x > 0))
                        {
                            Raylib.DrawTexturePro(WallDownAddon.tile, WallTopAddon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                        }

                    }
                }
            }
        }
    }
}
