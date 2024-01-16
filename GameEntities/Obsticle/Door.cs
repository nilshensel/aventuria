using Aventuria.Collision;
using Aventuria.Engine.Methods;
using Aventuria.Items;
using Aventuria.GameEntities.Obsticle;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.SoundManagement;

namespace Aventuria.GameEntities.Obsticle
{
    internal class Door : CollisionObsticle
    {
        LevelBuilder levelBuilder;
        private int[,] textureMap;
        Level nextLevel;
        private bool open;
        public Door(int X, int Y, LevelBuilder currentLevel, Level nextLevel)
        {
            Hitbox.Set(16, 16);
            this.X = 16 * X;
            this.Y = 16 * Y;
            TextureManager.LoadMTexture("door", @"Objects\door_small.png", new Vector2(0, 0), 2);
            TextureSpeed = 0f;
            Texture = TextureManager.Get("door");
            this.nextLevel = nextLevel;
            levelBuilder = currentLevel;
            textureMap = currentLevel.GetTextureMap();
            open = false;
        }
        public override void OnLogic()
        {
            float interactionRange = 30.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
            if ((distance <= interactionRange) && EntitySpawner.player.hasKey == true)
            {
                EntitySpawner.Inventory.useKey();
                if (EntitySpawner.player.hasKey == true && open == false)
                {
                    SoundManager soundManager = new SoundManager("/Sounds/Door.wav");
                    soundManager.PlaySound(0.1f);
                    Defaults.DefaultLevel = nextLevel;
                    TextureFrame = 1;
                    Texture = TextureManager.Get("door");
                    open = true;
                }
                if (open == true)
                    new ESymbole(X, Y, this, 30f);
            }
            if (open == true && Raylib.IsKeyDown(KeyboardKey.KEY_E))
            {
                Level.Load(nextLevel);
            }
        }
    }
}
