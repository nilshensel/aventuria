using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.Items;
using Aventuria.Methods;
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
    internal class Barrel : DestroyableObsticle
    {
        private Random random;

        public Barrel(float x, float y) : base()
        {
            X = 16 * x;
            Y = 16 * y - 5;
            Hitbox.Set(16, 21);
            MaxHP = 150;
            CurrentHP = MaxHP;
            TextureManager.LoadMTexture("Barrel", @"Objects\props\Barrel.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("Barrel1", @"Objects\props\Barrel_1.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("Barrel2", @"Objects\props\Barrel_2.png", new Vector2(0, -8), 1);
            Texture = TextureManager.Get("Barrel");
            random = new Random();
        }
        public override void takeDamage(double amount)
        {
            CurrentHP -= amount;
            if (CurrentHP <= 100 && CurrentHP > 50)
            {
                Texture = TextureManager.Get("Barrel1");
                SoundManager soundManager = new SoundManager("/Sounds/Barrel3.wav");
                soundManager.PlaySound(0.05f);
            }
            else if (CurrentHP <= 50 && CurrentHP > 0)
            {
                Texture = TextureManager.Get("Barrel2");
                SoundManager soundManager = new SoundManager("/Sounds/Barrel4.wav");
                soundManager.PlaySound(0.05f);
            }
            else if (CurrentHP <= 0)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Barrel2.wav");
                soundManager.PlaySound(0.05f);
                Destroy();
                int itemType = random.Next(0, 10);

                switch (itemType)
                {
                    case 1:
                        new HealthPack(X, Y);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}


