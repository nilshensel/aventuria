using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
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
		public Sword(float X, float Y, double direction, double speed, int attackDmg) : base(X, Y, direction, speed, 0)
		{
			IsPersistent = true;
			this.attackDmg = attackDmg;
			Hitbox.Set(6, 6, new(4,4));
			this.lifeTimer = 0;
		}

        public override void OnDraw() // todo: remove this and add texture
        {
            Hitbox.Draw();
        }

		public override void OnLogic()
		{
			Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

			double swordDirection = Method.PointDirection(EntitySpawner.player.Position, mousePos);

			double horizontalSpeed = Method.LengthDirectionX(5, swordDirection);
			double verticalSpeed = Method.LengthDirectionY(5, swordDirection);

			if (attacking)
			{
				X = EntitySpawner.player.X + (float)horizontalSpeed*lifeTimer;
				Y = EntitySpawner.player.Y + (float)verticalSpeed*lifeTimer;

				if (lifeTimer == 5) // let sword deal damage for one frame then end attack
				{
					projDmg = attackDmg;
					attacking = false;
				}

				lifeTimer++;
			}
			else
			{
				X = EntitySpawner.player.X + (float)horizontalSpeed;
				Y = EntitySpawner.player.Y + (float)verticalSpeed;
				projDmg = 0;
			}
		}

		public void Hit()
		{
			lifeTimer = 0;
			attacking = true;
		}

		// add sword durability
	}
}
