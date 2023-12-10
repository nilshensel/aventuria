using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.GameEntities;
using Aventuria.Methods;
using Aventuria.Enemies;
using Aventuria.Engine.Methods;

namespace Aventuria.GameLevels
{
    internal class Level1 : Level
    {
         public override void OnStart()
        {
            Level1Layout newLevel1 = new GameEntities.Level1Layout();
            EntitySpawner.spawnPlayer("Level1");
            EntitySpawner.spawnSkeletonWizard("Level1");

            new TestWall(100, 100, 40, 40); // remove this 
        }

    }
}
