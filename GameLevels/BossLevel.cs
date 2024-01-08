using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    internal class BossLevel : Level
    {
        public override void OnStart()
        {
            new Layout.BossLevelLayout();
            EntitySpawner.player.PlacePlayer(16 * 15, 16 * 3);
            EntitySpawner.spawnGoblinSword(20, 130);
        }

        public override string ToString() => "BossLevel";

    }
}
