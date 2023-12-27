using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons
{
    internal class Background : Entity
    {
        public Background()
        {

            this.X = - 65;
            this.Y =  - 45;
            TextureManager.LoadMTexture("FrameMenu", @"Objects\Frame_Menu.png", new Vector2(20, 10), 1);
            Texture = TextureManager.Get("FrameMenu");
        }
    }
}
