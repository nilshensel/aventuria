using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.GameLevels.Layout;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Engine.SaveSystem
{
    public static class SaveLoadSystem
    {
        static string saveFilesDir = "..\\..\\..\\SaveFiles\\";

		public static void DeleteSaveFile()
		{
			File.Delete(saveFilesDir + "testing" + ".bin");
		}

        public static void SaveFile()
        {
            BinaryFormatter formatter = new BinaryFormatter();

			// Save files using time:
            //string fileName = DateTime.Now.ToString("dd-M-yyyy-HH-mm-ss");
            //string path = saveFilesDir+fileName+".bin";

            string path = saveFilesDir+"testing"+".bin"; // this file will be overwritten each time

            FileStream stream = new FileStream(path, FileMode.Create);

            GameData gameData = new GameData();

            formatter.Serialize(stream, gameData);

            stream.Close();
        }

		public static void LoadFile(string path= "..\\..\\..\\SaveFiles\\testing.bin")
        {
            if (File.Exists(path))
            {
                BinaryFormatter formatter = new BinaryFormatter();

                FileStream stream = new FileStream(path, FileMode.Open);

                GameData gameData = formatter.Deserialize(stream) as GameData;

                stream.Close();

                LoadGameData(gameData);
            }
        }

		public static void LoadGameData(GameData gd)
        {
			// Set to saved level
			if (gd.currentLevel == "Level1")
			{
				Defaults.DefaultLevel = new Level1();
				Level.Load(Defaults.DefaultLevel);
			}
			else if (gd.currentLevel == "Level2")
			{
				Defaults.DefaultLevel = new Level2();
				EntitySpawner.player = new Player();
				Level.Load(Defaults.DefaultLevel);
			}
			else if (gd.currentLevel == "BossLevel")
			{
				Defaults.DefaultLevel = new BossLevel();
				EntitySpawner.player = new Player();
				Level.Load(Defaults.DefaultLevel);
			}



			EntitySpawner.player.PlacePlayer(gd.playerX, gd.playerY);

			// set player properties to saved states
			EntitySpawner.player.currentHP = gd.playerCurrentHP;
			EntitySpawner.player.maxHP = gd.playerMaxHP;
			EntitySpawner.player.currentAmmo = gd.currentAmmo;
            EntitySpawner.player.hasKey = gd.hasKey;
			EntitySpawner.player.ultimateUp = gd.ultimateUp;
			EntitySpawner.player.remainingUltCooldown = gd.remaningUltCooldown;
			EntitySpawner.player.healUp = gd.healUp;
			EntitySpawner.player.movementSpeed = gd.playerMovementSpeed;
			EntitySpawner.player.projDamage = gd.playerProjDamage;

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
						EntitySpawner.currentLevelDestroyableObsticles[i].takeDamage(dmgTaken);
					}
				}
			}


			if (gd.chestLooted && gd.currentLevel != "BossLevel") // chest only on level 1 and 2 
			{
				EntitySpawner.currentLevelChest.isOpen = true;
				EntitySpawner.currentLevelChest.itemSpawned = true;

				EntitySpawner.currentLevelChest.TextureFrame = 3.9f;

			}

			if (gd.hasKey) // all enemies are already dead
			{
				List<Entity> enemies = Entity.GetAll(typeof(Enemy));
				foreach (Enemy e in enemies)
				{
					e.Destroy();
				}
			}
		}

	}
}
