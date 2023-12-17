using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;

using Aventuria.Methods;
using Aventuria.TextureManagement;

namespace Aventuria.GameEntities
{
	internal class TestCollider : Entity
	{
		
		public TestCollider() {
			Hitbox.Set(16, 16);

			Random r = new Random();

			X = r.Next(256);
			Y = Entity.Count(typeof(TestCollider)) * 64;;
		}
		
		public override void BeginDraw()
		{
			Color c = Method.EntityCollisionPlace(this, X, Y, typeof(TestEntity)) != null ? Color.YELLOW : Color.WHITE;
			Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, c);

			Hitbox.Draw();
		}

	}
}
