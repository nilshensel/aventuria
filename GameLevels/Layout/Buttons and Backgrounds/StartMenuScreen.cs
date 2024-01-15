using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons_and_Backgrounds
{
    internal class StartMenuScreen : Entity
    {
        public StartMenuScreen()
        {

            this.X = -300;
            this.Y = -170;
            TextureManager.LoadMTexture("Animation", @"Objects\Menu\Start_Screen.png", new Vector2(0, 0), 19);
            TextureManager.LoadMTexture("Loop", @"Objects\Menu\Start_Screen_loop.png", new Vector2(0, 0), 10);
            Texture = TextureManager.Get("Animation");
            TextureSpeed = 0.1f;
            animationEnd = false;
        }
        public override void OnLogic()
        {
            if ((int)TextureFrame == 18)
            {
                Texture = TextureManager.Get("Loop");
            }
        }
    }
}
