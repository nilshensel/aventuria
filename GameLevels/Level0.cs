using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    internal class Level0 : Level
    {
        public override void OnStart()
        {
            new GameEntities.DefaultLevelMaster();

            Player player = new Player();
        }
    }
}
