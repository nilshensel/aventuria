using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities
{
    internal class Projectile : Entity
    {
        protected int lifeTimer = 600;
        public Projectile(float X, float Y, double Direction, double Speed, ManagedTexture texture)
        {
            Hitbox.Set(4, 4);

			Texture = texture;

            this.X = X;
            this.Y = Y;
            this.Direction = Direction;
            this.Speed = Speed;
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

		public override void OnDestroy() {
			Entity particle = new FXParticle(
				X, 
				Y, 
				TextureManager.LoadMTexture("projectilePop", @"Objects\projectiles\projectilePop.png", new Vector2(8, 8), 2)
			);

			particle.TextureSpeed = 0.25f;
		}
	}
}
