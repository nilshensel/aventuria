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
        private Sound loadSound;
        private Music loadMusic;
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
        }
        private void LoadSounds()
        {
            loadSound = Raylib.LoadSound(filePath);
        }
        public void PlaySound(float i)
        {
            SetVolume(i);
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
        public void SetVolume(float i)
        {
            Raylib.SetSoundVolume(loadSound, i);
        }
    }
}
