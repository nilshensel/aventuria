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
    internal class WinningScreenLayout : Level
    {
        public WinningScreenLayout()
        {
            View.followEntity = null;
            View.SetTargetPosition(0, 0, true);
            new Background();
            new Text(-150, -60, 1);
            new StartButton(0, 0);
            new ExitButton(0, 50);
        }

    }
}
