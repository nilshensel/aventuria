using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
	internal class Sword : Projectile
	{
		public bool attacking = false;
		public int attackDmg;

		public float attackDistance = 25;
		public int hitDuration;
		double hitSpeed;

		public Sword(float X, float Y, double direction, double speed, int attackDmg, int hitDuration) : base(X, Y, direction, speed, 0)
		{
			lifeTimer = 1; // Lifetimer is used for sword distance while attacking
			IsPersistent = true;
			this.hitDuration = hitDuration;
			this.attackDmg = attackDmg;
			hitSpeed = attackDistance / hitDuration;

			Hitbox.Set(0, 0);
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


				if (lifeTimer == hitDuration/2) // start damage dealing for half the duration 
				{
					projDmg = attackDmg;
					Hitbox.Set(8, 8, new(7, 2));
					Hitbox.Enabled = true;
				}				

				if (lifeTimer == hitDuration) // end attack
				{
					attacking = false;
					Hitbox.Set(0, 0);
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
				projDmg = 0;
			}

		}

		public void Hit()
		{
			lifeTimer = 1;
			attacking = true;
		}
	}
}
