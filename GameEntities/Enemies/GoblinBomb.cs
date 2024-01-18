using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class GoblinBomb : Enemy
    {
		private ManagedTexture explosionTexture = TextureManager.LoadMTexture("explosion", @"Objects\FX\FXExplosion.png", new Vector2(16, 16), 6);

        public GoblinBomb(float x, float y) : base()
        {
            X = x;
            Y = y;
            MaxHP = 150;
            CurrentHP = MaxHP;

            idleTexture = TextureManager.LoadMTexture("gobbomb_idle", @"Objects\enemies\goblinbomb\gobbomb_idle.png", new Vector2(13, 14), 4);
            movingTexture = TextureManager.LoadMTexture("gobbomb_run", @"Objects\enemies\goblinbomb\gobbomb_run.png", new Vector2(13, 14), 6);
			hurtTexture = TextureManager.LoadMTexture("gobbomb_hurt", @"Objects\enemies\goblinbomb\gobbomb_hurt.png", new Vector2(13, 14), 2);

			Hitbox.Set(16, 14, new Vector2(8, 7));
        }

        public override void OnLogic()
        {
            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(40);
                takeDamage(MaxHP);
            }
            else
            {
                move(2, Method.PointDirection(Position, EntitySpawner.player.Position));
            }
        }

        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            if (amount > 0)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Goblin_Damage.wav");
                soundManager.PlaySound(0.05f);
            }
        }

		public override void OnDestroy() {
			View.SetScreenshake(6, 30);

			FXParticle particle = new FXParticle(
				X,
				Y,
				explosionTexture,
				0.25f
			);
			particle.Depth = EntitySpawner.player.Depth; //gotta be this depth because if it's lower it will draw the explosion above the darkness
		}
	}
}
