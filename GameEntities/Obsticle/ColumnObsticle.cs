using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities
{
    internal class ColumnObsticle : Entity 
    {
        public ColumnObsticle(int X, int Y, int width = 16, int height = 37)
        {
			Hitbox.Set(width, height);
            this.X = 16 * X;
            this.Y = 16 * Y;
            TextureManager.LoadMTexture("column", @"Objects\column.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("column");
        }
    }
}
