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

		public float attackDistance = 20;

		int remainingBuff = 0;
		int hitDuration;


		public Sword(float X, float Y, double direction, double speed, int attackDmg, int hitDuration) : base(X, Y, direction, speed, 0)
		{
			Depth--;
			IsPersistent = true;
			this.attackDmg = attackDmg;
			this.lifeTimer = 1; // Lifetimer is used for sword distance while attacking
			this.hitDuration = hitDuration;

			Hitbox.Set(5, 5, new(7, 2));

			//prepare sprite for baton
			TextureManager.LoadMTexture("baton", @"Objects\baton.png", new(10, 18));
			Texture = TextureManager.Get("baton");
		}

		public override void OnDraw() // todo: remove this and add texture
		{
			base.OnDraw();
			Hitbox.Draw();
		}

		public override void OnLogic()
		{

			Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

			double swordDirection = Method.PointDirection(EntitySpawner.player.Position, mousePos);

			double hitSpeed = attackDistance / hitDuration;

			if (attacking)
			{
				double horizontalSpeed = Method.LengthDirectionX(hitSpeed, swordDirection);
				double verticalSpeed = Method.LengthDirectionY(hitSpeed, swordDirection);

				X = EntitySpawner.player.X + (float)horizontalSpeed * lifeTimer;
				Y = EntitySpawner.player.Y + (float)verticalSpeed * lifeTimer;

				DrawRotation = swordDirection-lifeTimer;


				if (lifeTimer == hitDuration - 1) // let sword deal damage for one frame then end attack
				{
					projDmg = attackDmg;
					attacking = false;
				}

				lifeTimer++;
			}
			else
			{
				DrawRotation = swordDirection;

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

		// add sword durability
	}
}
