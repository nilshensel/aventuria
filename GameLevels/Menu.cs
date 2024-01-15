using Aventuria.Engine.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;

namespace Aventuria.GameLevels
{
    public class Menu : Level
    {
        public override void OnStart()
        {
            new StartMenuScreen();
            new StartButton(0, -50);
            new LoadButton(0, 0);
            new ExitButton(0, 50);
        }
    }
}
