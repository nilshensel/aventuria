using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Numerics;

using Raylib_cs;

using Aventuria.Methods;
using Aventuria.TextureManagement;
using Aventuria.GameEntities;

namespace Aventuria.GameEntities
{
	internal class TestEntity : Entity
	{
		public TestEntity() {
			//textures
			TextureManager.LoadMTexture("gobbomb_idle", @"Objects\enemies\goblinbomb\gobbomb_idle.png", new Vector2(14, 12), 2);
			TextureManager.LoadMTexture("gobbomb_run", @"Objects\enemies\goblinbomb\gobbomb_run.png", new Vector2(14, 12), 6);
			
			TextureManager.LoadMTexture("wand", @"Objects\wand.png", new Vector2(6,4));

			Texture = TextureManager.Get("gobbomb_idle");
			TextureSpeed = 0.25f;
			
			//hitbox
			Hitbox.Set(16, 13, new Vector2(8, 5));

			//movement
			Friction = 1;

			View.followEntity = this;
		}

		private readonly double runSpeed = 4;

		private readonly double weaponDistance = 16;

		public override void OnLogic()
		{
			if(Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_LEFT)) View.SetScreenshake(10,20);

			int rl = Raylib.IsKeyDown(KeyboardKey.KEY_D) - Raylib.IsKeyDown(KeyboardKey.KEY_A);
			int du = Raylib.IsKeyDown(KeyboardKey.KEY_S) - Raylib.IsKeyDown(KeyboardKey.KEY_W);

			if(rl != 0 || du != 0) {
				Direction = Method.PointDirection(0, 0, rl, du);
				Speed = runSpeed;
			}


			if(Speed > 0) {
				Texture = TextureManager.Get("gobbomb_run");
				TextureSpeed = 0.25f;
			}
			else {
				Texture = TextureManager.Get("gobbomb_idle");
				TextureSpeed = 0.05f;
			}

			if(Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);

			rl = Raylib.IsKeyDown(KeyboardKey.KEY_RIGHT) - Raylib.IsKeyDown(KeyboardKey.KEY_LEFT);
			DrawRotation -= rl;

			du = Raylib.IsKeyDown(KeyboardKey.KEY_DOWN) - Raylib.IsKeyDown(KeyboardKey.KEY_UP);
			if(du != 0) YScale = du;
		}

		public override void BeginDraw()
		{
			Hitbox.Draw();

			double wandDir = Method.PointDirection(X, Y, Method.GetMouseWorldX(), Method.GetMouseWorldY());
			double Xpos = X + Method.LengthDirectionX(weaponDistance, wandDir);
			double Ypos = Y + Method.LengthDirectionY(weaponDistance, wandDir);

			TextureManager.DrawMTextureExt(TextureManager.Get("wand"), 0, (int)Xpos, (int)Ypos, 1, YScale*XScale, (float)wandDir, Color.WHITE);
			

			bool check = Method.EntityCollisionLine(Position, Method.GetMouseWorldPosition(), typeof(Obsticle.CollisionObsticle)) != null;
			Raylib.DrawLine((int)X, (int)Y, (int)Method.GetMouseWorldX(), (int)Method.GetMouseWorldY(), check ? Color.RED : Color.BLUE);
		}
	}
}
