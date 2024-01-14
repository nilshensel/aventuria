using Aventuria.Engine.Methods;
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
        public Barrel(float x, float y) : base()
        {
			Depth = 9997;
			
            X = 16 * x;
            Y = 16 * y - 5;
            Hitbox.Set(16, 21);
            MaxHP = 150;
            CurrentHP = MaxHP;
            Texture = TextureManager.LoadMTexture("Barrel", @"Objects\props\Barrel.png", new Vector2(0, 0), 3);
			TextureSpeed = 0;

			Console.WriteLine(CurrentHP / MaxHP * 2);
        }
        public override void takeDamage(double amount)
        {
            CurrentHP -= amount;

			if(CurrentHP > 0) 
			{
				TextureFrame = (float)Math.Ceiling(Texture.FrameCount - (CurrentHP / MaxHP * Texture.FrameCount));
			}
            else
            {
                Destroy();
                int itemType = Program.GameRandom.Next(0, 10);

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


