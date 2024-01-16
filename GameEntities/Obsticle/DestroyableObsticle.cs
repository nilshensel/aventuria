using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Players;
using Aventuria.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    internal class DestroyableObsticle : CollisionObsticle
    {
        private double maxHP;
        private double currentHP;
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
        public virtual void takeDamage(double amount)
        {
            CurrentHP -= amount;
            if (CurrentHP <= 0)
            {
                Destroy();
                Effect();

            }
        }
        public virtual void Effect() { }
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
