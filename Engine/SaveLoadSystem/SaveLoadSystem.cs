using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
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

                LevelBuilder lb = new LevelBuilder();
                if (gameData.currentLevel == "Level1") {
                    Defaults.DefaultLevel = new Level1();
                }                
                else if (gameData.currentLevel == "Level2") {
                    Defaults.DefaultLevel = new Level2();
                }
                else if (gameData.currentLevel == "BossLevel") {
                    Defaults.DefaultLevel = new BossLevel();
                }

                Level.Load(Defaults.DefaultLevel);

                EntitySpawner.player.X = gameData.playerX;
                EntitySpawner.player.Y = gameData.playerY;
                EntitySpawner.player.CurrentHP = gameData.playerCurrentHP;
                EntitySpawner.player.CurrentAmmo = gameData.currentAmmo;
                EntitySpawner.player.HasKey = gameData.hasKey;
                EntitySpawner.player.UltimateUp = gameData.ultimateUp;
                EntitySpawner.player.HealUp = gameData.healUp;

                return true;
            }
            return false;
        }
    }
}
