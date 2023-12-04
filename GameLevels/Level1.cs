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
            new GameEntities.Level1Layout();
            EntitySpawner.spawnPlayer("Level1");
            EntitySpawner.spawnGoblinBomb("Level1");
            EntitySpawner.spawnGoblinSword("Level1");
            EntitySpawner.spawnNecromacer("Level1");
            EntitySpawner.spawnScryingEye("Level1");
            EntitySpawner.spawnSkeletonWizard("Level1");
        }

    }
}
