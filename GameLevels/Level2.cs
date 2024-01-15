using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameLevels.Layout;
using Aventuria.Items;
using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    public class Level2 : Level
    {
        public override void OnStart()
        {
            Level2Layout level2 = new Level2Layout();
            EntitySpawner.player.PlacePlayer(16 * 14, 16 * 16);
            EntitySpawner.spawnGoblinBomb(level2);
            EntitySpawner.player.hasKey = false;
		}
        public override string ToString() => "Level2";
    }
}
