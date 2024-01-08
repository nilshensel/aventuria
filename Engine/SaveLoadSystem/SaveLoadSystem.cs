using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.GameLevels.Layout;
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

        public static void SaveFile()
        {
            BinaryFormatter formatter = new BinaryFormatter();

			// Save files using time:
			
            //string fileName = DateTime.Now.ToString("dd-M-yyyy-HH-mm-ss");
            //string path = saveFilesDir+fileName+".bin";

            string path = saveFilesDir+"testing"+".bin";

            FileStream stream = new FileStream(path, FileMode.Create);

            GameData gameData = new GameData();

            formatter.Serialize(stream, gameData);

            stream.Close();
        }

		public static bool LoadFile(string path= "..\\..\\..\\SaveFiles\\testing.bin")
        {
            if (File.Exists(path))
            {
                BinaryFormatter formatter = new BinaryFormatter();

                FileStream stream = new FileStream(path, FileMode.Open);

                GameData gameData = formatter.Deserialize(stream) as GameData;

                stream.Close();

                LoadGameData(gameData);

                return true;
            }
            return false;
        }

		public static void LoadGameData(GameData gd)
        {
			if (EntitySpawner.player != null) 
			{
				EntitySpawner.player.Destroy(); // remove old player entity
			}

			// Set to saved level
			if (gd.currentLevel == "Level1")
			{
				Defaults.DefaultLevel = new Level1();
			}
			else if (gd.currentLevel == "Level2")
			{
				Defaults.DefaultLevel = new Level2();
			}
			else if (gd.currentLevel == "BossLevel")
			{
				Defaults.DefaultLevel = new BossLevel();
			}

			EntitySpawner.player = new Player();

			Level.Load(Defaults.DefaultLevel);
			EntitySpawner.player.PlacePlayer(gd.playerX, gd.playerY);

			// set player properties to saved states
			EntitySpawner.player.CurrentHP = gd.playerCurrentHP;
			EntitySpawner.player.CurrentAmmo = gd.currentAmmo;
			EntitySpawner.player.HasKey = gd.hasKey;
			EntitySpawner.player.UltimateUp = gd.ultimateUp;
			EntitySpawner.player.HealUp = gd.healUp;
		}

	}
}
