using Aventuria.Engine.Methods;
using Aventuria.Engine.SaveSystem;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class PauseButton : Entity
    {
        private int MarginLeft;
        private int MarginTop;

        private ManagedTexture button = TextureManager.LoadMTexture("button_pause", @"Objects\UI\button_pause.png");

        public PauseButton(int X, int Y)
        {
            MarginLeft = Defaults.WindowWidth - X - button.Width;
            MarginTop = Y;
        }

        public override void OnGUI()
        {
            TextureManager.DrawMTexture(button, 0, MarginLeft, MarginTop);
        }

        public override void OnLogic()
        {
            if (Raylib.IsKeyDown(KeyboardKey.KEY_P))
            {
                SaveLoadSystem.SaveFile(false);
                Defaults.DefaultLevel = new PauseScreen();
                Level.Load(Defaults.DefaultLevel);
                EntitySpawner.player.Destroy();
            }
        }
    }
}
