using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEyeProjectile : Entity
    {
        private int lifetime = 300;
        private int time = 0;

        public ScryingEyeProjectile(float x, float y, double direction)
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            Speed = 4;
            Direction = direction;

            TextureManager.LoadMTexture("eye_projectile", @"Objects\enemies\eye\eye_projectile.png");
            Texture = TextureManager.Get("eye_projectile");
        }

        public override void OnLogic()
        {
            if (time < lifetime && Program.layerList[Depth].Contains(EntitySpawner.scryingEye))
            {
                if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    EntitySpawner.player.takeDamage(20);
                    Destroy();
                }

                //if colliding with anything other than the pillar and eye
                if ((Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(CollisionObsticle)) != null
                    || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Enemy)) != null)
                    && (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ScryingEyePillar)) == null
                    && Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ScryingEye)) == null))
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
