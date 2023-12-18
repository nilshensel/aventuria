using Aventuria.Engine.Methods;
using Aventuria.Methods;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class Enemy : Entity
    {
        public Enemy() : base() { }

        private double maxHP;
        private double currentHP;
        private int attackCD;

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

        public virtual void attack() { }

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
