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
		public override void OnLogic() {
			if(Raylib.IsKeyPressed(KeyboardKey.KEY_KP_ADD)) Depth++;
			if(Raylib.IsKeyPressed(KeyboardKey.KEY_KP_SUBTRACT)) Depth--;

			X = (float)Method.GetMouseWorldX();
			Y = (float)Method.GetMouseWorldY();
		}

		public override void OnDraw() {
			Raylib.DrawCircle((int)X, (int)Y, 16, Color.PINK);
		}

		public override void BeginGUI() {
			Raylib.DrawText($"Current Depth: {Depth}", 16, 16, 20, Color.BLACK);
			Raylib.DrawText("Left click on a\nsquare to change\nthe circle's depth", 16, 64, 20, Color.GRAY);
		}
	}
}
