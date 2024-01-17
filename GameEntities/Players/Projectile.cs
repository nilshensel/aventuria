using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Players
{
    internal class Projectile : Entity
    {
        protected int lifeTimer = 100;

		protected int projDmg;
		public int ProjDmg { get => projDmg; }

		public Projectile(float X, float Y, double Direction, double Speed, int projDmg)
        {
            this.X = X;
            this.Y = Y;
            this.Direction = Direction;
            this.Speed = Speed;
            this.projDmg = projDmg;

            //Hitbox.Set(4, 4);

            // set hitbox, texture, sound in derived projectile classes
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
				TextureManager.LoadMTexture("projectile_pop", @"Objects\FX\projectilePop.png", new Vector2(8,8), 2),
				0.4f
			);
		}
	}
}
