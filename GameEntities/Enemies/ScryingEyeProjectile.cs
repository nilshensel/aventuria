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
        private ScryingEye Source;

        public ScryingEyeProjectile(float x, float y, double direction, ScryingEye source)
        {
            Source = source;
            X = x;
            Y = y;
            Hitbox.Set(8, 8, new Vector2(4, 4));
            Speed = 3;
            Direction = direction;

            Texture = TextureManager.LoadMTexture("projectile_red", @"Objects\projectiles\projectile_red.png", new Vector2(8,8));
        }

        public override void OnLogic()
        {
            if (time < lifetime && Source.IsAlive)
            {
                //if colliding with the player
                if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    EntitySpawner.player.takeDamage(20);
                    Destroy();
                }

                //if colliding with anything other than the pillar and eye
                if ((Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null
                    || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null
                    || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(DestroyableObsticle)) != null)
                    || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Enemy)) != null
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
