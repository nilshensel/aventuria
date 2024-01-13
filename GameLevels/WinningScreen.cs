using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels
{
    internal class WinningScreen : Level
    {
        public override void OnStart()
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
