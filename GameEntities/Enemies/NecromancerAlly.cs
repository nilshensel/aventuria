using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Data.Common;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class NecromancerAlly : Enemy
    {
        private int initialAttackCD;
        private int moveCD;
        private Necromancer Source;

		private ManagedTexture boneTexture = TextureManager.LoadMTexture("necromancerAllyBone", @"Objects\FX\FXBone.png", new Vector2(8, 8), 3);

        public NecromancerAlly(float x, float y, Necromancer source) : base()
        {
            Source = source;

            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 120;
            initialAttackCD = AttackCD;
            moveCD = 60;

            idleTexture = TextureManager.LoadMTexture("necromancer_ally_idle", @"Objects\enemies\necromancer\necromancer_ally_idle.png", new Vector2(8, 8), 4);
            movingTexture = TextureManager.LoadMTexture("necromancer_ally_move", @"Objects\enemies\necromancer\necromancer_ally_move.png", new Vector2(8, 8), 6);
			hurtTexture = TextureManager.LoadMTexture("necromancer_ally_hurt", @"Objects\enemies\necromancer\necromancer_ally_hurt.png", new Vector2(8, 8), 2);

			Hitbox.Set(10, 14, new Vector2(5, 7));

			do
            {
                X = x +(float)Raylib.GetRandomValue(-32, 32);
                Y = y + (float)Raylib.GetRandomValue(-32, 32);
            }
            while (Method.EntityCollisionPlace(this, this.X, this.Y, typeof(CollisionObsticle)) != null
                || Method.EntityCollisionPlace(this, this.X, this.Y, typeof(Enemy)) != null);
		}

        public override void OnLogic()
        {
            if(Speed == 0)
            {
                Texture = TextureManager.Get("necromancer_ally_idle");
            }
            else
            {
                Texture = TextureManager.Get("necromancer_ally_move");
            }

            if(moveCD <= 0)
            {
                if (!Program.layerList[Depth].Contains(Source))
                {
                    takeDamage(MaxHP);
                }

                if (AttackCD <= 0 && Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    attack(20);
                    AttackCD = initialAttackCD;
                }
                else
                {
                    move(1, Method.PointDirection(Position, EntitySpawner.player.Position), Source);
                    AttackCD--;
                }
            }
            else
            {
                moveCD--;
            }
        }
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            if (amount > 0)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Skeleton_Damage.wav");
                soundManager.PlaySound(0.05f);
            }

			//particles
			for(int i=0; i<Program.GameRandom.Next(1,3); i++) {

				FXParticle particle = new FXParticle(
					X,
					Y,
					boneTexture,
					0,
					Program.GameRandom.Next(360),
					Program.GameRandom.Next(1,3) * 0.75
				);

				particle.DrawRotation = Program.GameRandom.Next(360);
				particle.Depth = Depth+1;

				particle.Friction = 0.05;
				particle.BounceOffSolid = true;
				
				particle.TextureFrame = Program.GameRandom.Next(boneTexture.FrameCount);
				particle.LifeTimer = (int)Math.Floor(Defaults.TargetFPS * 1.75);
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
