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
            EntitySpawner.spawnPlayer(30 ,30);
            //EntitySpawner.spawnGoblinBomb(60, 180);
            //EntitySpawner.spawnGoblinSword(60, 200);
            EntitySpawner.spawnSkeletonWizard(160, 350);
            EntitySpawner.spawnScryingEye(220 ,350);
        }
    }
}
