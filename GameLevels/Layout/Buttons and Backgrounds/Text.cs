using Aventuria.Collision;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons_and_Backgrounds
{
    internal class Text : Entity
    {
        public Text(float X, float Y, int i)
        {
            this.X = X;
            this.Y = Y;
            Hitbox.Set(96, 30);
            TextureManager.LoadMTexture("DeathText", @"Objects\DeathText.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("WinText", @"Objects\WinText.png", new Vector2(0, 0), 1);
            switch(i)
            {
                case 0:
                    Texture = TextureManager.Get("DeathText");
                    break;
                case 1:
                    Texture = TextureManager.Get("WinText");
                    break;
                default:
                    // Handle cases other than 0 and 1, if needed
                    break;
            }
        }
    }
}
