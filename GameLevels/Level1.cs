using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.GameEntities;
using Aventuria.Methods;
using Aventuria.GameEntities.Enemies;
using Aventuria.Engine.Methods;
using Aventuria.Items;

namespace Aventuria.GameLevels
{
    internal class Level1 : Level
    {
         public override void OnStart()
        {
            Level1Layout newLevel1 = new GameEntities.Level1Layout();
            EntitySpawner.spawnPlayer("Level1", 30 ,30);
            EntitySpawner.spawnGoblinSword("Level1");
            EntitySpawner.spawnGoblinBomb("Level1");
            new Key(16 * 11, 16 * 14);

        }
    }
}
