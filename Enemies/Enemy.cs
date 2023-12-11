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
