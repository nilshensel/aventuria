using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Engine.SaveSystem
{
    [Serializable] public class GameData
    {
        // Level Data 
        public string currentLevel;

        // Player Data
        public float playerX;
        public float playerY;
        public double playerCurrentHP;
        public int currentAmmo;
        public bool hasKey;
        public bool ultimateUp;
        public bool healUp;

        // Todo: Enemy and Item Data ... 
        public bool secretDoorDiscovered;
        public bool chestLooted;

        public int[] destroyableObsticleHPs;

		public GameData()
        {
            currentLevel = Defaults.DefaultLevel.ToString();
            playerX = EntitySpawner.player.X;
            playerY = EntitySpawner.player.Y;
            playerCurrentHP = EntitySpawner.player.CurrentHP;
            currentAmmo = EntitySpawner.player.CurrentAmmo;
            hasKey = EntitySpawner.player.HasKey;
            ultimateUp = EntitySpawner.player.UltimateUp;
            healUp = EntitySpawner.player.HealUp;

			destroyableObsticleHPs = new int[EntitySpawner.currentLevelDestroyableObsticles.Length];

            for (int i = 0; i < EntitySpawner.currentLevelDestroyableObsticles.Length; i++)
            {
                destroyableObsticleHPs[i] = (int) EntitySpawner.currentLevelDestroyableObsticles[i].CurrentHP;

			}

        }
    }
}
