using Aventuria.Engine.Methods;
using Aventuria.Methods;

namespace Aventuria.GameEntities.Enemies
{
    internal class Enemy : Entity
    {
        private double maxHP;
        private double currentHP;
        private int attackCD;
        private int enemyCount = 0;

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

        public Enemy() : base()
        {
            enemyCount++;
        }

        public virtual void move(double speed, double direction)
        {
            if (Method.EntityCollisionPlace(this, X + (float)Method.LengthDirectionX(speed, direction), Y + (float)Method.LengthDirectionY(speed, direction), typeof(Wall)) == null)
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
            CurrentHP -= amount;
            if (CurrentHP <= 0)
            {
                Destroy();
                enemyCount--;
                if (enemyCount <= 0)
                {
                    new GameEntities.Ladder(X, Y);
                }
            }
        }
        public override void EndLogic()
        {
            Entity? proj = Method.EntityCollisionPlace(this, Position, typeof(Projectile)); // check if Enemy is colliding with projectile

            if (proj != null)
            {
                proj.Destroy();
                this.takeDamage(50); // Todo: variable for projectile dmg
            }
        }

    }
}
