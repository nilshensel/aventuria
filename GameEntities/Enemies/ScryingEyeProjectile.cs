using Aventuria.Engine.Methods;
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

        public ScryingEyeProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            Speed = 4;
            Direction = Method.PointDirection(Position, EntitySpawner.player.Position);

            TextureManager.LoadMTexture("eye_projectile", @"Objects\projectiles\projectile_red.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("eye_projectile");
        }

        public override void OnLogic()
        {
            if (time < lifetime)
            {
                if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    EntitySpawner.player.takeDamage(20);
                    Destroy();
                }
                if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Obsticle.Wall)) != null)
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
