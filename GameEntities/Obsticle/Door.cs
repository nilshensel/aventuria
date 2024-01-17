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
			Depth = 9998;

            Hitbox.Set(16, 16);
            this.X = 16 * X;
            this.Y = 16 * Y;
            Texture = TextureManager.LoadMTexture("door", @"Objects\door_small.png", new Vector2(3, 2), 2);
			TextureSpeed = 0f;
            this.nextLevel = nextLevel;
            levelBuilder = currentLevel;
            textureMap = currentLevel.GetTextureMap();
            open = false;
        }
        public override void OnLogic()
        {
            float interactionRange = 30.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
            if ((distance <= interactionRange))
            {
                if (EntitySpawner.player.hasKey == true && open == false)
                {
                    SoundManager soundManager = new SoundManager("/Sounds/Door.wav");
                    soundManager.PlaySound(0.1f);
                    Defaults.DefaultLevel = nextLevel;
                    TextureFrame = 1;
                    Texture = TextureManager.Get("door");
                    EntitySpawner.player.hasKey = false;
                    open = true;
                }
                if (open == true)
                {
                    ESymbole eSymbole = new ESymbole(X, Y, this, 30f);
                    if (Raylib.IsKeyDown(KeyboardKey.KEY_E))
                    {
                        Level.Load(nextLevel);
                        eSymbole.Destroy();
                    }
                }
            }
        }
    }
}
