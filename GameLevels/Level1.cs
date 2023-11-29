using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.GameEntities;
using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    internal class Level1 : Level
    {
        public override void OnStart()
        {
            new GameEntities.BossLevelLayout();
            Player player = new Player();
        }
    }
}
