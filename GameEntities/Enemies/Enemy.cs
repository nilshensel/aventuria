using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameEntities.Players;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class Enemy : Entity
    {
        private double maxHP;
        private double currentHP;
        private int attackCD;

        protected ManagedTexture idleTexture;
        protected ManagedTexture movingTexture;
        protected ManagedTexture hurtTexture;

        public int hurtFramesLeft = 0;
        public int hurtFramesTarget = 15;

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
            Vector2 lookahead = new Vector2(X + (float)Method.LengthDirectionX(speed, direction), Y + (float)Method.LengthDirectionY(speed, direction));

            if (hurtFramesLeft > 0)
            {
                Speed = 0;
            }
            else if ((Method.EntityCollisionPlace(this, lookahead, typeof(CollisionObsticle)) == null
                && Method.EntityCollisionPlace(this, lookahead, typeof(Enemy)) == null)
                || (exception != null && Method.EntityCollisionPlace(this, lookahead, exception.GetType()) != null))
            {
                Speed = speed;
                Direction = direction;
            }
            else
            {
                Speed = 0;
            }
        }

        public virtual void attack(int amount)
        {
            EntitySpawner.player.takeDamage(amount);
        }

        public virtual void takeDamage(double amount)
        {
            hurtFramesLeft = hurtFramesTarget;
            Texture = hurtTexture;
            TextureFrame = 0;
            CurrentHP -= amount;

            if (CurrentHP <= 0)
            {
                Destroy();
                if (Entity.Count(typeof(Enemy)) == 0)
                //if (Entity.Count(typeof(Enemy)) == 0 && Program.layerList[EntitySpawner.player.Depth].Contains(EntitySpawner.player)) // this still caused bugs
                {
                    new Items.Key((int)X, (int)Y);
                }
            }
        }

        public override void EndLogic()
        {

            if (hurtFramesLeft > 0)
            {
                Texture = hurtTexture;
                hurtFramesLeft--;
            }
            else if (Speed > 0)
            {
                Texture = movingTexture;
            }
            else
            {
                Texture = idleTexture;
            }

            //face in walking direction
            int facingDirection = Math.Sign(Method.LengthDirectionX(Speed, Direction));
            if (facingDirection != 0)
            {
                XScale = facingDirection;
            }

            List<Entity> projectiles = Method.EntityCollisionPlaceList(this, Position, typeof(Projectile));

            foreach (Projectile p in projectiles)
            {
                p.Destroy();
                if (currentHP > 0)
                {
                    this.takeDamage(p.ProjDmg);
                }
            }
        }
    }
}
