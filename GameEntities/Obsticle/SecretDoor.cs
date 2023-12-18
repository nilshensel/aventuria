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
        private int[,] textureMap;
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
            textureMap = level.GetTextureMap();
            textureMap[(int)y,(int) x] = 5;
        }

            public override void takeDamage(double amount)
            {
                CurrentHP -= amount;
                if (CurrentHP <= 0)
                {
                    Destroy();
                    levelBuilder.GenerateSecretRoom((int) Y / 16, (int) X / 16);
                    
                }
            }
        }
    }

