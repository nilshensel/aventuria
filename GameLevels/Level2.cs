using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.Items;
using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    public class Level2 : Level
    {
        public override void OnStart()
        {
            new GameEntities.Level2Layout();
            EntitySpawner.spawnPlayer(16 * 14, 16 * 16);
            EntitySpawner.spawnGoblinBomb(60, 180);
        }

        public override string ToString() => "Level2";

    }
}
