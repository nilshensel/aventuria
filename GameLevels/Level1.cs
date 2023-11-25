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
<<<<<<< HEAD
            GameEntities.Level1Layout level1layout = new GameEntities.Level1Layout();
            new GameEntities.HoleObsticle(level1layout);
=======
            new GameEntities.Level2Layout();
>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492

        }
    }
}
