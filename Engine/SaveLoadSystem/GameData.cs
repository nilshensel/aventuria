using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameEntities.Players;
using Aventuria.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Engine.SaveSystem
{
    [Serializable] public class GameData
    {
        // Level Data 
        public string currentLevel;

		// Player Data
		public int playerSelection;
        public float playerX;
        public float playerY;
        public double playerMovementSpeed;
        public int playerCurrentHP;
        public int playerMaxHP;
        public int playerProjDamage;

		public int currentAmmo;
        public bool hasKey;
        public bool ultimateUp;
        public int remaningUltCooldown;
        public int remaningDashCooldown;
        public bool healUp;

        public bool chestLooted;

        public int[] destroyableObsticleHPs;

        // Inventory
        public string[] inventoryItems = new string[3];

        public int[] enemyHP;
        public int[,] enemyPos;

		public GameData()
        {
			playerSelection = EntitySpawner.Characternr;
			currentLevel = Defaults.DefaultLevel.ToString();
            playerX = EntitySpawner.player.X;
            playerY = EntitySpawner.player.Y; 

            playerCurrentHP = EntitySpawner.player.currentHP;
			playerMaxHP = EntitySpawner.player.maxHP;

            currentAmmo = EntitySpawner.player.currentAmmo;
            hasKey = EntitySpawner.player.hasKey;
            ultimateUp = EntitySpawner.player.ultimateUp;
			remaningUltCooldown = EntitySpawner.player.remainingUltCooldown;
			remaningDashCooldown = EntitySpawner.player.remainingDashCooldown;

            healUp = EntitySpawner.player.healUp;

            playerMovementSpeed = EntitySpawner.player.movementSpeed;
			playerProjDamage = EntitySpawner.player.attackDmg;

			destroyableObsticleHPs = new int[EntitySpawner.currentLevelDestroyableObsticles.Length];

            for (int i = 0; i < EntitySpawner.currentLevelDestroyableObsticles.Length; i++)
            {
                destroyableObsticleHPs[i] = (int) EntitySpawner.currentLevelDestroyableObsticles[i].CurrentHP;
			}

            if(EntitySpawner.currentLevelChest != null)
            {
                chestLooted = EntitySpawner.currentLevelChest.isOpen;
            }
            else
            {
                chestLooted = false;
            }

			Items.Items[] items = EntitySpawner.Inventory.GetInventoryItems;

            for (int i = 0; i < 3; i++)
            {
                if (items[i+1] is HealthPack)
                {
                    inventoryItems[i] = nameof(HealthPack);
                }
                else if (items[i+1] is PowerUpHealth)
                {
                    inventoryItems[i] = nameof(PowerUpHealth);
                }
                else if (items[i+1] is PowerUpDamage)
                {
                    inventoryItems[i] = nameof(PowerUpDamage);
                }
                else if (items[i+1] is PowerUpSpeed)
                {
                    inventoryItems[i] = nameof(PowerUpSpeed);
                }
            }

            // Store Enemy HP and Pos

            enemyHP = new int[EntitySpawner.currentlvlEnemies.Count];

            int c = 0;
            foreach (Enemy e in EntitySpawner.currentlvlEnemies)
            {
                enemyHP[c++] = (int) e.CurrentHP;
            }

			enemyPos = new int[EntitySpawner.currentlvlEnemies.Count, 2];
			int k = 0;
			foreach (Enemy e in EntitySpawner.currentlvlEnemies)
			{
				enemyPos[k, 0] = (int)e.X;
				enemyPos[k, 1] = (int)e.Y;
                k++;
                
			}

		}

	}
}
