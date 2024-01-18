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
	internal class WizardProj : Projectile
	{
		private SoundManager soundManager;

        public WizardProj(float X, float Y, double Direction, double Speed, int projDmg) : base(X, Y, Direction, Speed, projDmg)
		{
			Hitbox.Set(4, 4);
            lifeTimer = 30;

            Texture = TextureManager.LoadMTexture("projectile_purple", @"Objects\projectiles\projectile_purple.png", new Vector2(8, 8), 1);
			soundManager = new SoundManager("/Sounds/Player_Projectile.wav");
			soundManager.PlaySound(0.1f);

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
