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
    internal class RestartButton : Button
    {

        public RestartButton(float X, float Y)
        {
            this.X = X - 50;
            this.Y = Y;
            Hitbox.Set(96, 30);
            TextureManager.LoadMTexture("RestartButton", @"Objects\Menu\Restart.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("RestartPressedButton", @"Objects\Menu\Restart_h.png", new Vector2(0, 0), 1);
        }
        public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("RestartPressedButton");
            }
            else
                Texture = TextureManager.Get("RestartButton");
        }
        public override void ButtonPressedLogic()
        {
            Defaults.DefaultLevel = new CharacterSelection();
            Level.Load(Defaults.DefaultLevel);
        }
    }
}
