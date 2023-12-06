using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;

using Aventuria.Methods;

namespace Aventuria.GameEntities
{
	internal class TestCollider : Entity
	{
		
		public TestCollider() {
			Hitbox = new EntityHitbox(32, 32);

			Random r = new Random();

			X = r.Next(256);
			Y = r.Next(256);

		}
		
		public override void BeginDraw()
		{
			Color c = Method.EntityCollisionPlace(this, X, Y, typeof(TestEntity)) != null ? Color.YELLOW : Color.WHITE;

			Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, c);
		}

	}
}
