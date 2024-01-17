using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameLevels.Layout;
using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    internal class BossLevel : Level
    {
        public override void OnStart()
        {
            BossLevelLayout bosslevel = new BossLevelLayout();
            EntitySpawner.player.PlacePlayer(16 * 15, 16 * 3);
            EntitySpawner.spawnNecromacer(bosslevel);
            EntitySpawner.spawnScryingEye(bosslevel);
            EntitySpawner.spawnScryingEye(bosslevel);
        }

        public override string ToString() => "BossLevel";

    }
}
