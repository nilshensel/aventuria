using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class Enemy : Entity
    {
        public Enemy() : base()
        {

        }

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

        public virtual void move() { }

        public virtual void attack() { }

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
