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
            new Layout.WinningScreenLayout();
        }
    }
}
