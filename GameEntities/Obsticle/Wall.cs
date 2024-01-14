using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    internal class Wall : CollisionObsticle
    {
        public int width;
        public int height;

        public Wall(float x, float y, int width, int height)
        {
			Depth = 9999;

            X = x;
            Y = y;
            this.width = width;
            this.height = height;

            Hitbox.Set(width, height);
        }
    }
}
