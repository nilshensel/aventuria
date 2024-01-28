using Aventuria.Methods;
using System;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.TextureManagement;

namespace Aventuria.GameEntities.Players
{
	internal class MeleeUltProj : Projectile
	{
		Melee m;
		double distanceToPlayer = 20;
		double ultSpeed = 1;
		float horDir;
		float vertDir;

		public MeleeUltProj(Melee m, double direction, int dmg) : base(0, 0, direction, 0, dmg)
		{
			this.m = m;
			this.lifeTimer = 180;

			Hitbox.Set(3, 3, new(4, 4));

			Texture = TextureManager.LoadMTexture("MeleeUlt", @"Objects\projectiles\projectile_red.png", new Vector2(4, 4), 1);
		}

		public Vector2 FuturePos()
		{
			float X = m.X + (float)Method.LengthDirectionX(distanceToPlayer, Direction);
			float Y = m.Y + (float)Method.LengthDirectionY(distanceToPlayer, Direction);

			return new Vector2(X, Y);
		}

		public override void BeginLogic()
		{
			horDir = (float)Method.LengthDirectionX(distanceToPlayer, Direction);
			vertDir = (float)Method.LengthDirectionY(distanceToPlayer, Direction);

			X = m.X + horDir;
			Y = m.Y + vertDir;

			double newDir = Method.PointDirection(Position, FuturePos());

			// add horizontal and vertical speed
			X += (float)Method.LengthDirectionX(ultSpeed, newDir);
			Y += (float)Method.LengthDirectionY(ultSpeed, newDir);


			// Ring offset
			X -= 4;
			Y -= 3;
		}

		public override void OnLogic()
		{
			Direction += 5;

			if (lifeTimer > 0) lifeTimer--;
			else Destroy();
		}
	}
}
