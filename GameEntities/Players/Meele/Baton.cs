using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.GameEntities.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Engine.SoundManagement;

namespace Aventuria.GameEntities.Players
{
	internal class Baton : Entity
	{
		public bool attacking = false;
		public int currentDmg = 0;
		public int attackDmg;

		public float attackDistance = 25;
		double hitSpeed;
		int lifeTimer;
		double direction;
		public int hitDuration;


		public Baton(float X, float Y, double direction, double speed, int attackDmg, int hitDuration)
		{
			this.X = X;
			this.Y = Y;

			lifeTimer = 1; // Lifetimer is used for sword distance while attacking
			IsPersistent = true;
			hitSpeed = attackDistance / hitDuration;
			this.hitDuration = hitDuration;
			this.attackDmg = attackDmg;
			Hitbox.Set(8, 8, new(7, 2));
			Hitbox.Enabled = false;
		}

		public override void OnLogic()
		{

			Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

			double swordDirection = Method.PointDirection(EntitySpawner.player.Position, mousePos);

			if (attacking)
			{
				double horizontalSpeed = Method.LengthDirectionX(hitSpeed, swordDirection);
				double verticalSpeed = Method.LengthDirectionY(hitSpeed, swordDirection);

				X = EntitySpawner.player.X + (float)horizontalSpeed * lifeTimer;
				Y = EntitySpawner.player.Y + (float)verticalSpeed * lifeTimer;


				if (lifeTimer == hitDuration / 2) // start damage dealing for half the duration 
				{
                    SoundManager soundManager = new SoundManager("/Sounds/swing2.wav");
                    soundManager.PlaySound(0.1f);
                    currentDmg = attackDmg;
					Hitbox.Enabled = true;
				}

				if (lifeTimer == hitDuration) // end attack
				{
					attacking = false;
					Hitbox.Enabled = false;
				}

				lifeTimer++;
			}
			else
			{
				double horizontalSpeed = Method.LengthDirectionX(10, swordDirection);
				double verticalSpeed = Method.LengthDirectionY(10, swordDirection);

				X = EntitySpawner.player.X + (float)horizontalSpeed;
				Y = EntitySpawner.player.Y + (float)verticalSpeed;
				currentDmg = 0;
			}

		}

		public override void EndLogic()
		{
			base.EndLogic();

			if (Hitbox.Enabled) // deal dmg to enemies and obsticle
			{
				List<Entity> enemies = Method.EntityCollisionPlaceList(this, Position, typeof(Enemy));
				foreach (Enemy e in enemies)
				{
					e.takeDamage(attackDmg);
				}

				List<Entity> desOb = Method.EntityCollisionPlaceList(this, Position, typeof(DestroyableObsticle));
				foreach (DestroyableObsticle d in desOb)
				{
					d.takeDamage(attackDmg);
				}
			}
		}

		public override void OnDraw()
		{
			base.OnDraw();
			Hitbox.Draw();
		}

		public void Hit()
		{
			lifeTimer = 1;
			attacking = true;
		}
	}
}
