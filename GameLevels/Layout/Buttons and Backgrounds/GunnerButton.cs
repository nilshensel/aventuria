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
    internal class GunnerButton : Button
    {

        public GunnerButton(float X, float Y)
        {
            this.X = X - 50;
            this.Y = Y  ;
            Hitbox.Set(187, 201);
            TextureManager.LoadMTexture("GunnerButton", @"Objects\Menu\GunnerButton.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("GunnerPressedButton", @"Objects\Menu\GunnerButton_h.png", new Vector2(0, 0), 2);
            TextureSpeed = 0.05f;
        }
        public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("GunnerPressedButton");
            }
            else
                Texture = TextureManager.Get("GunnerButton");
        }
        public override void ButtonPressedLogic()
        {

		}
    }
}
