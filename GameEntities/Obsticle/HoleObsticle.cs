using Aventuria.Collision;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    internal class HoleObsticle : CollisionObsticle
    {
        public HoleObsticle(int X, int Y, int frame)
        {
			Depth = 9998;

            Hitbox.Set(16, 16);
            this.X = 16 * X;
            this.Y = 16 * Y;
            TextureManager.LoadMTexture("hole", @"Objects\LevelTiles\edge_down.png", new Vector2(0, 0), 2);
            TextureSpeed = 0;
            Texture = TextureManager.Get("hole");
            switch (frame)
            {
                case 0:
                    TextureFrame = 0;
                    break;
                case 1:
                    TextureFrame = 1;
                    break;

            }
        }
    }
}
