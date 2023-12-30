using Aventuria.Engine.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace Aventuria.GameLevels
{
    public class Menu : Level
    {
        public override void OnStart()
        {
            new Layout.MenuLayout();
        }
    }
}
