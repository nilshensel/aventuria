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

namespace Aventuria.GameEntities.Obsticle
{
    internal class Door : CollisionObsticle
    {
        LevelBuilder levelBuilder;
        private int[,] textureMap;
        private Walls walls;
        Level nextLevel;
        public Door(int X, int Y, LevelBuilder currentLevel, Level nextLevel)
        {
            Hitbox.Set(32, 32);
            this.X = 16 * X;
            this.Y = 16 * Y;
            TextureManager.LoadMTexture("door", @"Objects\door.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("door_open", @"Objects\door_open.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("door");
            this.nextLevel = nextLevel;
            levelBuilder = currentLevel;
            textureMap = currentLevel.GetTextureMap();
        }
        public override void OnLogic()
        {
            bool open = false;
            float interactionRange = 50.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
            if ((distance <= interactionRange) && EntitySpawner.player.hasKey == true)
            {
                Defaults.DefaultLevel = nextLevel;
                Texture = TextureManager.Get("door_open");
                open = true;

            }
            if (open == true && Raylib.IsKeyDown(KeyboardKey.KEY_E))
            {
                Level.Load(nextLevel);
            }
        }
    }
}
