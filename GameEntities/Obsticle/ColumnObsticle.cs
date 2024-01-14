using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Obsticle
{
    internal class ColumnObsticle : CollisionObsticle 
    {
        public ColumnObsticle(int X, int Y, int width = 16, int height = 37)
        {
			Depth = 9997;

			Hitbox.Set(width, height);
            this.X = 16 * X;
            this.Y = 16 * Y -5;
            TextureManager.LoadMTexture("column", @"Objects\column.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("column");
        }
    }
}
