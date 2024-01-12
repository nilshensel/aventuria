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
			Level1Layout level1 = new Level1Layout();
            EntitySpawner.spawnPlayer(level1);
            EntitySpawner.spawnSkeletonWizard(level1);
            EntitySpawner.spawnScryingEye(level1);
            EntitySpawner.spawnGoblinSword(level1);
        }
		public override string ToString() => "Level1";
    }
}
