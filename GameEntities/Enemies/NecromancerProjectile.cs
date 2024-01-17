using Aventuria.Collision;
using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class NecromancerProjectile : Enemy
    {
        private ManagedTexture particleTexture = TextureManager.LoadMTexture("necromancerSmoke", @"Objects\FX\necromancerSmoke.png", new Vector2(8, 8), 5);
        private int particleTimer = 20;
        private int lifetime = 300;
        private int time = 0;

        public NecromancerProjectile(float x, float y, double direction)
        {
            X = x;
            Y = y;
			
            Speed = 3;
            Direction = direction;

            Texture = TextureManager.LoadMTexture("necromancerProjectile", @"Objects\projectiles\necromancerProjectile.png", new Vector2(8,8), 3);

			Hitbox.Set(10, 10, new Vector2(5,5));
        }

        public override void OnLogic()
        {
            if (particleTimer > 0) particleTimer--;
            else
            {
                Entity particle = new FXParticle(
                    X + Program.GameRandom.Next(-3, 4),
                    Y + Program.GameRandom.Next(-3, 4),
                    particleTexture,
                    0.3f,
                    90,
                    0.5
                );

                particle.Depth += 1;
                particle.TextureFrame = Program.GameRandom.Next(0, 2);

                particleTimer = Program.GameRandom.Next(20, 40);
            }
            if (time < lifetime && Program.layerList[Depth].Contains(EntitySpawner.necromancer))
            {
                if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    EntitySpawner.player.takeDamage(20);
                    Destroy();
                }

                //if colliding with anythin other than the necromancer
                if ((Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(CollisionObsticle)) != null
                    || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Enemy)) != null)
                    && Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Necromancer)) == null)
                {
                    Destroy();
                }
                time++;
            }
            else
            {
                Destroy();
            }
        }
    }
}
