using Aventuria.Engine.Methods;
using Aventuria.Methods;
using System.Numerics;

namespace Aventuria.Enemies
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

        public virtual void attack() { }

        public virtual void attack(double amount)
        {
            EntitySpawner.player.takeDamage(amount);
        }

        public void moveAway(double speed)
        {
            float newX = X;
            float newY = Y;

            // player to the top left of enemy
            if ((X - EntitySpawner.player.X) <= 5 && (Y - EntitySpawner.player.Y) <= 5)
            {
                newX = X - 1;
                newY = Y - 1;
            }

            // player to the bottom left of enemy
            if ((X - EntitySpawner.player.X) <= 5 && (Y - EntitySpawner.player.Y) >= -5)
            {
                newX = X - 1;
                newY = Y + 1;
            }

            // player to the top right of enemy
            if ((X - EntitySpawner.player.X) >= -5 && (Y - EntitySpawner.player.Y) <= 5)
            {
                newX = X + 1;
                newY = Y - 1;
            }

            // player to the bottom right of enemy
            if ((X - EntitySpawner.player.X) >= -5 && (Y - EntitySpawner.player.Y) >= - 5)
            {
                newX = X + 1;
                newY = Y + 1;
            }

            if (newX != X && newY != Y)
            {
                Speed = speed;
                Direction = Method.PointDirection(this.Position, new Vector2(newX, newY));
            }
            else
            {
                // todo: stop moving once far enough away
                Speed = 0; // because this does not achieve that
            }
        }

        public void takeDamage(double amount)
        {
            CurrentHP -= amount;
            if (CurrentHP <= 0)
            {
                Destroy();
            }
        }
    }
}
