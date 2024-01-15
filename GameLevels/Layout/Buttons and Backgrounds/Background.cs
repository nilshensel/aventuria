using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons_and_Backgrounds
{
    internal class Background : Entity
    {
        public Background()
        {

            this.X = - 280;
            this.Y =  - 160;
            TextureManager.LoadMTexture("FrameMenu", @"Objects\Menu\Frame_Menu.png", new Vector2(20, 10), 1);
            Texture = TextureManager.Get("FrameMenu");
        }
    }
}
