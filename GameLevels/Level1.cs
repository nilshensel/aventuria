using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Methods;
using Aventuria.GameEntities.Enemies;
using Aventuria.Engine.Methods;
using Aventuria.Items;
using Aventuria.GameLevels.Layout;

namespace Aventuria.GameLevels
{
    internal class Level1 : Level
    {
         public override void OnStart()
        {
            new Level1Layout();
            EntitySpawner.spawnPlayer();
            //EntitySpawner.spawnGoblinBomb();
            //EntitySpawner.spawnGoblinSword();
            EntitySpawner.spawnSkeletonWizard();
            EntitySpawner.spawnScryingEye();
        }
    }
}
