using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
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
        public double playerMovementSpeed;
        public int playerCurrentHP;
        public int playerMaxHP;
        public int playerProjDamage;

		public int currentAmmo;
        public bool hasKey;
        public bool ultimateUp;
        public int remaningUltCooldown;
        public bool healUp;


        // Todo: Enemy and Item Data ... 
        public bool secretDoorDiscovered;
        public bool chestLooted;

        public bool keyLooted;

        public int[] destroyableObsticleHPs;

        // Inventory
        public string[] inventoryItems = new string[3];

		public GameData()
        {
            currentLevel = Defaults.DefaultLevel.ToString();
            playerX = EntitySpawner.player.X;
            playerY = EntitySpawner.player.Y;
            playerCurrentHP = EntitySpawner.player.currentHP;
			playerMaxHP = EntitySpawner.player.maxHP;
            currentAmmo = EntitySpawner.player.currentAmmo;
            hasKey = EntitySpawner.player.hasKey;
            ultimateUp = EntitySpawner.player.ultimateUp;
			remaningUltCooldown = EntitySpawner.player.remainingUltCooldown;
            healUp = EntitySpawner.player.healUp;
            playerMovementSpeed = EntitySpawner.player.movementSpeed;
			playerProjDamage = EntitySpawner.player.attackDmg;

			//chestLooted = EntitySpawner.currentLevelChest.isOpen;

			destroyableObsticleHPs = new int[EntitySpawner.currentLevelDestroyableObsticles.Length];

            for (int i = 0; i < EntitySpawner.currentLevelDestroyableObsticles.Length; i++)
            {
                destroyableObsticleHPs[i] = (int) EntitySpawner.currentLevelDestroyableObsticles[i].CurrentHP;
			}

   //         Items.Items[] items = EntitySpawner.Inventory.GetItems();
   //         for (int i = 0; i < 3; i++)
   //         {
			//	if (items[i] is HealthPack)
   //             {
   //                 inventoryItems[i] = "HealthPack";
			//	}
			//	else if (items[i] is Key)
			//	{
			//		inventoryItems[i] = "Key";
			//	}
			//	else if (items[i] is PowerUpHealth)
			//	{
			//		inventoryItems[i] = "PowerUpHealth";
			//	}
			//	else if (items[i] is PowerUpDamage)
			//	{
			//		inventoryItems[i] = "PowerUpDamage";
			//	}
			//	else if (items[i] is PowerUpSpeed)
			//	{
			//		inventoryItems[i] = "PowerUpSpeed";
			//	}
			//}

		}
    }
}
