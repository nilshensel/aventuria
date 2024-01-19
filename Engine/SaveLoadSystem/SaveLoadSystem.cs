using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.GameLevels.Layout;
using Aventuria.GameLevels.Layout.Interface;
using Aventuria.Items;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using Aventuria.GameEntities.Players;

namespace Aventuria.Engine.SaveSystem
{
	public static class SaveLoadSystem
	{
		static string saveFilePath = "..\\..\\..\\savefile.bin";

        public static void SetFilePath(bool permanent)
        {
            if (permanent)
            {
                saveFilePath = "..\\..\\..\\savefile.bin";
            }
            else
            {
                saveFilePath = "..\\..\\..\\tempsavefile.bin";
            }
        }

        public static void DeleteSaveFile(bool permanent = true)
        {
            SetFilePath(permanent);
            File.Delete(saveFilePath);
		}

		public static void SaveFile(bool permanent = true)
		{
			SetFilePath(permanent);

			BinaryFormatter formatter = new BinaryFormatter();

			FileStream stream = new FileStream(saveFilePath, FileMode.Create);

			GameData gameData = new GameData();

			formatter.Serialize(stream, gameData);

			stream.Close();
		}

		public static void LoadFile(bool permanent = true)
        {
            SetFilePath(permanent);

            if (File.Exists(saveFilePath))
			{
				BinaryFormatter formatter = new BinaryFormatter();

				FileStream stream = new FileStream(saveFilePath, FileMode.Open);

				GameData gameData = formatter.Deserialize(stream) as GameData;

				stream.Close();

				LoadGameData(gameData);
			}
		}

		public static void LoadGameData(GameData gd)
		{
			EntitySpawner.Characternr = gd.playerSelection;

			// Set to saved level
			if (gd.currentLevel == "Level1")
			{
				Defaults.DefaultLevel = new Level1();
			}
			else if (gd.currentLevel == "Level2")
			{
				EntitySpawner.spawnPlayer();
				Defaults.DefaultLevel = new Level2();
			}
			else if (gd.currentLevel == "BossLevel")
			{
				EntitySpawner.spawnPlayer();
				Defaults.DefaultLevel = new BossLevel();
			}

			Level.Load(Defaults.DefaultLevel);

			EntitySpawner.player.PlacePlayer(gd.playerX, gd.playerY);

			// set player properties to saved states
			EntitySpawner.player.currentHP = gd.playerCurrentHP;
			EntitySpawner.player.maxHP = gd.playerMaxHP;
			EntitySpawner.player.currentAmmo = gd.currentAmmo;
			EntitySpawner.player.hasKey = gd.hasKey;
			EntitySpawner.player.ultimateUp = gd.ultimateUp;
			EntitySpawner.player.remainingUltCooldown = gd.remaningUltCooldown;
			EntitySpawner.player.remainingDashCooldown = gd.remaningDashCooldown;
			EntitySpawner.player.healUp = gd.healUp;
			EntitySpawner.player.movementSpeed = gd.playerMovementSpeed;
			EntitySpawner.player.attackDmg = gd.playerProjDamage;

			for (int i = 0; i < gd.destroyableObsticleHPs.Length; i++) 
			{
				if (EntitySpawner.currentLevelDestroyableObsticles?[i] != null)
				{
					DestroyableObsticle obs = EntitySpawner.currentLevelDestroyableObsticles[i];
					double dmgTaken = obs.MaxHP - gd.destroyableObsticleHPs[i];

					if (dmgTaken >= obs.MaxHP && obs is not SecretDoor) // if barrel is dead destroy its entity
					{
						obs.Destroy();
					}
					else
					{
						EntitySpawner.currentLevelDestroyableObsticles[i].takeDamage(dmgTaken); // this also spawns the secret room by destryoign the secreot door 
					}
				}
			}

			if (EntitySpawner.player.hasKey) // all enemies are already dead 
			{
				List<Entity> enemies = Entity.GetAll(typeof(Enemy));
				foreach (Enemy e in enemies)
				{
					e.Destroy();
				}
			}
			else
			{
				// Load Enemies
				int ind = 0;
				foreach (Enemy e in EntitySpawner.currentlvlEnemies) // this should have the same enemies loaded by the current level
				{
					if (gd.enemyHP[ind] <= 0) // Enemy already dead // todo bugfix: player used key on door and then pauses
					{
						e.Destroy();
						//e.takeDamage(e.MaxHP);
					}
					else // enemy 
					{
						double dmgTaken = e.MaxHP - gd.enemyHP[ind];
						e.takeDamage(dmgTaken);
						e.X = gd.enemyPos[ind, 0];
						e.Y = gd.enemyPos[ind, 1];
					}
					ind++;
				}
			}

			if (gd.chestLooted)
			{
				EntitySpawner.currentLevelChest.itemSpawned = true;
				EntitySpawner.currentLevelChest.isOpen = true;
				EntitySpawner.currentLevelChest.TextureFrame = 3.9f;
			}

			if(EntitySpawner.currentSavePoint != null)
            {
                EntitySpawner.currentSavePoint.saved = true; // this disables saving on the same level after loading game file
                EntitySpawner.currentSavePoint.Texture = TextureManager.Get("active");

            }


			// Load Inventory
			EntitySpawner.Inventory.clearInventory();

			if (EntitySpawner.player.hasKey)
			{
				Key temp = new Key(0, 0);
				EntitySpawner.Inventory.addItem(temp);
				temp.Destroy();
			}

			for (int i = 0; i < 3; i++)
			{
				if (gd.inventoryItems[i] == nameof(HealthPack))
				{
					HealthPack temp = new HealthPack(0, 0);
					EntitySpawner.Inventory.addItem(temp);
					temp.Destroy();
				}
				else if (gd.inventoryItems[i] == nameof(PowerUpHealth))
				{
					PowerUpHealth temp = new PowerUpHealth(0, 0);
					EntitySpawner.Inventory.addItem(temp);
					temp.Destroy();
				}
				else if (gd.inventoryItems[i] == nameof(PowerUpDamage))
				{
					PowerUpDamage temp = new PowerUpDamage(0, 0);
					EntitySpawner.Inventory.addItem(temp);
					temp.Destroy();
				}
				else if (gd.inventoryItems[i] == nameof(PowerUpSpeed))
				{
					PowerUpSpeed temp = new PowerUpSpeed(0, 0);
					EntitySpawner.Inventory.addItem(temp);
					temp.Destroy();
				}
			}
		}
	}
}
