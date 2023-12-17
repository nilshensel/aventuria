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
    internal class HoleObsticle : Entity
    {
        private int Rows;
        private int Columns;
        private int[,] textureMap;

        public HoleObsticle(int X, int Y)
        {
            Hitbox.Set(16, 16);
            this.X = 16 * X;
            this.Y = 16 * Y;
            this.textureMap = textureMap;
            TextureManager.LoadMTexture("hole", @"Objects\black.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("hole");
        }
    }
}
