using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons
{
    internal class StartButton : Button
    {
        public StartButton(float X, float Y)
        {
            this.X = X - 50;
            this.Y = Y  ;
            Hitbox.Set(96, 30);
            SetHitbox(Hitbox.Rect);
            TextureManager.LoadMTexture("StartButton", @"Objects\Start.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("StartPressedButton", @"Objects\Start_h.png", new Vector2(0, 0), 1);
            Console.WriteLine(this.X);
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
            Level.Load(new Level1());
        }
    }
}
