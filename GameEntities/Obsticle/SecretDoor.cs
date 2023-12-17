using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    internal class SecretDoor : Enemies.Enemy
    {
        LevelBuilder levelBuilder;
        public SecretDoor(float x, float y, LevelBuilder level) : base()
        {
            X = 16 * x;
            Y = 16 * y;
            Hitbox.Set(16, 16);
            MaxHP = 0;
            CurrentHP = MaxHP;
            levelBuilder = level;
            TextureManager.LoadMTexture("wall_hole", @"Objects\wall_hole.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("wall_hole");
            takeDamage(10);
        }

            public override void takeDamage(double amount)
            {
                CurrentHP -= amount;
                if (CurrentHP <= 0)
                {
                    Destroy();
                    levelBuilder.GenerateSecretRoom();
                    
                }
            }
        }
    }

