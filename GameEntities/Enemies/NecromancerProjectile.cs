using Aventuria.Collision;
using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class NecromancerProjectile : Enemy
    {
        private int lifetime = 300;
        private int time = 0;
        private Necromancer Source;

        public NecromancerProjectile(float x, float y, double direction, Necromancer source)
        {
            Source = source;
            X = x;
            Y = y;
            Hitbox.Set(10, 10, new Vector2(5, 5));
            Speed = 3;
            Direction = direction;

            movingTexture = TextureManager.LoadMTexture("necromancer_projectile", @"Objects\enemies\necromancer\necromancer_projectile.png", new Vector2(8, 8));
            idleTexture = movingTexture;
            hurtTexture = movingTexture;
        }

        public override void OnLogic()
        {
            if (time < lifetime && Source.IsAlive)
            {
                //if colliding with player
                if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    EntitySpawner.player.takeDamage(20);
                    Destroy();
                }

                //if colliding with anything other than the necromancer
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
