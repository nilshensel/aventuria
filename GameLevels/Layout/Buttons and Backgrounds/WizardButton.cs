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
    internal class WizardButton : Button
    {

        public WizardButton(float X, float Y)
        {
            this.X = X;
            this.Y = Y;
            Hitbox.Set(125, 134);
            TextureManager.LoadMTexture("WizardButton", @"Objects\Menu\WizardButton1.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("WizardPressedButton", @"Objects\Menu\WizardButton_h1.png", new Vector2(0, 0), 2);
            TextureSpeed = 0.05f;
        }
        public override void BeginDraw()
        {
            if (hoveredButtonIndex == 1)
            {
                Texture = TextureManager.Get("WizardPressedButton");
            }
            else
                Texture = TextureManager.Get("WizardButton");
        }
        public override void ButtonPressedLogic()
        {
            EntitySpawner.Characternr = 0; //changes the character
            Defaults.DefaultLevel = new Level1();
            Level.Load(Defaults.DefaultLevel);
        }
    }
}
