using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout
{
    internal class MenuLayout : Level
    {
        public MenuLayout()
        {
            new Background();
            new StartButton(0, -50);
            new LoadButton(0, 0);
            new ExitButton(0, 50);

        }

    }
}
