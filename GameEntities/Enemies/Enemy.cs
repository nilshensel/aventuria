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

		protected ManagedTexture idleTexture;
		protected ManagedTexture movingTexture;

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

        public virtual void move(double speed, double direction, Enemy exception = null)
        {
            float lookahead = (float)Method.LengthDirectionX(speed, direction);
            if ((Method.EntityCollisionPlace(this, X + lookahead, Y + lookahead, typeof(CollisionObsticle)) == null
                && Method.EntityCollisionPlace(this, X + lookahead, Y + lookahead, typeof(Enemy)) == null)
                || ( exception != null && Method.EntityCollisionPlace(this, X + lookahead, Y + lookahead, exception.GetType()) != null))
            {
                Speed = speed;
                Direction = direction;
            }
            else
            {
                Speed = 0;
            }


			int facingDirection = Math.Sign(Method.LengthDirectionX(Speed, Direction));
			if(facingDirection != 0) XScale = facingDirection;
        }

        public virtual void attack(double amount)
        {
            EntitySpawner.player.takeDamage(amount);
        }

        public virtual void takeDamage(double amount)
        {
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
            List<Entity> projectiles = Method.EntityCollisionPlaceList(this, Position, typeof(Projectile));

            foreach (Projectile p in projectiles)
            {
                p.Destroy();
                this.takeDamage(EntitySpawner.player.projDamage);
            }
        }
    }
}
