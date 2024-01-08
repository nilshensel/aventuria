using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Enemies;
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


        }
        public override void takeDamage(double amount)
        {
            CurrentHP -= amount;
            if (CurrentHP <= 100 && CurrentHP > 50)
            {
                Texture = TextureManager.Get("Barrel1");
            }
            else if (CurrentHP <= 50 && CurrentHP > 0)
            {
                Texture = TextureManager.Get("Barrel2");
            }
            else if (CurrentHP <= 0)
            {
                Destroy();
                Effect();
            }
        }
    }
}


