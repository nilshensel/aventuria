using Aventuria.GameLevels.Layout.Buttons;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout
{
    internal class DeathScreenLayout : Level
    {
        public DeathScreenLayout()
        {
            View.SetTargetPosition(0, 0, true);
            //new Background();
            new StartButton(0, 0);
            new ExitButton(0, 50);
        }

    }
}
