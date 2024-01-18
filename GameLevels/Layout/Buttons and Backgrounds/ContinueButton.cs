using Aventuria.Engine.Methods;
using Aventuria.Engine.SaveSystem;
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
    internal class ContinueButton : Button
    {

        public ContinueButton(float X, float Y)
        {
            this.X = X - 50;
            this.Y = Y;
            Hitbox.Set(96, 30);
            TextureManager.LoadMTexture("ContinueButton", @"Objects\Menu\Continue.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("ContinuePressedButton", @"Objects\Menu\Continue_h.png", new Vector2(0, 0), 1);
        }
        public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("ContinueButton");
            }
            else
                Texture = TextureManager.Get("ContinuePressedButton");
        }
        public override void ButtonPressedLogic()
        {
            SaveLoadSystem.LoadFile(false);
            SaveLoadSystem.DeleteSaveFile(false);
        }
    }
}
