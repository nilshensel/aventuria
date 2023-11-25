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
            GameEntities.Level1Layout level1layout = new GameEntities.Level1Layout();
            new GameEntities.HoleObsticle(level1layout);

        }
    }
}
