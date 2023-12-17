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
    internal class Level2 : Level
    {
        public override void OnStart()
        {
            new GameEntities.Level2Layout();
            EntitySpawner.spawnPlayer("Level2", 50, 50);
            new Items.HealthPack(50, 50);
        }
    }
}
