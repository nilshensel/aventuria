using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using System.Numerics;


namespace Aventuria.GameEntities.Enemies
{
    internal class Enemy : Entity
    {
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

        public Enemy() : base() { }

        public virtual void move(double speed, double direction)
        {
            Vector2 lookahead = new Vector2(X + (float)Method.LengthDirectionX(speed, direction), Y + (float)Method.LengthDirectionY(speed, direction));
            if (Method.EntityCollisionPlace(this, lookahead, typeof(Wall)) == null &&
                Method.EntityCollisionPlace(this, lookahead, typeof(HoleObsticle)) == null &&
                Method.EntityCollisionPlace(this, lookahead, typeof(ColumnObsticle)) == null &&
                Method.EntityCollisionPlace(this, lookahead, typeof(SecretDoor)) == null)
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
                if (Entity.Count(typeof(Enemy)) - Entity.Count(typeof(SecretDoor)) == 0)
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
		  this.takeDamage(EntitySpawner.player.ProjDamage);
	    }
	}
  }
}
