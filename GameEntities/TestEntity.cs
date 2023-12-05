using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Numerics;

using Raylib_cs;

using Aventuria.Methods;
using Aventuria.TextureManagement;

namespace Aventuria.GameEntities
{
	internal class TestEntity : Entity
	{
		public TestEntity() {
			TextureManager.LoadMTexture("testWizard", @"Objects\wizard_idle_strip2.png", new Vector2(16, 16), 2);
			MTexture = TextureManager.Get("testWizard");

			Console.WriteLine(Defaults.DirectoryString);

			TextureManager.LoadMTexture("wand", @"Objects\wand.png", new Vector2(7,7));
			
			Hitbox = new EntityHitbox(32, 32, new Vector2(16, 16));

			Friction = 1;
		}


		public override void OnLogic()
		{
			int rl = Raylib.IsKeyDown(KeyboardKey.KEY_D) - Raylib.IsKeyDown(KeyboardKey.KEY_A);
			int du = Raylib.IsKeyDown(KeyboardKey.KEY_S) - Raylib.IsKeyDown(KeyboardKey.KEY_W);

			if(rl != 0 || du != 0) {
				Direction = Method.PointDirection(0, 0, rl, du);
				Speed = 4;
			}

			if(HorizontalSpeed != 0) DrawXScale = (int)HorizontalSpeed;

			rl = Raylib.IsKeyDown(KeyboardKey.KEY_RIGHT) - Raylib.IsKeyDown(KeyboardKey.KEY_LEFT);
			DrawRotation -= rl;

			du = Raylib.IsKeyDown(KeyboardKey.KEY_DOWN) - Raylib.IsKeyDown(KeyboardKey.KEY_UP);
			DrawYScale = du;
		}

		public override void BeginDraw()
		{
			Hitbox.Draw();

			double wandDir = Method.PointDirection(X, Y, Method.GetMouseWorldX(), Method.GetMouseWorldY());
			double Xpos = X + Method.LengthDirectionX(48, wandDir);
			double Ypos = Y + Method.LengthDirectionY(48, wandDir);

			TextureManager.DrawMTextureExt(TextureManager.Get("wand"), 0, (int)Xpos, (int)Ypos, 1, 1, (float)wandDir, Color.WHITE);
		}
	}
}
