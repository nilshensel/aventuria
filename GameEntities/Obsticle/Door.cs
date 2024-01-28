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
        private Level nextLevel;
        private bool open;
        public Door(int X, int Y, Level nextLevel)
        {
			Depth = 9998;
            Hitbox.Set(16, 16);
            this.X = 16 * X;
            this.Y = 16 * Y;
            Texture = TextureManager.LoadMTexture("door", @"Objects\props\door_small.png", new Vector2(3, 2), 2);
			TextureSpeed = 0f;
            this.nextLevel = nextLevel;
            open = false;
        }
        public override void OnLogic()
        {
            float interactionRange = 30.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
            if ((distance <= interactionRange))
            {
                if (EntitySpawner.player.hasKey == true && open == false) // only if player has key the door opens
                {
                    SoundManager soundManager = new SoundManager("/Sounds/Door.wav");
                    soundManager.PlaySound(0.1f);
                    Defaults.DefaultLevel = nextLevel;
                    TextureFrame = 1;
                    Texture = TextureManager.Get("door");
                    EntitySpawner.player.hasKey = false;
                    open = true;
                }
                if (open == true) // if player comes near the open door the ESymbole gets displayed
                {
                    ESymbole eSymbole = new ESymbole(X, Y, this, 30f);
                    if (Raylib.IsKeyDown(KeyboardKey.KEY_E)) // if player presses E the next Level gets loaded
                    {
                        Level.Load(nextLevel);
                        eSymbole.Destroy();
                    }
                }
            }
        }
    }
}
