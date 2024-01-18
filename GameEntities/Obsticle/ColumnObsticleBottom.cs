using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Obsticle
{
    internal class ColumnObsticleBottom : CollisionObsticle 
    {
        public ColumnObsticleBottom(int X, int Y, int width = 16, int height = 37)
        {
			Depth = 9998;

			Hitbox.Set(13, 15, new Vector2(-1, 0));
            this.X = X;
            this.Y = Y + 16 ;
            TextureManager.LoadMTexture("columnbottom", @"Objects\column_bottom.png", new Vector2(0, 16), 1);
            Texture = TextureManager.Get("columnbottom");
        }
    }
}
