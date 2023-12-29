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
using Raylib_cs;
using Aventuria.GameEntities.Obsticle;

namespace Aventuria.GameLevels
{
    internal class Level1 : Level
    {
         public override void OnStart()
        {
            Level1Layout newLevel1 = new GameEntities.Level1Layout();
            EntitySpawner.spawnPlayer(30 ,30);
            EntitySpawner.spawnGoblinBomb(60, 180);
        }

        public override string ToString() => "Level1";
    }
}
