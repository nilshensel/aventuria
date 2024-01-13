using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Aventuria.Defaults;


namespace Aventuria.Engine.SoundManagement
{
    public class SoundManager
    {
        public Sound loadSound;
        private string filePath;
        public SoundManager(string fileName)
        {
            filePath = DirectoryString + fileName;
            try { if (!File.Exists(filePath)) throw new FileNotFoundException(); }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"SoundManager: could not load '{fileName}'");
                throw;
            }
            LoadSounds();
            Raylib.SetMasterVolume(1);
        }
        private void LoadSounds()
        {
            loadSound = Raylib.LoadSound(filePath);
        }
        public void PlaySound()
        {
            Raylib.PlaySound(loadSound);
        }
        public void StopSound()
        {
            Raylib.StopSound(loadSound);
        }

        public void UnloadSounds()
        {
            Raylib.UnloadSound(loadSound);
        }
    }
}
