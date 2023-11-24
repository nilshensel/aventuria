using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria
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
            get { return MaxHP; }
            set { MaxHP = value; }
        }

        public double CurrentHP
        {
            get { return CurrentHP; }
            set { CurrentHP = value; }
        }

        public int AttackCD
        {
            get { return attackCD; }
            set { AttackCD = value; }
        }

        public virtual void attack() { }

        public virtual void takeDamage() { }

        /*
        public virtual void heal() { }
        */
    }
}
