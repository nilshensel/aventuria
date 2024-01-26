using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizardProjectile : Enemy
    {
        private ManagedTexture particleTexture;
        private int particleTimer = 20;
        private SkeletonWizard Source;

        public SkeletonWizardProjectile(float x, float y, SkeletonWizard source)
        {
            Source = source;
            Hitbox.Set(10, 10, new Vector2(5, 5));
            X = x;
            Y = y;
            MaxHP = 50;
            CurrentHP = MaxHP;

            movingTexture = TextureManager.LoadMTexture("evilSkeletonGuy_skull", @"Objects\projectiles\skeletonWizardProjectile.png", new Vector2(8, 8), 3);
            idleTexture = movingTexture;
            hurtTexture = movingTexture;
            particleTexture = TextureManager.LoadMTexture("evilSkeletonGuy_smoke", @"Objects\FX\skeletonWizardSmoke.png", new Vector2(8, 8), 5);
        }

        public override void OnLogic()
        {
            if (particleTimer == 0)
            {
                FXParticle particle = new FXParticle(
                    X + Program.GameRandom.Next(-3, 4),
                    Y + Program.GameRandom.Next(-3, 4),
                    particleTexture,
                    0.1f,
                    90,
                    0.5
                );

                particle.Depth += 1;
                particle.TextureFrame = Program.GameRandom.Next(0, 2);

                particleTimer = Program.GameRandom.Next(20, 40);
            }
            else
            {
                particleTimer--;
            }

            if (!Source.IsAlive)
            {
                takeDamage(MaxHP);
            }
            else if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(20);
                takeDamage(MaxHP);
            }
            else
            {
                move(1, Method.PointDirection(Position, EntitySpawner.player.Position), Source);
            }
        }

        public override void move(double speed, double direction, Enemy exception = null)
        {
            if (hurtFramesLeft > 0)
            {
                Speed = 0;
                return;
            }

            Vector2 lookahead = new Vector2(X + (float)Method.LengthDirectionX(speed, direction), Y + (float)Method.LengthDirectionY(speed, direction));
            if ((Method.EntityCollisionPlace(this, lookahead, typeof(ColumnObsticle)) == null
                && Method.EntityCollisionPlace(this, lookahead, typeof(Wall)) == null
                && Method.EntityCollisionPlace(this, lookahead, typeof(DestroyableObsticle)) == null
                || (exception != null && Method.EntityCollisionPlace(this, lookahead, exception.GetType()) != null)))
            {
                Speed = speed;
                Direction = direction;
            }
            else
            {
                Speed = 0;
            }
        }
    }
}
