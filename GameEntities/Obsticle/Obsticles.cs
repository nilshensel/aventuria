using Aventuria.Engine.Methods;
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
    internal class Obsticles : Entity
    {
        private string texture;

        public Obsticles(string texture1, int x, int y)
        {
            this.texture = texture1;
            TextureManager.LoadMTexture(texture, @"Objects\" + texture + ".png", new Vector2(x, y), 1);
            Texture = TextureManager.Get(texture);

        }
    }
}
