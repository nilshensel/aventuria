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
    internal class MeeleButton : Button
    {

        public MeeleButton(float X, float Y)
        {
            this.X = X;
            this.Y = Y;
            Hitbox.Set(125, 134);
            TextureManager.LoadMTexture("MeeleButton", @"Objects\Menu\MeeleButton.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("MeelePressedButton", @"Objects\Menu\MeeleButton_h1.png", new Vector2(0, 0), 2);
            TextureSpeed = 0.05f;
        }
        public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("MeelePressedButton");
            }
            else
                Texture = TextureManager.Get("MeeleButton");
        }
        public override void ButtonPressedLogic()
        {
            EntitySpawner.Characternr = 2; //changes the character
            Defaults.DefaultLevel = new Level1();
            Level.Load(Defaults.DefaultLevel);
        }
    }
}
