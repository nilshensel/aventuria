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
    internal class PowerUpHealth : Items
    {
        public PowerUpHealth(float x, float y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("healthUp", @"Objects\items\healthup.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("healthUp");
        }

        public override void Effect()
        {
            EntitySpawner.player.maxHP += 100;
        }
    }
}
