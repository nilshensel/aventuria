using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities
{
    internal class Projectile : Entity
    {
        protected int lifeTimer = 600;

        public Projectile(float x, float y, double direction, double speed, ManagedTexture ?texture = null)
        {
			Texture = texture ?? TextureManager.LoadMTexture("projectile_purple", @"Objects\projectiles\projectile_purple.png", new Vector2(8, 8), 1);
            
			Hitbox.Set(8, 8, new Vector2(4,4));

			SoundManager soundManager = new SoundManager("/Sounds/Player_Projectile.wav");
            soundManager.PlaySound(0.1f);

            X = x;
            Y = y;
            Direction = direction;
            Speed = speed;
        }

        public override void OnLogic()
        {
            // destroy projectile on collision with a wall entity
            if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null
                || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null)
            {
                lifeTimer = 0;
            }

            if (lifeTimer > 0) lifeTimer--;
            else Destroy();
        }

    }
}
