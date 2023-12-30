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
    internal class PowerUpDamage : Items
    {
        public PowerUpDamage(float x, float y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("damageUp", @"Objects\items\damageup.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("damageUp");
        }
        public override void Effect()
        {
            EntitySpawner.player.ProjDamage += 5;
        }
    }
}
