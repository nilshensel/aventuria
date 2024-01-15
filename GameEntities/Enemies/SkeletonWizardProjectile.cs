using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizardProjectile : Enemy
    {
		private int smokeTimer = 10;

        public SkeletonWizardProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16, new Vector2(8,8));
            Speed = 1;
            MaxHP = 50;
            CurrentHP = MaxHP;

            Texture = TextureManager.LoadMTexture("evilSkeletonGuy_skull", @"Objects\projectiles\skeletonWizardProjectile.png", new Vector2(8, 8), 3);
        }

        public override void OnLogic()
        {
            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(20);
                takeDamage(MaxHP);
            }
            else
            {
				Speed = 1;
				Direction = Method.PointDirection(Position, EntitySpawner.player.Position);
            }
			
			//spawn smoke particles
			if(smokeTimer > 0) smokeTimer--;
			else {
				Entity particle = new FXParticle(
					X + Program.GameRandom.Next(-4,4), 
					Y + Program.GameRandom.Next(-4,4),
					TextureManager.LoadMTexture("evilSkeleton_projectileSmoke", @"Objects\projectiles\skeletonWizardSmoke.png", new Vector2(8, 8), 5)
				);
				
				particle.Direction = 90;
				particle.Speed = 0.6f;
				particle.Depth = Depth+1;
				
				smokeTimer = Program.GameRandom.Next(8,12);
			}

        }

		public override void OnDestroy() {
			Entity particle = new FXParticle(
				X + Program.GameRandom.Next(-4,4), 
				Y + Program.GameRandom.Next(-4,4),
				TextureManager.LoadMTexture("evilSkeleton_projectileSmoke", @"Objects\projectiles\skeletonWizardSmoke.png", new Vector2(8, 8), 5)
			);
				
			particle.Direction = 90;
			particle.Speed = 0.6f;
			particle.Depth = Depth+1;
		}
	}
}
