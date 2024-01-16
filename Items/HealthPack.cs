using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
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
    internal class HealthPack : Items
    {
        public HealthPack(float x, float y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("healthPotion", @"Objects\items\pickups\healthPotion.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("healthPotion");
			
        }

        public override void Effect()
        {
            EntitySpawner.player.healUp = true;
        }
    }
}
