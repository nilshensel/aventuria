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
    internal class ExitButton : Button
    {
        public ExitButton(float X, float Y)
        {

            this.X = X - 50;
            this.Y = Y;
            Hitbox.Set(96, 30);
            SetHitbox(Hitbox.Rect);
            TextureManager.LoadMTexture("ExitButton", @"Objects\Exit.png", new Vector2(1, 1), 1);
            TextureManager.LoadMTexture("ExitPressedButton", @"Objects\Exit_h.png", new Vector2(0, 0), 1);

        }

        public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("ExitPressedButton");
            }
            else
                Texture = TextureManager.Get("ExitButton");
        }
        public override void ButtonPressedLogic()
        {
            Raylib.CloseWindow();
        }
    }
}
