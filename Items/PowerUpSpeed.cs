using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Items
{
    internal class PowerUpSpeed : Items
    {
        public PowerUpSpeed(float x, float y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("speedUp", @"Objects\items\speedup.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("speedUp");
        }
        public override void Effect()
        {
            EntitySpawner.player.movementSpeed += 1;
        }
    }
}
