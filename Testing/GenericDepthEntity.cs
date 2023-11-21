using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.Testing
{
	internal class GenericDepthEntity : Entity {
		private static int genDepthNum = 0;
		private int id = 0;

		private Color col;

		private Random random = new Random();

		public GenericDepthEntity() {
			//X = -128 + Program.random.Next(16, 257);
			Y = -128 + 48 * genDepthNum;

			Depth = random.Next(1, 11);

			id = genDepthNum;
			genDepthNum++;
			switch(genDepthNum%5) {
				case 0: col = Color.GREEN;
				break;
				case 1: col = Color.BLUE;
				break;
				case 2: col = Color.ORANGE;
				break;
				case 3: col = Color.YELLOW;
				break;
				case 4: col = Color.PURPLE;
				break;
			}

			SetHitbox(32,32,true);
		}

		public override void OnLogic() {
			if(Raylib.CheckCollisionPointRec(new System.Numerics.Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY()), new Rectangle(X, Y, 32, 32))) {
				if(Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_LEFT)) Testing.TestLevel.mouseEnt.Depth = Depth-1;
				if(Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_RIGHT)) Destroy();
			}
		}

		public override void OnDraw() {
			Raylib.DrawRectangle((int)X, (int)Y, 32, 32, col);

			Raylib.DrawText($"{Depth}", (int)X + 48, (int)Y, 20, Color.GRAY);

			DrawHitbox();
		}
	}
}
