using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    using Aventuria.GameEntities.Obsticle;
    using Raylib_cs;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Numerics;
    using System.Text;
    using System.Threading.Tasks;
    using global::Aventuria.Engine.Methods;
    using global::Aventuria.TextureManagement;
    using Aventuria.GameLevels;

namespace Aventuria.GameEntities.Obsticle
{
	internal class SavePoint : CollisionObsticle
	{
		private bool saved = false;
		public SavePoint(int X, int Y)
		{
			Hitbox.Set(16, 26);
			this.X = 16 * X;
			this.Y = 16 * Y + 10;
			TextureManager.LoadMTexture("idle", @"Objects\save_point_idle.png", new Vector2(0, 0), 3);
			TextureManager.LoadMTexture("active", @"Objects\save_point_activated.png", new Vector2(0, 0), 3);
			TextureSpeed = 0.03f;
			Texture = TextureManager.Get("idle");
		}
		public override void OnLogic()
		{
			float interactionRange = 40.0f;
			float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
			if ((distance <= interactionRange) && saved == false)
			{
				new ESymbole(X, Y, this, 40f);
				if (Raylib.IsKeyDown(KeyboardKey.KEY_E))
				{

					SoundManager soundManager = new SoundManager("/Sounds/save.wav");
					soundManager.PlaySound(0.1f);
					Texture = TextureManager.Get("active");
					saved = true;
					SaveLoadSystem.SaveFile();
				}
			}

		}
	}
}
