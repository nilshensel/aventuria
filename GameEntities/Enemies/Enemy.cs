using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;

using Aventuria.TextureManagement;

namespace Aventuria.GameEntities.Enemies
{
    internal class Enemy : Entity
    {
        private double maxHP;
        private double currentHP;
        private int attackCD;

		protected int hurtFramesCount = 15;	//the amount of frames the hurt animation will play
		protected int hurtFramesLeft = 0;	//the amount of frames left for the current hurt animation
		protected ManagedTexture hurtTexture;	//the texture to use for hurt animation

        public double MaxHP
        {
            get { return maxHP; }
            set { maxHP = value; }
        }

        public double CurrentHP
        {
            get { return currentHP; }
            set { currentHP = value; }
        }

        public int AttackCD
        {
            get { return attackCD; }
            set { attackCD = value; }
        }

        public Enemy() : base() { }

        public virtual void move(double speed, double direction)
        {
            if (Method.EntityCollisionPlace(this, X + (float)Method.LengthDirectionX(speed, direction), Y + (float)Method.LengthDirectionY(speed, direction), typeof(CollisionObsticle)) == null)
            {
                Speed = speed;
                Direction = direction;
            }
            else
            {
                Speed = 0;
            }
        }

        public virtual void attack(double amount)
        {
            EntitySpawner.player.takeDamage(amount);
        }

        public virtual void takeDamage(double amount)
        {
			if(hurtFramesLeft > 0) return;
			hurtFramesLeft = hurtFramesCount;
			TextureFrame = 0;

            CurrentHP -= amount;
            if (CurrentHP <= 0)
            {
                Destroy();
                if (Entity.Count(typeof(Enemy)) == 0)
                {
                    new Items.Key((int)X, (int)Y);
                }
            }
        }

        public override void EndLogic()
        {
			//face in correct direction
			int xscl = Math.Sign(Method.LengthDirectionX(Speed, Direction));
			if(xscl != 0) XScale = xscl;

			//take damage when colliding with player projectiles
            List<Entity> projectiles = Method.EntityCollisionPlaceList(this, Position, typeof(Projectile));
            foreach (Projectile p in projectiles)
            {
                p.Destroy();
                this.takeDamage(EntitySpawner.player.projDamage);
            }

			//hurt animation
			if(hurtFramesLeft > 0) {
				Texture = hurtTexture;

				hurtFramesLeft--;
			}
        }
    }
}
