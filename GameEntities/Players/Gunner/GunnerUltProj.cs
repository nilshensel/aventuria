using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
	internal class GunnerUltProj : Projectile
	{
		static Random Random = new Random();
		double initialDirection;

		public GunnerUltProj(float X, float Y, double Direction, double Speed) : base(X, Y, Direction, Speed) 
		{
			Hitbox.Set(8, 8);
			initialDirection = Direction;
		}

		public override void OnDraw() // todo textrue
		{
			base.OnDraw();
			Hitbox.Draw();
		}

		public override void OnLogic()
		{
			Direction = initialDirection + Random.Next(-40, 40); // works for now

			base.OnLogic();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();

			View.SetScreenshake(10, 30);

			for (int i = -4; i < 4; i++)
			{
				new GunnerProj(X, Y, 40 * i, 5); // todo: increase dmg of these
			}
		}
	}
}
