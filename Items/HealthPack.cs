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

using Aventuria.GameEntities;
using Aventuria.Methods;

namespace Aventuria.Items
{
    internal class HealthPack : Items
    {
		private ManagedTexture particleTexture = TextureManager.LoadMTexture("healFX", @"Objects\FX\healParticle.png", new Vector2(8, 8), 4);
        public HealthPack(float x, float y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("healthPotion", @"Objects\items\pickups\healthPotion.png", new Vector2(8, 8), 1);
            Texture = TextureManager.Get("healthPotion");
			Hitbox.Set(16, 16, new Vector2(8, 8));
        }
        public override void Effect()
        {
            EntitySpawner.player.healUp = true; // player can heal now

			//particles
			int amount = Program.GameRandom.Next(3,7);
			for(int i=0; i<amount; i++) {
				int dist = Program.GameRandom.Next(6,9);
				int dir = Program.GameRandom.Next(360);
				
				FXParticle particle = new FXParticle(
					EntitySpawner.player.X + (float)Method.LengthDirectionX(dist, dir),
					EntitySpawner.player.Y + (float)Method.LengthDirectionY(dist, dir),
					particleTexture,
					0.066f,
					90,
					0.6f
				);

				particle.Depth -= i%2;
				particle.TextureFrame = i%3;
				particle.Friction = 0.01f;
			}
        }
    }
}
