using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Obsticle
{
    internal class ColumnObsticle : CollisionObsticle 
    {
        public ColumnObsticle(int X, int Y, int width = 16, int height = 37)
        {
			Depth = -2;

			Hitbox.Set(13, 8, new Vector2(-1, -16));
            this.X = 16 * X;
            this.Y = 16 * Y ;
            TextureManager.LoadMTexture("column", @"Objects\column.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("column");
            new ColumnObsticleBottom((int)this.X,(int)this. Y);
        }
    }
}
