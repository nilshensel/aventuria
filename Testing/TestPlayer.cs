using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Testing
{
	internal class TestPlayer : Entity {
		
		int shotCooldown = 0;

		int[] walkSpeed = new int[] {3, 6};

		public TestPlayer() {
			Friction = 1;
			SetHitbox(32,32,true);
		}

		public override void OnLogic()
		{
			if(Raylib.IsKeyDown(KeyboardKey.KEY_ENTER)) Level.Load(new TestLevel());

			//moving
			int rl = Raylib.IsKeyDown(KeyboardKey.KEY_D) - Raylib.IsKeyDown(KeyboardKey.KEY_A);
			int du = Raylib.IsKeyDown(KeyboardKey.KEY_S) - Raylib.IsKeyDown(KeyboardKey.KEY_W);

			if(rl != 0 || du != 0) {
				Direction = Method.PointDirection(0,0,rl,du);
				
				HorizontalSpeed = Method.LengthDirectionX(walkSpeed[Raylib.IsKeyDown(KeyboardKey.KEY_LEFT_SHIFT)], Direction);
				VerticalSpeed = Method.LengthDirectionY(walkSpeed[Raylib.IsKeyDown(KeyboardKey.KEY_LEFT_SHIFT)], Direction);
			}

			//shooting
			if(shotCooldown > 0) shotCooldown--;
			else if(Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT)) {
				TestProjectile proj = new TestProjectile(
					X+16, 
					Y+16, 
					4, 
					(float)Method.PointDirection(X+16, Y+16, Method.GetMouseWorldX(), Method.GetMouseWorldY())
				);

				shotCooldown = 10;
			}
		}

	}
}
