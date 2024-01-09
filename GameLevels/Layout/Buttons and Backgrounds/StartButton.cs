using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons_and_Backgrounds
{
    internal class StartButton : Button
    {

        public StartButton(float X, float Y)
        {
            this.X = X - 50;
            this.Y = Y  ;
            Hitbox.Set(96, 30);
            TextureManager.LoadMTexture("StartButton", @"Objects\Start.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("StartPressedButton", @"Objects\Start_h.png", new Vector2(0, 0), 1);
		}
		public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("StartPressedButton");
            }
            else
                Texture = TextureManager.Get("StartButton");
        }
        public override void ButtonPressedLogic()
        {
			if (EntitySpawner.player != null) // removes old player entity on start of a new game
			{
				EntitySpawner.player.Destroy();
			}

            Defaults.DefaultLevel = new Level1();
			Level.Load(Defaults.DefaultLevel);
			EntitySpawner.spawnPlayer(30, 30);
        }
    }
}
