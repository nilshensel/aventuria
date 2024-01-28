using Aventuria.Collision;
using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    internal class Spike : Entity
    {
        private int lifeTimer = 10;
        public Spike(float x, float y) : base()
        {
			Depth = 9998;
            X = x * 16;
            Y = y * 16;
            Hitbox.Set(16, 16);
            TextureManager.LoadMTexture("Spike", @"Objects\props\floor_spikes_4.png", new Vector2(0, 0), 6);
            Texture = TextureManager.Get("Spike");
            TextureSpeed = 0.03f;
        }
        public override void OnLogic()
        {
            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player) && !((int)TextureFrame == 0))
            {
                if (lifeTimer > 0) //Damagecooldown, so the player wont get damage all the time
                {
                    lifeTimer--;
                }
                else
                {
                    attack(4);
                    lifeTimer = 30;
                }
            }
        }
        public void attack(int amount)
        {
            EntitySpawner.player.takeDamage(amount);
        }
    }
}
