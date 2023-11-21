using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.Testing
{
	internal class MouseDepthEntity : Entity {
		
		public MouseDepthEntity() {
			SetHitbox(32, 32, true);
		}

		public override void OnLogic() {
			if(Raylib.IsKeyPressed(KeyboardKey.KEY_KP_ADD)) Depth++;
			if(Raylib.IsKeyPressed(KeyboardKey.KEY_KP_SUBTRACT)) Depth--;

			X = (float)Method.GetMouseWorldX()-16;
			Y = (float)Method.GetMouseWorldY()-16;
		}

		public override void OnDraw() {
			Raylib.DrawCircle((int)X+16, (int)Y+16, 16, Collision.EntityCollision(this, typeof(GenericDepthEntity)) != null ? Color.LIME : Color.RED);

			DrawHitbox();
		}

		public override void BeginGUI() {
			Raylib.DrawText($"Current Depth: {Depth}", 16, 16, 20, Color.BLACK);
			Raylib.DrawText("Left click on a\nsquare to change\nthe circle's depth", 16, 64, 20, Color.GRAY);
		}
	}
}
